using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour {
    [SerializeField] string SceneName;
    public void Load()
    {
        SceneManager.LoadSceneAsync(SceneName,LoadSceneMode.Single);
    }
}