using UnityEngine;

[CreateAssetMenu(fileName = "WarCry", menuName = "Action/WarCry ", order = 0)]
public class WarCry : Action
{
    [SerializeField] float EffectPower = .75f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        cure.IncreaseCycleTime(EffectPower);
        Kaboom();
    }
    public override string Description()
    {
        return "You cry, a lot and powerfully. So loudly that you made some researches deaf";
    }
    public void Kaboom()
    {
        sound.PlaySound(); 
    }
    public override void Reset()
    {
    }
    public override string Title()
    {
        return "Battle Cry";
    }
}