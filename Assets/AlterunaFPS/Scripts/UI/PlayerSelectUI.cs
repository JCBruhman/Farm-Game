using UnityEngine;
using UnityEngine.UI;
using Alteruna;

namespace AlterunaFPS
{
    public class PlayerSelectUI : MonoBehaviour
    {
        [Header("UI Elements")]
        public GameObject playerSelectPanel; // The main panel for player selection
        public Button playerType1Button; // Button for Player Type 1
        public Button playerType2Button; // Button for Player Type 2
        public Button playerType3Button; // Button for Player Type 3

        [Header("Player Prefabs")]
        public GameObject playerType1Prefab;
        public GameObject playerType2Prefab;
        public GameObject playerType3Prefab;

        private Multiplayer _multiplayer;

        void Start()
        {
            // Ensure the player select panel is active when joining a room
            playerSelectPanel.SetActive(true);

            // Assign button listeners
            playerType1Button.onClick.AddListener(() => SelectPlayer(playerType1Prefab));
            playerType2Button.onClick.AddListener(() => SelectPlayer(playerType2Prefab));
            playerType3Button.onClick.AddListener(() => SelectPlayer(playerType3Prefab));

            // Get the Multiplayer instance
            _multiplayer = Multiplayer.Instance;
        }

        private void SelectPlayer(GameObject playerPrefab)
        {
            // Instantiate the selected player prefab
            if (playerPrefab != null)
            {
                Instantiate(playerPrefab, null); // Use Unity's Object.Instantiate
            }

            // Hide the player select panel after selection
            playerSelectPanel.SetActive(false);
        }
    }
}