using UnityEngine;

[CreateAssetMenu(fileName = "Nice", menuName = "Action/Nice", order = 0)]
public class Nice: Action
{
    [SerializeField] float CureProgressBuffNumber = 5f;
    [SerializeField] float InfectionSpeedBuff = 0.25f;
    public override void Act(Cure cure, Infection infection)
    {
        cure.IncreaseProgress(CureProgressBuffNumber);
        infection.DecreaseCycleTime(InfectionSpeedBuff);
    }
    public override string Description()
    {
        return "You enjoy the process while nerds are tryharding. Your chill aura make infection spread faster!";
    }
    public override void Reset()
    {
    }
    public override string Title()
    {
        return "Nice";
    }
}