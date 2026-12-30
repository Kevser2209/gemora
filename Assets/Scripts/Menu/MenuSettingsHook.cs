using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static partial class MenuSettingsHook
{
    [AutoStaticsCleanup]
    public static event Action Requested;

    [AutoStaticsCleanup]
    public static int RequestCount { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Requested = null;
        RequestCount = 0;
    }

    public static void Raise()
    {
        RequestCount++;
        Requested?.Invoke();
    }

    public static void ResetForTests()
    {
        Requested = null;
        RequestCount = 0;
    }
}
