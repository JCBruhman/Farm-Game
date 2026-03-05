using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;
using Alteruna;

public class PlayerHealth : AttributesSync
{
    private float health;
    private float lerpTimer;
    public float maxHealth = 100f;
    public float chipSpeed = 2f;
    public Image frontHealthBar;
    public Image backHealthBar;

    void Start()
    {
        health = maxHealth;
        // Try to cache UI references at startup if they exist in the scene.
        if (frontHealthBar == null)
        {
            var go = GameObject.Find("HB Front");
            if (go != null) frontHealthBar = go.GetComponent<Image>();
        }
        if (backHealthBar == null)
        {
            var go = GameObject.Find("HB Back");
            if (go != null) backHealthBar = go.GetComponent<Image>();
        }

        // Ensure both images use the Filled type so fillAmount is visible.
        if (frontHealthBar != null) frontHealthBar.type = Image.Type.Filled;
        if (backHealthBar != null) backHealthBar.type = Image.Type.Filled;
    }

    // Update is called once per frame
    void Update()
    {
        health = Mathf.Clamp(health, 0 , maxHealth);

        if (frontHealthBar == null)
        {
            var go = GameObject.Find("HB Front");
            if (go != null) frontHealthBar = go.GetComponent<Image>();
        }

        if (backHealthBar == null)
        {
            var go = GameObject.Find("HB Back");
            if (go != null) backHealthBar = go.GetComponent<Image>();
        }

        UpdateHealthUI();
        
    }
    public void UpdateHealthUI()
    {
        float fillF = frontHealthBar.fillAmount;
        float fillB = backHealthBar.fillAmount;
        float hFraction = health / maxHealth;
        if (fillB > hFraction)
        {
            backHealthBar.color = Color.red;
            frontHealthBar.fillAmount = hFraction;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete *= percentComplete;
            backHealthBar.fillAmount = Mathf.Lerp(fillB, hFraction, percentComplete);
        }

        if (fillB < hFraction)
        {
            backHealthBar.fillAmount = hFraction;
            backHealthBar.color = Color.green;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete *= percentComplete;
            frontHealthBar.fillAmount = Mathf.Lerp(fillF, fillB, percentComplete);
        }

        // If the front bar is very close to the back/target value, snap it to avoid visible mismatch.
        if (Mathf.Abs(frontHealthBar.fillAmount - hFraction) < 0.001f)
        {
            frontHealthBar.fillAmount = hFraction;
        }
    }
    public void TakeDamage(float damage) 
    {
        health -= damage;
        lerpTimer = 0f;
    }
    public void RestoreHealth(float healAmount) 
    {
        health += healAmount;
        lerpTimer = 0f;
    }

    // This method can be invoked remotely via Alteruna AttributesSync to apply damage
    [SynchronizableMethod]
    public void ApplyRemoteDamage(float damage)
    {
        TakeDamage(damage);
    }
}
