using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public enum Weapon 
{
    Sword,

    Lance,

    Axe
}

public class PlayerUnit : MonoBehaviour
{
    private int PlayerMaxHealth = 30;
    public int CurrentPHealth = 0;
    public Weapon activeWeapon;

    private Weapon CurrentWeapon;
    private IInteractable currentInteractable;
    [SerializeField] private TextMeshProUGUI PlayerTextComponent;


    public bool enemyAttcked = false;

    public int Damage = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentPHealth = PlayerMaxHealth;
        PlayerTextComponent.SetText("HP:" + CurrentPHealth + "/" + PlayerMaxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        PlayerTextComponent.SetText("HP: " + CurrentPHealth + "/" + PlayerMaxHealth);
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

        if (CurrentPHealth <= 0)
        {
            SceneManager.LoadScene("GameOverScene");
        }
    }

    public void Attack(InputAction.CallbackContext context) 
    {
        if (context.started && currentInteractable != null)
        {
            enemyAttcked = true;
            Debug.Log("Attacked");
            currentInteractable.Interact(activeWeapon);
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable))
        {
            currentInteractable = interactable;
        }
        
    } 
    void OntriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && currentInteractable == interactable)
        {
            currentInteractable = null;
        }
    }
}
