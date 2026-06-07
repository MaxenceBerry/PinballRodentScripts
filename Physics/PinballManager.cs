using System;
using UnityEngine;
using static GameConstante;

public class PinballManager : MonoBehaviour
{

    public static PinballManager Instance { get; private set; }

    [Header("GameObj")]
    [SerializeField] private Transform PinballSpawnPoint;

    [Header("Checks")]
    public bool IsOnSavePoint = false;

    [Header("Physics")]
    public Vector2 V2_currentSpeedPinBall = new Vector2(0, 0);
    private Vector2 V2_currentInputDirection = Vector2.zero;
    private GameConstante.SlopeAngle SlopeAngle = GameConstante.SlopeAngle.NONE;
    private GameConstante.SlopeDirection SlopeDirection = GameConstante.SlopeDirection.NONE;




    private Rigidbody2D Rigidbody_PinBall;
    private CircleCollider2D CircleCollider_PinBall;

    private ContactFilter2D collisionFilter;
    private RaycastHit2D[] hitBuffer = new RaycastHit2D[1];

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        Rigidbody_PinBall = GetComponent<Rigidbody2D>();
        CircleCollider_PinBall = GetComponent<CircleCollider2D>();

        collisionFilter.useTriggers = false;
        collisionFilter.SetLayerMask(Physics2D.AllLayers);
    }

    void FixedUpdate()
    {
        handleSpeedPinBall();
    }

    void OnEnable()
    {
        InputPinball.OnMovementInput += HandlePlayerInput;
    }

    void OnDisable()
    {
        InputPinball.OnMovementInput -= HandlePlayerInput;
    }

    // Fonction appel�e par l'�v�nement
    private void HandlePlayerInput(Vector2 inputDirection)
    {
        V2_currentInputDirection = inputDirection;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Slope"))
        {
            Vector3 _checkPositionToZ = transform.position;
            _checkPositionToZ.z = other.transform.position.z;

            if (other.bounds.Contains(_checkPositionToZ))
            {
                SlopeComponent slope = other.GetComponent<SlopeComponent>();

                if (slope != null)
                {
                    SlopeAngle = slope.SlopeAngle;
                    SlopeDirection = slope.SlopeDirection;

                    // Debug de la force de la pente
                    Debug.Log($"Pente active. angle: {SlopeAngle}");
                }
            }
            else
            {
                SlopeAngle = GameConstante.SlopeAngle.NONE;
                SlopeDirection = GameConstante.SlopeDirection.NONE;
            }

        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Slope"))
        {
            SlopeAngle = GameConstante.SlopeAngle.NONE;
            SlopeDirection = GameConstante.SlopeDirection.NONE;
        }
    }

    private void handleSpeedPinBall()
    {

        V2_currentSpeedPinBall = HomeMadePhysics.getNewSpeed(
        V2_currentSpeedPinBall, Time.fixedDeltaTime,
        V2_currentInputDirection,
        SlopeAngle, SlopeDirection
        );
        // --- 3. LIMITATIONS FINALES ---

        // Limitation de vitesse MAX_SPEED (Bumpers/Slopes)
        if (V2_currentSpeedPinBall.magnitude > GameConstante.FLT_MAX_SPEED)
        {
            V2_currentSpeedPinBall = V2_currentSpeedPinBall.normalized * GameConstante.FLT_MAX_SPEED;
        }

        // Locked if too slow


        // CORRECTION 2: Calcul des variables de mouvement avant la collision/le d�placement
        Vector2 _v2_desiredMovement = V2_currentSpeedPinBall * Time.fixedDeltaTime;
        float _moveDistance = _v2_desiredMovement.magnitude;

        // Si la bille ne bouge pas assez, on ne bouge pas.
        if (_moveDistance < GameConstante.FLT_MIN_DEPLACEMENT)
        {
            Rigidbody_PinBall.MovePosition(Rigidbody_PinBall.position);
            return;
        }

        // --- 4. GESTION DE LA COLLISION ET DU MOUVEMENT ---

        // --- 4.1. DETECTION MANUELLE (Anti-Tunneling) ---
        int hitCount = Rigidbody_PinBall.Cast(
            _v2_desiredMovement.normalized, // Direction du mouvement
            collisionFilter,
            hitBuffer,
            _moveDistance + GameConstante.FLT_MIN_DIST_PENETRATION
        );

        if (hitCount > 0)
        {
            // Une collision est d�tect�e
            RaycastHit2D hit = hitBuffer[0];

            // ********************************************
            // A. GESTION DE LA COLLISION
            // ********************************************

            Vector2 normaleCollision = hit.normal;

            // B. Logique de Bumper vs Mur
            if (hit.collider.CompareTag("Bumper"))
            {
                DebugSimple.LogDev("Bumper Hit", DebugSimple.FLAG_INFO);

                BumperComponent bumper = hit.collider.gameObject.GetComponent<BumperComponent>();
                if (bumper != null)
                {
                    // Appliquer la force du bumper (ajout de vitesse)
                    V2_currentSpeedPinBall += normaleCollision * bumper.BumperForce;
                    bumper.TriggerHitEffect();
                }
            }
            else if (hit.collider.CompareTag("Wall"))
            {
                DebugSimple.LogDev("Wall Hit", DebugSimple.FLAG_INFO);
                PinballSoundEffects.Instance.HitWallSoundEffectPlay();
    
                Vector2 vitesseIncident = V2_currentSpeedPinBall;
    
                // 1. Réflexion pure
                Vector2 vitesseReflechie = Vector2.Reflect(vitesseIncident, normaleCollision);
    
                // 2. Ajout d'une force de rebond proportionnelle (le côté "Bumper")
                // On multiplie la normale par la vitesse actuelle pour que le rebond soit dynamique
                float forceRebond = 0.5f; // Ajuste cette valeur (ex: entre 0.1 et 1.0)
                Vector2 impulsionMur = normaleCollision * (vitesseIncident.magnitude * forceRebond);
                impulsionMur = Vector2.zero;
    
                // On combine les deux
                V2_currentSpeedPinBall = (vitesseReflechie * GameConstante.FLT_ELASTICITY_RESTITUTION) + impulsionMur;
            }

            // Correction de la position (d�p�n�tration)
            
            float radius = CircleCollider_PinBall.radius;
            Vector2 targetPosition = hit.point + normaleCollision * (radius + GameConstante.FLT_MARGE_PENETRATION);
            float correctionDistance = (targetPosition - Rigidbody_PinBall.position).magnitude;

            if (correctionDistance > GameConstante.FLT_MIN_DIST_PENETRATION)
            {
                PinballSoundEffects.Instance.HitWallSoundEffectPlay();
                Rigidbody_PinBall.position = targetPosition;
            }
        }
        else
        {
            // --- 4.2. APPLICATION DU MOUVEMENT NORMAL ---
            // Si aucune collision n'est d�tect�e, on se d�place normalement
            Rigidbody_PinBall.MovePosition(Rigidbody_PinBall.position + _v2_desiredMovement);
        }
    }

    public void ResetPinball()
    {
        // Reinitialiser la position et la vitesse de la bille
        V2_currentSpeedPinBall = Vector2.zero;
        Rigidbody_PinBall.position = PinballSpawnPoint.position;

    }

    public float GetV2_currentSpeedPinBallFloat()
    {
        return V2_currentSpeedPinBall.magnitude;
    }
}