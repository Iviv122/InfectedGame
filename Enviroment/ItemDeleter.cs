using UnityEngine;

public class ItemDeleter : MonoBehaviour {
    void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);
    }
}