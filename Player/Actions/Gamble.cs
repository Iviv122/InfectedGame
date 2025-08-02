using UnityEngine;

[CreateAssetMenu(fileName = "Gamble", menuName = "Action/Gamble ", order = 0)]
public class Gamble : Action
{
    [SerializeField] float EffectPower = 3f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        if (Random.Range(0, 1f) != 1)
        {
            infection.DecreaseProgress(EffectPower);
        }
        else
        {
            infection.IncreaseProgress(EffectPower);
        }
        Kaboom();
    }
    public override string Description()
    {
        return "Gamble to get more infected. Or you will lose some, who knows :^)";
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
        return "Gamble";
    }
}