using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class PlayerUI
{
    public GameObject playerRoot;
    public Button stopButton;
    public TMP_Text resultText;
    public GameObject centerPanel;
    public TMP_Text targetText;
    public TMP_Text timerText;
    public GameObject winnerPanel;
}

public class MobileTimerGame : MonoBehaviour
{
    [Header("1. Mode Selection UI")]
    public GameObject modeSelectionPanel;
    public Button btn2Players;
    public Button btn3Players;
    public Button btn4Players;

    [Header("2. Players Data (Size = 4)")]
    public PlayerUI[] players = new PlayerUI[4];

    [Header("3. Control Buttons")]
    public Button startButton;
    public Button restartButton;

    [Header("4. Audio Settings")]
    public AudioSource audioSource;
    public AudioClip startSound;
    public AudioClip clickSound;
    public AudioClip hideSound;
    public AudioClip winSound;
    public AudioClip restartSound;

    [Header("5. Settings")]
    public float minTargetTime = 5f;
    public float maxTargetTime = 12f;
    public float targetDisplayDuration = 2f;
    public float hideTimerAt = 3f;

    private int activePlayerCount = 2;
    private float targetTime;
    private float currentTime;
    private bool isGameRunning = false;
    private bool isTimerStarted = false;

    private float[] playerStoppedTimes = new float[4];
    private bool[] playerHasStopped = new bool[4];

    void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (btn2Players != null) btn2Players.onClick.AddListener(() => SelectMode(2));
        if (btn3Players != null) btn3Players.onClick.AddListener(() => SelectMode(3));
        if (btn4Players != null) btn4Players.onClick.AddListener(() => SelectMode(4));

        for (int i = 0; i < players.Length; i++)
        {
            int index = i;
            if (players[i] != null && players[i].stopButton != null)
            {
                players[i].stopButton.onClick.AddListener(() => OnPlayerStop(index));
            }
        }

        if (startButton != null) startButton.onClick.AddListener(StartGame);
        if (restartButton != null) restartButton.onClick.AddListener(ResetToMenu);

