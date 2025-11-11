using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Header("Rotation")]
    [Tooltip("Axis to rotate around (X,Y,Z), defaults to Z axis. Will be normalized.")]
    [SerializeField] Vector3 axis = Vector3.forward;

    [Tooltip("Rotation speed in degrees per second.")]
    [SerializeField] float speed = 90f;

    private void Start()
    {
        if (axis == Vector3.zero) axis = Vector3.up;
        axis.Normalize();
    }

    private void Update()
    {
        transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}

