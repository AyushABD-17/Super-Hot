using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BulletTrail : MonoBehaviour
{
    [Header("Trail")]
    [SerializeField] private float trailLengthSeconds = 0.25f;
    [SerializeField] private float minPointDistance = 0.08f;

    private LineRenderer lr;

    // Store positions with timestamps (scaled time)
    private readonly List<Vector3> points = new List<Vector3>();
    private readonly List<float> times = new List<float>();

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();

        // Basic setup (no special colors requested)
        lr.positionCount = 0;
        lr.useWorldSpace = true;

        // Keep it simple and light
        lr.widthMultiplier = 0.03f;
        lr.numCapVertices = 2;
        lr.numCornerVertices = 2;
    }

    private void OnEnable()
    {
        points.Clear();
        times.Clear();
        AddPoint(transform.position);
    }

    private void Update()
    {
        Vector3 p = transform.position;

        // Add point if moved enough
        if (points.Count == 0 || (p - points[points.Count - 1]).sqrMagnitude >= (minPointDistance * minPointDistance))
        {
            AddPoint(p);
        }

        // Remove old points based on scaled time (so trail "lasts longer" in slow-mo)
        float now = Time.time;
        float cutoff = now - trailLengthSeconds;

        while (times.Count > 0 && times[0] < cutoff)
        {
            times.RemoveAt(0);
            points.RemoveAt(0);
        }

        // Update line renderer
        lr.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
            lr.SetPosition(i, points[i]);
    }

    private void AddPoint(Vector3 p)
    {
        points.Add(p);
        times.Add(Time.time);
    }
}
