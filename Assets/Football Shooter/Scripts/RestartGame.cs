using UnityEngine;

public class RestartGame : MonoBehaviour
{
    [Header("Referencias de Canvas")]
    public GameObject gameCanvas;           // Canvas del juego principal
    public GameObject finalScoreCanvas;    // Canvas de puntuación final
    
    [Header("Referencias del Timer")]
    public GameObject timerText;            // Texto del timer que debe activarse
    
    [Header("Índice del Canvas del Juego")]
    public int gameCanvasIndex = 0;        // Índice del canvas del juego para SwitchCanvas
    
    /// <summary>
    /// Método público para reiniciar completamente el juego.
    /// Asocia este método al evento OnClick del botón.
    /// </summary>
    public void RestartCompleteGame()
    {
        Debug.Log("[RestartGame] *** INICIANDO REINICIO COMPLETO DEL JUEGO ***");
        Debug.Log($"[RestartGame] Script ejecutándose en: {gameObject.name}");
        
        // 1. Reiniciar el GameManager
        RestartGameManager();
        
        // 2. Reiniciar el sistema de tiro
        RestartShootSystem();
        
        // 3. Reiniciar el arquero
        RestartGoalkeeper();
        
        // 4. Cambiar al canvas del juego
        SwitchToGameCanvas();
        
        Debug.Log("[RestartGame] *** ¡REINICIO COMPLETO DEL JUEGO TERMINADO! ***");
    }
    
    /// <summary>
    /// Método de prueba para verificar que el script funciona.
    /// Llama este método desde el botón para probar.
    /// </summary>
    public void TestMethod()
    {
        Debug.Log("*** [RestartGame] MÉTODO DE PRUEBA EJECUTADO CORRECTAMENTE ***");
        Debug.Log($"[RestartGame] El script está funcionando en: {gameObject.name}");
        Debug.Log($"[RestartGame] Game Canvas asignado: {(gameCanvas != null ? gameCanvas.name : "NULL")}");
        Debug.Log($"[RestartGame] Final Score Canvas asignado: {(finalScoreCanvas != null ? finalScoreCanvas.name : "NULL")}");
        Debug.Log($"[RestartGame] Game Canvas Index: {gameCanvasIndex}");
    }
    
    /// <summary>
    /// Reinicia el GameManager (puntaje, tiempo, estado)
    /// </summary>
    private void RestartGameManager()
    {
        Debug.Log("[RestartGame] Buscando GameManager...");
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            Debug.Log($"[RestartGame] GameManager encontrado en: {gameManager.gameObject.name}");
            // Usar el nuevo método público de reinicio
            gameManager.RestartGame();
            Debug.Log("[RestartGame] GameManager reiniciado usando el método público");
        }
        else
        {
            Debug.LogError("[RestartGame] *** ERROR: No se encontró GameManager en la escena ***");
        }
        
        // También reiniciar el Timer si existe por separado
        Debug.Log("[RestartGame] Buscando Timer...");
        Timer timer = FindObjectOfType<Timer>();
        if (timer != null)
        {
            Debug.Log($"[RestartGame] Timer encontrado en: {timer.gameObject.name}");
            timer.StartTimer();
        }
        else
        {
            Debug.LogWarning("[RestartGame] No se encontró Timer por separado en la escena");
        }
        
