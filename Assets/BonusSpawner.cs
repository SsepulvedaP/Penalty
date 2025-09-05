using UnityEngine;
using System.Collections.Generic; // Necesario para usar Listas

public class BonusSpawner : MonoBehaviour
{
    // Arrastra el prefab del objetivo "+5" aquí
    public GameObject bonusTarget;

    // Cada cuántos segundos aparecerá el objetivo
    public float spawnInterval = 7f;

    // Una lista de puntos donde puede aparecer el objetivo
    public List<Transform> spawnPoints;

    private float timer;

    void Start()
    {
        // Asegúrate de que el objetivo esté desactivado al empezar
        if (bonusTarget != null)
        {
            bonusTarget.SetActive(false);
        }
        timer = spawnInterval;
    }

    void Update()
    {
        // Resta el tiempo que pasa en cada frame
        timer -= Time.deltaTime;

        // Si el tiempo llega a cero
        if (timer <= 0)
        {
            // Y si el objetivo no está activo y tenemos puntos donde aparecer
            if (bonusTarget != null && !bonusTarget.activeSelf && spawnPoints.Count > 0)
            {
                SpawnTarget();
            }

            // Reinicia el contador
            timer = spawnInterval;
        }
    }

    void SpawnTarget()
    {
        // Elige un índice aleatorio de la lista de puntos
        int randomIndex = Random.Range(0, spawnPoints.Count);

        // Mueve el objetivo a la posición de ese punto
        bonusTarget.transform.position = spawnPoints[randomIndex].position;

        // Activa el objetivo para que sea visible
        bonusTarget.SetActive(true);
    }
}