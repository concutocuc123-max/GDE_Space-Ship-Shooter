using UnityEditor;

namespace Lab04.Tools
{
    // Package không mang theo Layer: tự tạo layer 10 Player và 11 Bullet khi import.
    [InitializeOnLoad]
    public static class Lab04Setup
    {
        public const int PLAYER_LAYER = 10;
        public const int BULLET_LAYER = 11;

        static Lab04Setup()
        {
            EditorApplication.delayCall += Apply;
        }

        public static void Apply()
        {
            var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = manager.FindProperty("layers");
            SetLayer(layers, PLAYER_LAYER, "Player");
            SetLayer(layers, BULLET_LAYER, "Bullet");
            manager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetLayer(SerializedProperty layers, int index, string name)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(layer.stringValue)) layer.stringValue = name;
        }
    }
}
