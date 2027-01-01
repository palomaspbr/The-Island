using UnityEngine;

/// <summary>Level 5: shows the decoded text when Shu spins 13 times without stopping.</summary>
public class RotDog : MonoBehaviour
{
    private const int SpinsNeeded = 13;
    private const float SecondsToGiveUp = 4f;

    public int rotacoes;
    public float tempo = 0;

    private AudioSource audioSource;
    public AudioClip clip;

    public GameObject texto;
    public GameObject texto_novo;
    public GameObject texto_novo_2;

    private bool isSolved;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isSolved) return;

        tempo += Time.deltaTime;
        if (tempo >= SecondsToGiveUp) rotacoes = 0;

        if (GameInput.KeysControlShu && Input.GetKeyDown(KeyCode.Z)) Rodou();
    }

    public void Rodou()
    {
        tempo = 0;
        rotacoes += 1;
        if (rotacoes == SpinsNeeded) Solve();
    }

    private void Solve()
    {
        isSolved = true;
        audioSource.PlayOneShot(clip);
        texto.SetActive(false);
        texto_novo.SetActive(true);
        texto_novo_2.SetActive(true);
        GameProgress.CanLeaveIsland = true;
    }
}
