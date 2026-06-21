using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MensagemContextual : MonoBehaviour
{
    [SerializeField] GameObject containerGameObject;
    [SerializeField] TextMeshProUGUI message;
    [SerializeField] CanvasGroup layoutGroup;

    [SerializeField] float fadeInSpeed = 1.2f;
    [SerializeField] float fadeOutSpeed = 1.5f;

    [SerializeField] GameObject leftButton;
    [SerializeField] TextMeshProUGUI leftButton_KeyText;

    [SerializeField] GameObject rightButton;
    [SerializeField] TextMeshProUGUI rightButton_KeyText;

    private Coroutine curCoroutine;
    private float currentAlpha;

    private void Awake()
    {
        currentAlpha = 0;
        layoutGroup.alpha = currentAlpha;
        message.text = "";
        leftButton.SetActive(false);
        rightButton.SetActive(false);
    }

    public void Show(Vector3 position, string message)
    {       
        this.message.text = message;
        containerGameObject.transform.position = position;

        leftButton.SetActive(false);
        rightButton.SetActive(false);

        if (curCoroutine != null)
        {
            StopCoroutine(curCoroutine);
        }
        curCoroutine = StartCoroutine(FadeIn());
    }

    public void Show(Vector3 position, string message, string keyText)
    {
        ContextualSpecs specs = new ContextualSpecs();

        specs.useLeftButton = true;
        specs.leftButtonKeyText = keyText;

        specs.useRightButton = false;        

        Show(position, message, specs);
    }

    public void Show(Vector3 position, string message, ContextualSpecs specs)
    {
        if (specs.useLeftButton)
        {
            leftButton.SetActive(true);
            leftButton_KeyText.text = specs.leftButtonKeyText;
        }
        else
        {
            leftButton.SetActive(false);
        }

        if (specs.useRightButton)
        {
            rightButton.SetActive(true);
            rightButton_KeyText.text = specs.rightButtonKeyText;
        }
        else
        {
            rightButton.SetActive(false);
        }

        this.message.text = message;
        containerGameObject.transform.position = position;

        if (curCoroutine != null)
        {
            StopCoroutine(curCoroutine);
        }
        curCoroutine = StartCoroutine(FadeIn());
    }

    public void Hide()
    {
        if (curCoroutine != null)
        {
            StopCoroutine(curCoroutine);
        }
        curCoroutine = StartCoroutine(FadeOut());
    }

    public void SetSpeeds(float FadeIn, float FadeOut)
    {
        fadeInSpeed = FadeIn;
        fadeOutSpeed = FadeOut;
    }


    IEnumerator FadeIn()
    {
        while (currentAlpha < 1)
        {
            currentAlpha += Time.deltaTime * fadeInSpeed;
            layoutGroup.alpha = currentAlpha;
            yield return null;
        }        

        curCoroutine = null;        
    }

    IEnumerator FadeOut()
    {        
        while (currentAlpha > 0)
        {
            currentAlpha -= Time.deltaTime * fadeOutSpeed;
            layoutGroup.alpha = currentAlpha;
            yield return null;
        }

        leftButton.SetActive(false);
        rightButton.SetActive(false);

        curCoroutine = null;        
    }


    public struct ContextualSpecs
    {
        public bool useLeftButton { get; set; }
        public string leftButtonKeyText { get; set; }

        public bool useRightButton { get; set; }
        public string rightButtonKeyText { get; set; }       
    }

}
