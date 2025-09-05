using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Integración con la API de Lukystar para guardar rondas de juego.
/// Maneja persistencia local de round por session_id y envío de datos a la API.
/// </summary>
public static class LukystarAPI
{
    // Configuración API
    private static string _baseUrl = "https://uat.influstar.com/api/v1"; // default UAT
    private const string SaveRoundPath = "/tournaments/save-round";
    private static string _saveRoundEndpointOverride; // endpoint completo opcional

    // PlayerPrefs
    private const string PrefsRoundsKey = "lukystar_rounds_map_v1";

    // Estado actual
    private static string _token;
    private static string _sessionId;
    private static int _currentRound;
    private static bool _firstRoundIssuedForThisSession;
    private static bool _debugLogsEnabled;

    // Eventos opcionales para UI
    public static event Action<string> OnTournamentFinished; // mensaje
    public static event Action<string> OnOfflineMode; // mensaje

    #region Data Models

    [Serializable]
    private class SessionRoundEntry
    {
        public string sessionId;
        public int round;
    }

    [Serializable]
    private class SessionRoundMap
    {
        public List<SessionRoundEntry> entries = new List<SessionRoundEntry>();

        public int GetRound(string sessionId)
        {
            var entry = entries.Find(e => e.sessionId == sessionId);
            return entry != null ? entry.round : 0;
        }

        public void SetRound(string sessionId, int round)
        {
            var entry = entries.Find(e => e.sessionId == sessionId);
            if (entry == null)
            {
                entries.Add(new SessionRoundEntry { sessionId = sessionId, round = round });
            }
            else
            {
                entry.round = round;
            }
        }
    }

    [Serializable]
    private class SaveRoundResponse
    {
        public bool status;
        public string message;
    }

    [Serializable]
    public class GameData
    {
        public int time;       // segundos jugados en la ronda
        public int points;     // número de goles en la ronda
        public int stars;      // opcional/no se envía
        public int difficulty; // opcional/no se envía
    }

    [Serializable]
    public class ApiResult
    {
        public bool success;
        public bool saved;
        public string error;
        public string message;
        public string rawJson;
        public long statusCode;
    }

    #endregion

    #region Public API

    public static void Configure(string token, string sessionId, int? roundId = null)
    {
        DebugLog($"Configure() iniciado - BaseUrl: {_baseUrl}");
        SetToken(token);
        SetSessionId(sessionId);

        if (roundId.HasValue && roundId.Value > 0)
        {
            SetRoundId(roundId.Value);
        }

        DebugLog($"Configure() listo - token: {MaskToken(_token)}, sessionId: {_sessionId}, round: {GetCurrentRoundId()}");
    }

    /// <summary>
    /// Establecer la URL base de la API (permite override en desarrollo).
    /// </summary>
    public static void SetBaseUrl(string baseUrl)
    {
        if (!string.IsNullOrEmpty(baseUrl))
        {
            _baseUrl = baseUrl.TrimEnd('/');
            DebugLog($"SetBaseUrl() -> {_baseUrl}");
        }
    }

    /// <summary>
    /// Obtener la URL base actual de la API.
    /// </summary>
    public static string GetBaseUrl()
    {
        return _baseUrl;
    }

    /// <summary>
    /// Establece un endpoint completo para guardar la ronda. Si está definido, ignora baseUrl+SaveRoundPath.
    /// </summary>
    public static void SetSaveRoundEndpointOverride(string endpointUrl)
    {
        if (!string.IsNullOrEmpty(endpointUrl))
        {
            _saveRoundEndpointOverride = endpointUrl;
            DebugLog($"SetSaveRoundEndpointOverride() -> {_saveRoundEndpointOverride}");
        }
    }

    public static string GetSaveRoundEndpoint()
    {
        return _saveRoundEndpointOverride;
    }

    public static void SetToken(string token)
    {
        _token = token;
        DebugLog($"SetToken() -> {MaskToken(_token)}");
    }

