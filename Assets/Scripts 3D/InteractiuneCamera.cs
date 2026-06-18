using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InteractiuneCamera : MonoBehaviour
{
    [Header("Setari Interactiune")]
    public float distantaInteractiune = 100f;
    public float razaInteractiune = 0.15f;

    [Tooltip("Layer-urile ignorate de SphereCast (ex: Monstru, Player)")]
    public LayerMask layerMaskIgnorat = 0;

    private LayerMask layerMaskInteractiune;
    private Button butonCurent;
    private Camera cameraJoc;

    void Start()
    {
        cameraJoc = Camera.main;

        layerMaskInteractiune = ~layerMaskIgnorat;
    }

    void Update()
    {
        if (cameraJoc == null) return;

        Ray raza = new Ray(cameraJoc.transform.position, cameraJoc.transform.forward);
        RaycastHit hit;

        if (Physics.SphereCast(raza, razaInteractiune, out hit, distantaInteractiune, layerMaskInteractiune))
        {
            Button butonLovit = hit.collider.GetComponent<Button>();

            if (butonLovit != null && butonLovit.interactable)
            {
                if (butonCurent != butonLovit)
                {
                    ResetareButonAnterior();
                    butonCurent = butonLovit;
                    butonCurent.Select();
                }

                if (Input.GetMouseButtonDown(0)) butonCurent.onClick.Invoke();
            }
            else ResetareButonAnterior();
        }
        else ResetareButonAnterior();
    }

    void ResetareButonAnterior()
    {
        if (butonCurent != null)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            butonCurent = null;
        }
    }
}
