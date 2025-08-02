using UnityEngine;

[CreateAssetMenu(fileName = "SwordDraft", menuName = "Action/SwordDraft ", order = 0)]
public class SwordDraft : Action
{
    [SerializeField] float CuttingNumber = 5;
    private bool IsOn = false;
    public override void Act(Cure cure, Infection infection)
    {
        if (IsOn)
        {

            cure.DecreaseCycleTime(CuttingNumber);
            infection.DecreaseCycleTime(CuttingNumber);
        }
        else
        {

            cure.IncreaseCycleTime(CuttingNumber);
            infection.IncreaseCycleTime(CuttingNumber);
        }
        IsOn = !IsOn;
        DrawSword();
    }
    public override string Description()
    {
        if (IsOn)
        {
            return "You decided to put sword away. Now you can spread as well as be researched";
        }
        else
        {
            return "You decided to use sword! It isn't particularly effective to spread infection but it is a good way to threat someone who researches you!";
        }
    }
    public void DrawSword()
    {
        // TODO
    }
    public override void Reset()
    {
        IsOn = false;
    }
    public override string Title()
    {
        if (IsOn)
        {
            return "Put Sword Away";
        }
        else
        {
            return "Get Sword";
        }
    }
}