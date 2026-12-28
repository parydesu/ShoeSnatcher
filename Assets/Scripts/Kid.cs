using System.Collections;
using UnityEngine;

// روی آبجکت Player هر بچه
public class Kid : MonoBehaviour
{
    public enum FootState { Ready, Attacking, PullingBack }

    [Header("Identity")]
    public bool isHuman = false;

    [Header("References")]
    public GameConfig gameConfig;
    public Animator animator;            // آبجکت مدل
    public GameObject leftShoeModel;
    public GameObject rightShoeModel;
    public Material goldenMaterial;
    public HealthBarUI healthBar;

    [Header("Runtime")]
    public float currentHealth = 100f;
    public bool isEliminated = false;
    public bool hasGoldenShoes = false;
    public int goldenShoesOwned = 0;     // کفش‌های دزدیده‌شده
    public int normalShoesOwned = 0;
    public FootState leftFootState = FootState.Ready;
    public FootState rightFootState = FootState.Ready;

    public string DisplayName =>
        isHuman ? "YOU" : (transform.parent != null ? transform.parent.name : name);

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    public bool Kick(bool isRightFoot) => UseFoot(isRightFoot, FootState.Attacking, "Kick", gameConfig.attackCooldown);
    public bool Push(bool isRightFoot) => UseFoot(isRightFoot, FootState.Attacking, "Push", gameConfig.attackCooldown);
    public bool PullBack(bool isRightFoot) => UseFoot(isRightFoot, FootState.PullingBack, "Pull", gameConfig.pullBackDuration);

    private bool UseFoot(bool isRightFoot, FootState state, string trigger, float duration)
    {
        if (isEliminated) return false;
        if ((isRightFoot ? rightFootState : leftFootState) != FootState.Ready) return false;

        SetFoot(isRightFoot, state);
        animator.SetTrigger(trigger + (isRightFoot ? "R" : "L"));
        StartCoroutine(ResetFoot(isRightFoot, duration));
        return true;
    }

    private IEnumerator ResetFoot(bool isRightFoot, float delay)
    {
        yield return new WaitForSeconds(delay);
        SetFoot(isRightFoot, FootState.Ready);
    }

    private void SetFoot(bool isRightFoot, FootState state)
    {
        if (isRightFoot) rightFootState = state;
        else leftFootState = state;
    }

    public void TakeDamage(float amount)
    {
        if (isEliminated) return;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        UpdateBar();
        animator.SetTrigger("Hit");
    }

    public void RefillHealth()
    {
        currentHealth = 100f;
        UpdateBar();
    }

    private void UpdateBar()
    {
        if (healthBar != null) healthBar.UpdateBar(currentHealth / 100f);
    }

    public void GiveGoldenShoes()
    {
        hasGoldenShoes = true;
        Paint(leftShoeModel);
        Paint(rightShoeModel);
    }

    private void Paint(GameObject shoe)
    {
        if (shoe == null || goldenMaterial == null) return;
        foreach (Renderer r in shoe.GetComponentsInChildren<Renderer>())
            r.sharedMaterial = goldenMaterial;
    }

    public void Eliminate(bool fall)
    {
        isEliminated = true;
        StopAllCoroutines();
        // فقط مدل و نوار مخفی می‌شن تا دوربین بازیکن روشن بمونه
        if (healthBar != null) healthBar.gameObject.SetActive(false);

        if (fall)
        {
            animator.SetTrigger("Fall");
            StartCoroutine(HideAfter(1.8f));
        }
        else animator.gameObject.SetActive(false);
    }

    private IEnumerator HideAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        animator.gameObject.SetActive(false);
    }
}
