using UnityEngine;

[CreateAssetMenu(fileName = "GenHack", menuName = "Action/GenHack", order = 0)]
public class GenHack : Action 
{
    [SerializeField] float SpreadAbilityBuffSpeed = 0.05f;
    public override void Act(Cure cure, Infection infection)
    {
        infection.DecreaseCycleTime(SpreadAbilityBuffSpeed);
        PlayEffect();
    }
    public override string Description()
    {
        return "You are so smart, that you hacked animal DNA. Now you can spread faster!";
    }
    public void PlayEffect()
    {
        // TODO
    }
    public override void Reset()
    {
        // nothing
    }
    public override string Title()
    {
        return "DNA Hack";
    }
}