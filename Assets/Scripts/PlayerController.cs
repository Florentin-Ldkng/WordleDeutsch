using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI textMeshProUGUI;
    [SerializeField]
    InputActionReference enterPress, backspacePress;
    private string currentGuess = "";
    void OnEnable()
    {
        Keyboard.current.onTextInput += ReadoutKeyboardChars;
        enterPress.action.performed += OnEnterPress;
        backspacePress.action.performed += OnBackspacePress;
    }
    void OnDisable()
    {
        Keyboard.current.onTextInput -= ReadoutKeyboardChars;
        enterPress.action.performed -= OnEnterPress;
        backspacePress.action.performed -= OnBackspacePress;
    }

    private void ReadoutKeyboardChars(char character)
    {
        if (char.IsLetter(character) && currentGuess.Length < 5)
        {
            currentGuess += character;
        }

        textMeshProUGUI.text = currentGuess.ToUpperInvariant();
    }

    private void OnEnterPress(InputAction.CallbackContext context)
    {
        currentGuess = "";

        textMeshProUGUI.text = currentGuess.ToUpperInvariant();
    }
    private void OnBackspacePress(InputAction.CallbackContext context)
    {
        if (currentGuess.Length > 0)
        {
            currentGuess = currentGuess.Remove(currentGuess.Length - 1);
        }

        textMeshProUGUI.text = currentGuess.ToUpperInvariant();
    }
}
