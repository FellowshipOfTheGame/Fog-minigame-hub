using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FogHub.EditorTools
{
    /// <summary>
    /// Mantém o catálogo de minigames e a lista de cenas do build em dia, sozinho:
    /// encontra todos os MinigameInfo do projeto, preenche o MinigameCatalog e coloca
    /// as cenas no Build Profile. Roda ao apertar Play, antes de buildar e pelo menu.
    ///
    /// Se der conflito de merge no MinigameCatalog.asset ou no EditorBuildSettings.asset,
    /// aceite qualquer um dos lados e aperte Play: a lista é refeita do zero.
    /// </summary>
    [InitializeOnLoad]
    public static class MinigameCatalogSync
    {
        public const string CatalogAssetPath = "Assets/MainCore/Resources/MinigameCatalog.asset";

        static MinigameCatalogSync()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode) Sync(false);
            };
        }

        [MenuItem("FoG/Atualizar catálogo de minigames", priority = 20)]
        static void SyncFromMenu()
        {
            var catalog = Sync(true);
            Selection.activeObject = catalog;
            EditorGUIUtility.PingObject(catalog);
        }

        public static MinigameCatalog Sync(bool verbose)
        {
            var catalog = GetOrCreateCatalog();

            var infos = AssetDatabase.FindAssets("t:" + nameof(MinigameInfo))
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(p => p)
                .Select(AssetDatabase.LoadAssetAtPath<MinigameInfo>)
                .Where(i => i != null)
                .ToList();

            foreach (var info in infos)
            {
                FixScenePath(info);
                if (!info.scene.IsSet)
                    Debug.LogWarning($"[FoG] O minigame '{info.displayName}' está sem cena. Arraste a cena no campo 'Scene'.", info);
            }

            if (!catalog.minigames.SequenceEqual(infos))
            {
                catalog.minigames = infos;
                EditorUtility.SetDirty(catalog);
                AssetDatabase.SaveAssetIfDirty(catalog);
            }

            SyncBuildScenes(infos);

            if (verbose)
                Debug.Log($"[FoG] Catálogo atualizado: {infos.Count} minigame(s), {catalog.GetPlayable().Count} disponível(is) no hub.", catalog);
            return catalog;
        }

        static MinigameCatalog GetOrCreateCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<MinigameCatalog>(CatalogAssetPath);
            if (catalog != null) return catalog;

            Directory.CreateDirectory(Path.GetDirectoryName(CatalogAssetPath));
            catalog = ScriptableObject.CreateInstance<MinigameCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogAssetPath);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        /// <summary>Se a cena foi movida/renomeada, atualiza o caminho a partir do GUID.</summary>
        static void FixScenePath(MinigameInfo info)
        {
            if (info.scene == null) info.scene = new SceneReference();
            var scene = info.scene;
            string fromGuid = string.IsNullOrEmpty(scene.guid) ? null : AssetDatabase.GUIDToAssetPath(scene.guid);

            if (!string.IsNullOrEmpty(fromGuid) && fromGuid != scene.path)
                scene.path = fromGuid;
            else if (string.IsNullOrEmpty(scene.guid) && !string.IsNullOrEmpty(scene.path))
                scene.guid = AssetDatabase.AssetPathToGUID(scene.path);
            else
                return;

            EditorUtility.SetDirty(info);
            AssetDatabase.SaveAssetIfDirty(info);
        }

        /// <summary>Menu principal sempre em primeiro; depois as cenas que já estavam; depois os minigames.</summary>
        static void SyncBuildScenes(List<MinigameInfo> infos)
        {
            var current = EditorBuildSettings.scenes;
            var wanted = new List<EditorBuildSettingsScene>();

            void Add(string path, bool enabled)
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
                if (wanted.Any(s => s.path == path)) return;
                wanted.Add(new EditorBuildSettingsScene(path, enabled));
            }

            Add(MinigameCatalog.MenuScenePath, true);
            foreach (var scene in current) Add(scene.path, scene.enabled);
            foreach (var info in infos) Add(info.scene.path, true);

            bool changed = current.Length != wanted.Count ||
                           current.Where((s, i) => s.path != wanted[i].path || s.enabled != wanted[i].enabled).Any();
            if (!changed) return;

            EditorBuildSettings.scenes = wanted.ToArray();
            // Sem isto a lista nova fica só na memória do editor e o
            // ProjectSettings/EditorBuildSettings.asset só é gravado quando o Unity salva o
            // projeto: quem resolve um merge e dá Play acabaria commitando a lista antiga.
            AssetDatabase.SaveAssets();
        }
    }

    class MinigameCatalogBuildStep : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport report) => MinigameCatalogSync.Sync(true);
    }
}
