using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Fungus;
// using FMODUnity;
// using FMOD.Studio;

public class VolumeControl : MonoBehaviour
{
    public Slider sfxSlider;
    public Slider musicSlider;
    public Toggle sfxToggle;
    public Toggle musicToggle;
    public AudioSource[] music;
    public List<AudioSource> sfx;
    public Sprite mute;
    public Sprite unmute;
    public Flowchart flowchart;

    // private GameObject fmodEvent = fmodManager.Instance.fmodEvent;
    // protected string masterBusString = "Bus:/";
    // protected FMOD.Studio.Bus masterBus;

    bool sfxMute;
    float sfxVol;
    bool musicMute;
    float musicVol;

    void Start()
    {
        if (FBPP.HasKey("musicVol")) { musicVol = FBPP.GetFloat("musicVol"); }
        else                         { musicVol = 0.3f; }
        musicSlider.value = musicVol;
        musicMute = false;

        if (FBPP.HasKey("musicMute") && FBPP.GetInt("musicMute") == 1) // muted
        { musicMute = true; musicSlider.value = 0; }
        MuteMusic();
        MusicSliderSynch();


        foreach (GameObject audio in GameObject.FindGameObjectsWithTag("sfx"))
        { sfx.Add(audio.GetComponent<AudioSource>()); }
        
        if (FBPP.HasKey("sfxVol")) { sfxVol = FBPP.GetFloat("sfxVol"); }
        else                       { sfxVol = 0.3f; }
        sfxSlider.value = sfxVol;
        sfxMute = false;

        if (FBPP.HasKey("sfxMute") && FBPP.GetInt("sfxMute") == 1) // muted
        { sfxMute = true; sfxSlider.value = 0; }
        MuteSfx();
        SfxSliderSynch();

        if (flowchart != null)
        { flowchart.SetBooleanVariable("mute", musicMute || sfxMute); }
    }


    public void MusicSliderSynch()
    {    
        musicVol = musicSlider.value;

        if (musicSlider.value < 0.01f && !musicMute)
        {
            musicMute = true;
            MuteMusic();
        }
        else if (musicSlider.value >= 0.01f)
        {
            if (musicMute) { musicMute = false; MuteMusic(); }

            // masterBus = RuntimeManager.GetBus(masterBusString);
            // masterBus.setVolume(musicVol);

            foreach (AudioSource song in music) { song.volume = musicVol; }

            FBPP.SetFloat("musicVol", musicVol);
            FBPP.Save();
        } 
    }

    public void MuteMusic()
    {
        musicToggle.isOn = musicMute;
        musicToggle.gameObject.GetComponent<Image>().sprite = musicMute ? unmute : mute;

        foreach (AudioSource song in music) { song.mute = musicMute; }
        // RuntimeManager.MuteAllEvents(true);

        FBPP.SetInt("musicMute", musicMute ? 1 : 0);
        FBPP.Save();
    }

    public void musicButton()
    {
        musicMute = musicToggle.isOn;
        musicToggle.gameObject.GetComponent<Image>().sprite = musicMute ? unmute : mute;

        if (musicMute) { musicSlider.value = 0; }
        else           { musicSlider.value = FBPP.GetFloat("musicVol"); }

        foreach (AudioSource song in music) { song.mute = musicMute; }

        FBPP.SetInt("musicMute", musicMute ? 1 : 0);
        FBPP.Save();
    }



    public void SfxSliderSynch()
    {    
        sfxVol = sfxSlider.value;

        if (sfxSlider.value < 0.01f && !sfxMute)
        {
            sfxMute = true;
            MuteSfx();
        }
        else if (sfxSlider.value >= 0.01f)
        {
            if (sfxMute) { sfxMute = false; MuteSfx(); }

            foreach (AudioSource fx in sfx) { fx.volume = sfxVol; }

            FBPP.SetFloat("sfxVol", sfxVol);
            FBPP.Save();
        } 
    }

    public void MuteSfx()
    {
        sfxToggle.isOn = sfxMute;
        sfxToggle.gameObject.GetComponent<Image>().sprite = sfxMute ? unmute : mute;

        foreach (AudioSource fx in sfx) { fx.mute = sfxMute; }
        // RuntimeManager.MuteAllEvents(true);

        FBPP.SetInt("sfxMute", sfxMute ? 1 : 0);
        FBPP.Save();
    }

    public void sfxButton()
    {
        sfxMute = sfxToggle.isOn;
        sfxToggle.gameObject.GetComponent<Image>().sprite = sfxMute ? unmute : mute;

        if (sfxMute) { sfxSlider.value = 0; }
        else         { sfxSlider.value = FBPP.GetFloat("sfxVol"); }

        foreach (AudioSource fx in sfx) { fx.mute = sfxMute; }

        FBPP.SetInt("sfxMute", sfxMute ? 1 : 0);
        FBPP.Save();
    }

    public void setItemVol(AudioSource sfx)
    { sfx.mute = sfxMute; sfx.volume = sfxVol; }


    public static IEnumerator FadeOut(AudioSource audioSource, float fadeTime) 
    {
        float startVolume = audioSource.volume;
        while (audioSource.volume > 0) 
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }
        audioSource.Stop();
    }

    public static IEnumerator FadeIn(AudioSource audioSource, float fadeTime, float targetVolume) 
    {
        audioSource.Play();
        audioSource.volume = 0f;
        while (audioSource.volume < targetVolume) 
        {
            audioSource.volume += Time.deltaTime / fadeTime;
            yield return null;
        }
    }

    public void FadeIn(AudioSource song)
    { StartCoroutine(FadeIn(song, 2.5f, musicVol)); }

    public void FadeOut(AudioSource song)
    { StartCoroutine(FadeOut(song, 2.5f)); }

}
