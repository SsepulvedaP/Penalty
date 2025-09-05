using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// MonoBehaviour Manager para ejecutar las corrutinas de LukystarAPI.
/// Debe agregarse a un GameObject en la escena para funcionar.
/// </summary>
public class LukystarAPIManager : MonoBehaviour
{
    [Header("Configuración de API")]
    [SerializeField] private bool autoConfigureFromURL = true;
    [SerializeField] private string fallbackToken = "";
    [SerializeField] private string fallbackSessionId = "";
    [SerializeField] private int fallbackRoundId = 1;
    [SerializeField] private string fallbackBaseUrl = "https://uat.influstar.com/api/v1"; // opcional: UAT por defecto
    [SerializeField] private string fallbackSaveRoundEndpoint = "https://uat.influstar.com/api/v1/tournaments/save-round"; // opcional: endpoint completo
    
    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;
    
    // Singleton para fácil acceso
    public static LukystarAPIManager Instance { get; private set; }
    
    // Estado de inicialización
    private bool isInitialized = false;
    private string externalToken;
    private string externalSessionId;
    private int? externalRoundId;
    
    private void Awake()
    {
        // Implementar singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        InitializeAPI();
    }
    
    private void Start()
    {
        // Configurar eventos de la API
        LukystarAPI.OnTournamentFinished += OnTournamentFinished;
        LukystarAPI.OnOfflineMode += OnOfflineMode;
        
        if (enableDebugLogs)
        {
            Debug.Log("[LukystarAPI] Manager iniciado correctamente");
        }

        // Propagar flag de debug al core
        LukystarAPI.SetDebugLogsEnabled(enableDebugLogs);
    }
    
    private void OnDestroy()
    {
        // Limpiar eventos
        LukystarAPI.OnTournamentFinished -= OnTournamentFinished;
        LukystarAPI.OnOfflineMode -= OnOfflineMode;
    }
    
