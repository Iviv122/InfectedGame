using UnityEngine;

[CreateAssetMenu(fileName = "Echo", menuName = "Action/Echo", order = 0)]
public class Echo: Action
{
    [SerializeField] float CuttingNumber = 1f;
    public override void Act(Cure cure, Infection infection)
    {
        cure.DecreaseProgress(CuttingNumber);
        infection.DecreaseProgress(CuttingNumber);
    }
    public override string Description()
    {
        return "Both you and researches are confused as hell";
    }
    public override void Reset()
    {
    }
    public override string Title()
    {
        return "Strange looking TV";
    }
}