using UnityEngine;

namespace Mario.Audio {

public enum AudioKey
{
    #region Player
    Jump,
    PowerUp,
    PowerDown,
    Death,
    #endregion

    #region Music
    Overworld
    #endregion
}

[System.Serializable]
public struct AudioKeyClip
{
    public AudioKey key;
    public AudioClip clip;
}
}
