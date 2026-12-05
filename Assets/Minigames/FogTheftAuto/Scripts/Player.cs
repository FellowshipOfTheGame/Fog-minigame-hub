using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] GameObject sprite;
    [SerializeField] GameObject explosionPrefab;

    public static event Action Crashed;
    private bool hasCrashed;

    private List<float> yPositions;

    private int lane = 2;

    public void Initialize(List<float> lanes)
    {

        yPositions = new List<float>(lanes);
        lane = 2;
        hasCrashed = false;
        sprite.SetActive(true);

        yPositions = new List<float>(lanes);
        Crashed -= Explode;
        Crashed += Explode;
    }

    void Move()
    {
        if (yPositions == null || yPositions.Count == 0) return;
        
        var keyboard = Keyboard.current;
        if(keyboard == null)
        {
            Debug.Log("Couldn't find keyboard");
            return;
        }

        if (keyboard.wKey.wasPressedThisFrame)
        {
            if(lane > 0)
            {
                lane--;
            }
        }
        else if (keyboard.sKey.wasPressedThisFrame)
        {
            if(lane < 4)
            {
                lane++;
            }
        }

        Vector3 nextPosition = new Vector3(transform.position.x, yPositions[lane], transform.position.z); 

        transform.position = nextPosition;
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (hasCrashed) return;
        if (collider.GetComponent<Car>() != null){
            Crashed?.Invoke();
        }
    }

    public void Explode()
    {
        if (hasCrashed) return;
        hasCrashed = true;
        sprite.SetActive(false);     // not Destroy
        Instantiate(explosionPrefab, transform.position, transform.rotation);
    }

    public void Update()
    {
        if (yPositions == null) return;
        Move();
    }
}
