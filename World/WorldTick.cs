using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

public class WorldTick : ITickable
{
    Cure cure;
    Infection infection;
    public WorldTick(Cure cure, Infection infection)
    {
        this.cure = cure;
        this.infection = infection;

        infection.OnEnd += Win;
        cure.OnEnd += Lose;
        Time.timeScale = 1;
    }
    void Lose()
    {
        Time.timeScale = 1;
        Debug.Log("Lose!");
        SceneManager.LoadSceneAsync("Lose",LoadSceneMode.Single);
    }
    void Win()
    {
        Time.timeScale = 1;
        Debug.Log("Win!");
        SceneManager.LoadSceneAsync("Win",LoadSceneMode.Single);
    }
    void ITickable.Tick()
    {
        cure.Tick(Time.deltaTime);
        infection.Tick(Time.deltaTime);
    }
}