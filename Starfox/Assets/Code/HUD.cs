using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    public Health playerHealth;
    public PlayerWeapons playerWeapons;
    public GameManager gameManager;
    public Image shieldFill;
    public TMP_Text shieldPercent;
    public TMP_Text livesText;
    public TMP_Text bombsText;
    public TMP_Text laserText;
    public TMP_Text pickupText;
    public Health bossHealth;
    public GameObject bossBar;
    public Image bossFill;
    float messageUntil;

    public void ShowPickup(string message, Color color)
    {
        pickupText.text = message;
        pickupText.color = color;
        messageUntil = Time.time + 1.2f;
    }

    public void ClearPickup()
    {
        messageUntil = 0f;
        pickupText.text = "";
    }

    void LateUpdate()
    {
        float fraction = Mathf.Clamp01(playerHealth.GetHealthFraction());
        shieldFill.rectTransform.anchorMax = new Vector2(fraction, 1f);
        shieldPercent.SetText("{0}%", Mathf.Round(fraction * 100f));
        livesText.SetText("{0}", gameManager.lives);
        bombsText.SetText("{0}", playerWeapons.GetBombs());
        laserText.SetText(playerWeapons.LaserMaxed ? "MAX" : "LV {0}", playerWeapons.LaserLevel);
        pickupText.alpha = Mathf.Clamp01((messageUntil - Time.time) * 3f);

        bool showBar = bossHealth.gameObject.activeInHierarchy && bossHealth.transform.position.z - playerHealth.transform.position.z < 150f;
        bossBar.SetActive(showBar);
        if(showBar)
        {
            float bossFraction = bossHealth.GetHealthFraction();
            bossFill.fillAmount = bossFraction;
            if(bossFraction <= 0.5f) bossFill.color = Color.Lerp(Color.red, Color.yellow, bossFraction * 2f);
            else bossFill.color = Color.Lerp(Color.green, Color.yellow, (1f - bossFraction) * 2f);
            if(bossHealth.invulnerable) bossFill.color = Color.gray;
        }
    }
}
