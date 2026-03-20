using UnityEngine;

public class Player_Locomotion : MonoBehaviour
{

    [SerializeField] private Vector2 movementSpeed;

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
            movementSpeed.y = 1;
        else if (Input.GetKey(KeyCode.A))
            movementSpeed.x = -1;
        else if (Input.GetKey(KeyCode.S))
            movementSpeed.y = -1;
        else if (Input.GetKey(KeyCode.D))
            movementSpeed.x = 1;
        else
            movementSpeed = Vector2.zero;
    }

    private void FixedUpdate()
    {
        transform.position += (Vector3) movementSpeed * Time.fixedDeltaTime;
    }

}
