using TMPro;
using UnityEngine;

public class StattsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsTextMesh;

    // This makes the script accessible without 'Find'
    public static StattsUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void HideUI()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.Instance != null && LanderController.Instance != null && statsTextMesh != null)
        {
            // We removed the words "Score:" etc. here so they don't double up
            statsTextMesh.text =
                GameManager.Instance.GetScore() + "\n" +
                Mathf.Round(GameManager.Instance.GetTime()) + "\n" +
                Mathf.Round(LanderController.Instance.GetspeedX()) + "\n" +
                Mathf.Round(LanderController.Instance.GetspeedY()) + "\n" +
                Mathf.Round(LanderController.Instance.GetFuel());
        }
    }
}