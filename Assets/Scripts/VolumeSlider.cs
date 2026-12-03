using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour, IPointerUpHandler
{
    public enum Channel { Music, Sfx }

    [SerializeField] private Channel channel = Channel.Music;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0.0001f;
        slider.maxValue = 1f;
    }

    private void OnEnable()
    {
        float saved = 1f;
        if (MusicManager.Instance != null)
            saved = channel == Channel.Music ? MusicManager.Instance.MusicVolume
                                             : MusicManager.Instance.SfxVolume;

        slider.SetValueWithoutNotify(Mathf.Clamp(saved, 0.0001f, 1f));
        slider.onValueChanged.AddListener(OnChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnChanged);
        SaveToDisk();
    }

    private void OnChanged(float value)
    {
        if (MusicManager.Instance == null) return;

        if (channel == Channel.Music) MusicManager.Instance.SetMusicVolume(value);
        else MusicManager.Instance.SetSfxVolume(value);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SaveToDisk();
        if (channel == Channel.Sfx && MusicManager.Instance != null)
            MusicManager.Instance.PlayClick();
    }

    private static void SaveToDisk()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.Data != null)
            SaveManager.Instance.Save();
    }
}
