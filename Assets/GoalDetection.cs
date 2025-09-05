using UnityEngine;
using System;

public class GoalDetection : MonoBehaviour
{

    public static event Action OnGoalScored;

    public GameObject goalEffectPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("¡GOOOOOOL! Activando efecto...");
            Debug.Log($"[GoalDetection] Posición del balón al cruzar la línea: {other.transform.position}");
            OnGoalScored?.Invoke();
            if (goalEffectPrefab != null)
            {
                GameObject effectInstance = Instantiate(goalEffectPrefab, other.transform.position, Quaternion.identity);
                effectInstance.AddComponent<DestroyAfterTime>();
            }
            else
            {
                Debug.LogError("¡No has asignado el prefab del efecto en el Inspector del objeto Gate!");
            }
        }
    }
}