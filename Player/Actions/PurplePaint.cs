using UnityEngine;

[CreateAssetMenu(fileName = "PurplePaint", menuName = "Action/PurplePaint ", order = 0)]
public class PurplePaint : Action
{
    [SerializeField] float EffectPower = .75f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        infection.IncreaseCycleTime(EffectPower*0.9f);
        cure.IncreaseCycleTime(EffectPower);
        Kaboom();
    }
    public override string Description()
    {
        return "Orks secret technology. You become invinsible. Also it is kindy uncomfortable";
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
        return "Puple Paint";
    }
}