using UnityEngine;

public class RocketGravity : MonoBehaviour
{
    public float thrust = 1f;
    public float turning = 0.1f;
    public float mass = 1f;

    private bool thrusting = false;
    public bool grounded { get; private set; } = false;
    private bool clockwise = false;
    private bool counterClockwise = false;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (Earth.Instance != null)
        {
            if (grounded && !thrusting)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                return;
            }

            Vector3 gravitationalForce = Earth.Instance.CalculateGravitationalForce(transform.position, mass);
            rb.AddForce(gravitationalForce);
        }
        else
        {
            Debug.LogWarning("Earth instance not found.");
        }

        if (thrusting)
        {
            rb.AddForce(transform.up * thrust);
        }

        // Rotação: define velocidade angular diretamente, sem acumular
        if (clockwise)
            rb.angularVelocity = -turning;
        else if (counterClockwise)
            rb.angularVelocity = turning;
        else
            rb.angularVelocity = 0f; // Para imediatamente ao soltar

        (Vector2 periapsis, Vector2 apoapsis) = GetOrbitalPoints();
    }

    public void SetThrusting(bool value)
    {
        thrusting = value;
    }

    public void SetClockwise(bool value)
    {
        clockwise = value;
        counterClockwise = !value;
    }
    
    public void SetCounterClockwise(bool value)
    {
        counterClockwise = value;
        clockwise = !value;
    }

    public (Vector2 periapsis, Vector2 apoapsis) GetOrbitalPoints()
    {
        if (Earth.Instance == null)
            return (Vector2.zero, Vector2.zero);

        Vector2 earthPos = (Vector2)Earth.Instance.transform.position;
        Vector2 r = (Vector2)transform.position - earthPos;
        Vector2 vel = rb.linearVelocity;
        float GM = Earth.Instance.gm;

        float rMag = r.magnitude;
        float vMag = vel.magnitude;

        float energy = (vMag * vMag) / 2f - GM / rMag;

        // Órbita não fechada (parábola ou hipérbole)
        if (energy >= 0f)
            return (Vector2.zero, Vector2.zero);

        float a = -GM / (2f * energy);

        Vector2 ev = ((vMag * vMag - GM / rMag) * r - Vector2.Dot(r, vel) * vel) / GM;
        float e = Mathf.Clamp(ev.magnitude, 0f, 0.9999f);

        float periapsisAngle = Mathf.Atan2(ev.y, ev.x);
        Vector2 periapsisDir = new Vector2(Mathf.Cos(periapsisAngle), Mathf.Sin(periapsisAngle));

        Vector2 periapsisPos = earthPos + periapsisDir * (a * (1f - e));
        Vector2 apoapsisPos = earthPos - periapsisDir * (a * (1f + e));

        return (periapsisPos, apoapsisPos);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Earth"))
            grounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Earth"))
            grounded = false;
    }
}
