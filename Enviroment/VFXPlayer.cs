using UnityEngine;

public class VFXPlayer : MonoBehaviour
{
    [SerializeField] ActionVFX[] vfxs;
    private void Awake() {
        foreach (var item in vfxs)
        {
            item.OnPlay += Play;
        }
    }
    private void Play(GameObject obj) {
        Instantiate(obj,transform.position,Quaternion.identity,null);
    }
}

