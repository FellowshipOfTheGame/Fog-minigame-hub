using UnityEngine;

public class CarClearer : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collider)
    {
        Car car = collider.gameObject.GetComponent<Car>();
        if(car != null)
        {
            car.Delete();
        }
    }
}
