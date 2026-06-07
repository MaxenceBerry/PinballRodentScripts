using UnityEngine;
using static GameConstante;

public class HomeMadePhysics
{
    public static Vector2 GetSlopeDirection(GameConstante.SlopeDirection direction)
    {
        Vector2 _vectorToReturn = Vector2.zero;
        if (direction == GameConstante.SlopeDirection.NONE)
        {
            _vectorToReturn = new Vector2(0, 0);
        }
        else if (direction == GameConstante.SlopeDirection.TOP)
        {
            _vectorToReturn = new Vector2(0, 1);
        }
        else if (direction == GameConstante.SlopeDirection.RIGHT)
        {
            _vectorToReturn = new Vector2(1, 0);
        }
        else if (direction == GameConstante.SlopeDirection.BOTTOM)
        {
            _vectorToReturn = new Vector2(0, -1);
        }
        else if (direction == GameConstante.SlopeDirection.LEFT)
        {
            _vectorToReturn = new Vector2(-1, 0);
        }
        float _cos45 = Mathf.Sqrt(2f) / 2f;
        if (direction == GameConstante.SlopeDirection.TOPRIGHT)
        {
            _vectorToReturn = new Vector2(_cos45, _cos45);
        }
        else if (direction == GameConstante.SlopeDirection.BOTTOMRIGHT)
        {
            _vectorToReturn = new Vector2(_cos45, -_cos45);
        }
        else if (direction == GameConstante.SlopeDirection.BOTTOMLEFT)
        {
            _vectorToReturn = new Vector2(-_cos45, -_cos45);
        }
        else if (direction == GameConstante.SlopeDirection.TOPLEFT)
        {
            _vectorToReturn = new Vector2(-_cos45, _cos45);
        }
        return _vectorToReturn;
    }

    public static float GetSlopeAngle(GameConstante.SlopeAngle slopeAngle)
    {
        float _sin30 = 0.5f;
        float _sin45 = Mathf.Sqrt(2f) / 2f;
        float _sin60 = Mathf.Sqrt(3f) / 2f;
        float _angleToRetrun = 0f;
        if (slopeAngle == GameConstante.SlopeAngle.NONE)
        {
            _angleToRetrun = 0f;
        }
        else if (slopeAngle == GameConstante.SlopeAngle.TRENTE)
        {
            _angleToRetrun = _sin30;
        }
        else if (slopeAngle == GameConstante.SlopeAngle.QUARANTECINQ)
        {
            _angleToRetrun = _sin45;
        }
        else if (slopeAngle == GameConstante.SlopeAngle.SOIXANTE)
        {
            _angleToRetrun = _sin60;
        }
            return _angleToRetrun;
    }
    public static Vector2 getAccelerateInputPlayer(Vector2 vectorInputDirectionNormated, Vector2 oldSpeed, float fixedDeltaTime)
    {
        Vector2 _accelerateToReturn = Vector2.zero;
        if (oldSpeed.magnitude < GameConstante.FLT_MAX_SPEED_CONTROLLABLE)
        {
            _accelerateToReturn = GameConstante.FLT_ACCELERATE_INPUT_PLAYER
            * vectorInputDirectionNormated;
        }
        else
        {

            Vector2 _speedDirection = oldSpeed.normalized;
            float _speedMagnitude = oldSpeed.magnitude;

            float angleDifference = Vector2.Angle(oldSpeed, vectorInputDirectionNormated) * Mathf.Deg2Rad;
            float dynamicTurnFactor = GameConstante.FLT_TURN_FACTOR_HIGH_SPEED * (angleDifference / Mathf.PI);
            Vector2 newDirection = Vector2.Lerp(
                _speedDirection,
                vectorInputDirectionNormated,
                dynamicTurnFactor);

            Vector2 desiredVelocity = newDirection.normalized * _speedMagnitude;

            _accelerateToReturn = (desiredVelocity - oldSpeed) / fixedDeltaTime;

        }
        return _accelerateToReturn;
    }

    public static Vector2 getAccelerateGravitySlope(GameConstante.SlopeAngle slopeAngle,
        GameConstante.SlopeDirection direction)
    {
       Vector2 _accelerateToReturn = GameConstante.FLT_ACCELERATE_GRAVITATION
            * GetSlopeAngle(slopeAngle)
            * GetSlopeDirection(direction);
        return _accelerateToReturn;
    }

    public static Vector2 getAccelerateSlowerFriction(Vector2 oldSpeed)
    {
        Vector2 _speedToReturn = Vector2.zero;

        _speedToReturn = -GameConstante.FLT_FRICTION * oldSpeed;
        return _speedToReturn;
    }

    public static Vector2 getaccelerateSlowerInerita(Vector2 oldSpeed)
    {
        Vector2 _speedToReturn = Vector2.zero;

        _speedToReturn = -GameConstante.FLT_INERTIA * oldSpeed;
        return _speedToReturn;
    }

    public static Vector2 getNewSpeed(
        Vector2 oldSpeed, float deltaTime,
        Vector2 vectorInputDirectionNormated,
        GameConstante.SlopeAngle slopeAngle, GameConstante.SlopeDirection slopeDirection
        )
    {
        Vector2 _speedToReturn = Vector2.zero;

        Vector2 _accelerateTotal = getAccelerateInputPlayer(
            vectorInputDirectionNormated,
            oldSpeed,
            deltaTime)
            + getAccelerateGravitySlope(slopeAngle,
            slopeDirection);
        Vector2 _accelerateSlowerTotal = getAccelerateSlowerFriction(oldSpeed)
            + getaccelerateSlowerInerita(oldSpeed);

        _speedToReturn = oldSpeed + (_accelerateSlowerTotal + _accelerateTotal) * deltaTime;

        return _speedToReturn;
    }

}
