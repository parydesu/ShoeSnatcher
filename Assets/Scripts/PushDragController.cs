using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PushDragController : MonoBehaviour
{
    public GameConfig gameConfig;
    public GameManager gameManager;
    public CombatManager combatManager;
    public Slider pushDefenseSlider;
    public Kid playerKid;
    public TextMeshProUGUI warningText;   // بچه‌ی PushDefense

    private bool isDragging;
    private float startTime;
    private float progress;
    private Kid attacker;
    private string side, sideEnd;

    void Awake()
    {
        pushDefenseSlider.onValueChanged.AddListener(OnSliderValueChanged);
        pushDefenseSlider.gameObject.SetActive(false);
    }

    public void StartPushDefense(Kid from)
    {
        if (isDragging || gameManager.currentState != GameState.Playing) return;

        attacker = from;
        isDragging = true;
        startTime = Time.time;
        progress = 0f;
        AudioManager.Play(Sfx.PushWarning);
        pushDefenseSlider.SetValueWithoutNotify(0f);
        pushDefenseSlider.gameObject.SetActive(true);

        SpawnManager spawn = FindObjectOfType<SpawnManager>();
        side = spawn.GetLeftNeighbor(playerKid) == from ? "<< " : "";
        sideEnd = side == "" ? " >>" : "";
    }

    void Update()
    {
        if (!isDragging) return;

        float left = gameConfig.pushDefenseTime - (Time.time - startTime);
        if (warningText != null)
        {
            warningText.text = side + "PUSH! DRAG!  " + Mathf.Max(0f, left).ToString("0.0") + sideEnd;
            // چشمک زدن
            warningText.color = Mathf.PingPong(Time.time * 4f, 1f) > 0.5f ? Color.red : Color.yellow;
        }
        if (left > 0f) return;

        Cancel();
        combatManager.Eliminate(playerKid, attacker, true);
    }

    private void OnSliderValueChanged(float value)
    {
        if (!isDragging) return;

        // باید بکشه؛ کلیک مستقیم روی انتهای نوار قبول نیست
        if (value - progress > 0.3f)
        {
            pushDefenseSlider.SetValueWithoutNotify(progress);
            return;
        }
        progress = value;
        if (progress >= 0.98f) Cancel();
    }

    public void Cancel()
    {
        isDragging = false;
        pushDefenseSlider.gameObject.SetActive(false);
    }
}
