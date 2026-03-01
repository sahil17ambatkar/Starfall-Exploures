using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            // This now matches SceneLoader.Load and SceneLoader.Scene
            SceneLoader.Load(SceneLoader.Scene.GameScene);
        });

        quitButton.onClick.AddListener(() =>
        {
            Debug.Log("Quitting Game...");
            Application.Quit();
        });
    }
}
