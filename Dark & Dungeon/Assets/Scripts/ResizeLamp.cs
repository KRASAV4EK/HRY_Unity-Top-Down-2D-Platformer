using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ResizeLamp : MonoBehaviour
{
    // Time in seconds for lamp timer
    public float timeLeft;
    // Default outer radius for lamp
    public float lightRadius = 4f;

    private PlayerController playerController;
    private Light2D lamp;
    // Modifier for updating time on timer
    private int modifierTime = 0;
    // Value for correct updating of time on timer
    private int currentTime = 0;
    // Modifier for updating radius of light for lamp
    private float modifierLight = 0.0f;
    private const float step = 0.022f;

    void Start() {
        // Get objects references
        playerController = GetComponent<PlayerController>();
        lamp = GetComponent<Light2D>();
        // Initialize lamp light radius 
        lamp.pointLightOuterRadius = lightRadius;
        // Scheduled update for lamp light
        InvokeRepeating("UpdatingLamp", 0.0f, 1.0f);
    }
    void Update(){
        // Use function if this variables was changed
        if (modifierTime != 0 || modifierLight != 0.0f) {
            FuelLamp();
        }
        // Time for timer seconds update (seconds = radius/step)
        timeLeft = lamp.pointLightOuterRadius / step;
    }
    void UpdatingLamp()
    {
        // Update lamp by substrating step(float value)
        if(lamp.pointLightOuterRadius > 0) {
            lamp.pointLightOuterRadius -= step;
            /* Invoke death of the player after radius of the light of lamp
             is deplited */
            if (lamp.pointLightOuterRadius <= .5f)
            {
                playerController.isDead = true;
            }
            // Value for correct updating of time on timer
            currentTime++;
        }
    }
    
    public void FuelLamp() {
        if(modifierLight != 0.0f) {
            // Update radius of light by adding but until value of 4
            if (lamp.pointLightOuterRadius > 2.44f) {
                lamp.pointLightOuterRadius = 4;
            } else {
                lamp.pointLightOuterRadius += modifierLight;
            }
            modifierLight = 0.0f;
        }
        if (modifierTime != 0) {
            // Update time for timer by substracting but until value of 0
            if (currentTime < 120){
                currentTime = 0;
            } else {
                currentTime -= modifierTime;
            }
            modifierTime = 0;
        }
    }

    // Getter function for time on timer
    public float GetTimeLeft()
    {
        return timeLeft;
    }
    
    // Setter for modifierLight value
    public void SetModifierLight(float value)
    {
        modifierLight = value;
    }

    // Setter for modifierLight values
    public void SetModifierTime(int value)
    {
        modifierTime = value;
    }
}
