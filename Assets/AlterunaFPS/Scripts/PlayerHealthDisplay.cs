using UnityEngine;
using TMPro;

namespace AlterunaFPS
{
    public class PlayerHealthDisplay : MonoBehaviour
    {
        [Header("References")]
        public Health playerHealth; // Reference to the player's Health script
        public TextMeshProUGUI healthText; // Reference to the TextMeshProUGUI component
        void Start()
        {
            // Automatically find the TextMeshProUGUI component on the object named "PlayerHealthNumber"
            GameObject healthObject = GameObject.Find("PlayerHealthNumber");
            if (healthObject != null)
            {
                healthText = healthObject.GetComponent<TextMeshProUGUI>();
                Debug.Log("PlayerHealthNumber object found and healthText assigned.");
            }
            else
            {
                Debug.LogError("PlayerHealthNumber object not found. Health text will not update.");
            }

            if (healthText != null)
            {
                healthText.text = "Health: 100"; // Initialize the health text
            }

            // Automatically find the Health component on the same GameObject
            playerHealth = GetComponent<Health>();
            if (playerHealth == null)
            {
                Debug.LogError("Health component not found on the GameObject. Please ensure the Health script is attached.");
            }
        }
        void Update()
        {
            if (playerHealth == null)
            {
                Debug.LogError("playerHealth reference is not assigned. Please assign it in the Inspector.");
                return;
            }

            if (healthText == null)
            {
                Debug.LogError("healthText reference is null. Ensure PlayerHealthNumber exists and has a TextMeshProUGUI component.");
                return;
            }

            // Update the health text to display the player's current health
            if (playerHealth.Alive)
            {
                healthText.text = $"Health: {playerHealth.HealthPoints:F1}";
            }
            else
            {
                healthText.text = "You are dead";
            }
        }
    }
}