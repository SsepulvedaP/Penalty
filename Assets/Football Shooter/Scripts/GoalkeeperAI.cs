using UnityEngine;
using System.Collections;

public class GoalkeeperAI : MonoBehaviour
{
    [Header("Configuración del Arquero")]
    public bool useTriggerSystem = true; // TRUE = usar triggers, FALSE = sistema aleatorio
    
    public Rigidbody ballRigidbody;

    public float reactionDistanceZ = -15f;
    public float rightPostX = 2.5f;
    public float leftPostX = -2.5f;
    // Altura mínima para considerar que el balón va alto.
    public float highShotThreshold = 2.0f;
    // Umbral para considerar que el tiro va al centro (en eje X).
    public float centerThreshold = 0.2f;

    private Animator animator;
    private bool hasMadeDecision = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Si no deseas lógica predictiva, simplemente elimina el método Update o déjalo vacío.
    void Update() { }

    /// <summary>
    /// Llamar a este método cuando el balón es pateado para reaccionar inmediatamente
    /// sin realizar cálculos predictivos complejos.
    /// </summary>
    /// <param name="shotVelocity">Velocidad del balón en el momento del disparo (espacio mundial).</param>
    public void ReactToShot(Vector3 shotVelocity)
    {
        // Si usamos el sistema de triggers, no hacer animaciones aleatorias
        if (useTriggerSystem)
        {
            Debug.Log($"[GoalkeeperAI] ReactToShot -> Sistema de triggers activado. Las animaciones se activan por zona.");
            return;
        }

        // Aseguramos que el arquero solo tome una decisión por disparo.
        if (hasMadeDecision) return;

        hasMadeDecision = true;

        // Lista de triggers posibles. Asegúrate de que existan en tu Animator.
        string[] triggers = { "DiveLeft", "DiveRight", "DiveTopLeft", "DiveTopRight", "CatchUp" };

        int randomIndex = Random.Range(0, triggers.Length);
        string chosenTrigger = triggers[randomIndex];

        animator.SetTrigger(chosenTrigger);

        Debug.Log($"[GoalkeeperAI] ReactToShot -> Trigger aleatorio lanzado: {chosenTrigger}. Velocidad recibida: {shotVelocity}");
    }
    
    /// <summary>
    /// Esta función es llamada por un Evento de Animación en el fotograma de contacto.
    /// 
    /// Verificamos que el balón esté cerca para aplicar la fuerza.
    /// Creamos una nueva velocidad para el balón para simular la parada.
    /// Rebotar hacia adelante.
    /// Impulso hacia arriba.
    /// Desvío lateral.
    /// </summary>
    public void PerformSave()
    {
        // Verificamos que el balón esté cerca para aplicar la fuerza.
        if (Vector3.Distance(transform.position, ballRigidbody.transform.position) < 5f)
        {
            // Creamos una nueva velocidad para el balón para simular la parada.
            Vector3 saveVelocity = ballRigidbody.linearVelocity;
            saveVelocity.z *= -1.2f; // Rebotar hacia adelante.
            saveVelocity.y = 5f;     // Impulso hacia arriba.
            saveVelocity.x += Random.Range(-3f, 3f); // Desvío lateral.

            ballRigidbody.linearVelocity = saveVelocity;
        }
    }

    /// <summary>
    /// Resetea el estado del arquero para el próximo disparo.
    /// </summary>
    public void resetGoalkeeper()
    {
        // Preparamos al arquero para que pueda tomar una nueva decisión.
        hasMadeDecision = false;
    }
}