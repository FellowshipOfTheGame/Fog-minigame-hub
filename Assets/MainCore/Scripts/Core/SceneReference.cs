using System;

namespace FogHub
{
    /// <summary>
    /// Referência a uma cena que aparece no Inspector como um campo de arrastar-e-soltar.
    /// Guarda o GUID (para sobreviver a renomeações) e o caminho (usado para carregar a cena).
    /// </summary>
    [Serializable]
    public class SceneReference
    {
        public string guid;
        public string path;

        public bool IsSet => !string.IsNullOrEmpty(path);

        public override string ToString() => path;
    }
}
