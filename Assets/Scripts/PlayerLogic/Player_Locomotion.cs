using UnityEngine;

public class Player_Locomotion : MonoBehaviour
{
    [SerializeField] private float currentSpeed = 5f;
    private Vector2 moveInput;

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY).normalized;
    }

    private void FixedUpdate()
    {
        if (moveInput.sqrMagnitude > 0)
        {
            transform.position += (Vector3)moveInput * currentSpeed * Time.fixedDeltaTime;

        }
    }

}
