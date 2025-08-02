using UnityEngine;
using UnityProgressBar;
using VContainer;

public class CureCycleProgressBar : MonoBehaviour
{
    Cure cure;
    [SerializeField] ProgressBar bar;
    [SerializeField] float debug;

    [Inject]
    public void Inject(Cure cure)
    {
        this.cure = cure;
        bar.MinValue = 0;
        bar.MaxValue = 1;
    }
    private void Update()
    {
        debug = bar.Value = cure.CycleProgress;
    }
}