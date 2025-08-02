using UnityEngine;

[CreateAssetMenu(fileName = "PinkFlask", menuName = "Action/PinkFlask", order = 0)]
public class PinkFlask : Action
{
    [SerializeField] float CuttingNumber = 10f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        cure.IncreaseProgress(CuttingNumber);
        infection.IncreaseProgress(CuttingNumber);
        Kaboom();
    }
    public override string Description()
    {
        return "Makes everyone strong. Increase progress of both sides";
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
        return "Pink flask";
    }
}