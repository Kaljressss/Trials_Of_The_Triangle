using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ErrorMsg : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float timeFade;
    TextMeshProUGUI text;

    public void SetText(string newText)
    {
        text.text = newText;
        text.alpha = 1f;
    }

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timeFade != 0f)
        {
            text.alpha -= 1f / timeFade * Time.deltaTime;
            if (text.alpha < 0f) text.alpha = 0f;
        }
    }
}
