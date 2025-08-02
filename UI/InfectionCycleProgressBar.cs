using UnityEngine;
using UnityProgressBar;
using VContainer;

public class InfectionCycleProgressBar : MonoBehaviour
{
    Infection infection;
    [SerializeField] ProgressBar bar;
    [SerializeField] float debug;
    [Inject]
    public void Inject(Infection infection)
    {
        this.infection = infection;
        bar.MinValue = 0;
        bar.MaxValue = 1;
    }
    private void Update()
    {
        debug = bar.Value = infection.CycleProgress;
    }
}