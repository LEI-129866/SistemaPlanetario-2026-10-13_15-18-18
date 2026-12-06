using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

// Alterna entre a câmara geral do sistema e a câmara da nave
public class CameraManager : MonoBehaviour
{
    [Header("Câmaras da Cena")]
    [SerializeField] private Camera systemCamera;
    [SerializeField] private Camera shipCamera;
    [SerializeField] private bool startOnSpaceship = false;

    private bool followingSpaceship;

    public bool IsFollowingSpaceship => followingSpaceship;

    void Start()
    {
        SetFollowSpaceship(startOnSpaceship);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        bool isTypingInUI = EventSystem.current != null &&
                            EventSystem.current.currentSelectedGameObject != null &&
                            EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null;

        if (!isTypingInUI && kb.cKey.wasPressedThisFrame)
        {
            ToggleTarget();
        }
    }

    public void ToggleTarget()
    {
        if (shipCamera == null || systemCamera == null) return;
        SetFollowSpaceship(!followingSpaceship);
    }

    public void SetFollowSpaceship(bool follow)
    {
        if (follow && shipCamera == null) return;
        if (!follow && systemCamera == null) return;

        followingSpaceship = follow;

        if (systemCamera != null)
        { systemCamera.gameObject.SetActive(!followingSpaceship); }

        if (shipCamera != null)
        { shipCamera.gameObject.SetActive(followingSpaceship); }
    }

    public bool isFollowingSpaceShip() => followingSpaceship;
}