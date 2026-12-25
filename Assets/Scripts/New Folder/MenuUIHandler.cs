using UnityEngine;
using TMPro;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField PlayerNameInputField;
    public TMP_Text HighScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(MenuManager.Instance.highScorePlayerName != null)
        {
            HighScoreText.text = $"Best Score : {MenuManager.Instance.highScorePlayerName} : {MenuManager.Instance.highScore}";
        }
    }

    public void StartNew()
    {
        MenuManager.Instance.SetCurrentPlayerName(PlayerNameInputField.text);
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
