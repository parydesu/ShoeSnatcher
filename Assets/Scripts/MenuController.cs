using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// دکمه‌های منو؛ توی هر دو صحنه
public class MenuController : MonoBehaviour
{
    public string menuScene = "MainMenu";
    public string gameScene = "Arena";

    public void StartGame() => StartCoroutine(Load(gameScene));
    public void OpenMainMenu() => StartCoroutine(Load(menuScene));
    public void Restart() => StartCoroutine(Load(SceneManager.GetActiveScene().name));
    public void Quit() => Application.Quit();

    // کمی صبر می‌کنه تا صدای کلیک شنیده بشه
    private IEnumerator Load(string scene)
    {
        AudioManager.PlayClick();
        yield return new WaitForSeconds(0.25f);
        SceneManager.LoadScene(scene);
    }
}
