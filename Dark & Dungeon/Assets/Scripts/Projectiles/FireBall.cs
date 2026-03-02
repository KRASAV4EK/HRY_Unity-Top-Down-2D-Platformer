using UnityEngine;

public class FireBall : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D rb;

    public float speed = 2.5f;
    public float timeOfLife = 3;
    public int damage = 10;

    private float timer;
    // Sound for hitting with fireball
    public AudioClip hitSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");

        rb.velocity = new Vector2(1, 0) * speed;

        if (player.transform.localScale.x <= 0)
        {
            transform.localScale = new Vector2(-1, 1);
            rb.velocity *= -1;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > timeOfLife)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D otherObject)
    {
        if (otherObject.CompareTag("Enemy") || otherObject.CompareTag("Boss"))
        {
            otherObject.gameObject.GetComponent<Enemy>().TakeDamage(damage);
            /* Plays sound by adding audio source in world on fireball hitspot
            and then deletes audio source after done playing sound*/
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
            Destroy(gameObject);
        }
        else if (otherObject.CompareTag("Wall"))
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
            Destroy(gameObject);
        }
    }
}
