using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StoryClass : MonoBehaviour
{
    [SerializeField] string sceneLoad;
    [SerializeField] Story[] stories;
    [SerializeField] TextMeshProUGUI label;
    [SerializeField] Image img;
    [SerializeField] TextMeshProUGUI SkipLabel;
    [SerializeField] GameObject NextButton;
    private int i = 0;
    private void Awake()
    {
        LoadStory(0);
    }
    public void Next()
    {

        i++;
        LoadStory(i);
        if (i == stories.Length-1)
        {
            GoPlay();
        }
    }
    private void GoPlay()
    {
        NextButton.SetActive(false);
        SkipLabel.text = "Revenge";
    }
    private void LoadStory(int i)
    {
        label.text = stories[i].Text;
        img.sprite = stories[i].sprite;
    }
}
