using TMPro;
using UnityEngine;

public class LandingPadVisual : MonoBehaviour
{
    [SerializeField] private TextMeshPro scoreMultiplierTextMesh;



    private void Awake()
    {
        // Try to find LandingPad on this object OR its parent
        LandingPad landingPad = GetComponentInParent<LandingPad>();

        // Safety check: Only update text if BOTH the script and the text mesh were found
        if (landingPad != null && scoreMultiplierTextMesh != null)
        {
            scoreMultiplierTextMesh.text = "x" + landingPad.GetScoreMultiplier();
        }
        else
        {
            Debug.LogWarning("LandingPadVisual is missing a reference! Check if LandingPad script is on the parent.");
        }
    }

}
