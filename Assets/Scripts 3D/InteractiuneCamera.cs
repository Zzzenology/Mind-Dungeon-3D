using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InteractiuneCamera : MonoBehaviour
{
    [Header("Setări Interacțiune")]
    public float distantaInteractiune = 100f;

    private Button butonCurent;
    private Camera cameraJoc;

    void Start()
    {
        // Găsim automat camera principală, indiferent pe ce obiect e pus acest script
        cameraJoc = Camera.main;

        if (cameraJoc == null)
        {
            Debug.LogError("EROARE: Nu am găsit nicio cameră cu tag-ul 'MainCamera' în scenă!");
        }
    }

    void Update()
    {
        if (cameraJoc == null) return;

        // SOLUȚIA: Raza pleacă acum STRICT din poziția camerei și în direcția ei reală de vizualizare
        Ray raza = new Ray(cameraJoc.transform.position, cameraJoc.transform.forward);
        RaycastHit hit;

        // Desenăm raza în Scene View. Acum o vei vedea cum pleacă din cameră direct spre butoane!
        Debug.DrawRay(cameraJoc.transform.position, cameraJoc.transform.forward * distantaInteractiune, Color.red);

        if (Physics.Raycast(raza, out hit, distantaInteractiune))
        {
            // Afișează în consolă exact ce nimerești cu punctul din centru
            Debug.Log("Punctul de pe ecran țintește: " + hit.collider.name);

            Button butonLovit = hit.collider.GetComponent<Button>();

            if (butonLovit != null && butonLovit.interactable)
            {
                if (butonCurent != butonLovit)
                {
                    ResetareButonAnterior();
                    butonCurent = butonLovit;
                    butonCurent.Select(); // Aprinde butonul (efect de hover)
                    Debug.Log("-> [BUTON ACTIVAT VIZUAL]: " + butonCurent.name);
                }

                // Verificăm apăsarea click-ului stânga
                if (Input.GetMouseButtonDown(0))
                {
                    Debug.Log("-> [S-A APĂSAT CLICK] pe butonul: " + butonCurent.name);
                    butonCurent.onClick.Invoke(); // Execută funcția din Unity (ex: Schimbă panelul)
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