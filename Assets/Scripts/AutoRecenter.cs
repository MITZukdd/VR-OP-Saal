using UnityEngine;
using UnityEngine.XR;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR.Management;

public class AutoRecenterSafe : MonoBehaviour
{
    public Transform xrOrigin;

    void Start()
    {
        if (xrOrigin == null)
            xrOrigin = transform;

        StartCoroutine(RecenterAfterXRInit());
    }

    IEnumerator RecenterAfterXRInit()
    {
        // Wait until XR loader is initialized
        while (XRGeneralSettings.Instance.Manager.activeLoader == null)
            yield return null;

        // Wait one more frame for camera to be ready
        yield return null;

        yield return new WaitForSeconds(2f);

        // Recenter
        var subsystems = new List<XRInputSubsystem>();
        SubsystemManager.GetInstances(subsystems);
        foreach (var s in subsystems)
        {
            if (s.running)
                s.TryRecenter();
        }

        // Move XR origin so camera is at world zero
        var cam = Camera.main.transform;
        if (cam != null)
        {
            Vector3 offset = -cam.localPosition;
            offset.y = 0;
            xrOrigin.position += offset;
            Debug.Log($"[AutoRecenterSafe] Offset applied: {offset}");
        }
    }
}
