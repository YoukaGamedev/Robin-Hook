using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float speed = 5;

    private Rigidbody2D rb2D;
    private Transform target;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();

        target = GameManager.instance.ClosestEnemy(transform.position);

        Vector2 dir = new Vector2(0.7f, -0.3f);

        if (target != null)
           dir = target.position - transform.position;

        dir.Normalize();

        rb2D.linearVelocity = dir * speed;
        transform.right = dir;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            transform.SetParent(collision.transform);
            rb2D.linearVelocity = Vector2.zero;

            GameManager.instance.enemies.Remove(collision.transform);
            collision.tag = "Dead";

            Destroy(collision.gameObject);
        }
    }
}
