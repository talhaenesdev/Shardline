#if UNITY_EDITOR
using Modules.GameplayModule.ViewsMediators;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Modules.GameplayModule.Editor
{
    public static class AudioFeedbackPolishBuilder
    {
        private const string ScenePath = "Assets/Modules/MainModule/Scenes/MainScene.unity";

        [MenuItem("Tools/Shardline/Apply Audio Feedback Polish")]
        public static void Apply()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var camera = GameObject.Find("RunCamera");
            if (camera == null)
                throw new System.InvalidOperationException("RunCamera was not found in MainScene.");

            if (camera.GetComponent<AudioFeedbackView>() == null)
                camera.AddComponent<AudioFeedbackView>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Shardline audio feedback polish applied.");
        }
    }
}
#endif
