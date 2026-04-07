using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class visionControl
{
    private DepthOfField depthOfField;
    private ColorAdjustments colorAdjustments;
    private AudioSource audioSource;

    public visionControl(Volume volume, AudioSource audioSource)
    {
        if (volume.profile.TryGet<DepthOfField>(out DepthOfField dof))
        {
            depthOfField = dof;
        }
        else
        {
            Debug.LogError("Depth of Field effect not found in the Volume Profile!");
        }

        if (volume.profile.TryGet<ColorAdjustments>(out ColorAdjustments colorAdj))
        {
            colorAdjustments = colorAdj;
        }
        else
        {
            Debug.LogError("Color Adjustments effect not found in the Volume Profile!");
        }

        this.audioSource = audioSource;
    }

    public void ApplyNormalVision()
    {
        DisableDepthOfField();
        DisableColorAdjustments();
        Debug.Log("Normal vision applied");
    }

    public void ApplyCataract(AudioClip clip)
    {
        ApplyDepthOfField(0.1f, 16.0f, 50.0f);
        ApplyColorAdjustments(-0.33f, new Color(255 / 255f, 208 / 255f, 114 / 255f), -0.7f);
        PlaySound(clip);
        Debug.Log("Cataract simulated");
    }

    public void ApplyMonofocal(AudioClip clip)
    {
        DisableColorAdjustments();
        ApplyDepthOfField(0.5f, 8.0f, 50.0f);
        PlaySound(clip);
        Debug.Log("Monofocal IOL simulated");
    }

    public void ApplyBifocal(AudioClip clip)
    {
        DisableColorAdjustments();
        ApplyDepthOfField(0.3f, 10.0f, 40.0f);
        PlaySound(clip);
        Debug.Log("Bifocal IOL simulated");
    }

    public void ApplyMultifocal(AudioClip clip)
    {
        DisableColorAdjustments();
        ApplyDepthOfField(0.4f, 12.0f, 35.0f);
        PlaySound(clip);
        Debug.Log("Multifocal IOL simulated");
    }

    public void ApplyEDOF(AudioClip clip)
    {
        DisableColorAdjustments();
        ApplyDepthOfField(0.6f, 9.0f, 60.0f);
        PlaySound(clip);
        Debug.Log("EDOF IOL simulated");
    }

    private void ApplyDepthOfField(float focusDistance, float aperture, float focalLength)
    {
        if (depthOfField != null)
        {
            EnableDepthOfField();
            depthOfField.focusDistance.value = focusDistance;
            depthOfField.aperture.value = aperture;
            depthOfField.focalLength.value = focalLength;
        }
    }

    private void ApplyColorAdjustments(float postExposure, Color colorFilter, float saturation)
    {
        if (colorAdjustments != null)
        {
            EnableColorAdjustments();
            colorAdjustments.postExposure.value = postExposure;
            colorAdjustments.colorFilter.value = colorFilter;
            colorAdjustments.saturation.value = saturation;
        }
    }

    private void EnableDepthOfField()
    {
        if (depthOfField != null)
        {
            depthOfField.active = true;
        }
    }

    private void DisableDepthOfField()
    {
        if (depthOfField != null)
        {
            depthOfField.active = false;
        }
    }

    private void EnableColorAdjustments()
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.active = true;
        }
    }

    private void DisableColorAdjustments()
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.active = false;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.Stop(); // Stop any currently playing audio
            audioSource.clip = clip;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is missing.");
        }
    }
}
