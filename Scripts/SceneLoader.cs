using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    // This is the 'Scene' definition the error says is missing
    public enum Scene
    {
        MainMenuScene,
        GameScene,
    }

    // This is the 'Load' definition the error says is missing
    public static void Load(Scene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }
}