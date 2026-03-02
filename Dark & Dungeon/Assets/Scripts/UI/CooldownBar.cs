using UnityEngine;
using UnityEngine.UI;

public class CooldownBar : MonoBehaviour
{
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    public void SetMaxCooldown(int delay){
        slider.maxValue = delay;
        slider.value = delay;

        fill.color = gradient.Evaluate(1f);
    }
    
    public void SetCooldown(int delay){
        slider.value = delay;

        fill.color = gradient.Evaluate(slider.normalizedValue);
    }
}
