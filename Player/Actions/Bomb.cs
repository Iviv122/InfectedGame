using UnityEngine;

[CreateAssetMenu(fileName = "Bomb", menuName = "Action/Bomb ", order = 0)]
public class Bomb : Action
{
    [SerializeField] float CuttingNumber = 2.5f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        cure.DecreaseProgress(CuttingNumber);
        infection.DecreaseProgress(CuttingNumber);
        Kaboom();
    }
    public override string Description()
    {
        return "Bomb does KABOOM! Reduces progres both for you and researches";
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
        return "Big Bomb";
    }
}