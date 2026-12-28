using System.Collections;
using UnityEngine;

// روی Player هر بچه؛ برای بازیکن انسان خودش غیرفعال می‌شه
public class NPCBrain : MonoBehaviour
{
    private Kid myKid;
    private CombatManager combatManager;
    private GameManager gameManager;

    void Start()
    {
        // پریفب نمی‌تونه به آبجکت صحنه وصل باشه، پس خودش پیداشون می‌کنه
        myKid = GetComponent<Kid>();
        combatManager = FindObjectOfType<CombatManager>();
        gameManager = FindObjectOfType<GameManager>();

        if (!myKid.isHuman) StartCoroutine(Think());
    }

    IEnumerator Think()
    {
        GameConfig config = myKid.gameConfig;
        while (!myKid.isEliminated)
        {
            yield return new WaitForSeconds(Random.Range(config.npcMinDelay, config.npcMaxDelay));
            if (myKid.isEliminated || gameManager.currentState != GameState.Playing) continue;

            bool isRight = Random.value > 0.5f;
            float roll = Random.value;

            if (roll < config.npcPushChance)
            {
                if (myKid.Push(isRight)) combatManager.ExecuteAttack(myKid, isRight, true);
            }
            else if (roll < config.npcPushChance + config.npcPullBackChance)
            {
                myKid.PullBack(isRight);
            }
            else if (myKid.Kick(isRight))
            {
                combatManager.ExecuteAttack(myKid, isRight);
            }
        }
    }
}
