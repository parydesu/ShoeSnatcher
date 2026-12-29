using UnityEngine;
using UnityEngine.UI;

// روی آبجکت Menu. مقدارها ذخیره می‌شن و توی بازی هم اعمال می‌شن
public class SettingsMenu : MonoBehaviour
{
    public Slider musicSlider;        // 0 تا 1
    public Slider sfxSlider;          // 0 تا 1
    public Slider sensitivitySlider;  // 0.5 تا 5

    void Start()
    {
        Bind(musicSlider, "music", 1f);
        Bind(sfxSlider, "sfx", 1f);
        Bind(sensitivitySlider, "sensitivity", 2f);
    }

    private void Bind(Slider slider, string key, float fallback)
    {
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(key, fallback));
        slider.onValueChanged.AddListener(value =>
        {
            PlayerPrefs.SetFloat(key, value);
            AudioManager.ApplyVolumes();
        });
    }
}
