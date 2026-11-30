using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// gere toda a interface gráfica (Canvas): sincroniza textos informativos e liga os botões,
// caixas de texto (seeds), toggle e slider de velocidade aos controladores da simulação
public class UIManager : MonoBehaviour
{
    [Header("Botões Principais")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button cameraToggleButton;

    [Header("Referências Principais")]
    [SerializeField] private LSystemTester lSystemTester;
    [SerializeField] private SceneBuilder sceneBuilder;
    [SerializeField] private RotateCamera rotateCamera;
    [SerializeField] private SpaceshipController spaceshipController;

    [Header("Textos Informativos")]
    [SerializeField] private TextMeshProUGUI stepText;
    [SerializeField] private TextMeshProUGUI wordText;
    [SerializeField] private TextMeshProUGUI playPauseButtonText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI cameraButtonText;
    [SerializeField] private TextMeshProUGUI shipTelemetryText; // mostra velocidade e força gravítica da nave

    [Header("Controlos da Fase 2 (Seeds, Fase Inicial e Velocidade)")]
    [SerializeField] private TMP_InputField lSystemSeedInput;
    [SerializeField] private TMP_InputField orbitPhaseSeedInput;
    [SerializeField] private Toggle randomInitialPhaseToggle;
    [SerializeField] private Slider speedSlider; // multiplicador temporal das órbitas e rotações

    [Header("Controlos Legados (Opcional)")]
    [SerializeField] private Slider orbitRadiusSlider;

    void Start()
    {
        // configura o slider de velocidade temporal e regista o listener para alterações em tempo real
        if (speedSlider != null)
        {
            speedSlider.minValue = 1f;
            speedSlider.maxValue = 50f;
            speedSlider.value = lSystemTester != null ? lSystemTester.TimeScaleMultiplier : 1f;
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
            OnSpeedChanged(speedSlider.value);
        }

        // configura as caixas de texto das sementes (aceitam apenas números inteiros)
        if (lSystemSeedInput != null && lSystemTester != null)
        {
            lSystemSeedInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            lSystemSeedInput.text = lSystemTester.LSystemSeed.ToString();
            lSystemSeedInput.onEndEdit.AddListener(OnLSystemSeedChanged);
        }

        if (orbitPhaseSeedInput != null && lSystemTester != null)
        {
            orbitPhaseSeedInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            orbitPhaseSeedInput.text = lSystemTester.OrbitPhaseSeed.ToString();
            orbitPhaseSeedInput.onEndEdit.AddListener(OnOrbitPhaseSeedChanged);
        }

        // configura o toggle que alterna entre fase orbital inicial a zero ou aleatória
        if (randomInitialPhaseToggle != null && lSystemTester != null)
        {
            randomInitialPhaseToggle.isOn = lSystemTester.UseRandomInitialPhase;
            randomInitialPhaseToggle.onValueChanged.AddListener(OnRandomPhaseToggleChanged);
        }

        // mantido para retrocompatibilidade caso o slider antigo ainda exista no Canvas
        if (orbitRadiusSlider != null)
        {
            orbitRadiusSlider.minValue = 4.0f;
            orbitRadiusSlider.maxValue = 8.0f;
            orbitRadiusSlider.value = 5.0f;
            orbitRadiusSlider.onValueChanged.AddListener(OnOrbitRadiusChanged);
        }

        UpdateUI();
    }

    void Update()
    {
        // atualiza continuamente os textos de estado (passo, palavra, modo de câmara e telemetria)
        UpdateUI();
    }

    // sincroniza os elementos visuais da UI com o estado atual do motor do L-System, câmara e nave
    private void UpdateUI()
    {
        if (lSystemTester == null || lSystemTester.Engine == null) return;

        // na Fase 2, a evolução termina quando nenhum símbolo da palavra atual tem produções aplicáveis
        bool isFinished = lSystemTester.Engine.IsFinished;

        // atualiza o contador de gerações e sinaliza visualmente o fim da evolução
        if (stepText != null)
        {
            stepText.text = isFinished
                ? $"Passo: {lSystemTester.Engine.CurrentStep} (Fim)"
                : $"Passo: {lSystemTester.Engine.CurrentStep}";
        }

        // desativa o botão de avançar assim que o L-System atinge o estado terminal
        if (nextButton != null)
        {
            nextButton.interactable = !isFinished;
        }

        // mostra a palavra atual do L-System formatada no ecrã
        if (wordText != null)
        {
            var word = lSystemTester.Engine.GetCurrentWord();
            wordText.text = $"Palavra: {lSystemTester.Engine.GetFormattedWord(word)}";
        }

        // alterna o rótulo do botão entre Play e Pause consoante o estado da reprodução automática
        if (playPauseButtonText != null)
        {
            playPauseButtonText.text = lSystemTester.IsPlaying ? "Pause" : "Play";
        }

        // indica qual é o alvo ativo da câmara (Sistema Planetário ou Nave Espacial)
        if (cameraButtonText != null && rotateCamera != null)
        {
            cameraButtonText.text = rotateCamera.IsFollowingSpaceship ? "Camara: Nave" : "Camara: Sistema";
        }

        // atualiza os dados físicos em tempo real da nave (módulo da velocidade e da força gravitacional)
        if (shipTelemetryText != null && spaceshipController != null)
        {
            float speed = spaceshipController.Velocity.magnitude;
            float gravForce = spaceshipController.LastGravityForce.magnitude;
            shipTelemetryText.text = $"Nave | Vel: {speed:F1} m/s | F_grav: {gravForce:E2} N";
        }
    }

    // --- métodos chamados pelos Botões do Canvas --- //

    public void OnClickNext()
    {
        lSystemTester.Pause();
        lSystemTester.AdvanceStep();
        ClearButtonSelection();
    }

    public void OnClickPrevious()
    {
        lSystemTester.Pause();
        lSystemTester.PreviousStep();
        ClearButtonSelection();
    }

    public void OnClickPlayPause()
    {
        lSystemTester.TogglePlayPause();
        ClearButtonSelection();
    }

    public void OnClickReset()
    {
        lSystemTester.ResetSystem();
        if (spaceshipController != null)
        {
            spaceshipController.ResetShip();
        }
        ClearButtonSelection();
    }

    public void OnClickToggleCamera()
    {
        if (rotateCamera != null)
        {
            rotateCamera.ToggleTarget();
        }
        ClearButtonSelection();
    }

    // remove o foco do botão clicado para evitar que a tecla Espaço/Enter volte a ativá-lo acidentalmente
    private void ClearButtonSelection()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    // --- Callbacks dos Controlos da Fase 2 --- //

    // aplica a nova semente ao L-System e reinicia a derivação desde o axioma
    private void OnLSystemSeedChanged(string text)
    {
        if (lSystemTester != null && int.TryParse(text, out int newSeed))
        {
            lSystemTester.SetLSystemSeed(newSeed);
        }
    }

    // aplica a nova semente às fases iniciais das órbitas e reconstrói a cena
    private void OnOrbitPhaseSeedChanged(string text)
    {
        if (lSystemTester != null && int.TryParse(text, out int newSeed))
        {
            lSystemTester.SetOrbitPhaseSeed(newSeed);
        }
    }

    // alterna entre fase inicial aleatória e fase inicial a zero
    private void OnRandomPhaseToggleChanged(bool isRandom)
    {
        if (lSystemTester != null)
        {
            lSystemTester.SetUseRandomInitialPhase(isRandom);
        }
    }

    // atualiza o fator de velocidade das órbitas/rotações e o texto indicador na UI
    private void OnSpeedChanged(float value)
    {
        if (lSystemTester != null)
        {
            lSystemTester.SetTimeScaleMultiplier(value);
        }

        if (speedText != null)
        {
            speedText.text = $"Velocidade: x{value:F0}";
        }
    }

    // Callback para compatibilidade com a UI da Fase 1
    private void OnOrbitRadiusChanged(float value)
    {
        if (sceneBuilder != null)
        {
            sceneBuilder.SetOrbitRadiusStep(value);
        }
    }
}