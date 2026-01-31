using System;
using System.Linq;

/// <summary>
/// Event Define
/// </summary>
public class EventKey
{
    public const string EnergyChange = "EnergyChange";
    public const string GameStart = "GameStart";
    public const string GameEnd = "GameEnd";

    public const string NpcSwitchMask = "NpcSwitchMask";
    public const string NpcSwitchMaskRequest = "NpcSwitchMaskRequest";
    public const string NpcStopMove = "NpcStopMove";
    public const string PlayerSwitchMask1 = "PlayerSwitchMask1";
    public const string PlayerSwitchMask2 = "PlayerSwitchMask2";
    public const string MaskMatchType = "MaskMatchType";

    public const string ChangeMusicTempo = "changeMusicTempo";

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
    // public static PlayerMaskType RandomOne()
    // {
    //     var curMask = GameManager.NpcManager.NormalNpc.GetMaskType();
    //     var values = (PlayerMaskType[])Enum.GetValues(typeof(PlayerMaskType));
    //     var availableMasks = values.Where(mask => mask != curMask).ToArray();
    //     return availableMasks[UnityEngine.Random.Range(0, availableMasks.Length)];
    // }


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
