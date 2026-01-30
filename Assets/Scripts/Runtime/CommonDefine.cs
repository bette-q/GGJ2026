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

public enum MaskMatchType
{
    Miss,
    Perfect,
    Good,
}