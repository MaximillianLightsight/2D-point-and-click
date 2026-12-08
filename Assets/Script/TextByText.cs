using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextByText : MonoBehaviour
{
    public List<TypewriterEffect> texts;

    private bool hasClicked = false;

    void Start()
    {
       StartCoroutine(RunDialogue());
    }

    IEnumerator RunDialogue()
    {
        foreach (var text in texts)
        {
            text.gameObject.SetActive(true);
            text.StartTyping();

            yield return new WaitUntil(() => !text.IsTyping);
            yield return new WaitForSeconds(0.3f);
        }
    }
}
