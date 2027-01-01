using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Checks that every scene can play sounds and that no sound was left empty.</summary>
public class SoundTests
{
    [Test]
    public void EveryScene_HasItsSounds()
    {
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            EditorSceneManager.OpenScene(scene.path);
            Assert.AreEqual(1, Find<SoundPlayer>().Length, "Sound players in " + scene.path);

            foreach (AudioSource source in Find<AudioSource>())
                Assert.IsNotNull(source.GetComponent<VolumeFollower>(), $"{scene.path}: {source.name} ignores the volume of the menus.");

            foreach (MonoBehaviour script in Find<MonoBehaviour>())
                AssertSoundsAreFilled(script, scene.path);
        }
    }

    [Test]
    public void EverySound_HasAClip()
    {
        string[] sounds = AssetDatabase.FindAssets("t:SoundEffect", new[] { "Assets" });
        Assert.IsNotEmpty(sounds);

        foreach (string guid in sounds)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SoundEffect>(path).clip, path);
        }
    }

    private static void AssertSoundsAreFilled(MonoBehaviour script, string scene)
    {
        SerializedProperty field = new SerializedObject(script).GetIterator();
        while (field.NextVisible(true))
        {
            if (field.type == "PPtr<$SoundEffect>")
                Assert.IsNotNull(field.objectReferenceValue, $"{scene}: {script.name}, {script.GetType().Name}, {field.name}");
        }
    }

    private static T[] Find<T>() where T : Object
    {
        return Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }
}
