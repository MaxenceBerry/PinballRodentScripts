using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [Header("R�f�rences")]
    [SerializeField] private Rigidbody2D pinballRigidbody;
    private float maxSpeed = GameConstante.FLT_MAX_SPEED_CAMERA;

    [Header("Tuning du D�calage")]
    private float minLookAheadDistance = GameConstante.FLT_MIN_LOOK_AHEAD_DISTANCE; // Distance de base
    private float maxLookAheadDistance = GameConstante.FLT_MAX_LOOK_AHEAD_DISTANCE; // Distance max � haute vitesse
    private float lookAheadSmoothTime = GameConstante.FLT_LOOK_AHEAD_SMOOTH_TIME; // Douceur de la transition
    private Vector3 currentVelocity = Vector3.zero;

    void Update()
    {
        if (pinballRigidbody == null) return;

        // 1. Calcul de la vitesse et de la magnitude
        Vector3 currentSpeed = pinballRigidbody.linearVelocity;
        float speedMagnitude = currentSpeed.magnitude;

        // 2. Normalisation de la vitesse (pour l'utiliser comme facteur de 0 � 1)
        float speedFactor = Mathf.Clamp01(speedMagnitude / maxSpeed);

        // 3. Calcul de la distance d�sir�e (plus vite = plus loin)
        float desiredDistance = Mathf.Lerp(minLookAheadDistance, maxLookAheadDistance, speedFactor);

        // 4. Calcul de la position cible (devant la bille)
        Vector3 direction = speedMagnitude > 0.1f ? currentSpeed.normalized : Vector3.up; // Utiliser UP si stationnaire
        Vector3 desiredTargetPosition = pinballRigidbody.transform.position + direction * desiredDistance;

        // 5. Interpolation douce vers la position cible
        // Cela remplace la transition douce que Cinemachine ferait habituellement sur le Follow.
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredTargetPosition,
            ref currentVelocity,
            lookAheadSmoothTime
        );
    }
}
