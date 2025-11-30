using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] Minefield minefield;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] Text gameOverText;
    [SerializeField] Button restartButton;

    private void Start()
    {
        // Скрываем панель в начале игры
        gameOverPanel.SetActive(false);

        // Настраиваем кнопку рестарта
        restartButton.onClick.AddListener(RestartGame);
    }

    public void ShowGameOver(bool isWin)
    {
        gameOverPanel.SetActive(true);
        gameOverText.text = isWin ? "You Win!" : "You Lose...";

        // Блокируем ввод в игре
        FindObjectOfType<PlayerInput>().SetActive(false);
    }

    private void RestartGame()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneIndex);
    }
}