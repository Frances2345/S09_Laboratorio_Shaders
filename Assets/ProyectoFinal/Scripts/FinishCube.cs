using UnityEngine;

public class FinishCube : MonoBehaviour
{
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
        transform.Rotate(0f, 70f * Time.deltaTime, 45f * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<FirstPersonPlayer>() == null)
            return;

        SceneTransition.Ensure().Winning();
    }
}
