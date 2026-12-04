using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

// controla a câmara orbital da cena, permitindo alternar entre o sistema planetário e a nave espacial
public class RotateCamera : MonoBehaviour
{
    [Header("Alvos da Câmara")]
    [SerializeField] private Transform systemTarget;    // centro do sistema planetário
    [SerializeField] private Transform spaceshipTarget; // nave espacial (Spaceship)
    [SerializeField] private bool followSpaceship = false;

    [Header("Velocidades e Limites")]
    [SerializeField] private float rotSpeed = 120f;
    [SerializeField] private float mouseSensitivity = 0.25f;
    [SerializeField] private float zoomSpeed = 25f;
    [SerializeField] private float minDist = 3f;
    [SerializeField] private float maxDist = 500f;

    private float yaw;          // ângulo horizontal (rotação em torno do eixo Y)
    private float pitch = 30f;  // ângulo vertical (inclinação em torno do eixo X)
    private float dist = 30f;   // distância atual da câmara ao alvo focado

    public bool IsFollowingSpaceship => followSpaceship;

    void Start()
    {
        Transform activeTarget = GetActiveTarget();
        if (!activeTarget) return;

        // inicializa a distância e os ângulos da câmara com base na sua posição inicial na cena
        dist = Mathf.Clamp(Vector3.Distance(transform.position, activeTarget.position), minDist, maxDist);
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    // usa LateUpdate para atualizar a câmara depois de os planetas e a nave concluírem o seu movimento no frame
    void LateUpdate()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        // verifica se o utilizador está a escrever num campo de texto da UI para não disparar atalhos acidentalmente
        bool isTypingInUI = EventSystem.current != null &&
                            EventSystem.current.currentSelectedGameObject != null &&
                            EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null;

        // tecla C alterna entre a vista do Sistema Planetário e a vista da Nave Espacial
        if (kb != null && !isTypingInUI && kb.cKey.wasPressedThisFrame)
        {
            ToggleTarget();
        }

        Transform activeTarget = GetActiveTarget();
        if (!activeTarget) return;

        // controlo com Rato (ativo em ambos os modos: botão direito para rodar, roda do rato para zoom)
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yaw += delta.x * mouseSensitivity;
                pitch -= delta.y * mouseSensitivity;
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                dist -= scroll * 0.05f * zoomSpeed;
            }
        }

        // controlo com Teclado (apenas no modo Sistema, evitando conflitos com os controlos de voo W/A/S/D/Q/E da nave)
        if (kb != null && !followSpaceship && !isTypingInUI)
        {
            if (kb.aKey.isPressed) yaw += rotSpeed * Time.deltaTime;
            if (kb.dKey.isPressed) yaw -= rotSpeed * Time.deltaTime;
            if (kb.wKey.isPressed) pitch += rotSpeed * Time.deltaTime;
            if (kb.sKey.isPressed) pitch -= rotSpeed * Time.deltaTime;

            if (kb.qKey.isPressed) dist += zoomSpeed * Time.deltaTime;
            if (kb.eKey.isPressed) dist -= zoomSpeed * Time.deltaTime;
        }

        // limita a inclinação vertical (evita inversão nos polos) e os limites mínimo/máximo de zoom
        pitch = Mathf.Clamp(pitch, -80f, 85f);
        dist = Mathf.Clamp(dist, minDist, maxDist);

        // calcula a orientação e recua 'dist' unidades a partir do ponto focado
        Vector3 focusPoint = activeTarget.position;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = focusPoint - (transform.rotation * Vector3.forward * dist);
    }

    // alterna o alvo ativo entre o centro do sistema e a nave espacial (chamado pela tecla C ou botão da UI)
    public void ToggleTarget()
    {
        if (spaceshipTarget == null) return;
        followSpaceship = !followSpaceship;
    }

    // define diretamente se a câmara deve seguir a nave (true) ou o sistema (false)
    public void SetFollowSpaceship(bool follow)
    {
        followSpaceship = follow && spaceshipTarget != null;
    }

    public bool isFollowingSpaceShip() { return followSpaceship; }

    // devolve o Transform do alvo atualmente selecionado pela câmara
    private Transform GetActiveTarget()
    {
        if (followSpaceship && spaceshipTarget != null)
            return spaceshipTarget;

        return systemTarget;
    }
}