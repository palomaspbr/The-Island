using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Changes scenes with a fade, and fades the music with it. Each scene has its own.</summary>
public class LevelManager : MonoBehaviour
{
    private const float MusicFadeSeconds = 1f;

    public static LevelManager Instance;

    public GameObject transitionsContainer;

    [Tooltip("Off in the intro, which controls the fade itself.")]
    public bool fadeInOnStart = true;

    public bool HasMusic = false;
    public GameObject musica;

    private SceneTransition[] transitions;
    private bool isLoading;

    private void Awake()
    {
        Instance = this;
        transitions = transitionsContainer.GetComponentsInChildren<SceneTransition>();
    }

    private void Start()
    {
        if (fadeInOnStart) StartCoroutine(transitions[0].AnimateTransitionOut());
    }

    public void LoadScene(string sceneName, string transitionName)
    {
        // A door, an answer and the boat can all ask more than once before the scene changes.
        if (isLoading) return;
        isLoading = true;

        StopAllCoroutines();
        StartCoroutine(LoadSceneAsync(sceneName, transitionName));
    }

    private IEnumerator LoadSceneAsync(string sceneName, string transitionName)
    {
        SceneTransition transition = transitions.First(t => t.name == transitionName);
        AsyncOperation scene = SceneManager.LoadSceneAsync(sceneName);
        scene.allowSceneActivation = false;

        if (HasMusic) StartCoroutine(FadeMusicOut(musica.GetComponent<AudioSource>()));

        yield return transition.AnimateTransitionIn();

        // The next scene starts black and fades in by itself.
        scene.allowSceneActivation = true;
    }

    private static IEnumerator FadeMusicOut(AudioSource music)
    {
        float volume = music.volume;
        for (float time = 0; time < MusicFadeSeconds; time += Time.deltaTime)
        {
            music.volume = Mathf.Lerp(volume, 0f, time / MusicFadeSeconds);
            yield return null;
        }
        music.volume = 0f;
    }
}
