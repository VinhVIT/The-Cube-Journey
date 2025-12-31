using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using System;
using UnityEngine.UI;

public class GameViewUI : MonoBehaviour
{
    public static event Action OnRestart;
    [SerializeField] private TextMeshProUGUI numberOfStepsTxt;
    [SerializeField] private Button resetButton;

    private void Start()
    {
        numberOfStepsTxt.text = LevelManager.GetMovesRemaining().ToString();
    }

    private void Update()
    {
        numberOfStepsTxt.text = LevelManager.GetMovesRemaining().ToString();
        if (TutorialManager.Instance != null)
        {
            resetButton.interactable = !TutorialManager.Instance.IsTutorialActive();
        }
    }
    public async void ResetLevel()
    {
        OnRestart?.Invoke();
        await Task.Delay(TimeSpan.FromSeconds(LevelManager.GetTimeBeforeRestart()));
        SceneManager.LoadScene(LevelManager.GetSceneName());
    }
}
