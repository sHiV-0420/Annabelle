using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    public int runCount = 0;
    public float idleTime = 0f;

    Vector3 lastPos;

    void Start()
    {
        lastPos = transform.position;
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, lastPos) > 0.1f)
        {
            runCount++;
            idleTime = 0f;
        }
        else
        {
            idleTime += Time.deltaTime;
        }

        lastPos = transform.position;
    }
}