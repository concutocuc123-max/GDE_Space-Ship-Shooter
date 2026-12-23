using UnityEditor;

namespace Lab03.Tools
{
    // Package không mang theo Layer: tự tạo layer 9 Cloud khi import.
    [InitializeOnLoad]
    public static class Lab03Setup
    {
        private const string LAYER = "Cloud";
        private const int LAYER_INDEX = 9;

        static Lab03Setup()
        {
            EditorApplication.delayCall += Apply;
        }

        public static void Apply()
        {
            var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layer = manager.FindProperty("layers").GetArrayElementAtIndex(LAYER_INDEX);
            if (!string.IsNullOrEmpty(layer.stringValue)) return;
            layer.stringValue = LAYER;
            manager.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
