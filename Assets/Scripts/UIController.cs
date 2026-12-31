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
    Color wrongColor, correctLetterColor, correctPlacementColor;
    void Awake()
    {
        Tiles = this.GetComponentsInChildren<TileLogic>().ToList();
    }
    void OnEnable()
    {
        gameLogic.OnStringChange += OnStringChange;
        gameLogic.OnRowCompletion += OnRowCompletion;
    }
    void OnDisable()
    {
        gameLogic.OnStringChange -= OnStringChange;
        gameLogic.OnRowCompletion -= OnRowCompletion;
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
}

public enum TileState
{
    Wrong,
    CorrectLetter,
    CorrectPlacement
}
