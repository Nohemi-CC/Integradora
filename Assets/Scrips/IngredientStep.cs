using UnityEngine;

[System.Serializable]
public class IngredientStep
{
    public string description;
    public GameObject targetObject;   // el objeto/ingrediente que debe poner
    public AudioClip voiceClip;       // opcional, audio para ese paso
    public float customHeight = 0.02f; // altura (en metros) para apilar bien

}

