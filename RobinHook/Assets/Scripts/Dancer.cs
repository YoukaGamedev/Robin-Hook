using UnityEngine;

public class Dancer : MonoBehaviour
{
    public Animator anim;
    public int animationsCount = 0;
    public float minSpeed = 0.5f, maxSpeed = 1.5f;

    private void Awake()
    {
        int r = Random.Range(0, animationsCount);
        float rSpeed = Random.Range(minSpeed, maxSpeed);

        anim.SetInteger("dance ID", r);
        anim.SetFloat("dance speed", rSpeed);
    }
}
