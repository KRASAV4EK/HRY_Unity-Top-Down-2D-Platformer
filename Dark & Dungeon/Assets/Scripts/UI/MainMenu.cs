using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayNewGame(){
        ManagerHelper.isNew = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void PlayLoadGame(){
        ManagerHelper.isNew = false;
        PlayerData data = SaveSystem.LoadPlayer();
        if(data.isTutorial) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        else SceneManager.LoadScene(2);
    }

    public void ExitGame(){
        Application.Quit();
    }
}
