using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource _sfxSource;
    [SerializeField] AudioClip _pointClip;
    public void PlayPointSfx()
    {
        _sfxSource.PlayOneShot(_pointClip);
    }
}
