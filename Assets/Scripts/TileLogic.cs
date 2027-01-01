using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TileLogic : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI tileText;
    [SerializeField]
    RawImage tileBackground;

    public void SetColor(Color backColor)
    {
        tileBackground.color = backColor;
    }
    public void ClearLetter()
    {
        tileText.text = "";
    }

    public void SetLetter(char letter)
    {
        tileText.text = letter.ToString();
    }
    public Color GetColor()
    {
        return tileBackground.color;
    }
}
