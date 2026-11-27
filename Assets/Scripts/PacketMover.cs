using System.Collections;
using UnityEngine;

public class PacketMover : MonoBehaviour
{
    public Transform[] points;
    public float speed = 3f;
    public bool demo = false;
    Vector3 target;

    void Awake() { target = transform.position; }

    void Start()
    {
        if (demo) StartCoroutine(Demo());
    }

    public void MoveTo(int index)
    {
        target = points[index].position;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    IEnumerator Demo()
    {
        for (int i = 0; i < points.Length; i++)
        {
            MoveTo(i);
            yield return new WaitForSeconds(1.5f);
        }
    }
}