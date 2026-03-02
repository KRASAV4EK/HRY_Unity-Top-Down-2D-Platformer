using UnityEngine;
using UnityEngine.UI;

public class ItemScore : MonoBehaviour
{
    private GameObject player;
    public Text scoreText;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update(){
        int hpFlaskScore = player.GetComponent<PlayerController>().hpFlask;
        int mpFlaskScore = player.GetComponent<PlayerController>().mpFlask;
        scoreText.text = (hpFlaskScore < 10) ? "0" + hpFlaskScore.ToString() : hpFlaskScore.ToString();
        scoreText.text += "\n";
        scoreText.text += (mpFlaskScore < 10) ? "0" + mpFlaskScore.ToString() : mpFlaskScore.ToString();
    }
}
