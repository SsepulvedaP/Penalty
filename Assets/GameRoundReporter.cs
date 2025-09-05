using UnityEngine;

/// <summary>
/// Reporta las rondas del juego a la API de Lukystar usando LukystarAPIManager.
/// Este script debe estar en un GameObject en la escena.
/// </summary>
public class GameRoundReporter : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private bool enableReporting = true;
    [SerializeField] private bool enableDebugLogs = true;
    
    // Referencias
    private GameManager gameManager;
    private bool gameStarted = false;
    
    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        
        if (gameManager == null)
        {
            Debug.LogError("[GameRoundReporter] No se encontró GameManager en la escena!");
        }
        
        if (enableDebugLogs)
        {
            Debug.Log("[GameRoundReporter] Inicializado");
        }
    }
    
    /// <summary>
    /// Llamado cuando inicia una nueva partida
    /// </summary>
    public void OnGameStart()
    {
        gameStarted = true;
        
        if (enableDebugLogs)
        {
            Debug.Log("[GameRoundReporter] Nueva partida iniciada");
        }
    }
    
    /// <summary>
    /// Llamado cuando termina una partida
    /// </summary>
    public void OnGameOver()
    {
        if (!gameStarted || !enableReporting)
        {
            if (enableDebugLogs)
            {
                Debug.Log("[GameRoundReporter] Reporte deshabilitado o juego no iniciado");
            }
            return;
        }
        
        if (gameManager == null)
        {
            Debug.LogError("[GameRoundReporter] GameManager no disponible para reportar");
            return;
        }
        
        // Obtener datos de la partida
        int timeSeconds = gameManager.GetTimePlayedSeconds();
        int goals = gameManager.GetScore();
        
        if (enableDebugLogs)
        {
            Debug.Log($"[GameRoundReporter] Reportando ronda - Tiempo: {timeSeconds}s, Goles: {goals}");
        }
        
        // Verificar que LukystarAPIManager existe
        if (LukystarAPIManager.Instance == null)
        {
            Debug.LogError("[GameRoundReporter] ⚠️ LukystarAPIManager no encontrado! Asegúrate de que esté en la escena.");
            return;
        }
        
        // Reportar a la API
        LukystarAPIManager.Instance.SaveGameRound(timeSeconds, goals, OnSaveComplete);
        
        gameStarted = false;
    }
    
    /// <summary>
    /// Callback cuando se completa el guardado
    /// </summary>
    private void OnSaveComplete(bool success)
    {
        if (enableDebugLogs)
        {
            if (success)
            {
                Debug.Log("[GameRoundReporter] ✅ Ronda guardada exitosamente en la API");
            }
            else
            {
                Debug.LogWarning("[GameRoundReporter] ⚠️ No se pudo guardar la ronda en la API (continuando en modo offline)");
            }
        }
    }
    
    /// <summary>
    /// Método para testing manual
    /// </summary>
    [ContextMenu("Test Report Round")]
    private void TestReportRound()
    {
        if (gameManager != null)
        {
            OnGameOver();
        }
        else
        {
            Debug.LogError("GameManager no encontrado para testing");
        }
    }
}