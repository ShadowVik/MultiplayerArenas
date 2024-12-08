using UnityEngine;
using UnityEngine.UI;

namespace Mirror.Examples.Basic
{
    public class PlayerUI : MonoBehaviour
    {
        [Header("Player Components")]
        public Image image;

        [Header("Child Text Objects")]
        public Text playerNameText;
        public Text playerDataText;

        public Text xpText;
        public Text levelText;
        public Text healthText;

        // Sets a highlight color for the local player
        public void SetLocalPlayer()
        {
            // add a visual background for the local player in the UI
            image.color = new Color(1f, 1f, 1f, 0.1f);
        }

        // This value can change as clients leave and join
        public void OnPlayerNumberChanged(byte newPlayerNumber)
        {
            playerNameText.text = string.Format("Player {0:00}", newPlayerNumber);
        }

        // Random color set by Player::OnStartServer
        public void OnPlayerColorChanged(Color32 newPlayerColor)
        {
            playerNameText.color = newPlayerColor;
        }

        // This updates from Player::UpdateData via InvokeRepeating on server
        public void OnPlayerDataChanged(ushort newPlayerData)
        {
            // Show the data in the UI
            playerDataText.text = string.Format("Data: {0:000}", newPlayerData);
        }

        // Update the XP in the UI
        public void OnXpChanged(int newXp)
        {
            xpText.text = string.Format("XP: {0:000}", newXp);
        }

        // Update the Level in the UI
        public void OnLevelChanged(int newLevel)
        {
            levelText.text = string.Format("Level: {0:00}", newLevel);
        }

        // Update the health in the UI
        public void OnPlayerHealthChanged(int newHealth)
        {
            healthText.text = string.Format("Health: {0:000}", newHealth);
            Debug.Log(newHealth);
        }

    }
}
