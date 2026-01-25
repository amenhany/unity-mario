using UnityEngine;

namespace Mario {

public static class TimeController
{
    public static bool IsFrozen { get; private set; }

    public static void Freeze()
    {
        if (IsFrozen) return;
        Time.timeScale = 0f;
        IsFrozen = true;
    }

    public static void Unfreeze()
    {
        Time.timeScale = 1f;
        IsFrozen = false;
    }
}
}
