using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    private GameObject boss;
    public bool isFinal = false;

    public GameObject dieMenu;
    public GameObject finishMenu;
    public Image dieImage;
    public Image endImage;
    public PlayerController player;
    public GameObject pauseMenuUI;
    public GameObject statsMenu;
    public GameObject[] menuHUD;

    private void Start(){
        if(isFinal) boss = GameObject.FindGameObjectWithTag("Boss");
    }
    
    void Update(){
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(GameIsPaused) Resume();
            else Pause();
        }
        if(player.isDead) DieMenu();
        if(boss != null && boss.GetComponent<Enemy>().isDead){
            End();
        }
    }

    public void Resume(){
        HUDmenu(true);
        pauseMenuUI.SetActive(false);
        statsMenu.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }
    void Pause(){
        HUDmenu(false);
        pauseMenuUI.SetActive(true);
        statsMenu.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    void HUDmenu(bool isTurnOn){
        foreach(GameObject obj in menuHUD){
            obj.SetActive(isTurnOn);
        }
    }

    void End(){
        HUDmenu(false);
        finishMenu.SetActive(true);
        StartCoroutine(Darkening(endImage));
    }

    public void DieMenu(){
        HUDmenu(false);
        dieMenu.SetActive(true);
        player.isDead = false;
        StartCoroutine(Darkening(dieImage));
    }

    IEnumerator Darkening(Image image){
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
    }

    public void GoToMenu(){
        // SceneManager.LoadScene("Menu");
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }
    public void QuitGame(){
        Application.Quit();
    }

    public void Respawn(){
        if(player.isTutorial) SceneManager.LoadScene(1);
        else SceneManager.LoadScene(2);
    }

}
