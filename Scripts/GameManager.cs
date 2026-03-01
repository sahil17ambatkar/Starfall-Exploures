using System;
using System.Collections;
using System.Collections.Generic; // This fixes the List<> error
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int levelNumber;
    [SerializeField] private List<GameLevel> gameLevelList;
    [SerializeField] private LanderController lander;
    private int score;
    private float time;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (lander != null)
        {
            lander.OnCoinPickup += Lander_OnCoinPickup;
            lander.OnLanded += Lander_OnLanded;
        }

        // You need to actually CALL the function for it to run!
        LoadCurrentLevel();
    } // You were missing this closing bracket for the Start method

    private void LoadCurrentLevel()
    {
        foreach (GameLevel gameLevel in gameLevelList)
        {
            if (gameLevel.GetLevelNumber() == levelNumber)
            {
                // FIX: Quaternion.identity (dot, not comma)
                GameLevel spawnedGameLevel = Instantiate(gameLevel, Vector3.zero, Quaternion.identity);

                // FIX: Use lander.transform.position (remove GetInstanceID)
                // FIX: Check spelling of GetLanderStartPosition (matches your GameLevel script)
                lander.transform.position = spawnedGameLevel.GetLanderStartPosition();
            }
        }
    }


    private void Update()
    {
        time += Time.deltaTime;
    }

    private void Lander_OnLanded(object sender, LanderController.OnLandedEventArgs e)
    {
        AddScore(e.score);

        // Instead of using Tags or Find, we use the Instance we created
        if (StattsUI.Instance != null)
        {
            StattsUI.Instance.HideUI();
        }
        else
        {
            // If the instance isn't set, this is a fallback that won't crash the game
            GameObject statsGo = GameObject.Find("Canvas/StattsUI"); // Use the actual name in Hierarchy
            if (statsGo != null) statsGo.SetActive(false);
        }
    }


    private void Lander_OnCoinPickup(object sender, EventArgs e)
    {
        AddScore(500); 
    }

    public void AddScore(int addScoreAmount)
    {
        score += addScoreAmount;
        Debug.Log("Current Score: " + score);
    }

    public int GetScore() => score;
    public float GetTime() => time;

    public void GoToNextLevel()
    {
        // FIX: Spelled 'levelNumber' correctly
        levelNumber++;
        SceneLoader.Load(SceneLoader.Scene.GameScene);
    }

    public void RetryLevel()
    {
        // FIX: Replaced comma with dot and fixed 'LoadScene' spelling
        SceneLoader.Load(SceneLoader.Scene.GameScene);
    }
}