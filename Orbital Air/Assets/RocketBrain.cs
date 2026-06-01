using UnityEngine;

public class RocketBrain : MonoBehaviour
{
    public float targetRadius = 100f; // orbita desejada

    public NeuralNetwork brain;
    private RocketGravity rocketGravity;

    private Rigidbody2D rb;

    private void Start()
    {
        rocketGravity = GetComponent<RocketGravity>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float[] inputs = GetNeuralInputs();
        float[] outputs = brain.Forward(inputs);

        if (outputs[0] > 0.5f)
        {
            rocketGravity.SetThrusting(true);
        }
        else
            rocketGravity.SetThrusting(false);

        if (outputs[1] > 0.5f)
            rocketGravity.SetClockwise(true);
        else
            rocketGravity.SetClockwise(false);

        if (outputs[2] > 0.5f)
            rocketGravity.SetCounterClockwise(true);
        else
            rocketGravity.SetCounterClockwise(false);
    }

    private float[] GetNeuralInputs()
    {
        Vector2 earthPos = (Vector2)Earth.Instance.transform.position;
        Vector2 r = (Vector2)transform.position - earthPos;
        Vector2 vel = rb.linearVelocity;
        float GM = Earth.Instance.gm;
        float targetVel = Mathf.Sqrt(GM / targetRadius); // velocidade circular alvo

        float dist = r.magnitude;
        float vMag = vel.magnitude;

        // Ângulo da velocidade
        float velAngle = Mathf.Atan2(vel.y, vel.x);

        // Tangente da órbita (perpendicular ao raio)
        Vector2 tangent = new Vector2(-r.y, r.x).normalized;
        float upAngle = Mathf.Atan2(transform.up.y, transform.up.x);
        float tangentAngle = Mathf.Atan2(tangent.y, tangent.x);
        float angleDiff = upAngle - tangentAngle;

        // Excentricidade
        float energy = (vMag * vMag) / 2f - GM / dist;
        float h = r.x * vel.y - r.y * vel.x;
        Vector2 ev = ((vMag * vMag - GM / dist) * r - Vector2.Dot(r, vel) * vel) / GM;
        float ecc = Mathf.Clamp(ev.magnitude, 0f, 1f);

        return new float[]
        {
            dist / targetRadius,
            vMag / targetVel,
            Mathf.Sin(velAngle),
            Mathf.Cos(velAngle),
            Mathf.Sin(angleDiff),
            Mathf.Cos(angleDiff),
            ecc,
            Mathf.Clamp(energy / 10f, -1f, 1f)
        };
    }

    public float GetFitness()
    {
        if (isDead()) return 0f;

        var (periapsis, apoapsis) = rocketGravity.GetOrbitalPoints();

        float periapsisError = Mathf.Abs(periapsis.magnitude - targetRadius) / targetRadius;
        float apoapsisError = Mathf.Abs(apoapsis.magnitude - targetRadius) / targetRadius;
        float altitudeError = Mathf.Max(periapsisError, apoapsisError);

        float altitudeFitness = Mathf.Exp(-altitudeError * 3f);

        float eccOrbit = Mathf.Abs(apoapsis.magnitude - periapsis.magnitude) / targetRadius;
        float eccPenalty = Mathf.Exp(-eccOrbit * 2f);

        return altitudeFitness * eccPenalty;
    }

    public bool isDead()
    {
        var (periapsis, apoapsis) = rocketGravity.GetOrbitalPoints();

        if (periapsis == Vector2.zero || apoapsis == Vector2.zero) return true;

        if (periapsis.magnitude <= Earth.Instance.radius) return true;
        if (apoapsis.magnitude <= Earth.Instance.radius) return true;

        return false;
    }

    public void ShowLogData()
    {
        var (periapsis, apoapsis) = rocketGravity.GetOrbitalPoints();

        Debug.Log($"Melhor indivíduo - Fitness: {GetFitness():F2}, Dead: {isDead()}, Periapsis: {periapsis.magnitude:F2}, Apoapsis: {apoapsis.magnitude:F2}");
    }
}
