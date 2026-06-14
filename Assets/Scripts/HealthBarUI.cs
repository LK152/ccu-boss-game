using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public NetworkHealth target;
    public Slider slider;

    private bool hasBeenAlive;

    void Start()
    {
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
        }
    }

    void Update()
    {
        if (target != null && slider != null)
        {
            float ratio = target.GetHPRatio();
            slider.value = ratio;
            if (ratio > 0f) hasBeenAlive = true;
            if (hasBeenAlive && ratio <= 0f) gameObject.SetActive(false);
        }
    }
}