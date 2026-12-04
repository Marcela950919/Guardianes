using UnityEngine;

public class PieceHighlight : MonoBehaviour
{
    [Header("Flotar y girar")]
    public float floatAmplitude = 0.15f;
    public float floatFrequency = 2.5f;
    public float rotateSpeed = 60f;

    [Header("Brillo por emisión (opcional)")]
    public bool pulseEmission = true;
    public Color emissionColor = new Color(1f, 0.8f, 0.2f); // Dorado cálido
    public float minIntensity = 0.5f;
    public float maxIntensity = 2.0f;
    public float pulseSpeed = 3f;

    private Vector3 startPos;
    private Material matInstance;
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private void Start()
    {
        startPos = transform.position;

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            matInstance = rend.material; // Instancia propia para no alterar otros objetos
            if (pulseEmission && matInstance.HasProperty(EmissionColorId))
            {
                matInstance.EnableKeyword("_EMISSION");
            }
        }
    }

    private void Update()
    {
        // Flotar arriba y abajo suavemente
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);

        // Girar sobre su eje vertical
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);

        // Pulsar brillo si el material soporta emisión
        if (pulseEmission && matInstance != null && matInstance.HasProperty(EmissionColorId))
        {
            float lerp = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            float intensity = Mathf.Lerp(minIntensity, maxIntensity, lerp);
            matInstance.SetColor(EmissionColorId, emissionColor * intensity);
        }
    }
}