    /// <summary>
    /// Inicializar la API con parámetros de la URL o valores por defecto
    /// </summary>
    private void InitializeAPI()
    {
        try
        {
            string token = "";
            string sessionId = "";
            int? roundId = null;
            
            if (autoConfigureFromURL)
            {
                // Extraer parámetros de la URL
                var urlParams = GetURLParameters();
                
                // Token: aceptar varios alias (token_user, access_token, auth_token, token)
                if (urlParams.ContainsKey("token_user")) token = urlParams["token_user"];
                else if (urlParams.ContainsKey("access_token")) token = urlParams["access_token"];
                else if (urlParams.ContainsKey("auth_token")) token = urlParams["auth_token"];
                else if (urlParams.ContainsKey("token")) token = urlParams["token"];
                else token = fallbackToken;

                // SessionId: aceptar session_id o sessionId
                if (urlParams.ContainsKey("session_id")) sessionId = urlParams["session_id"];
                else if (urlParams.ContainsKey("sessionId")) sessionId = urlParams["sessionId"];
                else sessionId = fallbackSessionId;

                // RoundId: aceptar round_id o roundId
                if (urlParams.ContainsKey("round_id") && int.TryParse(urlParams["round_id"], out int parsedRound))
                {
                    roundId = parsedRound;
                }
                else if (urlParams.ContainsKey("roundId") && int.TryParse(urlParams["roundId"], out int parsedRoundAlt))
                {
                    roundId = parsedRoundAlt;
                }

                // Base URL opcional para entornos locales/uat (base_url)
                if (urlParams.ContainsKey("base_url"))
                {
                    var baseUrl = urlParams["base_url"];
                    if (!string.IsNullOrEmpty(baseUrl))
                    {
                        LukystarAPI.SetBaseUrl(baseUrl);
                        if (enableDebugLogs)
                        {
                            Debug.Log($"[LukystarAPI] BaseUrl override desde URL: {LukystarAPI.GetBaseUrl()}");
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(fallbackBaseUrl))
                {
                    LukystarAPI.SetBaseUrl(fallbackBaseUrl);
                    if (enableDebugLogs)
                    {
                        Debug.Log($"[LukystarAPI] BaseUrl aplicado por fallback: {LukystarAPI.GetBaseUrl()}");
                    }
                }

                // Endpoint completo opcional: endpoint_url
                if (urlParams.ContainsKey("endpoint_url"))
                {
                    var endpoint = urlParams["endpoint_url"];
                    if (!string.IsNullOrEmpty(endpoint))
                    {
                        LukystarAPI.SetSaveRoundEndpointOverride(endpoint);
                        if (enableDebugLogs)
                        {
                            Debug.Log($"[LukystarAPI] Endpoint override desde URL: {LukystarAPI.GetSaveRoundEndpoint()}");
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(fallbackSaveRoundEndpoint))
                {
                    LukystarAPI.SetSaveRoundEndpointOverride(fallbackSaveRoundEndpoint);
                    if (enableDebugLogs)
                    {
                        Debug.Log($"[LukystarAPI] Endpoint override aplicado por fallback: {LukystarAPI.GetSaveRoundEndpoint()}");
                    }
                }
            }
            else
            {
                // Usar valores por defecto
                token = fallbackToken;
                sessionId = fallbackSessionId;
                roundId = fallbackRoundId;
                if (!string.IsNullOrEmpty(fallbackBaseUrl))
                {
                    LukystarAPI.SetBaseUrl(fallbackBaseUrl);
                }
                if (!string.IsNullOrEmpty(fallbackSaveRoundEndpoint))
                {
                    LukystarAPI.SetSaveRoundEndpointOverride(fallbackSaveRoundEndpoint);
                }
            }
            
            // Si llegaron credenciales externamente antes de que esto corra, priorizarlas
            if (!string.IsNullOrEmpty(externalToken)) token = externalToken;
            if (!string.IsNullOrEmpty(externalSessionId)) sessionId = externalSessionId;
            if (externalRoundId.HasValue) roundId = externalRoundId.Value;

            // Configurar la API
            LukystarAPI.Configure(token, sessionId, roundId);
            isInitialized = true;
            
            if (enableDebugLogs)
            {
                Debug.Log($"[LukystarAPI] Configurado - Token: {(!string.IsNullOrEmpty(token) ? "✅" : "❌")}, SessionId: {sessionId}, Round: {LukystarAPI.GetCurrentRoundId()}, BaseUrl: {LukystarAPI.GetBaseUrl()}");
            }

            // Auto test opcional: agrega ?debug_save=1 o ?auto_test=1 para forzar un guardado de prueba
            if (autoConfigureFromURL)
            {
                var testParams = GetURLParameters();
                if (testParams.ContainsKey("debug_save") || testParams.ContainsKey("auto_test"))
                {
                    if (enableDebugLogs)
                    {
                        Debug.Log("[LukystarAPI] Auto test activado por URL. Enviando SaveRound de prueba en 2s...");
                    }
                    StartCoroutine(AutoTestSaveRoutine());
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[LukystarAPI] Error en inicialización: {ex.Message}");
        }
    }

    // Permitir que un host externo (por ejemplo JavaScript en WebGL) inyecte credenciales dinámicas
    [Serializable]
    private class ExternalAuth
    {
        public string token;
        public string session_id;
        public int round_id;
        public string base_url;
    }

    // Llamable desde JS en WebGL: SendMessage('LukystarAPIManager','ReceiveExternalAuth', json)
    public void ReceiveExternalAuth(string json)
    {
        try
        {
            var data = JsonUtility.FromJson<ExternalAuth>(json);
            ApplyExternalAuth(data.token, data.session_id, data.round_id > 0 ? (int?)data.round_id : null, data.base_url);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[LukystarAPI] Error parseando auth externa: {ex.Message}");
        }
    }

    public void ApplyExternalAuth(string token, string sessionId, int? roundId = null, string baseUrl = null)
    {
        externalToken = token;
        externalSessionId = sessionId;
        externalRoundId = roundId;

        if (!string.IsNullOrEmpty(baseUrl))
        {
            LukystarAPI.SetBaseUrl(baseUrl);
        }

        if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(sessionId))
        {
            LukystarAPI.Configure(token, sessionId, roundId);
            isInitialized = true;
            if (enableDebugLogs)
            {
                Debug.Log($"[LukystarAPI] Credenciales externas aplicadas. SessionId: {sessionId}, Round: {LukystarAPI.GetCurrentRoundId()}");
            }
        }
    }
    
    /// <summary>
    /// Extraer parámetros de la URL actual
    /// </summary>
    private System.Collections.Generic.Dictionary<string, string> GetURLParameters()
    {
        var parameters = new System.Collections.Generic.Dictionary<string, string>();
        
        try
        {
            string url = Application.absoluteURL;
            if (enableDebugLogs)
            {
                Debug.Log($"[LukystarAPI] absoluteURL: '{url}'");
            }
            if (string.IsNullOrEmpty(url)) return parameters;
            
            if (url.Contains("?"))
            {
                string query = url.Split('?')[1];
                string[] pairs = query.Split('&');
                
                foreach (string pair in pairs)
                {
                    if (pair.Contains("="))
                    {
                        string[] keyValue = pair.Split('=');
                        if (keyValue.Length == 2)
                        {
                            string key = UnityEngine.Networking.UnityWebRequest.UnEscapeURL(keyValue[0]);
                            string value = UnityEngine.Networking.UnityWebRequest.UnEscapeURL(keyValue[1]);
                            parameters[key] = value;
                        }
                    }
                }
                if (enableDebugLogs)
                {
                    foreach (var kv in parameters)
                    {
                        var val = kv.Key.ToLower().Contains("token") ? "(enmascarado)" : kv.Value;
                        Debug.Log($"[LukystarAPI] URL param -> {kv.Key} = {val}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[LukystarAPI] Error extrayendo parámetros URL: {ex.Message}");
        }
        
        return parameters;
    }
    
    /// <summary>
    /// Guardar una ronda del juego (método público para llamar desde otros scripts)
    /// </summary>
    /// <param name="timeSeconds">Tiempo jugado en segundos</param>
    /// <param name="goals">Número de goles marcados</param>
    /// <param name="onComplete">Callback cuando termine (opcional)</param>
    public void SaveGameRound(int timeSeconds, int goals, Action<bool> onComplete = null)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[LukystarAPI] API no inicializada. No se puede guardar la ronda.");
            onComplete?.Invoke(false);
            return;
        }
        
        var gameData = new LukystarAPI.GameData
        {
            time = timeSeconds,
            points = goals
        };
        
        if (enableDebugLogs)
        {
            Debug.Log($"[LukystarAPI] Guardando ronda - Round: {LukystarAPI.GetNextRoundId()}, Tiempo: {timeSeconds}s, Goles: {goals}");
        }
        
        StartCoroutine(SaveRoundCoroutine(gameData, onComplete));
    }
    
    /// <summary>
    /// Corrutina para guardar la ronda
    /// </summary>
    private IEnumerator SaveRoundCoroutine(LukystarAPI.GameData gameData, Action<bool> onComplete)
    {
        bool success = false;
        
        yield return StartCoroutine(LukystarAPI.SaveRoundCoroutine(gameData, (result) =>
        {
            success = result.success && result.saved;
            
            if (enableDebugLogs)
            {
                if (success)
                {
                    Debug.Log($"[LukystarAPI] ✅ Ronda guardada exitosamente: {result.message}");
                }
                else
                {
                    Debug.LogWarning($"[LukystarAPI] ⚠️ No se pudo guardar la ronda: {result.error}");
                }
                Debug.Log($"[LukystarAPI] HTTP {result.statusCode} raw: {Truncate(result.rawJson, 200)}");
            }
        }));
        
        onComplete?.Invoke(success);
    }

    private IEnumerator AutoTestSaveRoutine()
    {
        yield return new WaitForSeconds(2f);
        var gd = new LukystarAPI.GameData { time = 5, points = 1 };
        yield return StartCoroutine(LukystarAPI.SaveRoundCoroutine(gd, (r) =>
        {
            Debug.Log($"[LukystarAPI] AutoTest -> success={r.success} saved={r.saved} code={r.statusCode} msg={r.message}");
        }));
    }

    private string Truncate(string txt, int max)
    {
        if (string.IsNullOrEmpty(txt)) return txt;
        return txt.Length <= max ? txt : txt.Substring(0, max) + "...";
    }
    
    /// <summary>
    /// Event handler para cuando el torneo finaliza
    /// </summary>
    private void OnTournamentFinished(string message)
    {
        Debug.LogWarning($"[LukystarAPI] 🏁 Torneo finalizado: {message}");
        // Aquí puedes agregar lógica para mostrar un mensaje al jugador
    }
    
    /// <summary>
    /// Event handler para modo offline
    /// </summary>
    private void OnOfflineMode(string message)
    {
        Debug.LogWarning($"[LukystarAPI] 📱 Modo offline: {message}");
        // Aquí puedes agregar lógica para mostrar que está en modo offline
    }
    
    /// <summary>
    /// Método para testing manual desde el Inspector
    /// </summary>
    [ContextMenu("Test Save Round")]
    private void TestSaveRound()
    {
        SaveGameRound(60, 3, (success) =>
        {
            Debug.Log($"Test resultado: {(success ? "✅ Éxito" : "❌ Fallo")}");
        });
    }
    
    /// <summary>
    /// Obtener información del estado actual
    /// </summary>
    public string GetAPIStatus()
    {
        if (!isInitialized) return "❌ No inicializado";
        
        return $"✅ Round actual: {LukystarAPI.GetCurrentRoundId()}";
    }
}
