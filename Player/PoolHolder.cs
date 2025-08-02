using UnityEngine;

public class PoolHolder : MonoBehaviour
{
    [SerializeField] ActionPool pool;
    private void Awake()
    {
        pool.Reset();
    }
}