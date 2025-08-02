
public class Cycle
{
    public event System.Action OnEnd;
    public float CycleTime = 3;
    protected CountdownTimer timer;
    protected CountdownTimer progress;
    public event System.Action GainedProgress;
    public float Progress
    {
        get
        {
            return progress.Time;
        }
    }
    public float CycleProgress
    {
        get
        {
            return timer.Time;
        }
    }
    protected void End()
    {
        OnEnd?.Invoke();
    }
    protected void TickProgress()
    {
        progress.Tick(1);
        GainedProgress?.Invoke();
    }
    public void DecreaseProgress(float value)
    {
        progress.Time += value;
        if (progress.Time > 100)
        {
            progress.Time = 100;
        }
    }
    public void IncreaseProgress(float value)
    {
        progress.Time -= value;
        for (int i = 0; i < value; i++)
        {
            GainedProgress?.Invoke();
        }
    }
    public void DecreaseCycleTime(float value)
    {

        CycleTime -= value;
        if (CycleTime <= 0)
        {
            CycleTime = 0;
        }
    }
    public void IncreaseCycleTime(float value)
    {
        CycleTime += value;
    }
    public void Tick(float deltaTime)
    {
        timer.Tick(deltaTime / CycleTime);
    }
}