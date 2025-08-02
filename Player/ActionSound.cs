using UnityEngine;

[CreateAssetMenu(fileName = "ActionSound", menuName = "ActionSound", order = 0)]
public class ActionSound : ScriptableObject {
    [SerializeField] AudioClip clip;
    public event System.Action<AudioClip> OnPlay;
    public void PlaySound()
    {
        OnPlay?.Invoke(clip);
    }
}