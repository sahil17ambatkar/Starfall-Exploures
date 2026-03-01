using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class LanderController : MonoBehaviour
{
    public static LanderController Instance { get; private set; }

    // --- STATES ---
    public enum State { Normal, GameOver }
    private State currentState = State.Normal;

    public class OnStateChangedEventArgs : EventArgs { public State state; }
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    // --------------

    public enum LandingType { Success, WrongLandingArea, TooSteepAngle, TooFastLanding }

    public class OnLandedEventArgs : EventArgs
    {
        public LandingType landingType;
        public int score;
        public float dotVector;
        public float landingSpeed;
        public float scoreMultiplier;
    }

    public event EventHandler<OnLandedEventArgs> OnLanded;
    public event EventHandler OnUpForce, OnRightForce, OnLeftForce, OnBeforeForce, OnCoinPickup;

    private Rigidbody2D landerRigidbody2D;
    private float fuelAmount = 10f;
    private Keyboard keyboard;

    private void Awake()
    {
        Instance = this;
        landerRigidbody2D = GetComponent<Rigidbody2D>();
        keyboard = Keyboard.current;
        landerRigidbody2D.gravityScale = 0.7f; // Set your gravity here
    }

    private void FixedUpdate()
    {
        // Don't allow movement if the game is over
        if (currentState == State.GameOver) return;

        OnBeforeForce?.Invoke(this, EventArgs.Empty);

        if (fuelAmount <= 0f) return;

        if (keyboard.upArrowKey.isPressed || keyboard.leftArrowKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            fuelAmount -= 1f * Time.deltaTime;

            if (keyboard.upArrowKey.isPressed)
            {
                landerRigidbody2D.AddForce(700f * transform.up * Time.deltaTime);
                OnUpForce?.Invoke(this, EventArgs.Empty);
            }
            if (keyboard.leftArrowKey.isPressed)
            {
                landerRigidbody2D.AddTorque(100f * Time.deltaTime);
                OnLeftForce?.Invoke(this, EventArgs.Empty);
            }
            if (keyboard.rightArrowKey.isPressed)
            {
                landerRigidbody2D.AddTorque(-100f * Time.deltaTime);
                OnRightForce?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        // If game is already over, don't trigger landing logic again
        if (currentState == State.GameOver) return;

        float speed = collision2D.relativeVelocity.magnitude;
        float dot = Vector2.Dot(Vector2.up, transform.up);

        if (collision2D.gameObject.TryGetComponent(out LandingPad landingPad))
        {
            if (speed > 4f)
            {
                OnLanded?.Invoke(this, new OnLandedEventArgs { landingType = LandingType.TooFastLanding, dotVector = dot, landingSpeed = speed });
                SetState(State.GameOver);
            }
            else if (dot < .90f)
            {
                OnLanded?.Invoke(this, new OnLandedEventArgs { landingType = LandingType.TooSteepAngle, dotVector = dot, landingSpeed = speed });
                SetState(State.GameOver);
            }
            else
            {
                float angleScore = 100 * Mathf.Abs(dot - 1f) * 10f;
                float speedScore = (4f - speed) * 100;
                int finalScore = Mathf.RoundToInt((angleScore + speedScore) * landingPad.GetScoreMultiplier());

                OnLanded?.Invoke(this, new OnLandedEventArgs
                {
                    landingType = LandingType.Success,
                    score = finalScore,
                    dotVector = dot,
                    landingSpeed = speed,
                    scoreMultiplier = landingPad.GetScoreMultiplier()
                });
                SetState(State.GameOver);
            }
        }
        else
        {
            OnLanded?.Invoke(this, new OnLandedEventArgs { landingType = LandingType.WrongLandingArea, dotVector = dot, landingSpeed = speed });
            SetState(State.GameOver);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (currentState == State.GameOver) return;

        if (collision.gameObject.TryGetComponent(out FuelPickup fuelPickup))
        {
            fuelAmount += 10f;
            fuelPickup.DestroySelf();
        }
        if (collision.gameObject.TryGetComponent(out CoinPickup coinPickup))
        {
            OnCoinPickup?.Invoke(this, EventArgs.Empty);
            coinPickup.DestroySelf();
        }
    }

    private void SetState(State newState)
    {
        this.currentState = newState;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = newState });
    }

    public float GetFuel() => fuelAmount;
    public float GetspeedX() => landerRigidbody2D.linearVelocity.x;
    public float GetspeedY() => landerRigidbody2D.linearVelocity.y;
}