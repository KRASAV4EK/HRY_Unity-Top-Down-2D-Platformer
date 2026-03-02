[System.Serializable]
public class PlayerData{
    public bool isNewGame;
    public bool isTutorial;
    public int lvl;
    //HP, MP
    public int maxHelth;
    public int currentHealth;
    public int maxMagic;
    public int currentMagic;
    //Rool and Magic cooldowm
    public int maxStamina;
    public int cooldownMagic;
    //damage
    public int fastAttackDamage;
    public int slowAttackDamage;
    //flask
    public int hpFlask;
    public int mpFlask;

    public PlayerData(PlayerController player){
        isNewGame = player.isNewGame;
        isTutorial = player.isTutorial;
        lvl = player.lvl;

        maxHelth = player.maxHelth;
        currentHealth = player.currentHealth;
        maxMagic = player.maxMagic;
        currentMagic = player.currentMagic;

        maxStamina = player.maxStamina;
        cooldownMagic = player.cooldownMagic;

        fastAttackDamage = player.fastAttackDamage;
        slowAttackDamage = player.slowAttackDamage;

        hpFlask = player.hpFlask;
        mpFlask = player.mpFlask;

    }
}
