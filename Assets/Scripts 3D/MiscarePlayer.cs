using UnityEngine;

public class MiscarePlayer : MonoBehaviour
{
    [Header("Setări Mișcare")]
    public float viteza = 5f;

    [Header("Setări Cameră")]
    public float sensibilitateMouse = 300f;
    public Transform cameraJucator; // Aici vom trage Main Camera

    private float rotatieX = 0f;

    void Start()
    {
        // La începutul jocului, blocăm și ascundem cursorul
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Dacă jocul este înghețat (ex: când apare UI-ul 2D), nu ne mai mișcăm
        if (Time.timeScale == 0f) return;

        // --- 1. PRIVIREA DIN MOUSE ---
        float mouseX = Input.GetAxis("Mouse X") * sensibilitateMouse * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilitateMouse * Time.deltaTime;

        // Rotim camera sus-jos (axa X)
        rotatieX -= mouseY;
        rotatieX = Mathf.Clamp(rotatieX, -90f, 90f); // Limităm ca să nu te dai peste cap
        cameraJucator.localRotation = Quaternion.Euler(rotatieX, 0f, 0f);

        // Rotim corpul jucătorului stânga-dreapta (axa Y)
        transform.Rotate(Vector3.up * mouseX);


        // --- 2. MIȘCAREA DIN TASTE (WASD) ---
        float miscareX = Input.GetAxis("Horizontal"); // A, D
        float miscareZ = Input.GetAxis("Vertical");   // W, S

        // TRUCUL MAGIC: Folosim transform.right și transform.forward
        // Asta înseamnă "dreapta mea" și "fața mea", nu dreapta și fața lumii 3D
        Vector3 directie = transform.right * miscareX + transform.forward * miscareZ;

        // Aplicăm mișcarea poziției jucătorului
        transform.position += directie * viteza * Time.deltaTime;
    }
}