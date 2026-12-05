#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using Vexora.Match;

namespace Vexora.Editor
{
    public static class VexoraSceneBuilder
    {
        [MenuItem("VEXORA/Создать тренировочную арену")]
        public static void CreateTrainingArena()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("VEXORA_RUNTIME").AddComponent<ArenaSceneBootstrap>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/ТренировочнаяАрена.unity");
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("VEXORA", "Сцена создана. Нажмите Play для запуска локального матча 3×3.", "Понятно");
        }
    }
}
#endif