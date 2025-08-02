using UnityEngine;

[CreateAssetMenu(fileName = "Butterfly", menuName = "Action/Butterfly", order = 0)]
public class Butterfly : Action
{
    [SerializeField] float SpreadAbilityBuffSpeed = 1f;
    public override void Act(Cure cure, Infection infection)
    {
        infection.IncreaseProgress(SpreadAbilityBuffSpeed);
        cure.IncreaseProgress(SpreadAbilityBuffSpeed);
    }
    public override string Description()
    {
        return "Abnormally looking butterfly said that it in love with you... What?";
    }
    public override void Reset()
    {
    }
    public override string Title()
    {
        return "Butterfly";
    }
}