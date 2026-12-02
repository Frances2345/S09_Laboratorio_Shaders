using UnityEngine;

public class CoinCollectible : MonoBehaviour
{
    public GameManager owner;

    private bool collected;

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
        transform.Rotate(0f, 140f * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        if (other.GetComponentInParent<FirstPersonPlayer>() == null)
            return;

        var manager = owner != null ? owner : GameManager.Instance;
        if (manager == null)
            return;

        collected = true;
        manager.Collect(this);
        Destroy(gameObject);
    }
}
