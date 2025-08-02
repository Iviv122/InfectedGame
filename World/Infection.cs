public class Infection : Cycle
{
    public Infection()
    {
        CycleTime = 5;
        timer = new(1);
        progress = new(100);
        timer.OnTimerStop += () =>
        {
            TickProgress();
            timer.Reset(1);
            timer.Start();
        };
        progress.OnTimerStop += () =>
        {
            End();
        };
        timer.Start();
        progress.Start();
        IncreaseProgress(5);
    }
}