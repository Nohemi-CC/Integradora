using UnityEngine;
using TMPro;

public class CookingInstructions : MonoBehaviour
{
    [Header("Referencias UI")]
    public TextMeshProUGUI TitleText;   // arrastra tu TitleText
    public TextMeshProUGUI BodyText;    // arrastra tu InstructionText

    [Header("Colores (opcional)")]
    public Color normalColor = Color.white;
    public Color okColor = new Color(0.75f, 1f, 0.75f);
    public Color warnColor = new Color(1f, 0.8f, 0.6f);

    /// <summary>
    /// Método genérico que usa AssemblyManager para poner el texto motivacional.
    /// </summary>
    public void SetText(string text)
    {
        if (BodyText != null)
        {
            BodyText.color = normalColor;
            BodyText.text = text;
        }
    }

    // Métodos opcionales si quieres usarlos en otros sitios
    public void ShowInfo(string text)
    {
        if (BodyText != null)
        {
            BodyText.color = normalColor;
            BodyText.text = text;
        }
    }

    public void ShowSuccess(string text)
    {
        if (BodyText != null)
        {
            BodyText.color = okColor;
            BodyText.text = text;
        }
    }

    public void ShowWarning(string text)
    {
        if (BodyText != null)
        {
            BodyText.color = warnColor;
            BodyText.text = text;
        }
    }

    // También puedes cambiar el título si quieres
    public void SetTitle(string title)
    {
        if (TitleText != null)
            TitleText.text = title;
    }
}
