using TMPro;
using UnityEngine;
using VContainer;

public class SimpleCureProgress : MonoBehaviour
{
    Cure infection;
    [SerializeField] TextMeshProUGUI label;

    [Inject]
    public void Inject(Cure infection)
    {
        this.infection = infection;   
    }

    private void Update()
    {
        label.text = "Cure: " + (100-infection.Progress) + "%";
    }    
}