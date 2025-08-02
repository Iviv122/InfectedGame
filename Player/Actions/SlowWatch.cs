using UnityEngine;

[CreateAssetMenu(fileName = "SlowWatch", menuName = "Action/SlowWatch", order = 0)]
public class SlowWatch: Action
{
    [SerializeField] float Diff = 1.5f;
    [SerializeField] ActionSound sound;
    public override void Act(Cure cure, Infection infection)
    {
        Time.timeScale /= Diff;
        sound.PlaySound();
    }
    public override string Description()
    {
        return "Slow down everything by 1.5";
    }
    public override void Reset()
    {
    }
    public override string Title()
    {
        return "Stopwatch";
    }
}