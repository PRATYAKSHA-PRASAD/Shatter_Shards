using UnityEngine;

public class BottleMovement : MonoBehaviour
{
    public float baseSpeed = 17f;              
    public float speedIncreaseRate = 27f;    
    public float maxSpeed = 370f;             

    public float leftBoundary = -601f;        
    public float rightBoundary = 501f;      

    private float currentSpeed;

    void Start()
    {
        currentSpeed = baseSpeed;
    }

    void Update()
    {
        currentSpeed = Mathf.Min(baseSpeed + (Time.timeSinceLevelLoad * speedIncreaseRate), maxSpeed);
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime, Space.World);
        if (transform.position.x > rightBoundary)
        {
            transform.position = new Vector3(leftBoundary, transform.position.y, transform.position.z);
        }
    }
}