using Unity.VisualScripting;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] Animator PlayerAnimator;
    [SerializeField] GameObject ScoreManager;
    [SerializeField] GameObject GameManager;
    [SerializeField] float collisionCooldown = 0.5f; // Cooldown duration in seconds
    Player Player;
    const string HitString = "Hit";
    float cooldownTimer = 0f; // Timer to track cooldown

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = gameObject.GetComponent<Player>();
        
    }

    // Update is called once per frame
    void Update()
    {
        cooldownTimer += Time.deltaTime; // Decrease the cooldown timer
    }

    void OnCollisionEnter(Collision Other)
    {
        switch (Other.gameObject.tag)
        {
            case "Obstacle":
                if (cooldownTimer < collisionCooldown)
                {
                    // Still in cooldown, ignore the collision
                    return;
                }
                //Debug.Log(Other.gameObject.name);
                PlayerAnimator.SetTrigger(HitString);
                cooldownTimer = 0f; // Reset the cooldown timer 
                break;

            case "Pickup":
        
                
                break;

            case "Coin":
                bool isGameOver = GameManager.GetComponent<GameManager>().GetGameOver();
                if (!isGameOver)
                {
                    Player.UpdateScore(5);
                    ScoreManager.GetComponent<ScoreManager>().UpdateScoreboard(Player.GetScore());
                }
                
                break;

            default:

                break;
        }
        
    }
}
