using UnityEngine;

public class CameraTilt : MonoBehaviour
{
    [SerializeField] float t;
    [Header("Offseting")]
    [SerializeField] float m; // normal 10 and boosted 25
    [SerializeField] Vector2 curOffset = new Vector2(0, 0);

    private Vector3 pivot;
    private Quaternion rot;
    private void Awake()
    {
        pivot = transform.position;
        rot = transform.rotation;
    }
    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToViewportPoint(Input.mousePosition);

        mousePos -= new Vector2(0.5f, 0.5f);

        curOffset.x = mousePos.x;
        curOffset.y = mousePos.y;

        Vector3 targetPos = pivot + new Vector3(curOffset.x * m, curOffset.y * m, 0);

        transform.position = Vector3.Lerp(transform.position, targetPos, t);
        transform.rotation =Quaternion.Slerp(transform.rotation,Quaternion.Euler(-mousePos.y*m,mousePos.x*m,0),15f); 
    }
}