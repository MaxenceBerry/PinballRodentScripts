using UnityEngine;

public class BumperComponent : MonoBehaviour
{
    [SerializeField]
    private float bumperForce = GameConstante.FLT_BUMPER_BOOST;
    public AudioSource Aud_BumperPinball;


    public float BumperForce
    {
        get { return bumperForce; }
    }

    public void TriggerHitEffect()
    {
        BumperSoundEffectPlay();
    }

        public void BumperSoundEffectPlay()
    {

        Aud_BumperPinball.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
        Aud_BumperPinball.volume = GameConstante.FLT_BUMPER_HIT_VOLUME_RATIO;

        if (!Aud_BumperPinball.isPlaying)
        {
            Aud_BumperPinball.Play();
        }

    }
}
