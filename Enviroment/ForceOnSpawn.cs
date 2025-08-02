using UnityEngine;

public class ForceOnSpawn : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] float Force;
    private void Awake() {
        rb.linearVelocity = transform.forward * Force;
    }
}