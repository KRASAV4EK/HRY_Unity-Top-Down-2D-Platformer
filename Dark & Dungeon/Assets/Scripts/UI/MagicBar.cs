using UnityEngine;
using UnityEngine.UI;

public class MagicBar : MonoBehaviour
{
    public Slider slider;
    public Image fill;

    public void SetMaxMagic(int magic){
        slider.maxValue = magic;
        slider.value = magic;
    }
    
    public void SetMagic(int magic){
        slider.value = magic;
    }
}
