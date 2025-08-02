using UnityEngine;
[CreateAssetMenu(fileName = "DecreaseSize", menuName = "Action/DecreaseSize", order = 0)]
public class DecreaseSize : Action
{
    // in seconds
    [SerializeField] float ResearchBuffSpeed = 1;
    [SerializeField] float SpreadAbilityBuffSpeed = 1;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        cure.DecreaseCycleTime(ResearchBuffSpeed);
        infection.DecreaseCycleTime(SpreadAbilityBuffSpeed);
        SizeChange();
    }
    public override string Description()
    {
        return "You are getting smaller. Now you can squish in everywhere you want, and it is easier to cut your body for research purposes.";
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
        return "Decrease Size";
    }
}