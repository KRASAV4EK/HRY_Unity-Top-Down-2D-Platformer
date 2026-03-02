using UnityEngine;

public class BossHealthBar : MonoBehaviour{
    private GameObject boss;

    private int maxHP, currentHP;
    public HealthBar healthBar;

    private void Start()
    {
        boss = GameObject.FindGameObjectWithTag("Boss");
        healthBar.SetMaxHealth(boss.GetComponent<Enemy>().maxHelth);
    }

    void Update(){
        healthBar.SetHealth(boss.GetComponent<Enemy>().currentHealth);
    }
}
