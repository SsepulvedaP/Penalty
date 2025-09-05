using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    // --- VARIABLES NUEVAS ---
    // Arrastra aquí el Canvas que se muestra al final (ScoreFinal)
    public GameObject finalScoreCanvas;
    // Arrastra aquí el objeto de texto del Canvas final donde mostrarás el tiempo
    public TextMeshProUGUI finalTimeText;
    // -------------------------

    // Variable pública para arrastrar tu objeto de texto desde el editor de Unity
    public TextMeshProUGUI timerText;

    // Tiempo inicial en segundos
    private float initialTime = 60f;
    private float currentTime;
    private float timePlayed = 0f; // Variable para contar el tiempo jugado
    private bool timerIsRunning = false;


    // Start se llama antes del primer frame
    void Start()
    {
        // Asegúrate de que el canvas final esté desactivado al empezar
        if (finalScoreCanvas != null)
        {
            finalScoreCanvas.SetActive(false);
        }
        
        // Inicia el cronómetro
        StartTimer();
    }

    // Update se llama una vez por frame
    void Update()
    {
        // Solo actualiza el cronómetro si está corriendo
        if (timerIsRunning)
        {
            if (currentTime > 0)
            {
                // Resta el tiempo que ha pasado desde el último frame
                currentTime -= Time.deltaTime;
                // Incrementa el tiempo jugado
                timePlayed += Time.deltaTime;
                UpdateTimerDisplay();
            }
            else
            {
                // El tiempo ha llegado a cero, detenemos todo y mostramos la pantalla final
                currentTime = 0;
                timerIsRunning = false;
                UpdateTimerDisplay();
                ShowFinalScreen(); // Llamamos a la nueva función
            }
        }
    }

    /// <summary>
    /// Actualiza el texto del cronómetro en la pantalla de juego.
    /// </summary>
    void UpdateTimerDisplay()
    {
        float timeToDisplay = currentTime < 0 ? 0 : currentTime;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        float milliseconds = (timeToDisplay * 100) % 100;
        timerText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
    }
    
    /// <summary>
    /// Muestra la pantalla final con el tiempo total jugado.
    /// </summary>
    public void ShowFinalScreen()
    {
        timerIsRunning = false; // Nos aseguramos de que el timer se detenga

        // --- LOG DE DEPURACIÓN ---
        Debug.Log($"[FIN DEL JUEGO] Tiempo total jugado: {timePlayed:F2} segundos.");

        if (finalScoreCanvas != null)
        {
            // Activamos el canvas de la puntuación final
            finalScoreCanvas.SetActive(true);

            // Calculamos y mostramos el tiempo total que el jugador estuvo en la partida
            float minutes = Mathf.FloorToInt(timePlayed / 60);
            float seconds = Mathf.FloorToInt(timePlayed % 60);
            
            // Asignamos el tiempo formateado al texto de la pantalla final
            if (finalTimeText != null)
            {
                finalTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
        }
    }


    // Método público para añadir tiempo extra (lo llamarás desde otro script)
    public void AddBonusTime(float bonusTime)
    {
        currentTime += bonusTime;
        UpdateTimerDisplay();
        
        // --- LOG DE DEPURACIÓN ---
        // Usamos :F2 para mostrar solo dos decimales.
        Debug.Log($"[BONUS] +{bonusTime}s añadidos. Tiempo restante ahora: {currentTime:F2}s. Tiempo jugado no se ve afectado: {timePlayed:F2}s.");
    }

    // Método para iniciar o reiniciar el cronómetro
    public void StartTimer()
    {
        currentTime = initialTime;
        timePlayed = 0f; // Reiniciamos el tiempo jugado
        timerIsRunning = true;

        // --- LOG DE DEPURACIÓN ---
        Debug.Log("[INICIO] Timer iniciado. Tiempo jugado reseteado a 0.");

        // Ocultamos la pantalla final si se reinicia el juego
        if (finalScoreCanvas != null)
        {
            finalScoreCanvas.SetActive(false);
        }
    }
}
