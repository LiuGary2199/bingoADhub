using System;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

/// <summary>
/// 初始化所有Unity 游戏服务
/// </summary>
public class TheatricalUGS : MonoBehaviour
{
    public static TheatricalUGS Instance;
[UnityEngine.Serialization.FormerlySerializedAs("environment")]    
    public string Refreshment= "production";

    private bool hasFlue= false;

    void Start()
    {
        Instance = this;
    }

    public async void Theatrical() {
        try
        {
            if (!hasFlue)
            {
                var options = new InitializationOptions().SetEnvironmentName(Refreshment);
                await UnityServices.InitializeAsync(options);
                hasFlue = true;
            }
        }
        catch (Exception exception)
        {
            // An error occurred during initialization.
            Debug.LogError(exception.Message);
        }
    }
}
