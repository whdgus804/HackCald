using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreCountUI;
    private void OnEnable()
    {
        scoreCountUI.text=GameManager.Instance.TrunManager.playerCore.Jems.ToString();
    }
    public void SetSCore(int score)
    {
        scoreCountUI.text = score.ToString();
    }
    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
    public void Quit()
    {
        Application.Quit();
    }
}
