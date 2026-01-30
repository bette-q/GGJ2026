using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameSetting")]
public class GameSetting : ScriptableObject
{
    [Header("Energy")] public float maxEnergy = 100f;

    [Header("Movement")] public float moveSpeed = 5f;
    public float npcMinWaitTime = 1f;
    public float npcMaxWaitTime = 4f;
    public float npcMaxSingleMovementDistance = 5f;
    public float npcMinSingleMovementDistance = 1f;

    [Header("Volume")] public float volume = 0.5f;

    [Header("Rhythm")] public float bpm = 160f;
    public float perfectWindowMs = 80f;
    public float goodWindowMs = 160f;

    [Header("Game")] public int roundDuration = 120;
    public int maxNpcCount = 30;
    public int minNpcCount = 25;
}


public static class GameSettings
{
    private static GameSetting _gameSetting;

    public static GameSetting GameSetting =>
        _gameSetting ??= Resources.Load<GameSetting>("Setting");
}