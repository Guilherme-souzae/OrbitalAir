using UnityEngine;

public class Earth : MonoBehaviour
{
    public static Earth Instance;

    public float radius = 1f;
    public float surfaceGravity = 9.81f;
    public float gm { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = CreateCircleSprite(2048);
        transform.localScale = Vector3.one * radius * 2f;

        gm = surfaceGravity * (radius * radius);
    }

    private Sprite CreateCircleSprite(int resolution)
    {
        Texture2D tex = new Texture2D(resolution, resolution);
        float center = resolution / 2f;
        float radius = resolution / 2f;

        for (int x = 0; x < resolution; x++)
        {
            for (int y = 0; y < resolution; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        }

        tex.Apply();
        return Sprite.Create(tex,new Rect(0, 0, resolution, resolution),new Vector2(0.5f, 0.5f),resolution);
    }

    public Vector3 CalculateGravitationalForce(Vector3 otherPosition, float otherMass)
    {
        Vector3 direction = transform.position - otherPosition;
        float distance = direction.magnitude;
        float forceMagnitude = (gm * otherMass) / (distance * distance);
        return direction.normalized * forceMagnitude;
    }
}
