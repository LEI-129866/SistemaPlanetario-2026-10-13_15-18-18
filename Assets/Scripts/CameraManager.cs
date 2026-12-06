using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

// Gere as duas câmeras da cena (vista orbital do sistema e câmera acoplada à nave),
// permitindo alternar entre ambas através da tecla C ou do botão da interface
public class CameraManager : MonoBehaviour
{
    [Header("Câmaras da Cena")]
    [SerializeField] private Camera systemCamera;       // câmera geral centrada no sistema planetário
    [SerializeField] private Camera shipCamera;         // câmera filha da nave espacial (ShipCam)
    [SerializeField] private bool startOnSpaceship = false;

    private bool followingSpaceship;

    // propriedade pública consultada pelo SpaceshipController e UIManager para saber qual câmera está ativa
    public bool IsFollowingSpaceship => followingSpaceship;

    void Start()
    {
        // define a câmara inicial da simulação consoante a opção configurada no Inspector
        SetFollowSpaceship(startOnSpaceship);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // verifica se o utilizador está a escrever num campo de texto (ex: seed) para não disparar o atalho
        bool isTypingInUI = EventSystem.current != null &&
                            EventSystem.current.currentSelectedGameObject != null &&
                            EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null;

        // tecla C alterna entre a câmera do sistema planetário e a câmera da nave
        if (!isTypingInUI && kb.cKey.wasPressedThisFrame)
        {
            ToggleTarget();
        }
    }

    // inverte a câmera ativa atual (chamado pela tecla C ou pelo botão na UI)
    public void ToggleTarget()
    {
        if (shipCamera == null || systemCamera == null) return;
        SetFollowSpaceship(!followingSpaceship);
    }

    // ativa a câmera pretendida e desativa a outra
    public void SetFollowSpaceship(bool follow)
    {
        if (follow && shipCamera == null) return;
        if (!follow && systemCamera == null) return;

        followingSpaceship = follow;

        if (systemCamera != null)
        {
            systemCamera.gameObject.SetActive(!followingSpaceship);
        }

        if (shipCamera != null)
        {
            shipCamera.gameObject.SetActive(followingSpaceship);
        }
    }

    // método auxiliar mantido para compatibilidade com chamadas externas
    public bool isFollowingSpaceShip() => followingSpaceship;
}