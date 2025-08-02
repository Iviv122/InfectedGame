using UnityEngine;
using VContainer;
using VContainer.Unity;

public class SpawnOnGain : MonoBehaviour
{
    Cure cure;
    Infection infection;
    [SerializeField] GameObject Flask;
    [SerializeField] GameObject Virus;

    [Inject]
    public void Inject(Cure cure, Infection infection)
    {
        this.cure = cure;
        this.infection = infection;
    }
    private void Awake()
    {
        infection.GainedProgress += SpawnVirus;
        cure.GainedProgress += SpawnFlask;
    }
    private void SpawnVirus()
    {
        for (int i = 0; i < Random.Range(2, 5); i++)
        {
            Instantiate(Virus, transform.position, Random.rotation, null);
        }
    }
    private void SpawnFlask()
    {
        for (int i = 0; i < Random.Range(2, 5); i++)
        {
            Instantiate(Flask, transform.position, Random.rotation, null);
        }
    }
}