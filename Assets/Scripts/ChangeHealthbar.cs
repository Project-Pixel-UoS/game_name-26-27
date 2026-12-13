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

    //<summary>
    //Sets the HP to full at the start
    //</summary>
    void Start()
    {
        currentHealth = maxHealth;
    }

    //<summary>
    //Updates the healthbar's text and current value to be accurate each frame
    //</summary>
    void Update()
    {
        healthText.text = currentHealth + " / " + maxHealth;
        healthBar.value = currentHealth / maxHealth;
    }

    //<summary>
    //Decreases healthbar health by input value
    //</summary>
    public void takeDamage(float damage)
    {
        currentHealth -= damage;
    }

    //<summary>
    //Increases healthbar health by input value.
    //</summary>
    public void healDamage(float damage)
    {
        currentHealth += damage;
    }
}