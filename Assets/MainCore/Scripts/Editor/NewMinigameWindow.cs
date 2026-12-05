using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FogHub.EditorTools
{
    /// <summary>
    /// FoG > Criar novo minigame...
    /// Cria Assets/Minigames/&lt;Pasta&gt;/ com a cena (cópia do template), o script e a ficha (MinigameInfo).
    /// </summary>
    public class NewMinigameWindow : EditorWindow
    {
        const string MinigamesFolder = "Assets/Minigames";
        public const string TemplateScenePath = "Assets/MainCore/Template/MinigameTemplate.unity";
        const string ScriptTemplatePath = "Assets/MainCore/Template/MinigameScript.cs.txt";
        const string PendingKey = "FogHub.NewMinigame.Pending";

        string displayName = "";
        string id = "";
        bool idEditedByHand;
        string author = "";
        string instruction = "";
        string controls = "";
        float duration = 5f;
        float durationAtMaxLevel = 3.5f;
        bool winOnTimeout;

        [MenuItem("FoG/Criar novo minigame...", priority = 0)]
        static void Open()
        {
            var window = GetWindow<NewMinigameWindow>(true, "Criar novo minigame", true);
            window.minSize = new Vector2(460, 360);
        }

        void OnGUI()
        {
            EditorGUIUtility.labelWidth = 200;
            EditorGUILayout.HelpBox(
                "Cria a pasta Assets/Minigames/<Pasta> com cena, script e ficha (MinigameInfo) prontos.\n" +
                "Depois é só programar o jogo e chamar Win() ou Lose().", MessageType.Info);
            EditorGUILayout.Space();

            displayName = EditorGUILayout.TextField(new GUIContent("Nome", "Como aparece no menu do hub."), displayName);
            if (!idEditedByHand) id = ToIdentifier(displayName);

            EditorGUI.BeginChangeCheck();
            id = EditorGUILayout.TextField(new GUIContent("Pasta / código",
                "Nome da pasta, da cena e da classe. Só letras, números e _."), id);
            if (EditorGUI.EndChangeCheck()) idEditedByHand = true;

            author = EditorGUILayout.TextField(new GUIContent("Autor(es)"), author);
            instruction = EditorGUILayout.TextField(new GUIContent("Instrução",
                "Ordem curta que aparece antes do jogo, estilo WarioWare: Pule!, Desvie!, Acerte!"), instruction);
            controls = EditorGUILayout.TextField(new GUIContent("Controles (opcional)",
                "Dica embaixo da instrução. Ex.: Mouse, ← → ou A D, Espaço."), controls);
            winOnTimeout = EditorGUILayout.Toggle(new GUIContent("Vence quando o tempo acaba",
                "Marque para jogos de sobrevivência (ex.: Desvie!). Desmarcado: tempo acabar = derrota."), winOnTimeout);
            duration = EditorGUILayout.Slider(new GUIContent("Duração no nível 1 (s)",
                "Segundos que o jogador tem no nível mais fácil."), duration, 1.5f, 15f);
            durationAtMaxLevel = EditorGUILayout.Slider(new GUIContent("Duração no nível máx. (s)",
                "Segundos no nível mais difícil. Menos tempo = mais difícil. " +
                "Em jogos de sobrevivência, deixe igual à duração do nível 1."), durationAtMaxLevel, 1.5f, 15f);

            EditorGUILayout.Space();
            string error = Validate();
            if (error != null) EditorGUILayout.HelpBox(error, MessageType.Warning);

            using (new EditorGUI.DisabledScope(error != null))
            {
                if (GUILayout.Button("Criar minigame", GUILayout.Height(34))) Create();
            }
        }

        string Validate()
        {
            if (string.IsNullOrWhiteSpace(displayName)) return "Dê um nome ao minigame.";
            if (string.IsNullOrEmpty(id)) return "A pasta/código não pode ficar vazia.";
            if (!Regex.IsMatch(id, "^[A-Za-z][A-Za-z0-9_]*$"))
                return "Pasta/código: só letras sem acento, números e _ (começando com letra).";
            if (IsReserved(id)) return $"'{id}' é um nome reservado do hub. Escolha outro.";
            if (AssetDatabase.IsValidFolder($"{MinigamesFolder}/{id}")) return $"Já existe a pasta {MinigamesFolder}/{id}.";
            if (string.IsNullOrWhiteSpace(instruction)) return "Escreva a instrução (ex.: Pule!).";
            if (!File.Exists(TemplateScenePath)) return "Cena template não encontrada em " + TemplateScenePath;
            if (!File.Exists(ScriptTemplatePath)) return "Template de script não encontrado em " + ScriptTemplatePath;
            return null;
        }

        /// <summary>Evita nomes que colidiriam com tipos/namespaces do hub (FogHub.*).</summary>
        static bool IsReserved(string name) =>
            name == "UI" || name == "EditorTools" || name == "Minigames" ||
            typeof(Minigame).Assembly.GetType("FogHub." + name) != null;

        void Create()
        {
            string folder = $"{MinigamesFolder}/{id}";
            if (!AssetDatabase.IsValidFolder(MinigamesFolder)) AssetDatabase.CreateFolder("Assets", "Minigames");
            AssetDatabase.CreateFolder(MinigamesFolder, id);

            string scenePath = $"{folder}/{id}.unity";
            if (!AssetDatabase.CopyAsset(TemplateScenePath, scenePath))
            {
                Debug.LogError("[FoG] Não consegui copiar a cena template.");
                return;
            }

            string className = id + "Minigame";
            string scriptPath = $"{folder}/{className}.cs";
            string code = File.ReadAllText(ScriptTemplatePath)
                .Replace("#ID#", id)
                .Replace("#NAME#", displayName.Trim())
                .Replace("#AUTHOR#", string.IsNullOrWhiteSpace(author) ? "?" : author.Trim());
            File.WriteAllText(scriptPath, code, new UTF8Encoding(false));

            var info = CreateInstance<MinigameInfo>();
            info.displayName = displayName.Trim();
            info.author = author.Trim();
            info.instruction = instruction.Trim();
            info.controls = controls.Trim();
            info.duration = duration;
            info.durationAtMaxLevel = durationAtMaxLevel;
            info.winOnTimeout = winOnTimeout;
            info.scene = new SceneReference { path = scenePath, guid = AssetDatabase.AssetPathToGUID(scenePath) };
            string infoPath = $"{folder}/{id}.asset";
            AssetDatabase.CreateAsset(info, infoPath);
            AssetDatabase.SaveAssets();

            // O script só existe depois de compilar: terminamos o trabalho após o reload.
            SessionState.SetString(PendingKey, string.Join("|", scenePath, $"FogHub.Minigames.{id}.{className}", infoPath, scriptPath));
            AssetDatabase.ImportAsset(scriptPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.Refresh();
            Close();
        }

        [InitializeOnLoadMethod]
        static void AfterReload() => EditorApplication.delayCall += FinishPending;

        static void FinishPending()
        {
            string pending = SessionState.GetString(PendingKey, "");
            if (string.IsNullOrEmpty(pending)) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += FinishPending;
                return;
            }
            SessionState.EraseString(PendingKey);

            var parts = pending.Split('|');
            string scenePath = parts[0], typeName = parts[1], infoPath = parts[2], scriptPath = parts[3];

            var type = TypeCache.GetTypesDerivedFrom<Minigame>().FirstOrDefault(t => t.FullName == typeName);
            if (type == null)
            {
                Debug.LogError($"[FoG] Não encontrei a classe {typeName}. Corrija os erros de compilação e " +
                               $"arraste {scriptPath} para o objeto 'Minigame' da cena {scenePath}.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning($"[FoG] Minigame criado, mas falta arrastar {scriptPath} para o objeto 'Minigame' da cena {scenePath}.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Minigame");
            if (root == null) root = new GameObject("Minigame");
            if (root.GetComponent(type) == null) root.AddComponent(type);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            MinigameCatalogSync.Sync(false);

            var info = AssetDatabase.LoadAssetAtPath<MinigameInfo>(infoPath);
            Selection.activeObject = info;
            EditorGUIUtility.PingObject(info);

            EditorUtility.DisplayDialog("Minigame criado!",
                $"Pronto! Tudo está em {Path.GetDirectoryName(scenePath).Replace('\\', '/')}:\n\n" +
                $"• {Path.GetFileName(scenePath)}  (cena, já aberta)\n" +
                $"• {Path.GetFileName(scriptPath)}  (seu código)\n" +
                $"• {Path.GetFileName(infoPath)}  (nome, instrução, tempo...)\n\n" +
                "Aperte Play para testar. Coloque tudo do seu jogo dentro dessa pasta.", "Bora!");
        }

        /// <summary>"Pegue a Moeda!" → "PegueAMoeda"</summary>
        static string ToIdentifier(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var builder = new StringBuilder();
            bool upperNext = true;
            foreach (char c in text.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (c < 128 && char.IsLetterOrDigit(c))
                {
                    builder.Append(upperNext ? char.ToUpperInvariant(c) : c);
                    upperNext = false;
                }
                else upperNext = true;
            }
            string result = builder.ToString();
            if (result.Length > 0 && char.IsDigit(result[0])) result = "Jogo" + result;
            return result;
        }
    }
}
