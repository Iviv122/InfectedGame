using UnityEngine;

[CreateAssetMenu(fileName = "RedEye", menuName = "Action/RedEye ", order = 0)]
public class RedEye : Action
{
    [SerializeField] float IncreaseInfection = 5f;
    [SerializeField] float IncreaseCure = 4.5f;
    public override void Act(Cure cure, Infection infection)
    {
        cure.IncreaseProgress(IncreaseCure);
        infection.IncreaseProgress(IncreaseInfection);
    }
    public override string Description()
    {
        return "Crosses are cool, researchers respect your brutrallity. Increases both infection spread and cure progress but infection does it in style.";
    }
    public override void Reset()
    {
    }
    public override string Title()
    {
        return "Red Cross Eye";
    }
}