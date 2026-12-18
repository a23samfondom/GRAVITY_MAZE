using UnityEngine;
using UnityEngine.InputSystem;

public class SensorTest : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 60f;
    [SerializeField] private float maxRotation = 20f;

    private Quaternion targetRotation;

    private void Start()
    {
        if (AttitudeSensor.current != null)
        {
            InputSystem.EnableDevice(AttitudeSensor.current);
            Debug.Log("Sensor de orientacion activado");
        }
        else
        {
            Debug.LogError("No se ha detectado el sensor de orientacion");
        }
    }

    private void Update()
    {
        if (AttitudeSensor.current == null)
            return;

        Quaternion deviceRotation = AttitudeSensor.current.attitude.ReadValue();

        float rotationX = deviceRotation.eulerAngles.x;
        float rotationZ = deviceRotation.eulerAngles.z;

        targetRotation = Quaternion.Euler(rotationX, 0f, rotationZ);

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
