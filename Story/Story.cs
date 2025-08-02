using UnityEngine;
[CreateAssetMenu(fileName = "Story", menuName = "Story", order = 0)]
public class Story : ScriptableObject 
{
    [SerializeField] public Sprite sprite;
    [SerializeField] public string Text;
}
