using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject projectile;
    public Transform spanwPos;

    public float offsetX = 0, offsetY = 0;
    private float curOffset;

    public void Spawn() {
        if (transform.localScale.x <= 0) {
            curOffset = -offsetX;
        } else {
            curOffset = offsetX;
        }

        Instantiate(projectile, spanwPos.position + new Vector3(curOffset, offsetY, 0), Quaternion.identity);
    }

    public void DamageUp()
    {
        FireBall ball = projectile.GetComponent<FireBall>();
        if (ball != null) ball.damage += 10;
    }

    public int ShowDamage(){
        FireBall ball = projectile.GetComponent<FireBall>();
        if (ball == null) return 0;

        return ball.damage;
    }
}
