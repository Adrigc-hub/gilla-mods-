using BepInEx;
using UnityEngine;
using UnityEngine.XR;

[BepInPlugin("com.tuusuario.gillamovement", "Gilla Movement Mod", "1.1.0")]
public class MovementMod : BaseUnityPlugin
{
    public static bool flyEnabled = false;
    public static bool speedEnabled = false;
    public static bool longArmsEnabled = false;

    public float flySpeed = 10f;
    public float speedMultiplier = 2.5f;
    public Vector3 longArmsScale = new Vector3(1.5f, 1.5f, 1.5f);

    private bool menuOpen = false;
    private bool prevLeftStickClick = false;
    private Rect panelRect = new Rect(25, 25, 260, 190);

    private Transform playerRoot;
    private Rigidbody playerRb;
    private Transform headCam;
    private Transform leftHand;
    private Transform rightHand;

    void Update()
    {
        HandleMenuToggle();

        if (playerRoot == null)
        {
            var cam = Camera.main;
            if (cam != null)
            {
                headCam = cam.transform;
                playerRoot = cam.transform.root;
                playerRb = playerRoot.GetComponent<Rigidbody>();
            }
            return;
        }

        // 1. Fly (Volar hacia donde miras)
        if (flyEnabled && playerRb != null && headCam != null)
        {
            playerRb.useGravity = false;
            playerRb.velocity = headCam.forward * flySpeed;
        }
        else if (playerRb != null)
        {
            playerRb.useGravity = true;
        }

        // 2. Speed Boost (Multiplica la velocidad horizontal)
        if (speedEnabled && playerRb != null)
        {
            Vector3 vel = playerRb.velocity;
            vel.x *= speedMultiplier;
            vel.z *= speedMultiplier;
            playerRb.velocity = Vector3.ClampMagnitude(vel, 20f);
        }

        // 3. Long Arms (Cambia la escala de las manos si están asignadas)
        Vector3 targetScale = longArmsEnabled ? longArmsScale : Vector3.one;
        if (leftHand != null) leftHand.localScale = targetScale;
        if (rightHand != null) rightHand.localScale = targetScale;
    }

    private void HandleMenuToggle()
    {
        bool pressed = IsLeftJoystickClicked();
        if (pressed && !prevLeftStickClick)
        {
            menuOpen = !menuOpen;
        }
        prevLeftStickClick = pressed;

        // Respaldo para pruebas en teclado/editor
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            menuOpen = !menuOpen;
        }
    }

    private bool IsLeftJoystickClicked()
    {
        var leftHandDevice = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (leftHandDevice.isValid &&
            leftHandDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool clicked))
        {
            return clicked;
        }
        return false;
    }

    void OnGUI()
    {
        if (!menuOpen) return;
        panelRect = GUI.Window(9042, panelRect, DrawModWindow, "Panel de Mods");
    }

    private void DrawModWindow(int windowId)
    {
        GUILayout.Space(6);
        flyEnabled = GUILayout.Toggle(flyEnabled, " Fly");
        speedEnabled = GUILayout.Toggle(speedEnabled, " Speed Boost");
        longArmsEnabled = GUILayout.Toggle(longArmsEnabled, " Long Arms");

        GUILayout.Space(10);
        if (GUILayout.Button("Apagar todo"))
        {
            flyEnabled = false;
            speedEnabled = false;
            longArmsEnabled = false;
        }

        GUI.DragWindow(new Rect(0, 0, 10000, 24));
    }

    public void ToggleFly() => flyEnabled = !flyEnabled;
    public void ToggleSpeed() => speedEnabled = !speedEnabled;
    public void ToggleLongArms() => longArmsEnabled = !longArmsEnabled;
}
