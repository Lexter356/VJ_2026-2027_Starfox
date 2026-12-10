using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    public Health playerHealth;
    public PlayerWeapons playerWeapons;
    public GameManager gameManager;
    public Image shieldFill;
    public TMP_Text livesText;
    public TMP_Text bombsText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float fraction = playerHealth.GetHealthFraction();
        shieldFill.fillAmount = fraction;
        livesText.text = "x " + gameManager.lives;
        bombsText.text = "BOMBS " + playerWeapons.GetBombs();
        shieldFill.color = Color.Lerp(Color.red, Color.green, fraction);
    }
}
