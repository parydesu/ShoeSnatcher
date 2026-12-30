using System.Collections;
using UnityEngine;

// روی آبجکت Player هر بچه
public class Kid : MonoBehaviour {
    public enum FootState { Ready, Attacking, PullingBack }

    [Header("Identity")]
    public bool isHuman = false;

    [Header("References")]
    public GameConfig gameConfig;
    public Animator animator;            // آبجکت مدل
    public GameObject leftShoeModel;
    public GameObject rightShoeModel;
    public HealthBarUI healthBar;

    [Header("Turning")]
    public float turnSpeed = 600f;        // درجه بر ثانیه
    public float turnDuration = 1f;       // زمان رو به هدف موندن موقع لگد
    public float pushTurnDuration = 2.5f; // زمان رو به هدف موندن موقع هل
    public float turnOffsetRight = 0f;
    public float turnOffsetLeft = 0f;

    private Transform faceTarget;
    private float faceUntil;
    private float faceOffset;
    private float yaw;
    private Quaternion modelBaseRotation;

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

    private void Awake() {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        modelBaseRotation = animator.transform.localRotation;
    }

    private void LateUpdate() {
        // موقع افتادن، جهت مدل تغییر نکنه
        if (!isEliminated) {
            float wanted = 0f;
            if (faceTarget != null && Time.time < faceUntil) {
                Vector3 dir = faceTarget.position - transform.position;
                dir.y = 0f;
                wanted = Vector3.SignedAngle(transform.forward, dir, Vector3.up) + faceOffset;
            }
            yaw = Mathf.MoveTowardsAngle(yaw, wanted, turnSpeed * Time.deltaTime);
        }
        animator.transform.localRotation = Quaternion.Euler(0f, yaw, 0f) * modelBaseRotation;
    }

    public void FaceTarget(Transform target, bool isRightFoot, bool isPush) {
        faceTarget = target;
        faceUntil = Time.time + (isPush ? pushTurnDuration : turnDuration);
        faceOffset = isRightFoot ? turnOffsetRight : turnOffsetLeft;
    }

    public bool Kick(bool isRightFoot) => UseFoot(isRightFoot, FootState.Attacking, "Kick", gameConfig.attackCooldown);
    public bool Push(bool isRightFoot) => UseFoot(isRightFoot, FootState.Attacking, "Push", gameConfig.attackCooldown);
    public bool PullBack(bool isRightFoot) => UseFoot(isRightFoot, FootState.PullingBack, "Pull", gameConfig.pullBackDuration);

    private bool UseFoot(bool isRightFoot, FootState state, string trigger, float duration) {
        if (isEliminated) return false;
        if ((isRightFoot ? rightFootState : leftFootState) != FootState.Ready) return false;

        SetFoot(isRightFoot, state);
        animator.SetTrigger(trigger + (isRightFoot ? "R" : "L"));
        StartCoroutine(ResetFoot(isRightFoot, duration));
        return true;
    }

    private IEnumerator ResetFoot(bool isRightFoot, float delay) {
        yield return new WaitForSeconds(delay);
        SetFoot(isRightFoot, FootState.Ready);
    }

    private void SetFoot(bool isRightFoot, FootState state) {
        if (isRightFoot) rightFootState = state;
        else leftFootState = state;
    }

    public void TakeDamage(float amount) {
        if (isEliminated) return;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        UpdateBar();
        animator.SetTrigger("Hit");
    }

    public void RefillHealth() {
        currentHealth = 100f;
        UpdateBar();
    }

    private void UpdateBar() {
        if (healthBar != null) healthBar.UpdateBar(currentHealth / 100f);
    }

    public ShoeDesign Shoes { get; private set; }

    public void WearShoes(ShoeDesign design) {
        if (design == null) return;
        Shoes = design;
        Replace(leftShoeModel, design.left);
        Replace(rightShoeModel, design.right);
    }

    // leftShoeModel و rightShoeModel همون جاکفشی‌ها هستن
    private void Replace(GameObject holder, GameObject prefab) {
        if (holder == null) return;
        foreach (Transform child in holder.transform) {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        if (prefab != null) Instantiate(prefab, holder.transform, false);
    }

    // کفش طلایی همون مدل مخصوص برنده؛ رنگی عوض نمی‌شه
    public void GiveGoldenShoes(ShoeDesign golden) {
        hasGoldenShoes = true;
        WearShoes(golden);
    }

    public void Eliminate(bool fall) {
        isEliminated = true;
        StopAllCoroutines();
        // فقط مدل و نوار مخفی می‌شن تا دوربین بازیکن روشن بمونه
        if (healthBar != null) healthBar.gameObject.SetActive(false);

        if (fall) {
            animator.SetTrigger("Fall");
            StartCoroutine(HideAfter(1.8f));
        } else animator.gameObject.SetActive(false);
    }

    private IEnumerator HideAfter(float delay) {
        yield return new WaitForSeconds(delay);
        animator.gameObject.SetActive(false);
    }
}