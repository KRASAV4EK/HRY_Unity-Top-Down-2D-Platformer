using UnityEngine;

public class Arrow : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D rb;

    public float speed = 2.5f;
    public float timeOfLife = 3;
    public int damage = 10;

    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");

        rb.velocity = new Vector2(1, 0) * speed;

        // Target X position check
        if (player.transform.position.x < transform.position.x)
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
        if (otherObject.CompareTag("Player") && !otherObject.gameObject.GetComponent<PlayerController>().GetRolling())
        {
            otherObject.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (otherObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
