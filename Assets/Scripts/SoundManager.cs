using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectVolume";
    public static SoundManager Instance { get; private set; }
    private float volume = .1f;


    [SerializeField] private AudioClipRefsSo audioClipRefsSo;


    private void Awake()
    {
        Instance = this;
        volume = PlayerPrefs.GetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, 0f);
    }
    private void PlaySound(AudioClip[] audioClipArray,Vector3 position,float volumeMultiplier=1f)
    {
        AudioSource.PlayClipAtPoint(audioClipArray[Random.Range(0,audioClipArray.Length)],position,volumeMultiplier*volume);
    }
    private void PlaySound(AudioClip audioClip,Vector3 position,float volumeMultiplier=1f)
    {
        AudioSource.PlayClipAtPoint(audioClip,position,volumeMultiplier*volume);
    }
    private void Start()
    {
        DelieveryManager.instance.OnRecipeSuccess += Delievery_OnRecipeSuccess;
        DelieveryManager.instance.OnRecipeFailed += Delievery_OnRecipeFailed;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
        Player.Instance.OnPickedSomething += Player_OnPickedSomething;
        BaseCounter.OnAnyObjectPlacedHere += BaseCounter_OnAnyObjectPlacedHere;
        TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyObjectTrashed;
    }

    private void TrashCounter_OnAnyObjectTrashed(object sender, System.EventArgs e)
    {
        TrashCounter trashCounter=sender as TrashCounter;
        PlaySound(audioClipRefsSo.trash,trashCounter.transform.position);
    }

    private void BaseCounter_OnAnyObjectPlacedHere(object sender, System.EventArgs e)
    {
        BaseCounter baseCounter=sender as BaseCounter;
        PlaySound(audioClipRefsSo.ObjectDrop, baseCounter.transform.position);
    }

    private void Player_OnPickedSomething(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSo.ObjectPickup, Player.Instance.transform.position);
    }

    private void CuttingCounter_OnAnyCut(object sender, System.EventArgs e)
    {

       CuttingCounter cuttingCounter =sender as CuttingCounter;
        PlaySound(audioClipRefsSo.chop, cuttingCounter.transform.position);
    }

    private void Delievery_OnRecipeFailed(object sender, System.EventArgs e)
    {
        DelieveryCounter delieveryCounter = DelieveryCounter.instance;
        PlaySound(audioClipRefsSo.delieveryFail,delieveryCounter.transform.position);
    }

    private void Delievery_OnRecipeSuccess(object sender, System.EventArgs e)
    {
        DelieveryCounter delieveryCounter = DelieveryCounter.instance;
        PlaySound(audioClipRefsSo.delieverySuccess, delieveryCounter.transform.position);
    }

    public void PlayFootStepSound(Vector3 position,float volume)
    {
        PlaySound(audioClipRefsSo.footStep,position, volume);
    }

    public void PlayCountDownSound()
    {
        PlaySound(audioClipRefsSo.warning,Vector3.zero);
    }

    public void PlayWarningSound(Vector3 position)
    {
        PlaySound(audioClipRefsSo.warning, position);
    }
    public void ChangeVolume()
    {
        volume += .1f;
        if (volume > 1f)
        {
            volume = 0f;
        }
        PlayerPrefs.SetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, volume);
        PlayerPrefs.Save();
    }
    public float GetVolume()
    {
        return volume;
    }
}
