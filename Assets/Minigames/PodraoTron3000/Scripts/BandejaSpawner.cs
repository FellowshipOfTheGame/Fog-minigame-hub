using System;
using Unity.VisualScripting;
using UnityEngine;

public class BandejaSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bandejaObject;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform targetPoint;

    [SerializeField] private float bandejaDuration = 6f;
    private float bandejaSpeed;

    private GameObject currentBandeja;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnarBandeja();
        bandejaSpeed = Vector3.Distance(spawnPoint.position, targetPoint.position) / bandejaDuration;
    }

    // Update is called once per frame
    void Update()
    {
        MoverBandeja();

        if(currentBandeja != null && Vector3.Distance(currentBandeja.transform.position, targetPoint.position) < 0.1f)
        {
            DestroyBandeja();
            SpawnarBandeja();
        }
    }

    public void SpawnarBandeja()
    {
        currentBandeja = Instantiate(bandejaObject, spawnPoint.position, spawnPoint.rotation);
        currentBandeja.SetActive(true);
    }

    private void MoverBandeja()
    {
        if (currentBandeja != null)
        {
            currentBandeja.transform.position = Vector3.MoveTowards(currentBandeja.transform.position, targetPoint.position, bandejaSpeed * Time.deltaTime);
        }
    }

    public void DestroyBandeja()
    {
        if (currentBandeja != null)
        {
            Destroy(currentBandeja);
        }
    }
    
    public void ChangeBandejaDuration(float newDuration)
    {
        bandejaDuration = newDuration;
        bandejaSpeed = Vector3.Distance(spawnPoint.position, targetPoint.position) / bandejaDuration;
    }
}
