using UnityEngine;

[DisallowMultipleComponent]
public class ElectricityVFX : MonoBehaviour
{
    [Header("Rayos")]
    public float length = 4f;
    public int segments = 14;
    public float jitter = 0.35f;
    public float width = 0.08f;
    public Color color = new Color(0.55f, 0.8f, 1f, 1f);
    public float updateInterval = 0.04f;

    [Header("Extras")]
    public bool createSparks = true;
    public float sparkRate = 40f;
    public bool createLight = true;
    public float lightRange = 6f;
    public float lightIntensity = 3f;

    LineRenderer line;
    Light glow;
    ParticleSystem sparks;
    float timer;
    Vector3[] points;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        if (line == null)
            line = gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = Mathf.Max(2, segments);
        line.startWidth = width;
        line.endWidth = width;
        line.numCapVertices = 2;
        line.material = CreateMaterial(color);
        line.startColor = color;
        line.endColor = color;
        points = new Vector3[line.positionCount];

        if (createLight)
        {
            glow = GetComponent<Light>();
            if (glow == null)
                glow = gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.range = lightRange;
            glow.intensity = lightIntensity;
            glow.color = color;
        }

        if (createSparks)
            CreateSparks();

        Rebuild();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < updateInterval)
            return;
        timer = 0f;

        Rebuild();

        float flicker = Random.Range(0.6f, 1.2f);
        line.startWidth = width * flicker;
        line.endWidth = width * flicker;

        if (glow != null)
            glow.intensity = lightIntensity * flicker;

        if (sparks != null)
        {
            var emission = sparks.emission;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(sparkRate * flicker);
        }
    }

    void Rebuild()
    {
        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * length;
        Vector3 dir = (end - start).normalized;

        Vector3 up = Vector3.Cross(dir, Random.onUnitSphere);
        if (up.sqrMagnitude < 0.001f)
            up = Vector3.up;
        up.Normalize();
        Vector3 right = Vector3.Cross(dir, up).normalized;

        for (int i = 0; i < points.Length; i++)
        {
            float t = i / (float)(points.Length - 1);
            Vector3 p = Vector3.Lerp(start, end, t);
            float taper = Mathf.Sin(t * Mathf.PI);
            Vector2 offset = Random.insideUnitCircle * jitter * taper;
            p += right * offset.x + up * offset.y;
            points[i] = p;
        }

        line.SetPositions(points);
    }

    void CreateSparks()
    {
        var go = new GameObject("Sparks");
        go.transform.SetParent(transform, false);
        sparks = go.AddComponent<ParticleSystem>();

        var main = sparks.main;
        main.startColor = new ParticleSystem.MinMaxGradient(color);
        main.startLifetime = 0.25f;
        main.startSpeed = 2.5f;
        main.startSize = 0.06f;
        main.gravityModifier = 1.2f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = sparks.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(sparkRate);

        var shape = sparks.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f;

        var renderer = sparks.GetComponent<ParticleSystemRenderer>();
        renderer.material = CreateMaterial(color);
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
    }

    static Material CreateMaterial(Color c)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        var mat = new Material(shader);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", c);
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", c);
        return mat;
    }
}
