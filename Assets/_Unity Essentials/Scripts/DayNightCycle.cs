using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day Cycle Settings")]
    [Tooltip("The length of a full day-night cycle in real-world seconds.")]
    public float dayLengthInSeconds = 60f;

    private float rotationSpeed;

    void Start()
    {
        // Calculate rotation speed in degrees per second (full 360 degrees per day length)
        if (dayLengthInSeconds > 0f)
        {
            rotationSpeed = 360f / dayLengthInSeconds;
        }
        else
        {
            rotationSpeed = 0f; // Avoid division by zero or negative values
            Debug.LogWarning("DayNightCycle: dayLengthInSeconds should be greater than 0. Rotation disabled.");
        }
    }

    void Update()
    {
        // Rotate the light around the Y-axis to simulate the sun/moon moving across the sky
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
