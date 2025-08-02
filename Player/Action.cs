using UnityEngine;

abstract public class Action : ScriptableObject
{
    [SerializeField] Sprite sprite;
    public Sprite Sprite {
        get {
            return sprite;
        }
    }
    abstract public void Reset();
    abstract public string Title();
    abstract public string Description();
    abstract public void Act(Cure cure, Infection infection);
}