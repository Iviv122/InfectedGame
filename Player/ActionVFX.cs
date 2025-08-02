using UnityEngine;

[CreateAssetMenu(fileName = "ActionSFX", menuName = "ActionSFX", order = 0)]
public class ActionVFX : ScriptableObject
{
    [SerializeField] GameObject vfx;
    public event System.Action<GameObject> OnPlay;
    public void PlaySound()
    {
        OnPlay?.Invoke(vfx);
    }
}