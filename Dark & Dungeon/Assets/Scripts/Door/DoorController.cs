using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{
    public GameObject darkMode; 
    public Image image;
    private Animator animator;
    private PlayerController player;
    // Variables to audio for door opening sound
    private AudioSource doorAudio;
    public AudioClip doorSound;

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        // Setting up audio source for door opening sound
        doorAudio = gameObject.AddComponent<AudioSource>();
        doorAudio.spatialBlend = 1.0f;
    }

    public void OnTriggerEnter2D(Collider2D otherObject)
    {
        if (otherObject.CompareTag("Player") && player.keyFound)
        {
            // Plays door opening sound
            doorAudio.PlayOneShot(doorSound);
            animator.SetTrigger("Open");
            ManagerHelper.isNew = false;
            player.SavePlayer();
            darkMode.SetActive(true);
            StartCoroutine(NextLevel());
        }
    }

    private IEnumerator NextLevel(){
        float elapsedTime = 0f;
        float fadeDuration = 1.5f;

        Color startColor = image.color;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, 1f);

        while (elapsedTime < fadeDuration)
        {
            image.color = Color.Lerp(startColor, targetColor, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        image.color = targetColor;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
