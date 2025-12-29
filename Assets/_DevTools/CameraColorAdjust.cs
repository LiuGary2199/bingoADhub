using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class CameraColorAdjust : MonoBehaviour
{
    [Range(0f, 2f)]
    public float brightness = 1.0f;

    [Range(0f, 2f)]
    public float saturation = 1.0f;

    [Range(0f, 1f)]
    public float hueShift = 0.0f;

    private Material _material;

    void OnEnable()
    {
        var shader = Shader.Find("Hidden/BrightnessSaturationHue");
        if (shader == null || !shader.isSupported)
        {
            enabled = false;
            Debug.LogWarning("Shader not found or unsupported");
            return;
        }
        _material = new Material(shader);
    }

    void OnDisable()
    {
        if (_material != null)
            DestroyImmediate(_material);
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (_material == null || Application.isPlaying == false)
        {
            Graphics.Blit(source, destination);
            return;
        }

        _material.SetFloat("_Brightness", brightness);
        _material.SetFloat("_Saturation", saturation);
        _material.SetFloat("_HueShift", hueShift);

        Graphics.Blit(source, destination, _material);
    }

    void OnValidate()
    {
        // 确保数值在合理范围内
        brightness = Mathf.Clamp(brightness, 0f, 2f);
        saturation = Mathf.Clamp(saturation, 0f, 2f);
        hueShift = Mathf.Clamp(hueShift, 0f, 1f);
    }
}