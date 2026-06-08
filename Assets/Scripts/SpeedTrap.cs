using UnityEngine;
public class SpeedTrap : MonoBehaviour
{
    [SerializeField] private float boostForce = 30f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Rigidbody rb = other.GetComponent<Rigidbody>();

        Vector3 direction = rb.linearVelocity.normalized;

        rb.AddForce(direction * boostForce, ForceMode.Impulse);
    }
}