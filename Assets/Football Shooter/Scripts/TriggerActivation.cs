using UnityEngine;

public class TriggerActivation : MonoBehaviour
{
    [Header("Configuración del Trigger")]
    [Tooltip("Lado del trigger: Left, Right o Center")]
    public string triggerSide = "Left";
    
    [Header("Referencias")]
    public GoalkeeperAI goalkeeper;
    
    // Variable estática para evitar múltiples activaciones en el mismo disparo
    private static bool hasTriggeredThisShot = false;
    
    [Header("Animaciones por Lado")]
    [Tooltip("Nombre del trigger de animación para el lado izquierdo")]
    public string leftSideAnimation = "DiveLeft";
    
    [Tooltip("Nombre del trigger de animación para el lado derecho")]
    public string rightSideAnimation = "DiveRight";
    
    [Tooltip("Nombre del trigger de animación para el centro")]
    public string centerAnimation = "CatchUp";

    private void Start()
    {
        // Auto-encontrar el arquero si no está asignado
        if (goalkeeper == null)
        {
            goalkeeper = FindObjectOfType<GoalkeeperAI>();
            if (goalkeeper == null)
            {
                Debug.LogWarning($"[TriggerActivation] No se encontró el GoalkeeperAI. Asigna manualmente en el Inspector del trigger {gameObject.name}.");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Debug detallado para ver qué objetos entran al trigger
        Debug.Log($"[TriggerActivation] DETECCIÓN: Objeto '{other.name}' entró al trigger '{gameObject.name}' (Lado: {triggerSide})");
        Debug.Log($"[TriggerActivation] Tag del objeto: '{other.tag}', Posición: {other.transform.position}");
        
        // Verificar que sea el balón el que entra al trigger
        if (other.CompareTag("Ball"))
        {
            Debug.Log($"[TriggerActivation] ✅ BALÓN CONFIRMADO en trigger {triggerSide}");
            
            // Si ya se activó una animación en este disparo, ignorar
            if (hasTriggeredThisShot)
            {
                Debug.Log($"[TriggerActivation] ❌ IGNORANDO trigger {triggerSide} - Ya se ejecutó una animación en este disparo");
                return;
            }
            
            Debug.Log($"[TriggerActivation] 🎯 ACTIVANDO animación para trigger {triggerSide} - Objeto: {gameObject.name}");
            
            if (goalkeeper != null)
            {
                // Marcar que ya se activó una animación
                hasTriggeredThisShot = true;
                
                // Activar la animación correspondiente según el lado
                ActivateGoalkeeperAnimation();
            }
            else
            {
                Debug.LogError($"[TriggerActivation] ❌ ERROR: No hay referencia al GoalkeeperAI en el trigger {gameObject.name}");
            }
        }
        else
        {
            Debug.Log($"[TriggerActivation] ⚠️ Objeto ignorado - No es el balón (Tag esperado: 'Ball', encontrado: '{other.tag}')");
        }
    }

    private void ActivateGoalkeeperAnimation()
    {
        Animator animator = goalkeeper.GetComponent<Animator>();
        
        if (animator != null)
        {
            string animationToTrigger = "";
            
            // Determinar qué animación activar según el lado del trigger
            // LÓGICA CORREGIDA: El arquero salta al lado OPUESTO del trigger
            // Trigger Left (balón va izquierda) = Arquero salta Right
            // Trigger Right (balón va derecha) = Arquero salta Left
            // Trigger Center (balón va centro) = Arquero ejecuta CatchUp
            switch (triggerSide.ToLower())
            {
                case "right":
                    animationToTrigger = rightSideAnimation; // Arquero va a SU derecha
                    Debug.Log($"[TriggerActivation] Balón va IZQUIERDA → Arquero salta DERECHA ({rightSideAnimation})");
                    break;
                case "left":
                    animationToTrigger = leftSideAnimation; // Arquero va a SU izquierda
                    Debug.Log($"[TriggerActivation] Balón va DERECHA → Arquero salta IZQUIERDA ({leftSideAnimation})");
                    break;
                case "center":
                    animationToTrigger = centerAnimation; // Arquero ejecuta animación de atrapada central
                    Debug.Log($"[TriggerActivation] Balón va CENTRO → Arquero ejecuta CATCHUP ({centerAnimation})");
                    break;
                default:
                    Debug.LogWarning($"[TriggerActivation] Lado no reconocido: {triggerSide}. Usa 'Left', 'Right' o 'Center'.");
                    return;
            }
            
            // DEBUGGING DETALLADO DEL ANIMATOR
            Debug.Log($"[TriggerActivation] ===== DEBUGGING ANIMATOR =====");
            Debug.Log($"[TriggerActivation] Animator Controller: {animator.runtimeAnimatorController?.name}");
            Debug.Log($"[TriggerActivation] Trigger a activar: '{animationToTrigger}'");
            
            // Verificar si el trigger existe en el animator
            bool triggerExists = false;
            foreach (var param in animator.parameters)
            {
                if (param.name == animationToTrigger)
                {
                    Debug.Log($"[TriggerActivation] ✅ Trigger '{animationToTrigger}' ENCONTRADO en el Animator");
                    triggerExists = true;
                    break;
                }
            }
            
            if (!triggerExists)
            {
                Debug.LogError($"[TriggerActivation] ❌ ERROR: Trigger '{animationToTrigger}' NO EXISTE en el Animator");
                Debug.LogError($"[TriggerActivation] Verifica la configuración en el Inspector del TriggerActivation");
                return; // No ejecutar SetTrigger si no existe
            }
            
            // Listar todos los parámetros disponibles
            Debug.Log("[TriggerActivation] Parámetros disponibles en el Animator:");
            foreach (var param in animator.parameters)
            {
                Debug.Log($"[TriggerActivation] - {param.name} (Tipo: {param.type})");
            }
            
            // Activar el trigger de animación
            animator.SetTrigger(animationToTrigger);
            Debug.Log($"[TriggerActivation] 🎯 SetTrigger('{animationToTrigger}') EJECUTADO para el lado {triggerSide}");
            
            // Verificar el estado actual del animator
            Debug.Log($"[TriggerActivation] Estado actual del Animator: {animator.GetCurrentAnimatorStateInfo(0).fullPathHash}");
        }
        else
        {
            Debug.LogError("[TriggerActivation] No se encontró el componente Animator en el GoalkeeperAI");
        }
    }
    
    /// <summary>
    /// Método estático para resetear el estado de triggers al iniciar un nuevo disparo
    /// </summary>
    public static void ResetTriggerState()
    {
        hasTriggeredThisShot = false;
        Debug.Log("[TriggerActivation] Estado de triggers reseteado para nuevo disparo");
    }
}
