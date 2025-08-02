using UnityEngine;

[CreateAssetMenu(fileName = "Pill", menuName = "Action/Pill", order = 0)]
public class Pill : Action
{
    // in seconds
    [SerializeField] float ProgressBuff = 0.25f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        infection.DecreaseCycleTime(ProgressBuff);
        ShotSound();
    }
    public override string Description()
    {
        return "Red-green pill... It looks like you but without your face";
    }
    private void ShotSound()
    {
        sound.PlaySound();
    }
    public override void Reset()
    {
        // nothing
    }
    public override string Title()
    {
        return "Pill";
    }
}