using UnityEngine;

public class DebugSimple
{

    // =========================================================
    // ATTRIBUTS DE CONTR�LE STATIQUES
    // Modifiez ces bool�ens pour activer/d�sactiver les types de logs.
    // =========================================================
    public static bool INFO_ENABLED = true;
    public static bool WARNING_ENABLED = true;
    public static bool ALERT_ENABLED = true;

    // D�finitions des Flags pour la m�thode LogDev (rend le code appelant plus lisible)
    public const string FLAG_INFO = "INFO";
    public const string FLAG_WARNING = "WARNING";
    public const string FLAG_ALERT = "ALERT";

    // =========================================================
    // M�THODE PRINCIPALE DE LOGGING
    // =========================================================

    /// <summary>
    /// Affiche un message de log si le flag correspondant est activ�.
    /// </summary>
    /// <param name="text">Le message � logger.</param>
    /// <param name="flag">Le type de log (DevLogger.FLAG_INFO, etc.).</param>
    public static void LogDev(string text, string flag)
    {
        string logMessage = $"[{flag}] - {text}";

        switch (flag)
        {
            case FLAG_INFO:
                if (INFO_ENABLED)
                {
                    Debug.Log(logMessage);
                }
                break;

            case FLAG_WARNING:
                if (WARNING_ENABLED)
                {
                    // Utilise Debug.LogWarning pour afficher en jaune dans la console Unity
                    Debug.LogWarning(logMessage);
                }
                break;

            case FLAG_ALERT:
                if (ALERT_ENABLED)
                {
                    // Utilise Debug.LogError pour afficher en rouge/erreur dans la console Unity
                    Debug.LogError(logMessage);
                }
                break;

            default:
                // Log par d�faut si un flag non reconnu est pass�
                Debug.Log(logMessage);
                break;
        }
    }
}