    public static void SetSessionId(string sessionId)
    {
        _sessionId = sessionId;
        _firstRoundIssuedForThisSession = false; // asegura que la primera llamada a GetNextRoundId no incremente

        int savedRound = LoadRoundForSession(sessionId);
        _currentRound = savedRound > 0 ? savedRound : 1; // si no hay, iniciar en 1
        PersistRoundForSession();
        DebugLog($"SetSessionId() -> {_sessionId}. Round inicial para sesión: {_currentRound}");
    }

    public static void SetRoundId(int roundId)
    {
        if (roundId <= 0) roundId = 1;
        _currentRound = roundId;
        PersistRoundForSession();
        DebugLog($"SetRoundId() -> {_currentRound}");
    }

    public static int GetNextRoundId()
    {
        if (!_firstRoundIssuedForThisSession)
        {
            _firstRoundIssuedForThisSession = true;
            if (_currentRound <= 0) _currentRound = 1;
            PersistRoundForSession();
            DebugLog($"GetNextRoundId() primera partida -> {_currentRound}");
            return _currentRound; // primera partida de la sesión: NO incrementa
        }

        _currentRound = (_currentRound <= 0) ? 1 : _currentRound + 1; // siguientes partidas: incrementa
        PersistRoundForSession();
        DebugLog($"GetNextRoundId() incrementado -> {_currentRound}");
        return _currentRound;
    }

    public static int GetCurrentRoundId()
    {
        return _currentRound > 0 ? _currentRound : 1;
    }

    public static void ResetRounds()
    {
        _currentRound = 0;
        _firstRoundIssuedForThisSession = false;
        PersistRoundForSession();
    }

