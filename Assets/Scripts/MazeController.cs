
using UnityEngine;
using UnityEngine.InputSystem;

public class MazeController : MonoBehaviour
{
    [SerializeField] private InputActionReference moveBoard;

    [SerializeField] private float rotationSpeed = 60f;
    [SerializeField] private float maxRotation = 20f;

    private float rotationX;
    private float rotationZ;

    private Quaternion targetRotation;

    Vector3 rot;

    private void Start()
    {
        rot = Vector3.zero;
        Input.gyro.enabled = true;
    }

    private void OnEnable()
    {
        moveBoard.action.Enable();
    }

    private void OnDisable()
    {
        moveBoard.action.Disable();
    }

    private void Update()
    {
        Rotation();
    }

    private void Rotation()
    {
        /*Vector2 movement = moveBoard.action.ReadValue<Vector2>();

        rotationX = movement.y * maxRotation;
        rotationZ = -movement.x * maxRotation;

        targetRotation = Quaternion.Euler(rotationX, 0f, rotationZ);

        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);*/

        rot = Input.gyro.rotationRateUnbiased;

        transform.Rotate(rot);
    }
}
