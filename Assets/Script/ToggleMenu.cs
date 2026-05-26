using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PopupMenuToggle : MonoBehaviour
{
    [Header("UI & Camera")]
    public GameObject MainMenu;
    public Camera playerCamera; // Kamera XR atau Main Camera
    public CanvasGroup blackScreen; // UI fade screen
    public float fadeDuration = 1f;

    [Header("Player & Spawn Points")]
    public Transform player;
    public Transform spawnMainEntrance;
    public Transform spawnTingkat1;
    public Transform spawnTingkat2;
    public Transform spawnTingkat3;

    private InputAction toggleMenuAction;

    void Awake()
    {
        Debug.Log("Awake called");
        // Mendukung tombol Tab (keyboard) dan A (controller)
        toggleMenuAction = new InputAction(type: InputActionType.Button);
        toggleMenuAction.AddBinding("<Keyboard>/tab");
        toggleMenuAction.AddBinding("<XRController>{RightHand}/primaryButton"); // Tombol A
        toggleMenuAction.AddBinding("<XRController>{LeftHand}/primaryButton");  // Tombol X (opsional)
        toggleMenuAction.AddBinding("<OculusTouchController>{RightHand}/buttonSouth"); // Tombol A
    }

    void OnEnable()
    {
        toggleMenuAction.performed += ToggleMenu;
        toggleMenuAction.Enable();  
    }

    void OnDisable()
    {
        toggleMenuAction.performed -= ToggleMenu;
        toggleMenuAction.Disable();
    }

    void Start()
    {
        if (MainMenu != null && MainMenu.activeSelf)
        {
            PositionMenuInFrontOfPlayer();
        }

        if (blackScreen != null)
        {
            blackScreen.alpha = 0;
            blackScreen.gameObject.SetActive(false);
        }
    }

    void ToggleMenu(InputAction.CallbackContext context)
    {
        Debug.Log("ToggleMenu pressed"); // Tambahkan ini
        if (MainMenu == null || playerCamera == null) return;

        bool show = !MainMenu.activeSelf;
        MainMenu.SetActive(show);

        if (show)
        {
            PositionMenuInFrontOfPlayer();
        }
    }

    public void CloseMenu()
    {
        if (MainMenu != null)
        {
            MainMenu.SetActive(false);
        }
    }

   private void PositionMenuInFrontOfPlayer()
{
    float distance = 1.5f;
    Vector3 headPos = playerCamera.transform.position;
    Vector3 forward = playerCamera.transform.forward;
    forward.y = 0f;
    forward.Normalize();

    Vector3 targetPos = headPos + forward * distance;
    targetPos.y = headPos.y - 0.2f;

    MainMenu.transform.position = targetPos;

    Quaternion lookRotation = Quaternion.LookRotation(MainMenu.transform.position - headPos);
    MainMenu.transform.rotation = Quaternion.Euler(0, lookRotation.eulerAngles.y, 0);
}

    // Tombol Panel Teleport
    public void TeleportToMainEntrance() => FadeAndTeleport(spawnMainEntrance);
    public void TeleportToTingkat1() => FadeAndTeleport(spawnTingkat1);
    public void TeleportToTingkat2() => FadeAndTeleport(spawnTingkat2);
    public void TeleportToTingkat3() => FadeAndTeleport(spawnTingkat3);

    public void FadeAndTeleport(Transform target)
    {
        if (target != null && player != null)
        {
            StartCoroutine(FadeTeleportRoutine(target));
        }
    }

    private IEnumerator FadeTeleportRoutine(Transform target)
    {
        Debug.Log("Teleporting to: " + target.name + " at " + target.position);

        yield return StartCoroutine(FadeCanvas(0f, 1f)); // Fade to black

        player.position = target.position;
        player.rotation = target.rotation;

        yield return new WaitForSeconds(0.2f);

        yield return StartCoroutine(FadeCanvas(1f, 0f)); // Fade back

        CloseMenu();
    }


   private IEnumerator FadeCanvas(float from, float to)
    {
        Debug.Log("Fading from " + from + " to " + to);
        float elapsed = 0f;
        blackScreen.gameObject.SetActive(true);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            blackScreen.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }
        
        blackScreen.alpha = to;
        
        if (to == 0f)
        {
            blackScreen.gameObject.SetActive(false);
        }
    }

}
