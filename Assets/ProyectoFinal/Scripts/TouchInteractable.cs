using UnityEngine;

public class TouchInteractable : MonoBehaviour
{
    private float cooldown;

    private void Awake()
    {
        ConfigurePhysics();
    }

    private void Reset()
    {
        ConfigurePhysics();
    }

    private void ConfigurePhysics()
    {
        var collider = GetComponent<Collider>();
        if (collider != null)
            collider.isTrigger = true;

        var body = GetComponent<Rigidbody>();
        if (body == null)
            body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void Update()
    {
        if (cooldown > 0f)
            cooldown -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (cooldown > 0f)
            return;

        if (other.GetComponentInParent<FirstPersonPlayer>() == null)
            return;

        cooldown = 1.5f;
        if (GameManager.Instance != null)
            GameManager.Instance.StartGame();
    }
}
