using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class DamageNumberScript : MonoBehaviour
{

    public TMP_Text damageText;
    public float timeToFade;
    private float opacityReduction;
    private Color currentColor;

    //<summary>
    //Ran each time the script is enabled and disabled
    //Sets the text to be equal to the damage taken, which is passed to the method when called as an integer
    //Sets the opacity to maximum and finds the amount to reduce the opacity by each frame.
    //Enables the script so that Update can run each frame.
    //<summary
    public void displayText(int damageTaken)
    {
        currentColor = damageText.color;
        currentColor.a = 1f;
        damageText.color = currentColor;
        damageText.text = damageTaken.ToString();
        opacityReduction = Time.deltaTime / timeToFade;
        this.enabled = true;
    }

    //<summary>
    //If opacity is above 0, then reduce the opacity by opacityReduction each frame.
    //Will disable itself when opacity is 0 or below.
    //</summary>
    void Update()
    {
        if (currentColor.a >= 0) {
            currentColor.a = damageText.color.a - opacityReduction;
            damageText.color = currentColor;
        }
        else
            this.enabled = false;
    }
    
}
