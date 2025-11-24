using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using UnityEngine.SceneManagement;


public class SequenceManager : MonoBehaviour
{
    [Header("Setup")]
    public List<SequencePad> pads = new();          // Asigna Pad0..Pad3 en el Inspector
    public XRInteractionManager interactionManager; // Arrastra el XR Interaction Manager
    public TextMeshProUGUI statusText;              // Opcional (UI en mundo)

    [Header("Gameplay")]
    public float flashTime = 0.45f;
    public float betweenFlashes = 0.25f;
    public float startDelay = 1.0f;
    public int startLength = 1;
    public int maxLength = 10;

    [Header("UI")]
    public GameObject startPanel;   // panel con el botón
    public bool autoStart = false;  // si quieres que inicie solo


    [Header("Flow al terminar")]
    [SerializeField] string nextSceneName = "";   // déjalo vacío si prefieres cargar por índice
    [SerializeField] float nextSceneDelay = 1.5f; // pausa antes de cambiar de escena

    [Header("Final del juego")]
    public GameObject endPanel;          // panel de motivación
    public TextMeshProUGUI endText;      // texto motivacional
    public float endPanelDuration = 3f;  // segundos que se muestra antes de cambiar de escena

    [Header("Level Display")]
    public GameObject levelPanel;   // arrastra LevelCanvas aquí
    public TextMeshProUGUI levelText; // arrastra LevelText aquí
    public float levelDisplayDuration = 2f; // segundos que durará visible

    [Header("Error Panel")]
    public GameObject errorPanel;
    public TextMeshProUGUI errorText;
    public float errorPanelDuration = 2.5f;




    private readonly List<int> _sequence = new();
    private int _inputIndex = 0;
    private bool _inputEnabled = false;
    private bool _isShowingSequence = false;
    private int _level = 0;

    void Awake()
    {
        // Enlazar eventos de selección de cada pad
        for (int i = 0; i < pads.Count; i++)
        {
            var p = pads[i];
            p.padIndex = i;

            var interactable = p.GetComponent<XRBaseInteractable>();
            if (interactable != null)
            {
                interactable.selectEntered.RemoveAllListeners();
                interactable.selectEntered.AddListener(_ => OnPadPressed(p.padIndex));
            }
        }

        if (!interactionManager) interactionManager = FindObjectOfType<XRInteractionManager>();
    }

    void Start()
    {
        if (endPanel) endPanel.SetActive(false); // que NO tape nada al inicio

        if (autoStart) StartCoroutine(StartGame());
        else
        {
            _inputEnabled = false;
            _isShowingSequence = false;
            SetStatus("Pulsa INICIAR para comenzar");
            if (startPanel) startPanel.SetActive(true);
        }
    }



    public void StartFromUIButton()
    {
        if (startPanel) startPanel.SetActive(false);
        StopAllCoroutines();
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        _inputEnabled = false;
        _isShowingSequence = false;
        _sequence.Clear();
        _inputIndex = 0;

        SetStatus("Prepárate…");
        yield return new WaitForSeconds(startDelay);

        // Genera la secuencia inicial (al menos 1)
        for (int i = 0; i < Mathf.Max(1, startLength); i++)
            _sequence.Add(Random.Range(0, pads.Count));

        // ⚠️ Aquí mostramos primero el nivel 1
        _level = 1;
        yield return StartCoroutine(ShowLevelPanel(_level));

        // Y AHORA sí mostramos la secuencia al jugador
        yield return ShowSequenceAndEnableInput();
    }


    IEnumerator NextRound()
    {
        _level++;

        if (_level > maxLength)
        {
            SetStatus("¡Felicidades, completaste los 10 niveles!");
            yield break;
        }

        // Panel “Nivel X” ANTES de flashear la nueva secuencia
        yield return StartCoroutine(ShowLevelPanel(_level));

        // Extiende la secuencia para este nivel
        if (_sequence.Count < maxLength)
            _sequence.Add(Random.Range(0, pads.Count));

        _inputIndex = 0;

        // Pequeña pausa opcional
        yield return new WaitForSeconds(0.5f);

        // Ahora sí, mostrar secuencia y habilitar input
        yield return ShowSequenceAndEnableInput();
    }



