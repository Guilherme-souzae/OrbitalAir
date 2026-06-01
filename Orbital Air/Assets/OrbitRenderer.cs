using UnityEngine;

public class OrbitRenderer : MonoBehaviour
{
    public int resolution = 200;

    private void Update()
    {
        DrawOrbit();
    }

    private void DrawOrbit()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        Vector2 rocketPos = rb.position;
        Vector2 rocketVel = rb.linearVelocity;
        Vector2 earthPos = (Vector2)Earth.Instance.transform.position;
        float GM = Earth.Instance.gm;

        Vector2 r = rocketPos - earthPos;
        float rMag = r.magnitude;
        float vMag = rocketVel.magnitude;

        float energy = (vMag * vMag) / 2f - GM / rMag;

        if (energy >= 0f)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        float a = -GM / (2f * energy);

        float h = r.x * rocketVel.y - r.y * rocketVel.x;

        Vector2 ev = ((vMag * vMag - GM / rMag) * r - Vector2.Dot(r, rocketVel) * rocketVel) / GM;

        float e = ev.magnitude;
        e = Mathf.Clamp(e, 0f, 0.9999f);

        float b = a * Mathf.Sqrt(1f - e * e);

        float periapsisAngle = Mathf.Atan2(ev.y, ev.x);

        Vector2 focusToCenter = new Vector2(
            Mathf.Cos(periapsisAngle + Mathf.PI),
            Mathf.Sin(periapsisAngle + Mathf.PI)) * (a * e);

        Vector2 ellipseCenter = earthPos + focusToCenter;

        lineRenderer.positionCount = resolution + 1;
        for (int i = 0; i <= resolution; i++)
        {
            float angle = (i / (float)resolution) * Mathf.PI * 2f;
            float x = a * Mathf.Cos(angle);
            float y = b * Mathf.Sin(angle);
            float rx = x * Mathf.Cos(periapsisAngle) - y * Mathf.Sin(periapsisAngle);
            float ry = x * Mathf.Sin(periapsisAngle) + y * Mathf.Cos(periapsisAngle);

            lineRenderer.SetPosition(i, ellipseCenter + new Vector2(rx, ry));
        }
    }
}