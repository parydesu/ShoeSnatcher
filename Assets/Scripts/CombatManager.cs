using System.Collections;
using UnityEngine;

public class CombatManager : MonoBehaviour {
    public GameConfig gameConfig;
    public SpawnManager spawnManager;
    public GameManager gameManager;
    public PushDragController pushDragController;
    public TargetIndicator targetIndicator;

    public void ExecuteAttack(Kid attacker, bool isRightFoot, bool isPushAttack = false) {
        if (gameManager.currentState != GameState.Playing) return;

        Kid target = isRightFoot ? spawnManager.GetRightNeighbor(attacker) : spawnManager.GetLeftNeighbor(attacker);
        if (target == null) return;

        attacker.FaceTarget(target.transform, isRightFoot, isPushAttack);

        // مثلث فقط برای حمله‌های بازیکن
        if (attacker.isHuman && targetIndicator != null) targetIndicator.Show(target);

        StartCoroutine(Hit(attacker, target, isRightFoot, isPushAttack));
    }

    private IEnumerator Hit(Kid attacker, Kid target, bool isRightFoot, bool isPush) {
        yield return new WaitForSeconds(gameConfig.hitDelay);

        if (gameManager.currentState != GameState.Playing || attacker.isEliminated || target.isEliminated) yield break;

        // رو به هم وایسادن، پس پای مقابل هدف چک می‌شه
        Kid.FootState targetFoot = isRightFoot ? target.leftFootState : target.rightFootState;
        // صدای درگیری‌های بقیه آروم‌تره
        float volume = attacker.isHuman || target.isHuman ? 1f : 0.25f;

        if (targetFoot == Kid.FootState.PullingBack) {
            AudioManager.Play(Sfx.Miss, volume);
            yield break;
        }
        AudioManager.Play(isPush ? Sfx.Push : Sfx.Kick, volume);

        if (isPush) {
            if (target.isHuman) pushDragController.StartPushDefense(attacker);
            else if (Random.value > gameConfig.npcPushDefenseChance) Eliminate(target, attacker, true);
            yield break;
        }

        target.TakeDamage(Damage(attacker, target));
        if (target.currentHealth <= 0f) Eliminate(target, attacker);
    }

    private float Damage(Kid attacker, Kid target) {
        if (attacker.hasGoldenShoes)
            return target.hasGoldenShoes ? gameConfig.damageGoldenToGolden : gameConfig.damageGoldenToNormal;
        return target.hasGoldenShoes ? gameConfig.damageNormalToGolden : gameConfig.damageNormalToNormal;
    }

    public void Eliminate(Kid loser, Kid attacker, bool fall = false) {
        if (loser.isEliminated) return;

        if (attacker != null && !attacker.isEliminated) {
            if (loser.hasGoldenShoes) {
                attacker.goldenShoesOwned++;
                attacker.GiveGoldenShoes(loser.Shoes);
            } else {
                attacker.normalShoesOwned++;
                // کسی که کفش طلایی داره، طلایی رو درنمیاره
                if (!attacker.hasGoldenShoes) attacker.WearShoes(loser.Shoes);
            }

            attacker.RefillHealth();
            AudioManager.Play(loser.hasGoldenShoes ? Sfx.GoldSteal : Sfx.Steal, attacker.isHuman ? 1f : 0.4f);
        }

        loser.Eliminate(fall);
        gameManager.HandleElimination(loser);
    }
}