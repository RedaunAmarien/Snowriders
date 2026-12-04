using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

[RequireComponent(typeof(AudioSource))]
public class TrackBGM : MonoBehaviour
{
    [SerializeField] AudioSource sourceA;
    [SerializeField] AudioSource sourceB;
    double songTime;
    double introEndTime;
    bool introPlaying;
    bool noIntro;

    // Update is called once per frame
    void Update()
    {
        if (!introPlaying)
            return;

        songTime = AudioSettings.dspTime;
        if (songTime + 1 > introEndTime)
        {
            sourceB.PlayScheduled(introEndTime);
            introPlaying = false;
        }
    }

    public void Init(AudioClip intro, AudioClip main)
    {
        if (intro == null)
            noIntro = true;
        else
            sourceA.clip = intro;

        sourceB.clip = main;
    }

    public void BeginMusic()
    {
        if (noIntro)
        {
            sourceB.Play();
        }
        else
        {
            sourceA.Play();
            introEndTime = songTime + sourceA.clip.length;
            introPlaying = true;
        }
    }
}
