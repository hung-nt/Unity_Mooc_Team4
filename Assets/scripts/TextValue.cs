using UnityEngine;
using UnityEngine.UI;

public class TextValue : MonoBehaviour
{
    [Tooltip("Reference to the UI Text component that will display the content.")]
    public Text obj;

    [Tooltip("Input string value used to update the displayed text.")]
    public string textInput;

    private string currentText = "";

    public void SetText(string newText)
    {
        textInput = newText;
    }

    void Start()
    {
    }

    void Update()
    {   
        //Debug.Log("updating text: " + textInput);
        if (currentText != textInput)
        {
            currentText = textInput;
            obj.text = textInput;
        }
    }
}
