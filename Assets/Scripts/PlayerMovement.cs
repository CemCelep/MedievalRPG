using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float acceleration = 10f;

    private CharacterController controller;
    private InputAction moveAction;
    private float verticalVelocity;
    private Vector3 HorizontalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    private void Update()
    {
        //reading WASD value
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        //Turning character
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        }

        //Gravity

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        //Move
        HorizontalVelocity = Vector3.MoveTowards(HorizontalVelocity, direction * moveSpeed, acceleration * Time.deltaTime);
        Vector3 Velocity = HorizontalVelocity;
        Velocity.y = verticalVelocity;
        controller.Move(Velocity * Time.deltaTime);
    }

}

