using UnityEngine;
using UnityEngine.UI;

/// <summary>A slider of the menus that changes the volume of the music or of the sound effects.</summary>
[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private VolumeKind kind;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(Change);
    }

    private void OnEnable()
    {
        slider.SetValueWithoutNotify(GameVolume.Get(kind) * slider.maxValue);
    }

    private void Change(float value)
    {
        GameVolume.Set(kind, value / slider.maxValue);
    }
}
