using TMPro;
using UnityEngine;
using VContainer;

public class SimpleInfectionProgress : MonoBehaviour
{
    Infection infection;
    [SerializeField] TextMeshProUGUI label;

    [Inject]
    public void Inject(Infection infection)
    {
        this.infection = infection;   
    }

    private void Update()
    {
        label.text = "Infection: " + (100 -infection.Progress) + "%";
    }    
}