using UnityEngine;

public class Road : MonoBehaviour
{
    public float speed;

    // Update is called once per frame
    void Update()
    {
        float delta = Time.deltaTime;
        transform.position -= new Vector3(speed, 0, 0) * delta;
    }
}
