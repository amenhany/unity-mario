using Mario.Audio;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    void Start()
    {
        AudioManager.Instance.PlayMusic(AudioKey.Overworld);
    }
}
