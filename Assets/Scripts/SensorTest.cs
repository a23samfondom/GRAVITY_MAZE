using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SensorTest : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private float sensitivity = 1f;
    [SerializeField] private float smoothSpeed = 8f;

    private Quaternion initialRotation;

    private float horizontal;
    private float vertical;

    private float smoothHorizontal;
    private float smoothVertical;

    public float Horizontal => smoothHorizontal;
    public float Vertical => smoothVertical;

    private IEnumerator Start()
    {
        if (AttitudeSensor.current != null)
        {
            InputSystem.EnableDevice(AttitudeSensor.current);

            yield return new WaitForSeconds(0.5f);

            initialRotation = AttitudeSensor.current.attitude.ReadValue();

            smoothHorizontal = 0f;
            smoothVertical = 0f;
        }
        else
        {
            Debug.LogError("No se ha detectado el sensor de orientacion.");
        }
    }

    private void Update()
    {
        if (AttitudeSensor.current == null)
            return;

        Quaternion currentRotation = AttitudeSensor.current.attitude.ReadValue();

        Quaternion relativeRotation =
            Quaternion.Inverse(initialRotation) * currentRotation;

        Vector3 rotation = relativeRotation.eulerAngles;

        if (rotation.x > 180f) rotation.x -= 360f;
        if (rotation.y > 180f) rotation.y -= 360f;
        if (rotation.z > 180f) rotation.z -= 360f;

        horizontal = rotation.y * sensitivity;
        vertical = rotation.x * sensitivity;

        smoothHorizontal = Mathf.Lerp(
            smoothHorizontal,
            horizontal,
            smoothSpeed * Time.deltaTime
        );

        smoothVertical = Mathf.Lerp(
            smoothVertical,
            vertical,
            smoothSpeed * Time.deltaTime
        );
    }
}
