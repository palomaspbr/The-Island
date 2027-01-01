using UnityEngine;
using UnityEngine.UI;

/// <summary>Plays a sound at each step of its slider, to hear how loud the sound effects are.</summary>
[RequireComponent(typeof(Slider))]
public class SliderSound : MonoBehaviour
{
    [SerializeField] private SoundEffect sound;

    private void Awake()
    {
        GetComponent<Slider>().onValueChanged.AddListener(_ => sound.Play());
    }
}
