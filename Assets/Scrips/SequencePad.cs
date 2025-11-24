using UnityEngine;

public class SequencePad : MonoBehaviour
{
    [Header("Visual")]
    public Renderer targetRenderer;
    public Color baseColor = Color.gray;
    public Color highlightColor = Color.white;
    [Range(0f, 3f)] public float emissionIntensity = 1.5f; // qué tanto “brilla”

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip beep;

    [HideInInspector] public int padIndex;

    Material _mat;
    static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        if (!targetRenderer) targetRenderer = GetComponentInChildren<Renderer>();
        // .material crea una instancia (no modifica el material original)
        _mat = targetRenderer.material;

        // Asegura que el shader tenga emission activo
        _mat.EnableKeyword("_EMISSION");

        SetToBase();
    }

    public void Flash(float time)
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(time));
    }

    System.Collections.IEnumerator FlashRoutine(float t)
    {
        // Sube a highlight + emission
        SetBaseColor(highlightColor);
        SetEmission(highlightColor * Mathf.LinearToGammaSpace(emissionIntensity)); // URP usa gamma para emission

        if (audioSource && beep) audioSource.PlayOneShot(beep);

        yield return new WaitForSeconds(t);

        // Regresa a base
        SetToBase();
    }

    void SetToBase()
    {
        SetBaseColor(baseColor);
        SetEmission(Color.black); // emission off
    }

    void SetBaseColor(Color c)
    {
        if (_mat.HasProperty(BaseColorID)) _mat.SetColor(BaseColorID, c);
        else _mat.color = c; // fallback por si no es URP/Lit
    }

    void SetEmission(Color c)
    {
        if (_mat.HasProperty(EmissionColorID)) _mat.SetColor(EmissionColorID, c);
    }
}
