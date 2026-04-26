using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

public class keyPressDetection : MonoBehaviour
{
    [Header("Vision Settings")]
    public Volume globalVolume;
    public List<AudioClip> iolClips;

    [Header("Environment Settings")]
    [SerializeField] private GameObject[] environmentObjects;   // [0] Indoor, [1] Outdoor, [2] Night
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] playerLocations;       // [0], [1]
    [SerializeField] private Material[] skyboxes;               // [0], [1]

    private visionControl visionManager;
    private AudioSource audioSource;

    private List<System.Action<AudioClip>> iolMethods;
    private int currentEffectIndex = 0;

    void Start()
    {
        // Default Environment Setup
        EnableOnlyOneEnvironment(0); // Enable gameObject[0]
        MovePlayerToLocation(0);     // Move player to location[0]
        SetSkybox(0);                // Apply skybox[0]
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
            Debug.LogError("Global Volume is not assigned in Inspector!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            OnCyclePrevious();

        if (Input.GetKeyDown(KeyCode.RightArrow))
            OnCycleNext();

        if (Input.GetKeyDown(KeyCode.Space))
            OnResetVision();
    }

    public void OnCyclePrevious()
    {
        CycleIOL(-1);
    }

    public void OnCycleNext()
    {
        CycleIOL(1);
    }

    public void OnResetVision()
    {
        Debug.Log("Resetting to Normal Vision...");
        visionManager?.ApplyNormalVision();
    }

    [Preserve]
    public void OnBluetoothLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return;

        line = line.Trim();
        Debug.Log("[BT] Received: " + line);

        var parts = line.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return;

        switch (parts[0].ToUpperInvariant())
        {
            case "RESET":
                OnResetVision();
                break;

            case "CYCLE":
                if (parts.Length >= 2 && int.TryParse(parts[1], out var dir))
                {
                    CycleIOL(dir);
                }
                else
                {
                    Debug.LogWarning("[BT] Invalid CYCLE command: " + line);
                }
                break;

            case "INDOOR":
                HandleIndoor(parts);
                break;

            case "OUTDOOR":
                HandleOutdoor();
                break;

            case "NIGHT":
                HandleNight();
                break;

            default:
                Debug.LogWarning("[BT] Unknown command: " + line);
                break;
        }
    }

    [Preserve]
    public void OnBluetoothHostMessage(string message)
    {
        if (string.IsNullOrEmpty(message))
            return;

        if (message.StartsWith("ERR|"))
            Debug.LogWarning("[BT] " + message);
        else
            Debug.Log("[BT] " + message);
    }

    // -----------------------------
    // ENVIRONMENT HANDLERS
    // -----------------------------

    private void HandleIndoor(string[] parts)
    {
        EnableOnlyOneEnvironment(0); // Indoor object ON

        // Indoor always uses skybox[0]
        SetSkybox(0);

        // Indoor 0 -> location[0]
        // Indoor 1 -> location[1]
        if (parts.Length >= 2 && int.TryParse(parts[1], out int indoorIndex))
        {
            if (indoorIndex == 0)
                MovePlayerToLocation(0);
            else if (indoorIndex == 1)
                MovePlayerToLocation(1);
            else
                Debug.LogWarning("Invalid Indoor index: " + indoorIndex);
        }
        else
        {
            // default fallback
            MovePlayerToLocation(0);
        }
    }

    private void HandleOutdoor()
    {
        EnableOnlyOneEnvironment(1); // Outdoor object ON
        SetSkybox(0);                // skybox[0]
        MovePlayerToLocation(0);     // location[0]
    }

    private void HandleNight()
    {
        EnableOnlyOneEnvironment(2); // Night object ON
        SetSkybox(1);                // skybox[1]
        MovePlayerToLocation(0);     // location[0]
    }

    private void EnableOnlyOneEnvironment(int activeIndex)
    {
        if (environmentObjects == null || environmentObjects.Length == 0)
            return;

        for (int i = 0; i < environmentObjects.Length; i++)
        {
            if (environmentObjects[i] != null)
                environmentObjects[i].SetActive(i == activeIndex);
        }
    }

    private void MovePlayerToLocation(int locationIndex)
    {
        if (player == null)
        {
            Debug.LogWarning("Player Transform is not assigned.");
            return;
        }

        if (playerLocations == null || playerLocations.Length <= locationIndex || playerLocations[locationIndex] == null)
        {
            Debug.LogWarning("Invalid player location index: " + locationIndex);
            return;
        }

        player.position = playerLocations[locationIndex].position;
        player.rotation = playerLocations[locationIndex].rotation;

        Debug.Log("Player moved to location: " + locationIndex);
    }

    private void SetSkybox(int skyboxIndex)
    {
        if (skyboxes == null || skyboxes.Length <= skyboxIndex || skyboxes[skyboxIndex] == null)
        {
            Debug.LogWarning("Invalid skybox index: " + skyboxIndex);
            return;
        }

        RenderSettings.skybox = skyboxes[skyboxIndex];
        DynamicGI.UpdateEnvironment();

        Debug.Log("Skybox changed to index: " + skyboxIndex);
    }

    // -----------------------------
    // IOL CYCLING
    // -----------------------------

    private void CycleIOL(int direction)
    {
        if (iolMethods != null && iolMethods.Count > 0)
        {
            currentEffectIndex =
                (currentEffectIndex + direction + iolMethods.Count) % iolMethods.Count;

            if (iolClips != null && iolClips.Count > currentEffectIndex)
            {
                iolMethods[currentEffectIndex]?.Invoke(iolClips[currentEffectIndex]);
                Debug.Log("Simulated IOL: " + currentEffectIndex);
            }
            else
            {
                Debug.LogWarning("No AudioClip assigned for this IOL.");
            }
        }
    }
}
