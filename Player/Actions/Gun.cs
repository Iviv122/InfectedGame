using UnityEngine;

[CreateAssetMenu(fileName = "GunPlay", menuName = "Action/GunPlay", order = 0)]
public class GunPlay : Action
{
    // in seconds
    [SerializeField] float ResearchBuffSpeed = 0.25f;
    [SerializeField] float ResearchProgressDecrease = .75f;
    public override void Act(Cure cure, Infection infection)
    {
        cure.DecreaseCycleTime(ResearchBuffSpeed);
        cure.DecreaseProgress(ResearchProgressDecrease);
        ShotSound();
    }
    public override string Description()
    {
        return "You decided to get rid of some researchers and their works in convenient way. Sadly other will be afraid and will work faster.";
    }
    public void ShotSound()
    {
        // TODO
    }
    public override void Reset()
    {
        // nothing
    }
    public override string Title()
    {
        return "GunPlay";
    }
}