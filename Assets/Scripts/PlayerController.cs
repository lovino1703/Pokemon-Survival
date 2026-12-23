using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;

    [SerializeField] private float movespeed;
    public Vector3 playerMoveDirection;
    public float playerMaxHealth;
    public float playerHealth;

    public int experience;
    public int currentLevel;
    public int maxLevel;
    public List<int> playerLevels;

    private bool isImmune;
    public Weapon activeWeapon;
    [SerializeField] private float immunityDuration;
    [SerializeField] private float immunityTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        for (int i = playerLevels.Count; i < maxLevel; i++)
        {
            playerLevels.Add(Mathf.CeilToInt(playerLevels[playerLevels.Count-1] * 1.1f + 15));
        }
        playerHealth = playerMaxHealth;
        UIController.Instance.UpdateHealthSlider();
        UIController.Instance.UpdateExpSlider();
    }
    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        playerMoveDirection = new Vector2 (inputX, inputY).normalized;

        animator.SetFloat("MoveX",inputX);
        animator.SetFloat("MoveY",inputY);

        if(playerMoveDirection == Vector3.zero)
        {
            animator.SetBool("IsMoving",false);
        }
        else
        {
            animator.SetBool("IsMoving", true);
        }

        if (immunityTimer > 0)
        {
            immunityTimer -= Time.deltaTime;
        } else
        {
            isImmune = false;
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(playerMoveDirection.x * movespeed, playerMoveDirection.y * movespeed);

    }

    public void TakeDamage (float damage)
    {
        if (!isImmune)
        {
            isImmune = true;
            immunityTimer = immunityDuration;
            playerHealth -= damage;
            UIController.Instance.UpdateHealthSlider();
            if (playerHealth <= 0)
            {
                gameObject.SetActive(false);
                GameManager.Instance.GameOver();
            }
        }
    }

    public void GetExperience(int expToGet)
    {
        experience += expToGet;
        UIController.Instance.UpdateExpSlider();
        if(experience >= playerLevels[currentLevel - 1])
        {
            LevelUp();
        } 
    }

    public void LevelUp()
    {
        experience -= playerLevels[currentLevel -1];
        currentLevel++;
        UIController.Instance.UpdateExpSlider();
        UIController.Instance.levelUpBtns[0].ActivateButton(activeWeapon);
        UIController.Instance.LevelUpPanelOpen();
    }
}
