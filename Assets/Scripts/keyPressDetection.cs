using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class keyPressDetection : MonoBehaviour
{
    public Volume globalVolume; 
    public List<AudioClip> iolClips; 

    private visionControl visionManager;
    private AudioSource audioSource;

    private List<System.Action<AudioClip>> iolMethods;
    private int currentEffectIndex = 0;
    private int currentLocationIndex = 0;

    [Header("Different Locations")]
    public Transform[] locations;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (globalVolume != null)
        {
            visionManager = new visionControl(globalVolume, audioSource);

            visionManager.ApplyNormalVision();
            iolMethods = new List<System.Action<AudioClip>>
            {
                visionManager.ApplyCataract,
                visionManager.ApplyMonofocal,
                visionManager.ApplyBifocal,
                visionManager.ApplyMultifocal,
                visionManager.ApplyEDOF
            };
        }
        else
        {
            Debug.LogError("Global Volume is not assigned in the Inspector!");
        }
        if (locations != null && locations.Length > 0)
        {
            currentLocationIndex = 0;
            transform.position = locations[currentLocationIndex].position;
            transform.rotation = locations[currentLocationIndex].rotation;
        }
        else
        {
            Debug.LogWarning("Locations array is empty!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            CycleIOL(-1);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            CycleIOL(1);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Resetting to Normal Vision...");
            visionManager?.ApplyNormalVision();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            CycleLocation();
        }
    }

    private void CycleIOL(int direction)
    {
        if (iolMethods != null && iolMethods.Count > 0)
        {
            currentEffectIndex = (currentEffectIndex + direction + iolMethods.Count) % iolMethods.Count;

            if (iolClips != null && iolClips.Count > currentEffectIndex)
            {
                iolMethods[currentEffectIndex]?.Invoke(iolClips[currentEffectIndex]);
                Debug.Log($"Simulated IOL: {currentEffectIndex}");
            }
            else
            {
                Debug.LogWarning("No AudioClip assigned for this IOL.");
            }
        }
    }
    private void CycleLocation()
    {
        if (locations == null || locations.Length == 0)
        {
            Debug.LogWarning("No locations assigned!");
            return;
        }

        // Move to next index
        currentLocationIndex++;

        // Loop back if exceeded
        if (currentLocationIndex >= locations.Length)
        {
            currentLocationIndex = 0;
        }

        // Apply new position & rotation
        transform.position = locations[currentLocationIndex].position;
        transform.rotation = locations[currentLocationIndex].rotation;

        Debug.Log($"Moved to location index: {currentLocationIndex}");
    }
}
