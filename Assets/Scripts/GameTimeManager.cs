using UnityEngine;
using System;
using TMPro;

public class GameTimeManager : MonoBehaviour
{
    public static GameTimeManager Instance { get; private set; }

    public DateTime currentTime; // czas w grze
    public float timeMultiplier = 60f; // ile sekund gry mija w 1 sekundê realn¹ (tu: 60 = minuta na sekundê)
    private float timeScale = 2f;      // mno¿nik prêdkoœci (1x, 2x, 4x, 0 = pauza)
    private float previousScale = 0f;
    public TextMeshProUGUI timeDisplay; // UI do wyœwietlania czasu
    public string timeSpeed ="||";
    public float GameDeltaTime { get; private set; }
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // ustaw start gry np. na 1 stycznia 2025 08:00
        currentTime = new DateTime(2025, 1, 1, 8, 0, 0);
        timeSpeed = "||";
        timeScale = 0f;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime * timeMultiplier * timeScale;
        currentTime = currentTime.AddSeconds(deltaTime);
        timeDisplay.text = currentTime.ToString("dd.MM.yyyy HH:mm") + " " + timeSpeed;
        GameDeltaTime = Time.deltaTime * timeScale * timeMultiplier;
    }

    public void Pause()
    {
        if (timeScale == 0f) 
        { 
            timeScale = previousScale; 
            if(timeScale == 4f) timeSpeed = ">";
            else if (timeScale == 10f) timeSpeed = ">>";
            else if (timeScale == 30f) timeSpeed = ">>>";
        }
        else
        {
            timeScale = 0f;
            timeSpeed = "||";
        }
    }

    public void PlayNormal()
    {
        previousScale = timeScale;
        timeScale = 4f;
        timeSpeed = ">";
    }

    public void Play2x()
    {
        previousScale = timeScale;
        timeScale = 10f;
        timeSpeed = ">>";
    }

    public void Play4x()
    {
        previousScale = timeScale;
        timeScale = 40f;
        timeSpeed = ">>>";
    }

    public string GetTimeString()
    {
        return currentTime.ToString("dd.MM.yyyy HH:mm");
    }
}
