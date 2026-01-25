using System;
using UnityEngine;

namespace Mario.Audio {

public static class PlayerAudioEvents
{
    public static event Action<AudioKey> OnJump;
    public static void Jump() => OnJump?.Invoke(AudioKey.Jump);
}
}