        // Reiniciar el StartGame para activar el timer correctamente
        Debug.Log("[RestartGame] Reiniciando StartGame...");
        RestartStartGame();
    }
    

    
    /// <summary>
    /// Reinicia el sistema de tiro y la posición del balón
    /// </summary>
    private void RestartShootSystem()
    {
        Debug.Log("[RestartGame] Buscando script Shoot...");
        Shoot shootScript = FindObjectOfType<Shoot>();
        if (shootScript != null)
        {
            Debug.Log($"[RestartGame] Script Shoot encontrado en: {shootScript.gameObject.name}");
            // Llamar al método reset del script Shoot para reiniciar el balón
            shootScript.reset();
            shootScript.enableTouch(); // Asegurar que el touch esté habilitado
            Debug.Log("[RestartGame] Sistema de tiro reiniciado correctamente");
        }
        else
        {
            Debug.LogError("[RestartGame] *** ERROR: No se encontró el script Shoot en la escena ***");
        }
    }
    
    /// <summary>
    /// Reinicia el arquero a su estado inicial
    /// </summary>
    private void RestartGoalkeeper()
    {
        Debug.Log("[RestartGame] Buscando GoalkeeperAI...");
        GoalkeeperAI goalkeeper = FindObjectOfType<GoalkeeperAI>();
        if (goalkeeper != null)
        {
            Debug.Log($"[RestartGame] GoalkeeperAI encontrado en: {goalkeeper.gameObject.name}");
            goalkeeper.resetGoalkeeper();
            Debug.Log("[RestartGame] Arquero reiniciado correctamente");
        }
        else
        {
            Debug.LogWarning("[RestartGame] No se encontró GoalkeeperAI en la escena");
        }
    }
    
    /// <summary>
    /// Cambia al canvas del juego y oculta el canvas final
    /// </summary>
    private void SwitchToGameCanvas()
    {
        Debug.Log("[RestartGame] Cambiando canvas...");
        
        // Ocultar canvas final directamente
        if (finalScoreCanvas != null)
        {
            Debug.Log($"[RestartGame] Ocultando canvas final: {finalScoreCanvas.name}");
            finalScoreCanvas.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[RestartGame] Final Score Canvas no está asignado");
        }
        
        // Mostrar canvas del juego directamente
        if (gameCanvas != null)
        {
            Debug.Log($"[RestartGame] Mostrando canvas del juego: {gameCanvas.name}");
            gameCanvas.SetActive(true);
        }
        else
        {
            Debug.LogWarning("[RestartGame] Game Canvas no está asignado");
        }
        
        // Alternativamente, si prefieres usar SwitchCanvas
        Debug.Log("[RestartGame] Buscando SwitchCanvas...");
        SwitchCanvas switchCanvas = FindObjectOfType<SwitchCanvas>();
        if (switchCanvas != null)
        {
            Debug.Log($"[RestartGame] SwitchCanvas encontrado en: {switchCanvas.gameObject.name}");
            Debug.Log($"[RestartGame] Cambiando a canvas index: {gameCanvasIndex}");
            switchCanvas.ShowCanvas(gameCanvasIndex);
        }
        else
        {
            Debug.LogWarning("[RestartGame] No se encontró SwitchCanvas en la escena");
        }
        
        Debug.Log("[RestartGame] Cambio de canvas completado");
    }
    
    /// <summary>
    /// Reinicia el sistema StartGame para que el timer se active correctamente
    /// </summary>
    private void RestartStartGame()
    {
        StartGame startGame = FindObjectOfType<StartGame>();
        if (startGame != null)
        {
            Debug.Log($"[RestartGame] StartGame encontrado en: {startGame.gameObject.name}");
            
            // Reiniciar el StartGame desactivando y reactivando
            GameObject startGameObject = startGame.gameObject;
            startGameObject.SetActive(false);
            
            // Esperar un frame y reactivar
            StartCoroutine(ReactivateStartGame(startGameObject));
        }
        else
        {
            Debug.LogWarning("[RestartGame] No se encontró StartGame en la escena");
        }
        
        // Alternativamente, buscar y activar directamente el timer text
        ActivateTimerTextDirectly();
    }
    
    /// <summary>
    /// Activa directamente el timer text como respaldo
    /// </summary>
    private void ActivateTimerTextDirectly()
    {
        // Primero intentar con la referencia directa
        if (timerText != null)
        {
            Debug.Log($"[RestartGame] Activando timer text via referencia directa: {timerText.name}");
            timerText.SetActive(true);
            return;
        }
        
        Debug.Log("[RestartGame] Referencia directa de timerText no asignada, buscando automáticamente...");
        
        // Buscar objetos que puedan ser el timer text
        GameObject[] timerCandidates = GameObject.FindGameObjectsWithTag("Untagged");
        
        foreach (GameObject candidate in timerCandidates)
        {
            if (candidate.name.ToLower().Contains("timer") && 
                (candidate.GetComponent<UnityEngine.UI.Text>() != null || 
                candidate.GetComponent<TMPro.TextMeshProUGUI>() != null))
            {
                Debug.Log($"[RestartGame] Activando timer text encontrado automáticamente: {candidate.name}");
                candidate.SetActive(true);
                break;
            }
        }
    }
    
    /// <summary>
    /// Corrutina para reactivar el StartGame después de un frame
    /// </summary>
    private System.Collections.IEnumerator ReactivateStartGame(GameObject startGameObject)
    {
        yield return null; // Esperar un frame
        startGameObject.SetActive(true);
        Debug.Log("[RestartGame] StartGame reactivado - el timer debería funcionar ahora");
    }
}
