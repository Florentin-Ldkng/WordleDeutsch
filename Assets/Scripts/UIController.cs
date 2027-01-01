using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class UIController : MonoBehaviour
{
    List<TileLogic> Tiles;
    [SerializeField]
    WordleGameLogic gameLogic;
    [SerializeField]
    Color wrongColor, correctLetterColor, correctPlacementColor, invalidGuessColor, standardColor;
    [SerializeField]
    [Range(0.05f,1f)]
    float invalidFlashRecoveryTime;
    [SerializeField]
    TextMeshProUGUI upperHeadline,lowerHeadline;
    Coroutine flashColorCoroutine;
    void Awake()
    {
        Tiles = this.GetComponentsInChildren<TileLogic>().ToList();
    }
    void OnEnable()
    {
        gameLogic.OnStringChange += OnStringChange;
        gameLogic.OnRowCompletion += OnRowCompletion;
        gameLogic.OnInvalidGuess += OnInvalidGuess;
        gameLogic.OnGameReset += OnGameReset;
        gameLogic.OnGameLoss += OnGameLoss;
        gameLogic.OnGameWin += OnGameWin;
    }
    void OnDisable()
    {
        gameLogic.OnStringChange -= OnStringChange;
        gameLogic.OnRowCompletion -= OnRowCompletion;
        gameLogic.OnInvalidGuess -= OnInvalidGuess;
        gameLogic.OnGameReset -= OnGameReset;
        gameLogic.OnGameLoss -= OnGameLoss;
        gameLogic.OnGameWin -= OnGameWin;
    }

    private void OnStringChange(string currString)
    {
        int rowIndex = gameLogic.CurrRow * 5;
        for (int i = 0; i < 5; i++)
        {
            if (currString.Length > i)
            {
                Tiles[rowIndex + i].SetLetter(currString[i]);
            }
            else
            {
                Tiles[rowIndex + i].ClearLetter();
            }
        }
    }
    private void OnRowCompletion(TileState[] tileStates)
    {
        if (flashColorCoroutine != null)
        {
            StopCoroutine(flashColorCoroutine);
        }

        for (int i = 0; i < tileStates.Length; i++)
        {
            var tileBGColor = tileStates[i] switch
            {
                TileState.Wrong => wrongColor,
                TileState.CorrectLetter => correctLetterColor,
                TileState.CorrectPlacement => correctPlacementColor,
                _ => throw new System.ArgumentOutOfRangeException()
            };

            Tiles[(gameLogic.CurrRow * 5) + i].SetColor(tileBGColor);
        }
    }
    private void OnInvalidGuess()
    {
        if (flashColorCoroutine != null)
        {
            StopCoroutine(flashColorCoroutine);
        }

        flashColorCoroutine = StartCoroutine(FlashRowRed());
    }

    private IEnumerator FlashRowRed()
    {
        int rowIndex = gameLogic.CurrRow * 5;

        float ellapsedTime = 0;
        for (int i = 0; i < 5; i++)
        {
            Tiles[rowIndex + i].SetColor(invalidGuessColor);
        }


        while (ellapsedTime / invalidFlashRecoveryTime <= 1)
        {
            for (int i = 0; i < 5; i++)
            {
                Tiles[rowIndex + i].SetColor(Color.Lerp(invalidGuessColor,standardColor,ellapsedTime / invalidFlashRecoveryTime));
            }
            ellapsedTime += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < 5; i++)
        {
            Tiles[rowIndex + i].SetColor(standardColor);
        }
    }

    private void OnGameReset()
    {
        upperHeadline.text = "Wortraten";
        lowerHeadline.text = "Wort tippen, Enter zum Prüfen";
        foreach (var tile in Tiles)
        {
            tile.SetColor(standardColor);
            tile.ClearLetter();
        } 
    }

    private void OnGameWin()
    {
        upperHeadline.text = "Gewonnen";
        lowerHeadline.text = "Enter zum Neustarten";
    }
    private void OnGameLoss(string solution)
    {
        upperHeadline.text = $"Lösung: {solution.ToUpperInvariant()}";
        lowerHeadline.text = "Verloren, Enter zum Neustarten";
    }
}

public enum TileState
{
    Wrong,
    CorrectLetter,
    CorrectPlacement
}
