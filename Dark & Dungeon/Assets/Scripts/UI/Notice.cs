using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Notice : MonoBehaviour{

    private GameObject player;
    public Text scoreText;

    int startLvl;
    int startExp;
    int startHpFlask;
    int startMpFlask;
    bool key;

    bool cleaner;

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player");

        startLvl = player.GetComponent<PlayerController>().lvl;
        startExp = player.GetComponent<PlayerController>().currentExp;
        startHpFlask = player.GetComponent<PlayerController>().hpFlask;
        startMpFlask = player.GetComponent<PlayerController>().mpFlask;
        key = player.GetComponent<PlayerController>().keyFound;

    }

    void Update(){
        Wathing();
    }

    void Wathing(){
        cleaner = true;
        if(startExp != player.GetComponent<PlayerController>().currentExp){
            if (player.GetComponent<PlayerController>().currentExp != 0) Printing(0);
            startExp = player.GetComponent<PlayerController>().currentExp;

        }else if(startLvl != player.GetComponent<PlayerController>().lvl){
            Printing(1);
            startLvl = player.GetComponent<PlayerController>().lvl;

        } else if(startHpFlask != player.GetComponent<PlayerController>().hpFlask){
            if(startHpFlask < player.GetComponent<PlayerController>().hpFlask) Printing(2);
            else Printing(12);
            startHpFlask = player.GetComponent<PlayerController>().hpFlask;
        }else if(startMpFlask != player.GetComponent<PlayerController>().mpFlask){
            if(startMpFlask < player.GetComponent<PlayerController>().mpFlask) Printing(3);
            else Printing(13);
            startMpFlask = player.GetComponent<PlayerController>().mpFlask;
        }else if(key != player.GetComponent<PlayerController>().keyFound){
            Printing(4);
            key = player.GetComponent<PlayerController>().keyFound;
        } else{
            cleaner = false;
        }

        if (cleaner) StartCoroutine(Cleaning());
    }
    void Printing(int option){
        switch(option){
            case 0:
                scoreText.text += "+50 exp";
                break;
            case 1:
                scoreText.text += "new lvl";
                break;
            case 2:
                scoreText.text += "+hp flask";
                break;
            case 12:
                scoreText.text += "used hp flask";
                break;
            case 3:
                scoreText.text += "+mp flask";
                break;
            case 13:
                scoreText.text += "used mp flask";
                break;
            case 4:
                scoreText.text += "key found";
                break;
        }
        scoreText.text += "\n";
    }

    bool Alert(){
        return true;
        // return exp.GetComponent<Enemy>().isDead;
    }

    IEnumerator Cleaning(){
        yield return new WaitForSeconds(2f);
        scoreText.text = "";
    }
}
