using UnityEngine;
[CreateAssetMenu(fileName = "ColorSwitch", menuName = "Action/ColorSwitch", order = 0)]
public class ColorSwitch : Action
{
    [SerializeField] int ProgressReset = 10;
    private bool IsUsed = false;
    public override void Act(Cure cure, Infection infection)
    {
        if (!IsUsed)
        {
            cure.DecreaseProgress(ProgressReset);
        }
        IsUsed = true;
        SwapColor();
    }

    public override string Title()
    {
        return "Color Switch";
    }
    public override string Description()
    {
        if (IsUsed)
        {
            return "Everyone know about your color change! Sadly you won't suprise anyone with that";
        }
        else
        {
            return $"Confuse everyone with your color change! Resets cure progress by a lot!";
        }
    }
    public void SwapColor()
    {
        // TODO
    }
    public override void Reset()
    {
        IsUsed = false;
    }

}