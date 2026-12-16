using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 moveInput;
    private PlayerInputActions playerInputActions;
    private CharacterController characterController;

    private Vector3 lastMoveDirection = Vector3.forward;
    public Vector3 LastMoveDirection => lastMoveDirection;
    public float rotateSpeed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
    }

    // Update is called once per frame
    void Update()
    {
       MovePlayer();
       RotatePlayer();
    }


    private void MovePlayer()
    {
        moveInput = playerInputActions.Player.Move.ReadValue<Vector2>();
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);

        if (move.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = move.normalized;
        }

        characterController.Move(move * moveSpeed * Time.deltaTime);
    }

    private void RotatePlayer()
    {
        Quartenion targetRotation = Quaternion.LookRotation(lastMoveDirection);

        transform.rotation = Quarternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
    }
}
