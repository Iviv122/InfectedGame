using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] ActionSound[] vfxs;
    private void Awake() {
        foreach (var item in vfxs)
        {
            item.OnPlay += Play;
        }
    }
    private void Play(AudioClip clip)
    {
        source.PlayOneShot(clip);
    }
}
