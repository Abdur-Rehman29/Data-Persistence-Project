using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUI : MonoBehaviour
{
    public TMP_InputField _inputName;
    public TextMeshProUGUI _bestScoreText;

    private void Start()
    {
        // Display the loaded high score immediately
        if (DataManager.Instance != null)
        {
            _bestScoreText.text = $"Best Score : {DataManager.Instance._bestPlayerName} : {DataManager.Instance._highScore}";
        }
    }

    public void StartBtnClicked()
    {
        // Save the current player's name to the Singleton before switching scenes
        DataManager.Instance._currentPlayerName = _inputName.text;
        SceneManager.LoadScene("Main");
    }

    public void Quit()
    {
        // Conditional Compiling 
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
