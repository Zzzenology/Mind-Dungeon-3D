using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InteractiuneCamera : MonoBehaviour
{
    [Header("Setari Interactiune")]
    public float distantaInteractiune = 100f;
    public float razaInteractiune = 0.15f;

    private Button butonCurent;
    private Camera cameraJoc;

    void Start()
    {
        cameraJoc = Camera.main;

        if (cameraJoc == null)
        {
            Debug.LogError("EROARE: Nu am gasit nicio camera cu tag-ul 'MainCamera' in scena!");
        }
    }

    void Update()
    {
        if (cameraJoc == null) return;

        Ray raza = new Ray(cameraJoc.transform.position, cameraJoc.transform.forward);
        RaycastHit hit;

        Debug.DrawRay(cameraJoc.transform.position, cameraJoc.transform.forward * distantaInteractiune, Color.red);

        if (Physics.SphereCast(raza, razaInteractiune, out hit, distantaInteractiune))
        {
            Debug.Log("Punctul de pe ecran tinteste: " + hit.collider.name);

            Button butonLovit = hit.collider.GetComponent<Button>();

            if (butonLovit != null && butonLovit.interactable)
            {
                if (butonCurent != butonLovit)
                {
                    ResetareButonAnterior();
                    butonCurent = butonLovit;
                    butonCurent.Select();
                    Debug.Log("-> [BUTON ACTIVAT VIZUAL]: " + butonCurent.name);
                }

                if (Input.GetMouseButtonDown(0))
                {
                    Debug.Log("-> [S-A APASAT CLICK] pe butonul: " + butonCurent.name);
                    butonCurent.onClick.Invoke();
                }
            }
            else
            {
                ResetareButonAnterior();
            }
        }
        else
        {
            ResetareButonAnterior();
        }
    }

    void ResetareButonAnterior()
    {
        if (butonCurent != null)
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
            butonCurent = null;
        }
    }
}
