using UnityEngine;

public class Player_Locomotion : MonoBehaviour
{

    private Vector2 movementSpeed;
    [SerializeField] private float currentSpeed;

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
            movementSpeed.y = currentSpeed;
        else if (Input.GetKey(KeyCode.A))
            movementSpeed.x = -currentSpeed;
        else if (Input.GetKey(KeyCode.S))
            movementSpeed.y = -currentSpeed;
        else if (Input.GetKey(KeyCode.D))
            movementSpeed.x = currentSpeed;
        else
            movementSpeed = Vector2.zero;
    }

    private void FixedUpdate()
    {
        transform.position += (Vector3) movementSpeed * Time.fixedDeltaTime;
    }

}