    IEnumerator ShowLevelPanel(int levelNumber)
    {
        if (levelPanel && levelText)
        {
            levelText.text = $"Nivel {levelNumber}";
            levelPanel.SetActive(true);

            yield return new WaitForSeconds(levelDisplayDuration);

            levelPanel.SetActive(false);
        }
    }


    IEnumerator ShowSequenceAndEnableInput()
    {
        _isShowingSequence = true;
        _inputEnabled = false;

        for (int i = 0; i < _sequence.Count; i++)
        {
            pads[_sequence[i]].Flash(flashTime);
            yield return new WaitForSeconds(flashTime + betweenFlashes);
        }

        _isShowingSequence = false;
        _inputEnabled = true;
        SetStatus($"Repite la secuencia ({_sequence.Count})");
    }

    void OnPadPressed(int index)
    {
        if (_isShowingSequence || !_inputEnabled) return;
        if (_sequence.Count == 0) return;
        if (_inputIndex < 0 || _inputIndex >= _sequence.Count) return;

        pads[index].Flash(0.15f);

        if (index == _sequence[_inputIndex])
        {
            _inputIndex++;
            if (_inputIndex >= _sequence.Count)
            {
                _inputEnabled = false;

                if (_sequence.Count >= maxLength) // llegó al nivel 10
                {
                    SetStatus("¡Excelente! Has completado todos los niveles 🎉");
                    // Oculta el panel de inicio por si aún está activo
                    if (startPanel) startPanel.SetActive(false);
                    // Muestra el final y después cambia de escena
                    StartCoroutine(ShowEndPanelAndLoadNext());
                }
                else
                {
                    StartCoroutine(NextRound());
                }
            }



        }
        else
        {
            _inputEnabled = false;
            SetStatus("❌ Error. Intento fallido, reiniciando...");

            // Frases aleatorias para variar el mensaje de error 😄
            string[] mensajesError = {
        "¡Ups! Te equivocaste 😅",
        "Inténtalo otra vez 💪",
        "Casi lo logras 👀",
        "No te rindas 🔁",
        "¡Tú puedes hacerlo mejor! 🙌"
    };

            // Seleccionar uno al azar
            string mensaje = mensajesError[Random.Range(0, mensajesError.Length)];

            // Mostrar panel de error con el mensaje
            StartCoroutine(ShowErrorPanel(mensaje));

            // Esperar un poco antes de reiniciar
            StartCoroutine(RestartAfter(2.5f));
        }

    }

    IEnumerator RestartAfter(float t)
    {
        yield return new WaitForSeconds(t);
        StartCoroutine(StartGame());
    }

    void SetStatus(string msg)
    {
        if (statusText) statusText.text = msg;
        Debug.Log(msg);
    }

   

    IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(nextSceneDelay);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // si no asignaste nombre, carga la siguiente en Build Settings
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    IEnumerator ShowEndPanelAndLoadNext()
    {
        // Mostrar overlay final en VR
        if (endPanel)
        {
            endPanel.SetActive(true);           // ← se hace visible el EndCanvas
            if (endText) endText.text = "¡Felicidades! Completaste todos los niveles 🎉";
            yield return new WaitForSeconds(endPanelDuration); // p.ej. 3 s
        }

        // Luego cambiamos de escena
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    IEnumerator ShowErrorPanel(string message)
    {
        if (errorPanel && errorText)
        {
            errorText.text = message;
            errorPanel.SetActive(true);
            yield return new WaitForSeconds(errorPanelDuration);
            errorPanel.SetActive(false);
        }
    }


}
