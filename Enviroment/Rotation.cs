using UnityEngine;

public class Rotation : MonoBehaviour
{
    [SerializeField] float x;
    [SerializeField] float y;
    [SerializeField] float z;
    void FixedUpdate()
    {
        transform.Rotate(new Vector3(x,y,z));    
    }
}
