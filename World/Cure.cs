public class Cure: Cycle
{
    // starts with 0%
    
    public Cure()
    {
        CycleTime = 3;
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
    }
    
}