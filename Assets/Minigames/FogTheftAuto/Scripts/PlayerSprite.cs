using Unity.Mathematics;
using UnityEngine;

public class PlayerSprite : MonoBehaviour
{
    [SerializeField] GameObject frontWheel;
    [SerializeField] GameObject backWheel;

    [SerializeField] float wheelSpeed;
    [SerializeField] float wiggleIntensity;
    [SerializeField] float wiggleSpeed;

    float time = 0.0f;

    Vector3 initialScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialScale = transform.localScale;
    }

    void AnimateWiggle()
    {
        transform.localScale = new Vector3(initialScale.x, initialScale.y + initialScale.y * math.cos(time / math.PI * 180 * wiggleSpeed) * wiggleIntensity, initialScale.z);
    }

    void AnimateCar()
    {
        frontWheel.transform.rotation = Quaternion.Euler(0, 0, wheelSpeed * time / math.PI * 180);
        backWheel.transform.rotation = Quaternion.Euler(0, 0, wheelSpeed * time / math.PI * 180);
    }

    // Update is called once per frame
    void Update()
    {
        float delta = Time.deltaTime;
        time += delta;
        
        //AnimateFoguinho();
        AnimateWiggle();
        AnimateCar();
    }
}
