using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public Kid playerKid;
    public Slider playerHealthSlider;
    public GameObject leftButtons;
    public GameObject rightButtons;

    void Update()
    {
        playerHealthSlider.normalizedValue = playerKid.currentHealth / 100f;

        if (playerKid.isEliminated)
        {
            playerHealthSlider.gameObject.SetActive(false);
            leftButtons.SetActive(false);
            rightButtons.SetActive(false);
        }
    }
}
