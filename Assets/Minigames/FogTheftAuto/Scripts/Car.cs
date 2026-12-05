using System;
using Unity.VisualScripting;
using UnityEngine;

public class Car : MonoBehaviour
{
    public float speed = 3.0f;

    // Update is called once per frame
    void Update()
    {   
        float delta = Time.deltaTime;
        transform.position -= new Vector3(speed, 0.0f) * delta;
    }

    public void Delete()
    {
        Destroy(gameObject);
    }
}
