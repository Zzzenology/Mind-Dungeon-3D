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

        GameObject goRosu = new GameObject("OverlayRosu");
        goRosu.transform.SetParent(canvasGO.transform, false);
        imagineRosu = goRosu.AddComponent<Image>();
        imagineRosu.color = new Color(1f, 0f, 0f, 0f);
        imagineRosu.raycastTarget = false;

        RectTransform rtRosu = goRosu.GetComponent<RectTransform>();
        rtRosu.anchorMin = Vector2.zero;
        rtRosu.anchorMax = Vector2.one;
        rtRosu.sizeDelta = Vector2.zero;

        GameObject goVerde = new GameObject("OverlayVerde");
        goVerde.transform.SetParent(canvasGO.transform, false);
        imagineVerde = goVerde.AddComponent<Image>();
        imagineVerde.color = new Color(0f, 1f, 0f, 0f);
        imagineVerde.raycastTarget = false;

        RectTransform rtVerde = goVerde.GetComponent<RectTransform>();
        rtVerde.anchorMin = Vector2.zero;
        rtVerde.anchorMax = Vector2.one;
        rtVerde.sizeDelta = Vector2.zero;

        canvasGO.SetActive(false);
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
                float progres = timpScurs / durataPunch;
                float forta = Mathf.Sin(progres * Mathf.PI);
                float punchBack = forta * distantaCameraPunchback;
                float shakeX = Random.Range(-1f, 1f) * intensitateShake;
                float shakeY = Random.Range(-1f, 1f) * intensitateShake;

                transform.position = restingWorld
                    - transform.forward * punchBack
                    + transform.right * shakeX
                    + transform.up * shakeY;
            }
            else
            {
                float shakeX = Random.Range(-1f, 1f) * intensitateShake * 0.6f;
                float shakeY = Random.Range(-1f, 1f) * intensitateShake * 0.6f;
                transform.position = restingWorld
                    + transform.right * shakeX
                    + transform.up * shakeY;
            }
        }
        else
        {
            imagineVerde.color = new Color(0f, 1f, 0f, alpha);
            imagineRosu.color = new Color(1f, 0f, 0f, 0f);
        }
    }

    public void JoacaEfectGresit(float durata = 2f)
    {
        transform.localPosition = pozitieLocalaOriginala;
        efectActiv = true;
        eGresit = true;
        timpScurs = 0f;
        durataTotal = durata;
        durataPunch = Mathf.Min(0.25f, durata);
        Debug.Log("[EfecteCamera] Red flash started, duration=" + durata);
    }

    public void JoacaEfectCorect(float durata = 1f)
    {
        transform.localPosition = pozitieLocalaOriginala;
        efectActiv = true;
        eGresit = false;
        timpScurs = 0f;
        durataTotal = durata;
        Debug.Log("[EfecteCamera] Green flash started, duration=" + durata);
    }
}
