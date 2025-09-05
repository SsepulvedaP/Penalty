using UnityEngine;
using UnityEngine.UI;

public class BonusTimeTarget : MonoBehaviour
{
    [Header("Configuración del Bonus")]
    public float bonusTime = 5f;
    public float visibilityDuration = 4f; // Duración que el bonus estará visible
    
    // Cambiamos la referencia a GameManager
    private GameManager gameManager;
    private bool isVisible = true;

    void Start()
    {
        // Al empezar, busca automáticamente el GameManager en la escena.
        gameManager = FindObjectOfType<GameManager>();
        
        // Iniciar el temporizador para que desaparezca después de 4 segundos
        Invoke("HideBonus", visibilityDuration);
    }

    private void OnEnable()
    {
        // Cuando el objeto se reactiva (por el spawner), restauramos su estado
        isVisible = true;
        // Reactivar collider por si fue deshabilitado externamente
        var col = GetComponent<Collider>();
        if (col != null) col.enabled = true;

        // Reiniciar el temporizador de visibilidad
        CancelInvoke("HideBonus");
        Invoke("HideBonus", visibilityDuration);

        // Asegurar que los renderers/imagenes estén visibles
        SetVisualsEnabled(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Solo procesar si el bonus está visible
        if (!isVisible) return;
        
        if (other.CompareTag("Ball"))
        {
            Rigidbody ballRigidbody = other.GetComponent<Rigidbody>();
            if (ballRigidbody == null) return;

            Vector3 ballVelocity = ballRigidbody.linearVelocity;
            Vector3 targetForward = -transform.forward;

            float dotProduct = Vector3.Dot(ballVelocity.normalized, targetForward);

            if (dotProduct < 0)
            {
                // Nos aseguramos de que encontró el GameManager antes de llamarlo
                if (gameManager != null)
                {
                    // Llamamos al método correcto en el GameManager
                    gameManager.AddBonusTime(bonusTime);
                    Debug.Log($"¡Bonus de +{bonusTime} segundos obtenido!");
                }
                else
                {
                    Debug.LogError("No se encontró el GameManager en la escena.");
                }
                
                // Cancelar el temporizador ya que el bonus fue recogido
                CancelInvoke("HideBonus");
                gameObject.SetActive(false);
            }
        }
    }
    
    /// <summary>
    /// Oculta el bonus automáticamente después del tiempo establecido
    /// </summary>
    private void HideBonus()
    {
        isVisible = false;
        Debug.Log("El bonus +5 ha desaparecido por tiempo agotado.");
        gameObject.SetActive(false);
    }

    private void SetVisualsEnabled(bool enabled)
    {
        // SpriteRenderer (mundo 2D/3D)
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in spriteRenderers) sr.enabled = enabled;

        // MeshRenderer (modelos 3D)
        var meshRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (var mr in meshRenderers) mr.enabled = enabled;

        // UI Image (si el bonus es parte de un Canvas)
        var images = GetComponentsInChildren<Image>(true);
        foreach (var img in images) img.enabled = enabled;
    }
}