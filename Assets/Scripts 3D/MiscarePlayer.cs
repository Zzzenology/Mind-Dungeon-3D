using UnityEngine;

public class MiscarePlayer : MonoBehaviour
{
    [Header("Setări Mișcare")]
    public float viteza = 5f;

    [Header("Setări Cameră")]
    public float sensibilitateMouse = 300f;
    public Transform cameraJucator; 

    private float rotatieX = 0f;

    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // REZOLVARE BIFA 1: Citim rotația exactă a camerei așa cum ai așezat-o tu în Editor.
        // Astfel, jocul nu o mai forțează să privească fix înainte dacă tu ai înclinat-o spre monstru.
        if (cameraJucator != null)
        {
            Vector3 euler = cameraJucator.localEulerAngles;
            rotatieX = euler.x;

            // Unity stochează unghiurile de la 0 la 360. Corectăm valorile negative (ex: -10 devine 350)
            if (rotatieX > 180f) rotatieX -= 360f;
        }
    }

    void Update()
    {
        // MODIFICARE: Folosim unscaledDeltaTime pentru ca mouse-ul să meargă și când jocul e pus pe pauză/înghețat
        float mouseX = Input.GetAxis("Mouse X") * sensibilitateMouse * Time.unscaledDeltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilitateMouse * Time.unscaledDeltaTime;

        if (Time.frameCount < 10)
        {
            mouseX = 0f;
            mouseY = 0f;
        }

        // Camera se va roti ÎNTOTDEAUNA, chiar dacă ai pierdut sau ai câștigat
        rotatieX -= mouseY;
        rotatieX = Mathf.Clamp(rotatieX, -90f, 90f);
        cameraJucator.localRotation = Quaternion.Euler(rotatieX, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);

        // MODIFICARE: Abia de aici încolo blocăm mișcarea fizică (WASD) dacă jocul e înghețat
        if (Time.timeScale == 0f) return;

        float miscareX = Input.GetAxis("Horizontal");
        float miscareZ = Input.GetAxis("Vertical");

        Vector3 directie = transform.right * miscareX + transform.forward * miscareZ;

        transform.position += directie * viteza * Time.deltaTime;
    }
}