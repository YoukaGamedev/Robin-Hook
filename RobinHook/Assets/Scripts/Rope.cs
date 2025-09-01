using UnityEngine;

public class Rope : MonoBehaviour
{
    private LineRenderer rope;

    private void Start()
    {
        rope = GetComponent<LineRenderer>();
    }

    public void SetStartPoint (Vector3 startPos)
    {
        rope.SetPosition(0, startPos);
    }

    public void SetEndPoint(Vector3 endPos)
    {
        rope.SetPosition(1, endPos);
    }
}
