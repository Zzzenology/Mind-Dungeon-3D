using UnityEngine;
using UnityEngine.UI;

public class EfecteCamera : MonoBehaviour
{
    [Header("Camera Punchback")]
    public float distantaCameraPunchback = 0.8f;

    [Header("Shake Settings")]
    public float intensitateShake = 0.7f;

    private Vector3 pozitieLocalaOriginala;
    private Image imagineRosu;
    private Image imagineVerde;
    private Canvas canvasEfect;

    private bool efectActiv = false;
    private bool eGresit = false;
    private float timpScurs = 0f;
    private float durataTotal = 2f;
    private float durataPunch = 0.25f;

    void Awake()
    {
        pozitieLocalaOriginala = transform.localPosition;
        CreeazaOverlayuri();
    }

    void CreeazaOverlayuri()
    {
        GameObject canvasGO = new GameObject("CanvasEfecte");
        canvasEfect = canvasGO.AddComponent<Canvas>();
        canvasEfect.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasEfect.sortingOrder = 999;

        imagineRosu = CreeazaImaginePeCanvas(canvasGO, "OverlayRosu", new Color(1f, 0f, 0f, 0f));
        imagineVerde = CreeazaImaginePeCanvas(canvasGO, "OverlayVerde", new Color(0f, 1f, 0f, 0f));

        canvasGO.SetActive(false);
    }

    Image CreeazaImaginePeCanvas(GameObject parinte, string nume, Color culoare)
    {
        GameObject go = new GameObject(nume);
        go.transform.SetParent(parinte.transform, false);
        Image img = go.AddComponent<Image>();
        img.color = culoare;
        img.raycastTarget = false;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        return img;
    }

    void LateUpdate()
    {
        if (!efectActiv) return;

        timpScurs += Time.unscaledDeltaTime;

        if (timpScurs >= durataTotal)
        {
            efectActiv = false;
            transform.localPosition = pozitieLocalaOriginala;
            imagineRosu.color = new Color(1f, 0f, 0f, 0f);
            imagineVerde.color = new Color(0f, 1f, 0f, 0f);
            canvasEfect.gameObject.SetActive(false);
            return;
        }

        canvasEfect.gameObject.SetActive(true);
        float alpha = Mathf.Lerp(0.5f, 0f, timpScurs / durataTotal);

        if (eGresit)
        {
            imagineRosu.color = new Color(1f, 0f, 0f, alpha);
            imagineVerde.color = new Color(0f, 1f, 0f, 0f);

            Vector3 restingWorld = transform.parent
                ? transform.parent.TransformPoint(pozitieLocalaOriginala)
                : pozitieLocalaOriginala;

            if (timpScurs < durataPunch)
            {

                float forta = Mathf.Sin((timpScurs / durataPunch) * Mathf.PI);
                transform.position = restingWorld
                    - transform.forward * (forta * distantaCameraPunchback)
                    + transform.right  * (Random.Range(-1f, 1f) * intensitateShake)
                    + transform.up     * (Random.Range(-1f, 1f) * intensitateShake);
            }
            else
            {

                transform.position = restingWorld
                    + transform.right * (Random.Range(-1f, 1f) * intensitateShake * 0.6f)
                    + transform.up    * (Random.Range(-1f, 1f) * intensitateShake * 0.6f);
            }
        }
        else
        {
            imagineVerde.color = new Color(0f, 1f, 0f, alpha);
            imagineRosu.color  = new Color(1f, 0f, 0f, 0f);
        }
    }

    public void JoacaEfectGresit(float durata = 2f)
    {
        transform.localPosition = pozitieLocalaOriginala;
        efectActiv = true; eGresit = true;
        timpScurs = 0f; durataTotal = durata;
        durataPunch = Mathf.Min(0.25f, durata);
    }

    public void JoacaEfectCorect(float durata = 1f)
    {
        transform.localPosition = pozitieLocalaOriginala;
        efectActiv = true; eGresit = false;
        timpScurs = 0f; durataTotal = durata;
    }
}
