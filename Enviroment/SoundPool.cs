using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundPool", menuName = "SoundPool", order = 0)]
public class SoundPool : ScriptableObject
{
    [SerializeField] private List<AudioClip> clips;
    public AudioClip GetSound()
    {
        return clips[Random.Range(0,clips.Count)];
    }
}