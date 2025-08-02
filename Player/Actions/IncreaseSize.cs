using UnityEngine;

[CreateAssetMenu(fileName = "IncreaseSize", menuName = "Action/IncreaseSize", order = 0)]
public class IncreaseSize : Action
{
    // in seconds
    [SerializeField] float ResearchPenaltySpeed = 1;
    [SerializeField] float SpreadAbilityPenaltySpeed = 1;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        cure.IncreaseCycleTime(ResearchPenaltySpeed);
        infection.IncreaseCycleTime(SpreadAbilityPenaltySpeed);
        SizeChange();
    }
    public override string Description()
    {
        return "You are getting bigger. In fact, so big that it becomes harder to spread, as well as research your thick body";
    }
    public void SizeChange()
    {
        sound.PlaySound();
    }
    public override void Reset()
    {
        // nothing
    }
    public override string Title()
    {
        return "Increase Size";
    }
}