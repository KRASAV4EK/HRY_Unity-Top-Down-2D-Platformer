using UnityEngine;
using UnityEngine.UI;

public class StatsScore : MonoBehaviour
{
    private GameObject player;
    public Text scoreText;
    public Text lvlText;
    public Text expText;

    int hpMax, hp;
    int mpMax, mp;
    int damageFirst, damageSecond, magicDamage;
    int lvl, exp;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update(){
        GetStats();
        PrintStats();
        PrintLvl();
        PrintExp();
    }

    void GetStats(){
        hpMax = player.GetComponent<PlayerController>().maxHelth;
        hp = player.GetComponent<PlayerController>().currentHealth;
        mpMax = player.GetComponent<PlayerController>().maxMagic;
        mp = player.GetComponent<PlayerController>().currentMagic;
        damageFirst = player.GetComponent<PlayerController>().fastAttackDamage;
        damageSecond = player.GetComponent<PlayerController>().slowAttackDamage;
        lvl = player.GetComponent<PlayerController>().lvl;
        exp = player.GetComponent<PlayerController>().currentExp;
        magicDamage = player.GetComponent<PlayerController>().fireDamage;
    }

    void PrintStats(){
        scoreText.text = hp + "/" + hpMax + "\n";
        scoreText.text += mp + "/" + mpMax + "\n";
        scoreText.text += damageFirst + "|" + damageSecond + "\n";
        scoreText.text += magicDamage;
    }
    void PrintLvl(){
        lvlText.text = (lvl < 10) ? "0" + lvl.ToString() : lvl.ToString();
    }
    void PrintExp(){
        if(exp >= 100) expText.text = exp.ToString() + "/200";
        else if (exp >= 10) expText.text = "0" + exp.ToString() + "/200";
        else expText.text = "00" + exp.ToString() + "/200";
    }
}
