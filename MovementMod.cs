using BepInEx;
using UnityEngine;

[BepInPlugin("com.tuusuario.gillamovement", "Gilla Movement Mod", "1.0.0")]
public class MovementMod : BaseUnityPlugin
{
    public static bool flyEnabled = false;
    public static bool speedEnabled = false;
    public static bool longArmsEnabled = false;

    public float flySpeed = 10f;
    public float speedMultiplier = 2.5f;
    public Vector3 longArmsScale = new Vector3(1.5f, 1.5f, 1.5f);

    private Transform playerRoot;
    private Rigidbody playerRb;
    private Transform headCam;
    private Transform leftHand;
    private Transform rightHand;

    void Update()
    {
        // Si aún no hemos encontrado al jugador, intenta buscarlo (ajusta los nombres a los reales)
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

    // Funciones para activar/desactivar desde un menú o tecla
    public void ToggleFly() => flyEnabled = !flyEnabled;
    public void ToggleSpeed() => speedEnabled = !speedEnabled;
    public void ToggleLongArms() => longArmsEnabled = !longArmsEnabled;
}