        ResetToMenu();
    }

    public void ResetToMenu()
    {
        StopAllCoroutines();
        isGameRunning = false;
        isTimerStarted = false;

        if (modeSelectionPanel != null) modeSelectionPanel.SetActive(true);
        if (startButton != null) startButton.gameObject.SetActive(false);
        if (restartButton != null) restartButton.gameObject.SetActive(false);

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null && players[i].playerRoot != null)
                players[i].playerRoot.SetActive(false);
        }
    }

    public void SelectMode(int count)
    {
        PlaySound(clickSound);
        activePlayerCount = count;

        if (modeSelectionPanel != null) modeSelectionPanel.SetActive(false);
        if (startButton != null) startButton.gameObject.SetActive(true);

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null && players[i].playerRoot != null)
            {
                players[i].playerRoot.SetActive(i < activePlayerCount);
            }
        }

        ResetRoundUI();
    }

    void ResetRoundUI()
    {
        for (int i = 0; i < activePlayerCount; i++)
        {
            playerHasStopped[i] = false;
            playerStoppedTimes[i] = -1f;

            if (players[i] == null) continue;

            if (players[i].resultText != null) players[i].resultText.text = "STOP";
            if (players[i].stopButton != null) players[i].stopButton.interactable = false;
            if (players[i].winnerPanel != null) players[i].winnerPanel.SetActive(false);
            
            if (players[i].centerPanel != null) players[i].centerPanel.SetActive(false);
            if (players[i].targetText != null) players[i].targetText.gameObject.SetActive(false);
            if (players[i].timerText != null) players[i].timerText.gameObject.SetActive(false);
        }
    }

    public void StartGame()
    {
        PlaySound(startSound);
        if (startButton != null) startButton.gameObject.SetActive(false);
        StartCoroutine(RunGameRoutine());
    }

    IEnumerator RunGameRoutine()
    {
        targetTime = Mathf.Round(Random.Range(minTargetTime, maxTargetTime) * 100f) / 100f;
        currentTime = 0f;
        ResetRoundUI();

        string targetStr = "Target: " + targetTime.ToString("F2") + "s";
        for (int i = 0; i < activePlayerCount; i++)
        {
            if (players[i] != null)
            {
                if (players[i].centerPanel != null) players[i].centerPanel.SetActive(true);
                if (players[i].targetText != null)
                {
                    players[i].targetText.text = targetStr;
                    players[i].targetText.gameObject.SetActive(true);
                }
            }
        }

        yield return new WaitForSeconds(targetDisplayDuration);

        for (int i = 0; i < activePlayerCount; i++)
        {
            if (players[i] != null)
            {
                if (players[i].targetText != null) players[i].targetText.gameObject.SetActive(false);

                if (players[i].timerText != null)
                {
                    players[i].timerText.text = "0.00";
                    players[i].timerText.gameObject.SetActive(true);
                }

                if (players[i].stopButton != null) players[i].stopButton.interactable = true;
            }
        }

        isGameRunning = true;
        isTimerStarted = true;
    }

    void Update()
    {
        if (!isGameRunning || !isTimerStarted) return;

        currentTime += Time.deltaTime;

        if (currentTime < hideTimerAt)
        {
            string timeStr = currentTime.ToString("F2");
            for (int i = 0; i < activePlayerCount; i++)
            {
                if (players[i]?.timerText != null) players[i].timerText.text = timeStr;
            }
        }
        else
        {
            if (players[0]?.centerPanel != null && players[0].centerPanel.activeSelf)
            {
                for (int i = 0; i < activePlayerCount; i++)
                {
                    if (players[i]?.centerPanel != null) players[i].centerPanel.SetActive(false);
                }
                PlaySound(hideSound);
            }
        }
    }

    void OnPlayerStop(int index)
    {
        if (isGameRunning && index < activePlayerCount && !playerHasStopped[index])
        {
            PlaySound(clickSound);
            playerHasStopped[index] = true;
            playerStoppedTimes[index] = currentTime;

            if (players[index]?.resultText != null) players[index].resultText.text = "READY";
            if (players[index]?.stopButton != null) players[index].stopButton.interactable = false;

            bool allStopped = true;
            for (int i = 0; i < activePlayerCount; i++)
            {
                if (!playerHasStopped[i]) allStopped = false;
            }

            if (allStopped) FinishGame();
        }
    }

    void FinishGame()
    {
        isGameRunning = false;

        for (int i = 0; i < activePlayerCount; i++)
        {
            if (players[i] != null)
            {
                if (players[i].resultText != null)
                    players[i].resultText.text = playerStoppedTimes[i].ToString("F2") + "s";

                if (players[i].centerPanel != null) players[i].centerPanel.SetActive(true);

                if (players[i].targetText != null)
                {
                    players[i].targetText.text = "Target: " + targetTime.ToString("F2") + "s";
                    players[i].targetText.gameObject.SetActive(true);
                }

                if (players[i].timerText != null)
                {
                    players[i].timerText.gameObject.SetActive(false);
                }
            }
        }

        PlaySound(winSound);

        float minDiff = float.MaxValue;
        for (int i = 0; i < activePlayerCount; i++)
        {
            float diff = Mathf.Abs(targetTime - playerStoppedTimes[i]);
            if (diff < minDiff) minDiff = diff;
        }

        for (int i = 0; i < activePlayerCount; i++)
        {
            float diff = Mathf.Abs(targetTime - playerStoppedTimes[i]);
            if (Mathf.Approximately(diff, minDiff))
            {
                if (players[i]?.winnerPanel != null) players[i].winnerPanel.SetActive(true);
            }
        }

        if (restartButton != null) restartButton.gameObject.SetActive(true);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }
}