    /// <summary>
    /// Guardar ronda con UnityWebRequest. No bloquea el hilo principal.
    /// </summary>
    public static IEnumerator SaveRoundCoroutine(GameData data, Action<ApiResult> onDone = null)
    {
        var result = new ApiResult { success = false, saved = false, error = null, message = null, rawJson = null, statusCode = -1 };

        if (string.IsNullOrEmpty(_token) || string.IsNullOrEmpty(_sessionId))
        {
            DebugWarn($"Configuración incompleta antes de enviar. token={MaskToken(_token)} sessionId={_sessionId} baseUrl={_baseUrl}");
            result.error = "Configuración incompleta (token/sessionId). Modo offline.";
            onDone?.Invoke(result);
            yield break;
        }

        string url = !string.IsNullOrEmpty(_saveRoundEndpointOverride)
            ? _saveRoundEndpointOverride
            : (_baseUrl + SaveRoundPath);

        // Construir payload con DTO explícito (evita stripping AOT en WebGL)
        var payload = new SaveRoundPayload
        {
            session_id = _sessionId,
            round_id = GetCurrentRoundId(),
            time_played = data != null ? data.time : 0,
            points = data != null ? data.points : 0,
        };

        string json = JsonUtility.ToJson(payload);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        DebugLog($"HTTP POST {url}\n  session_id={_sessionId}\n  round_id={GetCurrentRoundId()} time_played={(data!=null?data.time:0)} points={(data!=null?data.points:0)}\n  Authorization={MaskToken(_token)}");

        using (var uwr = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
        {
            uwr.uploadHandler = new UploadHandlerRaw(bodyRaw);
            uwr.downloadHandler = new DownloadHandlerBuffer();
            uwr.SetRequestHeader("Content-Type", "application/json");
            uwr.SetRequestHeader("Accept", "application/json");
            uwr.SetRequestHeader("Authorization", $"Bearer {_token}");
            uwr.SetRequestHeader("X-Request-Nonce", GenerateNonce());

#if UNITY_2020_1_OR_NEWER
            yield return uwr.SendWebRequest();
#else
            yield return uwr.Send();
#endif

            result.statusCode = uwr.responseCode;
            string responseText = null;

            if (uwr.downloadHandler != null)
            {
                responseText = uwr.downloadHandler.text;
                result.rawJson = responseText;
            }

            if (uwr.result != UnityWebRequest.Result.Success)
            {
                // Error de red/HTTP
                result.success = false;
                result.saved = false;
                result.error = "Modo offline/continuar sin guardar";
                result.message = uwr.error;
                OnOfflineMode?.Invoke("Jugando en modo offline");
                DebugWarn($"HTTP ERROR {(int)uwr.responseCode} -> {uwr.error}");
                onDone?.Invoke(result);
                yield break;
            }

            // Éxito HTTP, procesar JSON
            bool apiStatus = true;
            string apiMessage = null;
            try
            {
                // JsonUtility no soporta anónimos, así que deserializamos con un contenedor simple
                var resp = JsonUtility.FromJson<SaveRoundResponse>(responseText);
                if (resp != null)
                {
                    apiStatus = resp.status;
                    apiMessage = resp.message;
                }
            }
            catch (Exception ex)
            {
                // Si no podemos parsear, asumimos ok para no bloquear al jugador
                apiStatus = true;
            }

            DebugLog($"HTTP {(int)uwr.responseCode} OK\n  body: {Truncate(responseText, 300)}");

            if (!apiStatus)
            {
                // Torneo finalizado
                result.success = false;
                result.saved = false;
                result.error = "Torneo finalizado";
                result.message = string.IsNullOrEmpty(apiMessage) ? "El torneo ha finalizado." : apiMessage;
                OnTournamentFinished?.Invoke("El torneo ha finalizado. No se pueden guardar más rondas.");
                DebugWarn($"API status=false: {result.message}");
            }
            else
            {
                // Guardado correcto
                result.success = true;
                result.saved = true;
                result.message = apiMessage;
                DebugLog("Ronda guardada correctamente");
            }
        }

        onDone?.Invoke(result);
    }

    #endregion

    #region Helpers

    private static string GenerateNonce()
    {
        System.Random r = new System.Random();
        long ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        return $"{r.Next(100000, 999999)}-{r.Next(100000, 999999)}-{ts}-{r.Next(100000, 999999)}";
    }

    public static void SetDebugLogsEnabled(bool enabled)
    {
        _debugLogsEnabled = enabled;
        DebugLog($"Debug logs habilitados: {_debugLogsEnabled}");
    }

    private static string MaskToken(string token)
    {
        if (string.IsNullOrEmpty(token)) return "(vacío)";
        if (token.Length <= 8) return "****";
        return token.Substring(0, 4) + "..." + token.Substring(token.Length - 4);
    }

    private static string Truncate(string text, int max)
    {
        if (string.IsNullOrEmpty(text)) return text;
        return text.Length <= max ? text : text.Substring(0, max) + "...";
    }

    private static void DebugLog(string message)
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (_debugLogsEnabled)
        {
            Debug.Log($"[LukystarAPI] {message}");
        }
#endif
    }

    private static void DebugWarn(string message)
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (_debugLogsEnabled)
        {
            Debug.LogWarning($"[LukystarAPI] {message}");
        }
#endif
    }

    private static int LoadRoundForSession(string sessionId)
    {
        var map = LoadMap();
        return map.GetRound(sessionId);
    }

    private static void PersistRoundForSession()
    {
        if (string.IsNullOrEmpty(_sessionId)) return;
        var map = LoadMap();
        map.SetRound(_sessionId, _currentRound);
        SaveMap(map);
    }

    private static SessionRoundMap LoadMap()
    {
        if (!PlayerPrefs.HasKey(PrefsRoundsKey))
        {
            return new SessionRoundMap();
        }

        string json = PlayerPrefs.GetString(PrefsRoundsKey, "{}");
        try
        {
            var map = JsonUtility.FromJson<SessionRoundMap>(json);
            return map ?? new SessionRoundMap();
        }
        catch
        {
            return new SessionRoundMap();
        }
    }

    private static void SaveMap(SessionRoundMap map)
    {
        string json = JsonUtility.ToJson(map);
        PlayerPrefs.SetString(PrefsRoundsKey, json);
        PlayerPrefs.Save();
    }

    // JsonUtility no serializa anónimos; DTO explícito para evitar problemas de stripping en IL2CPP
    [Serializable]
    private class SaveRoundPayload
    {
        public string session_id;
        public int round_id;
        public int time_played;
        public int points;
    }

    #endregion
}


