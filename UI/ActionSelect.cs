using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class ActionSelect : MonoBehaviour
{
    [SerializeField] ActionPool pool;
    [SerializeField] Image img;
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI description;
    public event System.Action OnSelect;
    private Action act;
    private Cure cure;
    private Infection infection;
    [Inject]
    private void Inject(Cure cure, Infection infection)
    {
        this.cure = cure;
        this.infection = infection;
    }
    private void Awake()
    {
        Reroll();
    }
    public void Reroll()
    {
        act = pool.GetRandomAction();
        img.sprite = act.Sprite;
        title.text = act.Title();
        description.text = act.Description();
    }
    public void Act()
    {
        act.Act(cure, infection);
        OnSelect?.Invoke();
    }
}