using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class DeliveryUI : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    
    public string deliveryMessage;
    public string questMessage;
<<<<<<< Updated upstream
    public float typingSpeed = 0.05f;
    public float dialogueDuration = 3f;

    public UnityEngine.UI.Image[] CharacterImages;

    private bool isTalking = false;
=======
    public float typingSpeed = 0.03f;
>>>>>>> Stashed changes

    void Start()
    {
        dialoguePanel.SetActive(false);
        //TakeQuest();
    }

    public void TakeQuest()
    {
        if (!isTalking)
        {
            dialoguePanel.SetActive(true);
            StartCoroutine(TypeDialogue(questMessage));
            StartCoroutine(characterTalking());
        }
        else { Debug.LogWarning("Cant play message since character is already talking"); }
    }

<<<<<<< Updated upstream
    public void QuestFinished()
    {
        if (!isTalking)
        {
            dialoguePanel.SetActive(true);
            StartCoroutine(TypeDialogue(deliveryMessage));
            StartCoroutine(characterTalking());
        }
        else { Debug.LogWarning("Cant play message since character is already talking"); }

    }

    IEnumerator TypeDialogue(string message)
    {
        isTalking = true;
        dialogueText.text = "";
        foreach (char letter in message)
        {
            dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        yield return new WaitForSecondsRealtime(dialogueDuration);
        dialoguePanel.SetActive(false);
        isTalking = false;
    }

    public IEnumerator characterTalking()
    {
        
        float timer = 0f;

        while (timer < dialogueDuration)
        {
            CharacterImages[0].enabled = true;
            CharacterImages[1].enabled = false;
            yield return new WaitForSecondsRealtime(0.1f);
            timer += typingSpeed;
            CharacterImages[0].enabled = false;
            CharacterImages[1].enabled = true;
            yield return new WaitForSecondsRealtime(0.2f);
            timer += typingSpeed;
        }

        CharacterImages[0].enabled = true;
        CharacterImages[1].enabled = false;
        
    }
=======
    public IEnumerator TypeLine()
    {
        yield return new WaitForSeconds(typingSpeed);
    }

>>>>>>> Stashed changes
}
