using UnityEngine;

public class ChestController : MonoBehaviour
{
    // Percentage of picking up certain item from chest
    public int expPercent = 20;
    public int hpPercent = 20;
    public int manaPercent = 20;
    public int lampPercent = 20;

    private bool hasKey = false; // True if key is in chest
    private bool isOpened = false;

    private Animator animator;
    private GameObject[] chests;

    private PlayerController playerController;
    private ResizeLamp lantern;

    // Variables for audio
    private AudioSource chestAudio;
    public AudioClip chestSound;

    void Start() {
        // Initializes object which stats need to change
        animator = GetComponent<Animator>();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        lantern = GameObject.Find("Player").GetComponent<ResizeLamp>();
        // Initializes audio source for chest
        chestAudio = gameObject.AddComponent<AudioSource>();
        chestAudio.spatialBlend = 1.0f;
        // Initializes array of chest objects on the map
        if (chests == null) {
            chests = GameObject.FindGameObjectsWithTag("Chest");
        }
    }

    public void Open() {
        int counter = 0;
        if (!isOpened) {
            // Count how many chests which are not opened on the map
            foreach (GameObject chest in chests) {
                if (chest.GetComponent<Animator>().GetBool("IsOpen") == false) {
                    counter++;
                }
            }
            // If last not opened chest on map, it will have a key in it
            if (counter == 1) {
                hasKey = true;
            }
            // Open animation and sound
            isOpened = true;
            chestAudio.PlayOneShot(chestSound);
            animator.SetBool("IsOpen", true);
            // Function to get random item with percentage
            GetStaff();
            // And if it's last chest, obtain a key with it
            if (hasKey) {
                GetKey();
            }
        }
    }

    public void GetStaff() {
        // Items are obtainable with random chance based on percentage
        // Experience gain to player
        float number = Random.Range(1, 101);
        if (number <= expPercent)
        {
            Debug.Log("Experience gained.");
            playerController.currentExp += 50;
        }
        // Health points flask gain to player
        number = Random.Range(1, 101);
        if (number <= hpPercent)
        {
            Debug.Log("HP flask gained.");
            playerController.hpFlask++;
        }
        // Mana points flask gain to player
        number = Random.Range(1, 101);
        if (number <= manaPercent)
        {
            Debug.Log("MP flask gained.");
            playerController.mpFlask++;
        }
        // Lamp fueling (timer and brightness gain)
        number = Random.Range(1, 101);
        if (number <= lampPercent)
        {
            Debug.Log("Lamp refueled.");
            lantern.SetModifierLight(1.56f);
            lantern.SetModifierTime(120);
        }
    }

    // Key gained to player
    public void GetKey() {
        Debug.Log("Key gained.");
        playerController.keyFound = true;
    }
}
