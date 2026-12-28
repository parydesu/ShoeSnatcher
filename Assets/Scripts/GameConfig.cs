using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "ScriptableObjects/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Match")]
    public float matchDuration = 300f;
    public float circleRadius = 2f;
    public int initialGoldenShoesCount = 2;

    [Header("Damage")]
    public float damageNormalToNormal = 10f;
    public float damageNormalToGolden = 5f;
    public float damageGoldenToNormal = 15f;
    public float damageGoldenToGolden = 10f;

    [Header("Timing (seconds)")]
    public float hitDelay = 0.5f;          // فرصت عقب کشیدن پا
    public float attackCooldown = 1.5f;
    public float pullBackDuration = 1f;
    public float pushDefenseTime = 3.5f;

    [Header("NPC")]
    public float npcMinDelay = 2f;
    public float npcMaxDelay = 5f;
    [Range(0f, 1f)] public float npcPushChance = 0.15f;
    [Range(0f, 1f)] public float npcPullBackChance = 0.3f;
    [Range(0f, 1f)] public float npcPushDefenseChance = 0.85f;
}
