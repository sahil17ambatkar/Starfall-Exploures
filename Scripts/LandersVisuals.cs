using UnityEngine;

public class LandersVisuals : MonoBehaviour
{
    [SerializeField] private GameObject landerExplosionVfx;

    private void Start()
    {
        // Subscribing to the OnLanded event from the LanderController
        LanderController.Instance.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnLanded(object sender, LanderController.OnLandedEventArgs e)
    {
        switch (e.landingType)
        {
            case LanderController.LandingType.TooFastLanding:
            case LanderController.LandingType.TooSteepAngle:
            case LanderController.LandingType.WrongLandingArea:
                // Crash!
                if (landerExplosionVfx != null)
                {
                    Instantiate(landerExplosionVfx, transform.position, Quaternion.identity);
                }

                // Optional: Hide the lander sprite so it looks like it actually blew up
                if (TryGetComponent(out SpriteRenderer sr)) sr.enabled = false;
                break;

            case LanderController.LandingType.Success:
                // You could add a "Success" firework here later!
                break;
        }
    }
}