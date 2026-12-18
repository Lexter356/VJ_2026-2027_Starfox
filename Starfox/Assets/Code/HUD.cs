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
    public GameObject bossTip;
    public Image bossFill;
    public TMP_Text bossPercent;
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

    static void SetBar(Image fill, TMP_Text percent, float fraction)
    {
        fill.rectTransform.anchorMax = new Vector2(fraction, 1f);
        percent.SetText("{0}%", Mathf.Round(fraction * 100f));
    }

    void LateUpdate()
    {
        SetBar(shieldFill, shieldPercent, Mathf.Clamp01(playerHealth.GetHealthFraction()));
        livesText.SetText("{0}", gameManager.lives);
        bombsText.SetText("{0}", playerWeapons.GetBombs());
        laserText.SetText(playerWeapons.LaserMaxed ? "MAX" : "LV {0}", playerWeapons.LaserLevel);
        pickupText.alpha = Mathf.Clamp01((messageUntil - Time.time) * 3f);

        bool showBar = bossHealth.gameObject.activeInHierarchy && bossHealth.transform.position.z - playerHealth.transform.position.z < 150f;
        bossBar.SetActive(showBar);
        bossTip.SetActive(showBar && bossHealth.invulnerable);
        if(!showBar) return;

        float hp = Mathf.Clamp01(bossHealth.GetHealthFraction());
        SetBar(bossFill, bossPercent, hp);
        if(bossHealth.invulnerable) bossFill.color = Color.gray;
        else if(hp < 0.5f) bossFill.color = Color.Lerp(Color.red, Color.yellow, hp * 2f);
        else bossFill.color = Color.Lerp(Color.yellow, Color.green, hp * 2f - 1f);
    }
}
