using UnityEngine;

public class FootInput : MonoBehaviour
{
    public Kid playerKid;
    public CombatManager combatManager;
    public GameManager gameManager;

    // این‌ها به OnClick دکمه‌ها وصل می‌شن
    public void OnKickLeft() => Attack(false, false);
    public void OnKickRight() => Attack(true, false);
    public void OnPushLeft() => Attack(false, true);
    public void OnPushRight() => Attack(true, true);
    public void OnPullBackLeft() { if (CanAct) playerKid.PullBack(false); }
    public void OnPullBackRight() { if (CanAct) playerKid.PullBack(true); }

    private bool CanAct => gameManager.currentState == GameState.Playing && !playerKid.isEliminated;

    private void Attack(bool isRight, bool isPush)
    {
        if (!CanAct) return;
        bool used = isPush ? playerKid.Push(isRight) : playerKid.Kick(isRight);
        if (used) combatManager.ExecuteAttack(playerKid, isRight, isPush);
    }
}
