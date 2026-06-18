using UnityEngine;

public class MiscarePlayer : MonoBehaviour
{
    [Header("Setari Miscare")]
    public float viteza = 5f;

    [Header("Setari Camera")]
    public float sensibilitateMouse = 300f;
    public Transform cameraJucator;

    private float rotatieX = 0f;
    private float timpBlocareMouse = 0.15f;

    [HideInInspector] public bool pozitieBlockata = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rotatieX = 0f;
        if (cameraJucator != null) cameraJucator.localRotation = Quaternion.identity;
    }

    void Update()
    {
        float mouseX = 0f;
        float mouseY = 0f;

        if (timpBlocareMouse > 0f)
        {
            timpBlocareMouse -= Time.unscaledDeltaTime;
            Input.GetAxis("Mouse X");
            Input.GetAxis("Mouse Y");
        }
        else
        {
            mouseX = Input.GetAxis("Mouse X") * sensibilitateMouse * Time.unscaledDeltaTime;
            mouseY = Input.GetAxis("Mouse Y") * sensibilitateMouse * Time.unscaledDeltaTime;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            rotatieX -= mouseY;
            rotatieX = Mathf.Clamp(rotatieX, -90f, 90f);
            cameraJucator.localRotation = Quaternion.Euler(rotatieX, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }

        if (Time.timeScale == 0f || pozitieBlockata) return;

        float miscareX = Input.GetAxis("Horizontal");
        float miscareZ = Input.GetAxis("Vertical");
        transform.position += (transform.right * miscareX + transform.forward * miscareZ) * viteza * Time.deltaTime;
    }
}
