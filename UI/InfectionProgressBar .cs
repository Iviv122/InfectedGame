using UnityEngine;
using UnityProgressBar;
using VContainer;

public class InfectionProgressBar : MonoBehaviour
{
    Infection infection;
    [SerializeField] ProgressBar bar;
    [SerializeField] float debug;
    [Inject]
    public void Inject(Infection infection)
    {
        this.infection = infection;
        bar.MinValue = 0;
        bar.MaxValue = 100;
    }
    private void Update()
    {
        debug = bar.Value = 100 - infection.Progress;
    }
}