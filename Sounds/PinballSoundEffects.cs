using System;
using UnityEngine;

public class PinballSoundEffects : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource Aud_RollingPinball;
    public AudioSource Aud_PinballHitBumper;
    public static PinballSoundEffects Instance { get; private set; }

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
    }
    // Update is called once per frame
    void Update()
    {
        UpdateRollingPinball();
    }

    private void UpdateRollingPinball()
    {
        float _mag_currentSpeedPinBall = PinballManager.Instance.V2_currentSpeedPinBall.magnitude;
        float _desiredCurrentSpeedPinBallVolume = _mag_currentSpeedPinBall * GameConstante.FLT_PINBALL_ROLL_VOLUME_RATIO;

        _desiredCurrentSpeedPinBallVolume = Mathf.Clamp(
            _desiredCurrentSpeedPinBallVolume,
            GameConstante.FLT_MIN_PINBALL_ROLL_VOLUME,
            GameConstante.FLT_MAX_PINBALL_ROLL_VOLUME);
            
        Aud_RollingPinball.volume = Mathf.Lerp(
            Aud_RollingPinball.volume,
            _desiredCurrentSpeedPinBallVolume,
            Time.deltaTime * 10);
        float _desiredCurrentSpeedPinBallPitch = _mag_currentSpeedPinBall * GameConstante.FLT_PINBALL_ROLL_PITCH_RATIO;
        _desiredCurrentSpeedPinBallPitch = Mathf.Clamp(
            _desiredCurrentSpeedPinBallPitch,
            GameConstante.FLT_MIN_PINBALL_ROLL_PITCH,
            GameConstante.FLT_MAX_PINBALL_ROLL_PITCH);

    Aud_RollingPinball.pitch = Mathf.Lerp(Aud_RollingPinball.pitch,
    _desiredCurrentSpeedPinBallPitch,
    Time.deltaTime * 1.5f);
    }

    public void HitWallSoundEffectPlay()
    {
        float _mag_currentSpeedPinBall = PinballManager.Instance.V2_currentSpeedPinBall.magnitude;
        float _desiredCurrentSpeedPinBallVolume = _mag_currentSpeedPinBall * GameConstante.FLT_PINBALL_HIT_VOLUME_RATIO;

        Aud_PinballHitBumper.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        Aud_PinballHitBumper.volume = _desiredCurrentSpeedPinBallVolume;

        if (!Aud_PinballHitBumper.isPlaying)
        {
            Aud_PinballHitBumper.Play();
        }

    }
}
