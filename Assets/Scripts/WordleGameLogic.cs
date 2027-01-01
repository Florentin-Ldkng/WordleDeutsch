using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class WordleGameLogic : MonoBehaviour
{
    [SerializeField]
    InputActionReference enterPress, backspacePress;
    [SerializeField]
    TextAsset allowedTextAsset, solutionTextAsset;
    public event System.Action<string> OnStringChange;
    public event System.Action<TileState[]> OnRowCompletion;
    public event System.Action OnInvalidGuess;
    public event System.Action<string> OnGameLoss;
    public event System.Action OnGameWin;
    public event System.Action OnGameReset;
    public int CurrRow { get; private set; }
    private string currentGuess = "";
    private HashSet<string> allowedWords;
    private string[] potentialSolutions;
    private bool runningGame = true;
    private string solution;

    void Awake()
    {
        GenerateWordLists();
        DrawSolution();
    }
    void OnEnable()
    {
        CurrRow = 0;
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
        if (!runningGame)
        {
            return;
        }
        if (char.IsLetter(character) && currentGuess.Length < 5)
        {
            currentGuess += char.ToUpperInvariant(character);
        }
        OnStringChange?.Invoke(currentGuess);
    }

    private void OnEnterPress(InputAction.CallbackContext context)
    {
        if (!runningGame)
        {            
            DrawSolution();
            currentGuess = "";
            CurrRow = 0;
            OnGameReset?.Invoke();
            runningGame = true;
            return;
        }
        if (currentGuess.Length == 5 && allowedWords.Contains(currentGuess))
        {
            OnRowCompletion?.Invoke(EvalGuess());            

            if (solution == currentGuess)
            {
                OnGameWin?.Invoke();
                runningGame = false;
                return;
            }

            if (CurrRow < 5)
            {
                CurrRow++;
                currentGuess = "";
            }
            else
            {
                OnGameLoss?.Invoke(solution);
                runningGame = false;
                return;
            }
        }
        else
        {
            OnInvalidGuess?.Invoke();
        }
    }
    private void OnBackspacePress(InputAction.CallbackContext context)
    {
        if (!runningGame)
        {
            return;
        }
        if (currentGuess.Length > 0)
        {
            currentGuess = currentGuess.Remove(currentGuess.Length - 1);
        }
        OnStringChange?.Invoke(currentGuess);
    }
    private void GenerateWordLists()
    {
        allowedWords = new HashSet<string>(allowedTextAsset.text.Split('\n', System.StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);

        potentialSolutions = solutionTextAsset.text.Split('\n', System.StringSplitOptions.RemoveEmptyEntries);
    }

    private void DrawSolution()
    {
        solution = potentialSolutions[UnityEngine.Random.Range(0, potentialSolutions.Length)].ToUpperInvariant();
    }
    private TileState[] EvalGuess()
    {
        var tempReducedSolution = new List<char>(solution);
        TileState[] tileStates = new TileState[5];

        for (int i = 0; i < currentGuess.Length; i++)
        {
            if (currentGuess[i] == solution[i])
            {
                tileStates[i] = TileState.CorrectPlacement;
                tempReducedSolution.Remove(solution[i]);
            }
            else
            {
                tileStates[i] = TileState.Wrong;
            }
        }

        for (int i = 0; i < currentGuess.Length; i++)
        {
            if (tileStates[i] != TileState.CorrectPlacement && tempReducedSolution.Remove(currentGuess[i]))
            {
                tileStates[i] = TileState.CorrectLetter;
            }
        }

        return tileStates;
    }
}
