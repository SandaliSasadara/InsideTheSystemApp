using UnityEngine;

public class PacketMover : MonoBehaviour
{
    public Transform[] points;
    public float speed = 0.35f;
    int targetIndex = 0;

    public void MoveTo(int index) { targetIndex = index; }

    void Update()
    {
        if (points == null || points.Length == 0) return;
        transform.position = Vector3.MoveTowards(
            transform.position, points[targetIndex].position, speed * Time.deltaTime);
    }
}