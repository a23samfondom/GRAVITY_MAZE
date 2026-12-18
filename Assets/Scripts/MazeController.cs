
using UnityEngine;

public class MazeController : MonoBehaviour
{
    [Header("Sensor")]
    [SerializeField] private SensorTest sensor;

    [Header("Configuracion")]
    [SerializeField] private float maxRotation = 20f;

    private Quaternion initialRotation;

    private void Start()
    {
        initialRotation = Quaternion.identity;
        transform.localRotation = initialRotation;
    }

    private void Update()
    {
        if (sensor == null)
            return;

        float horizontal = Mathf.Clamp(
            sensor.Horizontal, -maxRotation, maxRotation
        );

        float vertical = Mathf.Clamp(
            sensor.Vertical, -maxRotation, maxRotation
        );

        Quaternion targetRotation = Quaternion.Euler(
            -vertical,
            0f,
            -horizontal
        );

        transform.localRotation = targetRotation;
    }
}
