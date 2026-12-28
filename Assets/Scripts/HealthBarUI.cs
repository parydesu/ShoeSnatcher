using UnityEngine;
using UnityEngine.UI;

// این اسکریپت روی نوار جون (HeadBar) قرار می‌گیرد
public class HealthBarUI : MonoBehaviour
{
    public Slider slider;

    private void Awake()
    {
        if (slider == null) slider = GetComponentInChildren<Slider>(true);
    }

    // مقدار بین ۰ تا ۱
    public void UpdateBar(float amount)
    {
        if (slider != null) slider.normalizedValue = Mathf.Clamp01(amount);
    }
}
