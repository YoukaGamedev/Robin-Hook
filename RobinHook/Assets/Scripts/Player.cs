using UnityEngine;

public class Player : MonoBehaviour
{
    public float swingForce, bounciness = 100f;
    private Transform target;
    public Transform findNodesPoint;
    public AudioClip swingSound;
    public AudioClip loseSound;
    public AudioClip winSound;
    public AudioClip hitSound;

    public GameObject particles;
    public Animator animator;

    [Header("Bow")]
    public GameObject arrowPrefab;
    public GameObject bow;
    public bool canShoot = false;

    private int swingCount = 0;
    private float swingForceMultipliyer = 1;
    private bool onTheRope = false;
    private bool swingLeft = true;
    private bool swingRight = true;
    private bool stopHorizontal = false;
    private Rope rope;
    private DistanceJoint2D distanceJoint2D;
    private new Rigidbody2D rigidbody2D;
    private Node[] nodes;
    private AudioSource audioSource;

    private void Start()
    {
        rope = GetComponent<Rope>();
        distanceJoint2D = GetComponent<DistanceJoint2D>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        nodes = FindObjectsOfType<Node>();
    }

    private void Update()
    {
        FindClosestNode();
        RopeActions();

        animator.SetFloat("velocityY", rigidbody2D.linearVelocity.y);

        if (stopHorizontal)
        {
            Vector2 newVelocity = new Vector2 (0, rigidbody2D.linearVelocity.y);
            rigidbody2D.linearVelocity = Vector2.Lerp(rigidbody2D.linearVelocity, newVelocity, 0.05f);
        }
    }

    private void FindClosestNode ()
    {
        if (!onTheRope)
        {
            float minDistance = Vector3.Distance(findNodesPoint.position, nodes[0].transform.position);

            foreach (Node node in nodes)
            {
                float distance = Vector3.Distance(findNodesPoint.position, node.transform.position);

                node.Deactivatd();

                if (minDistance >= distance && node.transform.position.x > transform.position.x)
                {
                    target = node.transform;
                    minDistance = distance;
                }
            }

            target.GetComponent<Node>().Ready();
        }
    }

    private void RopeActions ()
    {
        if (onTheRope)
            HoldRope();
    }

    public void GrabRope ()
    {
        onTheRope = true;

        Instantiate(particles, transform.position, Quaternion.identity);

        distanceJoint2D.connectedBody = target.gameObject.GetComponent<Rigidbody2D>();
        distanceJoint2D.enabled = true;
        target.GetComponent<Node>().Activated();

        swingForceMultipliyer = distanceJoint2D.distance / 10; // the less distance betwen player and node the less force applayed

        swingLeft = false;

        Vector2 direction = transform.position - target.position;
        Quaternion newRotation = Quaternion.FromToRotation(Vector3.down, direction);
        transform.rotation = newRotation;

        rigidbody2D.AddForce(transform.right * swingForce * 5 * swingForceMultipliyer);

        animator.SetBool("onTheRope", onTheRope);
    }

    public void HoldRope()
    {
        rope.SetStartPoint(target.position);
        rope.SetEndPoint(transform.position + transform.up);

        Vector2 direction = transform.position - target.position;
        Quaternion newRotation = Quaternion.FromToRotation(Vector3.down, direction);
        transform.rotation = newRotation;

        AddSwingForce(direction.x);
    }

    public void ReleaseRope()
    {
        onTheRope = false;

        Instantiate(particles, transform.position, Quaternion.identity);

        audioSource.PlayOneShot(swingSound);

        distanceJoint2D.enabled = false;

        swingCount = 0;
        swingLeft = true;
        swingRight = true;

        rope.SetStartPoint(Vector3.zero);
        rope.SetEndPoint(Vector3.zero);

        transform.localRotation = Quaternion.identity;

        animator.SetBool("onTheRope", onTheRope);
    }

    private void AddSwingForce (float x)
    {
        if (x > 0)
        {
            if (swingRight)
            {
                rigidbody2D.AddForce(transform.right * swingForce * swingForceMultipliyer * swingCount);

                swingRight = false;
                swingLeft = true;

                if (swingCount < 5)
                    swingCount++;

                animator.SetTrigger("swingRight");
            }   
        }
        else
        {
            if (swingLeft)
            {
                rigidbody2D.AddForce(-transform.right * swingForce * swingForceMultipliyer * swingCount);

                swingLeft = false;
                swingRight = true;

                if (swingCount < 5)
                    swingCount++;

                animator.SetTrigger("swingLeft");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            animator.SetTrigger("hitTheGround");

            audioSource.PlayOneShot(hitSound);

            ReleaseRope();
        }       

        if (collision.gameObject.tag == "Bounce Platform")
        {
            rigidbody2D.linearVelocity = collision.GetContact(0).normal * bounciness;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Finish")
        {
            audioSource.PlayOneShot(winSound);

            stopHorizontal = true;

            FindObjectOfType<GameManager>().PlayerWon();

            if (onTheRope)
                ReleaseRope();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "DeathZone")
        {
            audioSource.PlayOneShot(loseSound);

            GameManager.instance.PlayerLost();
        }
    }

    public void ShootArrow()
    {
        if (GameManager.instance.enemies.Count <= 0 || !canShoot)
            return;

        Instantiate(arrowPrefab, transform.position, Quaternion.identity);
    }
}
