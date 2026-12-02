using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Monedas: arrastra aqui tus GameObjects")]
    public List<GameObject> coins = new List<GameObject>();

    [Header("Opcional: si lo dejas vacio se crea automaticamente")]
    public GameObject cuadradoRojo;
    public GameObject cuadradoVerde;

    [Header("Opcional")]
    public FirstPersonPlayer player;

    private Canvas canvas;
    private GameObject hudPanel;
    private Text hudText;

    private GameObject goalRoot;
    private int totalCoins;
    private int collectedCoins;
    private bool started;
    private bool completed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (player == null)
            player = Object.FindAnyObjectByType<FirstPersonPlayer>();

        PrepareCoins();
        EnsureRedCube();
        EnsureGreenCube();
        BuildHUD();
    }

    private void PrepareCoins()
    {
        var uniqueCoins = new List<GameObject>();
        for (int i = 0; i < coins.Count; i++)
        {
            var candidate = coins[i];
            if (candidate == null || uniqueCoins.Contains(candidate))
                continue;
            uniqueCoins.Add(candidate);
        }

        totalCoins = uniqueCoins.Count;

        for (int i = 0; i < uniqueCoins.Count; i++)
        {
            var coin = uniqueCoins[i];

            var collider = coin.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;

            var body = coin.GetComponent<Rigidbody>();
            if (body == null)
                body = coin.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            var collectible = coin.GetComponent<CoinCollectible>();
            if (collectible == null)
                collectible = coin.AddComponent<CoinCollectible>();
            collectible.owner = this;
        }

        if (totalCoins == 0)
            Debug.LogWarning("GameManager: la lista 'coins' esta vacia. Arrastra tus monedas en el Inspector.");
    }

    private void EnsureRedCube()
    {
        if (cuadradoRojo == null)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "CuadradoRojo_Inicio";
            cube.transform.position = GetDefaultPosition(4f, 0.7f, 0f);
            cube.transform.localScale = Vector3.one * 1.4f;
            ApplyMaterial(cube, new Color(0.9f, 0.1f, 0.1f), new Color(0.7f, 0.02f, 0.02f) * 1.5f);
            cuadradoRojo = cube;
        }

        ConfigureTrigger(cuadradoRojo);
        if (cuadradoRojo.GetComponent<TouchInteractable>() == null)
            cuadradoRojo.AddComponent<TouchInteractable>();
    }

    private void EnsureGreenCube()
    {
        if (cuadradoVerde == null)
        {
            var root = new GameObject("PuntoFinal");
            root.transform.position = GetDefaultPosition(11f, 0f, 0f);

            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "CuadradoVerde_Meta";
            cube.transform.SetParent(root.transform, false);
            cube.transform.localPosition = Vector3.up * 1.2f;
            cube.transform.localScale = Vector3.one * 1.3f;
            ApplyMaterial(cube, new Color(0.1f, 0.9f, 0.2f), new Color(0.05f, 0.8f, 0.1f) * 2.5f);

            CreateBeacon(root.transform);

            goalRoot = root;
            cuadradoVerde = cube;
        }
        else
        {
            goalRoot = cuadradoVerde;
        }

        ConfigureTrigger(cuadradoVerde);
        if (cuadradoVerde.GetComponent<FinishCube>() == null)
            cuadradoVerde.AddComponent<FinishCube>();

        if (goalRoot != null)
            goalRoot.SetActive(false);
    }

    private Vector3 GetDefaultPosition(float forwardDistance, float up, float side)
    {
        Vector3 center = player != null ? player.transform.position : Vector3.zero;
        Vector3 forward = player != null ? player.transform.forward : Vector3.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;
        forward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        return center + forward * forwardDistance + right * side + Vector3.up * up;
    }

    private void ConfigureTrigger(GameObject target)
    {
        if (target == null)
            return;

        var collider = target.GetComponent<Collider>();
        if (collider != null)
            collider.isTrigger = true;

        var body = target.GetComponent<Rigidbody>();
        if (body == null)
            body = target.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void ApplyMaterial(GameObject target, Color color, Color emission)
    {
        var renderer = target.GetComponent<Renderer>();
        var material = GameMaterials.CreateLit(color, emission);
        if (material != null && renderer != null)
            renderer.sharedMaterial = material;
    }

    private void CreateBeacon(Transform parent)
    {
        var beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beacon.name = "HazPuntoFinal";
        beacon.transform.SetParent(parent, false);
        beacon.transform.localPosition = Vector3.up * 3f;
        beacon.transform.localScale = new Vector3(0.8f, 3f, 0.8f);

        ApplyMaterial(beacon, new Color(0.1f, 0.9f, 0.3f), new Color(0.1f, 0.9f, 0.3f) * 1.5f);

        var collider = beacon.GetComponent<Collider>();
        if (collider != null)
            Destroy(collider);

        var lightObject = new GameObject("LuzPuntoFinal");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = Vector3.up * 3f;

        var pointLight = lightObject.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.color = new Color(0.2f, 1f, 0.3f);
        pointLight.range = 14f;
        pointLight.intensity = 4f;
    }

    private void BuildHUD()
    {
        canvas = RuntimeUI.CreateCanvas("GameHUD", 500);
        canvas.transform.SetParent(transform, false);

        var hud = RuntimeUI.CreatePanel(canvas.transform, "HUD", new Vector2(1000f, 160f), new Color(0f, 0f, 0f, 0.45f));
        hud.anchorMin = new Vector2(0.5f, 1f);
        hud.anchorMax = new Vector2(0.5f, 1f);
        hud.pivot = new Vector2(0.5f, 1f);
        hud.anchoredPosition = new Vector2(0f, -30f);
        hudPanel = hud.gameObject;

        hudText = RuntimeUI.CreateText(hud, "HUDText", "", 28, TextAnchor.MiddleCenter, new Vector2(960f, 140f), Vector2.zero, Color.white);
        hudPanel.SetActive(false);
    }

    public void StartGame()
    {
        if (started || completed)
            return;

        started = true;
        collectedCoins = 0;
        hudPanel.SetActive(true);
        UpdateHUD("¡Consigue todas las monedas para ganar!");
    }

    public void Collect(CoinCollectible coin)
    {
        if (completed)
            return;

        if (!started)
            StartGame();

        collectedCoins++;

        if (collectedCoins >= totalCoins)
            Complete();
        else
            UpdateHUD("¡Consigue todas las monedas para ganar!");
    }

    private void Complete()
    {
        completed = true;

        if (goalRoot != null)
            goalRoot.SetActive(true);

        UpdateHUD("¡Completado! Ahora busca el CUADRADO VERDE.");
    }

    private void UpdateHUD(string message)
    {
        if (hudText == null)
            return;

        hudText.text = message + "\nMonedas: " + collectedCoins + " / " + totalCoins;
    }
}
