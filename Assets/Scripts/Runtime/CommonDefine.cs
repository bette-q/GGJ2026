using System;

/// <summary>
/// Event Define
/// </summary>
public class EventKey
{
    public const string EnergyChange = "EnergyChange";
    public const string GameStart = "GameStart";
    public const string GameEnd = "GameEnd";

    public const string NpcSwitchMask = "NpcSwitchMask";
    public const string PlayerSwitchMask = "PlayerSwitchMask";
    public const string MaskMatchType = "MaskMatchType";
}

public enum GameState
{
    None,
    BeforeGameStart,
    Gameplay,
    GameOver,
}


public enum MaskMatchType
{
    Miss,
    Perfect,
    Good,
}

public enum PlayerMaskType
{
    Mask1,
    Mask2,
    Mask3,
}

public static class Extensions
{
    public static PlayerMaskType RandomOne()
    {
        var values = (PlayerMaskType[])Enum.GetValues(typeof(PlayerMaskType));
        return values[UnityEngine.Random.Range(0, values.Length)];
    }

    public static string GetMaskName(this PlayerMaskType type, bool isLeft)
    {
        var str = isLeft ? "Left" : "Right";
        return type switch
        {
            PlayerMaskType.Mask1 => $"Mask1_{str}",
            PlayerMaskType.Mask2 => $"Mask2_{str}",
            _ => $"Mask3_{str}"
        };
    }
}

public interface IMask
{
    public PlayerMaskType GetMaskType();
}