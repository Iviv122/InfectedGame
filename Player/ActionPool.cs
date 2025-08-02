using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionPool", menuName = "ActionPool", order = 0)]
public class ActionPool : ScriptableObject
{
    public List<Action> actions;
    public Action GetRandomAction()
    {
        return actions[Random.Range(0, actions.Count)];
    }
    public void Reset()
    {
        foreach (var item in actions)
        {
            item.Reset();
        }
    }
}