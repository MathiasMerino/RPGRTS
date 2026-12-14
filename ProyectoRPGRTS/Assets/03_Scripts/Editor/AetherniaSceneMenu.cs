using Aethernia.Editor.Characters;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aethernia.Editor
{
    public static class AetherniaSceneMenu
    {
        public const string OpenMainSceneItem = "Tools/Aethernia/Open Main Scene";
        public const string MainSceneLabel = "MAIN_SCENE";

        [MenuItem(OpenMainSceneItem, false, 0)]
        public static void OpenMainScene()
        {
            var path = Chapter01Flow.ScenePath;
            var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            if (asset == null)
            {
                Debug.LogError("Aethernia: no se encontró la escena principal en " + path);
                return;
            }
            if (SceneManager.GetActiveScene().path != path || SceneManager.sceneCount != 1)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }
            Selection.activeObject = asset;
            if (!Application.isBatchMode) EditorGUIUtility.PingObject(asset);
        }

        [MenuItem(OpenMainSceneItem, true)]
        private static bool CanOpenMainScene() => !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
