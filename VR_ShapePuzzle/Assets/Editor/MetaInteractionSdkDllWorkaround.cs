// Editor-only workaround. Not included in any build.
//
// Windows Smart App Control can block Meta's unsigned InteractionSdk.dll. Every Meta
// interactor calls into that DLL when it selects, so the resulting DllNotFoundException
// aborts the selection halfway and the grabbed object is never released.
//
// If (and only if) the DLL cannot be loaded, this resets each interactor's native id to
// its "unset" value during Play mode, which makes the SDK skip that call. The blocked DLL
// is never loaded. Delete this file once the DLL loads normally.
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class MetaInteractionSdkDllWorkaround
{
    private const double RescanSeconds = 1.0; // catches interactors created or loaded later
    private const ulong UnsetNativeId = 0x494e56414c494420; // Interactor.DefaultNativeId

    private static bool? _dllBlocked;
    private static Type _interactorType;
    private static double _nextScan;
    private static bool _logged;

    static MetaInteractionSdkDllWorkaround()
    {
        EditorApplication.update += OnUpdate;
        EditorApplication.playModeStateChanged += state =>
        {
            _nextScan = 0;
            _logged = false;
        };
    }

    private static void OnUpdate()
    {
        if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < _nextScan)
        {
            return;
        }
        _nextScan = EditorApplication.timeSinceStartup + RescanSeconds;

        if (_dllBlocked == null)
        {
            _dllBlocked = IsDllBlocked();
        }
        if (_dllBlocked != true)
        {
            return;
        }

        int count = 0;
        foreach (var behaviour in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (behaviour != null && _interactorType.IsInstanceOfType(behaviour) && Patch(behaviour))
            {
                count++;
            }
        }

        if (count > 0 && !_logged)
        {
            _logged = true;
            Debug.Log("[MetaInteractionSdkDllWorkaround] InteractionSdk.dll could not be loaded. " +
                      "Skipping its call on " + count + " interactors (Editor only).");
        }
    }

    private static bool Patch(MonoBehaviour interactor)
    {
        for (var type = interactor.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField("_nativeId",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field == null || field.FieldType != typeof(ulong))
            {
                continue;
            }
            if ((ulong)field.GetValue(interactor) == UnsetNativeId)
            {
                return false;
            }
            field.SetValue(interactor, UnsetNativeId);
            return true;
        }
        return false;
    }

    private static bool IsDllBlocked()
    {
        Assembly sdk = null;
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name == "Oculus.Interaction")
            {
                sdk = assembly;
                break;
            }
        }

        _interactorType = sdk?.GetType("Oculus.Interaction.IInteractor");
        var probe = sdk?.GetType("Oculus.Interaction.NativeMethods")?.GetMethod(
            "isdk_NativeComponent_Activate", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        if (_interactorType == null || probe == null)
        {
            return false;
        }

        try
        {
            probe.Invoke(null, new object[] { UnsetNativeId });
            return false;
        }
        catch (TargetInvocationException e) when (e.InnerException is DllNotFoundException)
        {
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
