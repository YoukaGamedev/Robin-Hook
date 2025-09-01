using UnityEngine;

public class DeathByTime : MonoBehaviour
{
    public float lifetime = 1.5f;

    private void Awake()
    {
        Destroy(this.gameObject, lifetime);
    }
}
