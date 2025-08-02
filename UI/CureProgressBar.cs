using UnityEngine;
using UnityProgressBar;
using VContainer;

public class CureProgressBar : MonoBehaviour
{
    Cure cure;
    [SerializeField] ProgressBar bar;
    [SerializeField] float debug;

    [Inject]
    public void Inject(Cure cure)
    {
        this.cure = cure;
        bar.MinValue = 0;
        bar.MaxValue = 100;
    }
    private void Update()
    {
        debug = bar.Value = 100 - cure.Progress;
    }
}