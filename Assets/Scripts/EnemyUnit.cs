using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class EnemyUnit : MonoBehaviour, IInteractable
{
    private int EnemyMaxHealth = 24;
    public int CurrentEHealth = 0;
    public Weapon activeWeapon;
    private bool broken = false;

    public bool PlayerAttackOver = false;

    private Weapon CurrentWeapon;

    public PlayerUnit Player;
    public UIManager UI;
    [SerializeField] public bool armored = false;
    private bool brokenAttacked = false;
    [SerializeField] private TextMeshProUGUI EnemyTextComponent;

    public int Damage = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentEHealth = EnemyMaxHealth;
        EnemyTextComponent.SetText("HP:" + CurrentEHealth + "/" + EnemyMaxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (activeWeapon == Weapon.Sword)
        {
            Damage = 5;
        }
        else if (activeWeapon == Weapon.Lance)
        {
            Damage = 6;
        }
        else
        {
            Damage = 7;
        }
        EnemyTextComponent.SetText("HP: " + CurrentEHealth + "/" + EnemyMaxHealth);
        HealthChange();

        if (CurrentEHealth <= 0)
        {
            SceneManager.LoadScene("GameOverScene");
        }
        
        
    }

    public void Interact(Weapon weaponType) 
    {
        Debug.Log("Enemy Attacked");

        if (CheckBreak(weaponType)) 
        {
            broken = true;
            Debug.Log("Enemy Broken");
        }
        else 
        {
            Debug.Log("Enemy Not Broken");
            StartCoroutine(EnemyTurn());
            //AttackPlayer();
            
        }
    }

    private bool CheckBreak(Weapon weaponType)
    {
        if (!armored)
        {
            if (!broken)
            {
            if (weaponType == Weapon.Axe)
        {
            if (activeWeapon == Weapon.Lance) 
            {
                UI.ShowBreakText();
                return true;
            }
        }
        else if (weaponType == Weapon.Lance)
        {
            if (activeWeapon == Weapon.Sword)
            {
                UI.ShowBreakText();
                return true;
            }
        }
        else if (weaponType == Weapon.Sword)
        {
            if (activeWeapon == Weapon.Axe)
            {
                UI.ShowBreakText();
                return true;
            }
        }
                return false;
            }
        
        }

        return false;


    }

    private void HealthChange()
    {
        if (Player.enemyAttcked)
        {
            CurrentEHealth -= Player.Damage;
            Player.enemyAttcked = false;
            PlayerAttackOver = true;
        }
    }


    IEnumerator EnemyTurn()
    {
        Debug.Log("My turn");
        yield return new WaitForSeconds(2f);
        AttackPlayer();

    }
    

    private void AttackPlayer()
    {
        if (PlayerAttackOver && !broken)
        {
            Debug.Log("Player Attacked");
            Player.CurrentPHealth -= Damage;
            PlayerAttackOver = false;

        }
        else
        {
            Debug.Log("Oh no, I'm broken");
            PlayerAttackOver = false;
            brokenAttacked = true;
            broken = false;
        }
    }

    public void ChangeWeaponSword()
    {
        CurrentWeapon = activeWeapon;

        if (CurrentWeapon == Weapon.Sword)
        {
            return;
        }

        activeWeapon = Weapon.Sword;
    }
    public void ChangeWeaponLance()
    {
        CurrentWeapon = activeWeapon;

        if (CurrentWeapon == Weapon.Lance)
        {
            return;
        }

        activeWeapon = Weapon.Lance;
    }
    public void ChangeWeaponAxe()
    {
        CurrentWeapon = activeWeapon;

        if (CurrentWeapon == Weapon.Axe)
        {
            return;
        }

        activeWeapon = Weapon.Axe;
    }

    public void isEnemyArmored()
    {
        if (armored)
        {
            armored = false;
        }
        else
        {
            armored = true;
        }
    }
    
}
