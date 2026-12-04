using System.Collections;
using UnityEngine;

public class CoronaFinal : MonoBehaviour
{
    public Transform camaraObjetivo;
    public Vector3 distanciaFrenteCamara = new Vector3(0f, -0.1f, 2.0f);
    public float duracionCrecimiento = 0.8f;
    public Vector3 tamanoFinal = new Vector3(2.5f, 2.5f, 2.5f);
    public float velocidadGiro = 45f;

    private void OnEnable()
    {
        if (camaraObjetivo == null && Camera.main != null)
        {
            camaraObjetivo = Camera.main.transform;
        }

        transform.localScale = Vector3.zero;
        StartCoroutine(AparecerGrande());
    }

    private IEnumerator AparecerGrande()
    {
        float tiempo = 0f;

        while (tiempo < duracionCrecimiento)
        {
            tiempo += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracionCrecimiento);
            float suavizado = 1f - Mathf.Pow(1f - progreso, 3f);

            if (camaraObjetivo != null)
            {
                transform.position = camaraObjetivo.TransformPoint(distanciaFrenteCamara);
                transform.rotation = camaraObjetivo.rotation * Quaternion.Euler(0f, tiempo * velocidadGiro, 0f);
            }

            transform.localScale = Vector3.LerpUnclamped(Vector3.zero, tamanoFinal, suavizado);
            yield return null;
        }

        while (true)
        {
            if (camaraObjetivo != null)
            {
                transform.position = camaraObjetivo.TransformPoint(distanciaFrenteCamara);
                transform.Rotate(Vector3.up * velocidadGiro * Time.deltaTime, Space.Self);
            }
            yield return null;
        }
    }
}