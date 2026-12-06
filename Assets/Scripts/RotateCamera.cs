using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

// Controla a câmara orbital da vista geral do sistema planetário
public class RotateCamera : MonoBehaviour
{
    [Header("Alvo da Câmara")]
    [SerializeField] private Transform systemTarget; // centro do sistema planetário

    [Header("Velocidades e Limites")]
    [SerializeField] private float rotSpeed = 120f;
    [SerializeField] private float mouseSensitivity = 0.25f;
    [SerializeField] private float zoomSpeed = 25f;
    [SerializeField] private float minDist = 3f;
    [SerializeField] private float maxDist = 500f;

    private float yaw;          // ângulo horizontal (rotação em torno do eixo Y)
    private float pitch = 30f;  // ângulo vertical (inclinação em torno do eixo X)
    private float dist = 30f;   // distância atual da câmara ao alvo

    void Start()
    {
        if (!systemTarget) return;

        // Inicializa distância e ângulos com base na posição inicial da câmara
        dist = Mathf.Clamp(Vector3.Distance(transform.position, systemTarget.position), minDist, maxDist);
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    // Atualiza depois de os planetas concluírem o movimento no frame
    void LateUpdate()
    {
        if (!systemTarget) return;

        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        bool isTypingInUI = EventSystem.current != null &&
                            EventSystem.current.currentSelectedGameObject != null &&
                            EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null;

        // Controlo com Rato (botão direito para rodar, roda do rato para zoom)
        /*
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
        */

        // Controlo com Teclado
        if (kb != null && !isTypingInUI)
        {
            if (kb.aKey.isPressed) yaw += rotSpeed * Time.deltaTime;
            if (kb.dKey.isPressed) yaw -= rotSpeed * Time.deltaTime;
            if (kb.wKey.isPressed) pitch += rotSpeed * Time.deltaTime;
            if (kb.sKey.isPressed) pitch -= rotSpeed * Time.deltaTime;

            if (kb.qKey.isPressed) dist += zoomSpeed * Time.deltaTime;
            if (kb.eKey.isPressed) dist -= zoomSpeed * Time.deltaTime;
        }

        // Limita inclinação vertical e distância de zoom
        pitch = Mathf.Clamp(pitch, -80f, 85f);
        dist = Mathf.Clamp(dist, minDist, maxDist);

        // Calcula orientação e recua 'dist' unidades a partir do ponto focado
        Vector3 focusPoint = systemTarget.position;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = focusPoint - (transform.rotation * Vector3.forward * dist);
    }
}