using UnityEngine;

public class PushTrap : MonoBehaviour
{
    [SerializeField] private float pushForce = 20f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Rigidbody rb = other.GetComponent<Rigidbody>();

        Vector3 randomDirection = new Vector3(
            Random.Range(-1f, 1f),
            0,
            Random.Range(-1f, 1f)
        ).normalized;

        rb.AddForce(randomDirection * pushForce, ForceMode.Impulse);
    }
}