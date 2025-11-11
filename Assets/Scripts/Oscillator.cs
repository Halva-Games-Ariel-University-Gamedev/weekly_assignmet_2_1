using System;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [Header("Motion")]
    [Tooltip("Direction of oscillation (will be normalized).")]
    [SerializeField] Vector3 direction = Vector3.right;

    [Tooltip("Maximum distance from the center.")]
    [SerializeField] float amplitude = 1f;

    [Tooltip("Oscillations per second.")]
    [SerializeField] float frequency = 1f;

    [Tooltip("Offset in radians.")]
    [SerializeField] float phase = 0f;

    [Tooltip("If true, oscillate in local space (relative to parent rotation).")]
    [SerializeField] bool useLocalSpace = false;

    private Vector3 worldCenter;
    private Vector3 localCenter;

    void Start()
    {
        direction = direction == Vector3.zero ? Vector3.right : direction.normalized;
        
        worldCenter = transform.position;
        localCenter = transform.localPosition;
    }

    void Update()
    {
        float s = Mathf.Sin(Mathf.PI * 2f * frequency * Time.time + phase); // smooth accel/decel
        Vector3 offset = direction.normalized * (amplitude * s);

        if (useLocalSpace) transform.localPosition = localCenter + offset;
        else transform.position = worldCenter + offset;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 pos;

        if (!Application.isPlaying) pos = transform.position;
        else if (useLocalSpace) pos = transform.parent ? transform.parent.TransformPoint(localCenter) : localCenter;
        else pos = worldCenter;

        Vector3 dir = direction == Vector3.zero ? Vector3.right : direction.normalized;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pos - dir * amplitude, pos + dir * amplitude);
        Gizmos.DrawSphere(pos - dir * amplitude, 0.05f);
        Gizmos.DrawSphere(pos, 0.05f);
        Gizmos.DrawSphere(pos + dir * amplitude, 0.05f);
    }
}