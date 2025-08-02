using System.Collections.Generic;
using UnityEngine;

public class CardSelect : MonoBehaviour
{
    [SerializeField] List<ActionSelect> selects;
    [SerializeField] float y;
    [SerializeField] float t;
    [SerializeField] AudioSource source;
    [SerializeField] SoundPool Select;
    [SerializeField] SoundPool Draft;
    [SerializeField] SoundPool Discard;
    private Vector3 startPos;
    private Vector3 hiddenPos;
    private void Awake()
    {
        startPos = transform.position;
        hiddenPos = transform.position - new Vector3(0, y, 0);
        foreach (var item in selects)
        {
            item.OnSelect += Change;
        }
    }
    private void Change()
    {
        source.PlayOneShot(Select.GetSound());
        Hide();
    }
    private void Hide()
    {
        StopAllCoroutines();
        StartCoroutine(HideThenShow());
    }

    private System.Collections.IEnumerator HideThenShow()
    {
        yield return StartCoroutine(MoveToPosition(hiddenPos));
        Reroll();
        source.PlayOneShot(Draft.GetSound());
        yield return StartCoroutine(MoveToPosition(startPos));
    }

    private System.Collections.IEnumerator MoveToPosition(Vector3 targetPos)
    {
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPos, t * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
    }
    private void Reroll()
    {
        foreach (var item in selects)
        {
            item.Reroll();
        }
    }
    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}