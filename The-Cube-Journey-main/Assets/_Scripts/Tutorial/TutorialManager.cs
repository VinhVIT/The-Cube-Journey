using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;
    [SerializeField] private GameObject controlTutorial;
    [SerializeField] private GameObject destinateTutorial;
    [SerializeField] private GameObject stepTutorial;
    private bool isTutorialActive = false;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        Invoke("StartTutorial", 1.25f);
        isTutorialActive = true;
    }
    private void StartTutorial()
    {
        controlTutorial.SetActive(true);
        Time.timeScale = 0f;
    }
    public void ResetTimeScale()
    {
        Time.timeScale = 1f;
        isTutorialActive = false;
    }
    public void TriggerDestinationTutorial()
    {
        destinateTutorial.SetActive(true);
    }
    public void TriggerStepTutorial()
    {
        int moveRemain = LevelManager.GetMovesRemaining() + 1;
        LevelManager.SetMovesRemaining(moveRemain);
        stepTutorial.SetActive(true);
        Time.timeScale = 0f;
    }
    public bool IsTutorialActive() => isTutorialActive;
}
