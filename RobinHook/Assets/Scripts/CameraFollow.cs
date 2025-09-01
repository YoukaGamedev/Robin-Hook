using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float smoothTime = 1;

    public Transform target;
    public Transform bg;
    public float resizeConst = 6;

    private Vector3 velocity = Vector3.zero;
    private float finishX;

    private void Awake()
    {
        float newBGSize = Camera.main.orthographicSize / resizeConst * 2;
        bg.localScale = new Vector3(newBGSize, newBGSize, newBGSize);
    }

    private void Start()
    {
        finishX = GameObject.FindGameObjectWithTag("Finish").transform.position.x + 6;
    }

    private void Update()
    {
        Vector3 newPos = Vector3.zero;

        newPos.x = target.position.x + 4;
        newPos.x = Mathf.Clamp(newPos.x, 4, finishX);
        if (target.position.y > 8)
        {
            newPos.y = target.position.y - 8;
            Resize(newPos.y + 13);
        }
        newPos.z = -10;

        transform.position = Vector3.SmoothDamp(transform.position, newPos, ref velocity, smoothTime);
    }

    private void Resize(float newCameraSize)
    {
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, newCameraSize, 0.05f);

        float newBGSize = Camera.main.orthographicSize / resizeConst * 2;
        bg.localScale = new Vector3(newBGSize, newBGSize, newBGSize);
    }
}
