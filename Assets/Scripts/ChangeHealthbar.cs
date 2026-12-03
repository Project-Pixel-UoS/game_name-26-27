using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class ChangeHealthbar : MonoBehaviour
{

    public Slider healthBar;
    public TMP_Text healthText;
    public float maxHealth;
    public float currentHealth;

    // Sets the HP to full at the start
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame, updates the healthbar on the display
    void Update()
    {
        healthText.text = currentHealth + " / " + maxHealth;
        healthBar.value = currentHealth / maxHealth;
    }

    //Decreases healthbar by value
    public void takeDamage(float damage)
    {
        currentHealth -= damage;
    }

    //Increases healthbar by value
    public void healDamage(float damage)
    {
        currentHealth += damage;
    }
}