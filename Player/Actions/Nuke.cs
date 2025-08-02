using UnityEngine;

[CreateAssetMenu(fileName = "Nuke", menuName = "Action/Nuke", order = 0)]
public class Nuke : Action
{
    [SerializeField] float CuttingNumber = 10f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        cure.DecreaseProgress(CuttingNumber);
        infection.DecreaseProgress(CuttingNumber);
        Kaboom();
    }
    public override string Description()
    {
        return "Nuke, everyone regrets";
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
        return "Nuke";
    }
}