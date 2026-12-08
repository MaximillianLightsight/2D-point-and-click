using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{

    [Header("Warning Scene")]
    [SerializeField] private TextMeshProUGUI continueText;

    [SerializeField] private bool loadSceneWhenFinished;
    [SerializeField] private string nextScene;
    [SerializeField] private SceneTransition sceneTransition;
    [SerializeField] private Animator dialogueAnimator;
    [SerializeField] private TextMeshProUGUI nameComponent;

    public TextMeshProUGUI textComponent;
    public DialogueLine[] lines;
    public float textSpeed;


    private int index;
    private bool canContinue = false;

    void Start()
    {
        textComponent.text = string.Empty;

        if (continueText != null)
        {
            continueText.text = "";
        }

        StartDialogue();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text != lines[index].line)
            {
                StopAllCoroutines();
                textComponent.text = lines[index].line;

                if (index == lines.Length - 1 && continueText != null)
                {
                    continueText.gameObject.SetActive(true);
                    canContinue = true;
                }
            }
            else
            {
                if (canContinue)
                {
                    StartCoroutine(EndDialogue());
                }
                else
                {
                    NextLine();
                }
            }
        }
    }

    void StartDialogue()
    {
        Debug.Log("Start Dialogue");
        Debug.Log(dialogueAnimator);

        if (dialogueAnimator != null)
        {
            dialogueAnimator.SetTrigger("Show");
        }

        index = 0;
        StartCoroutine(TypeLine());
        canContinue = false;
    }

    IEnumerator TypeLine()
    {
        Debug.Log("TypeLine");

        Debug.Log(nameComponent);

        Debug.Log(lines);

        Debug.Log(lines.Length);

        Debug.Log(index);

        if (nameComponent != null)
        {
            nameComponent.text = lines[index].characterName;
        }

        textComponent.text = "";

        Debug.Log("Typing...");
        foreach (char c in lines[index].line)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        if (index == lines.Length - 1 && continueText != null)
        {
            StartCoroutine(TypeContinueText());
        }

    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            StartCoroutine(EndDialogue());
        }
    }

    IEnumerator EndDialogue()
    {

        if (dialogueAnimator != null)
        {
            dialogueAnimator.SetTrigger("Hide");
        }

        yield return new WaitForSeconds(0.25f);

        if (loadSceneWhenFinished)
        {
            if (sceneTransition != null)
            {
                sceneTransition.LoadScene(nextScene);
            }
            else
            {
                Debug.LogWarning("SceneTransition reference is missing!");
            }
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    IEnumerator TypeContinueText()
    {
        continueText.text = "";

        string message = "Click to Continue>>";

        foreach (char c in message)
        {
            continueText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        canContinue = true;

    }

    [System.Serializable]
    public class DialogueLine
    {
        public string characterName;

        [TextArea(3, 10)]
        public string line;
    }
}
