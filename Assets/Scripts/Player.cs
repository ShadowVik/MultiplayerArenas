using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Mirror.Examples.Basic
{
    public class Player : NetworkBehaviour
    {
        // Events that the PlayerUI will subscribe to
        public event System.Action<byte> OnPlayerNumberChanged;
        public event System.Action<Color32> OnPlayerColorChanged;
        public event System.Action<ushort> OnPlayerDataChanged;

        public event System.Action<int> OnPlayerXpChanged;
        public event System.Action<int> OnPlayerLevelChanged;
        public event System.Action<int> OnPlayerHealthChanged;

        public PlayFabManager playFabManager;

        // Players List to manage playerNumber
        static readonly List<Player> playersList = new List<Player>();

        [Header("Player UI")]
        public GameObject playerUIPrefab;

        GameObject playerUIObject;
        PlayerUI playerUI = null;


        [SyncVar]
        public int inArena = 0;

        private ushort damageAccumulated = 0;
        private ushort attack = 0;
        private ushort maxPlayerHealth = 110;

        [SyncVar(hook = nameof(OnMonsterHealthChanged))]
        public int monsterHealth = 0;
        private void OnMonsterHealthChanged(int oldHealth, int newHealth)
        {
            // Logic to be executed on the client when monsterHealth changes.
            // For example, updating UI.
            UpdateHealthDisplay();
        }

        private int maxMonsterHealth = 0;


        [Header("Arena Display")]
        public TextMeshProUGUI arenaText;

        //public PlayFabManager playFabManager;

        private UnityEngine.UI.Image healthBar;

        private Canvas cachedCanvas;
        private TextMeshProUGUI cachedArenaText;
        private UnityEngine.UI.Image cachedMonsterImage;

        private Dictionary<string, Sprite> arenaSprites = new Dictionary<string, Sprite>();
        private Dictionary<string, int> arenaMaxHealths = new Dictionary<string, int>()
        {
            {"1", 10},
            {"2", 25},
            {"3", 50}
        };

        private void Awake()
        {
            Application.targetFrameRate = 60;

            cachedCanvas = FindObjectOfType<Canvas>();
            cachedArenaText = cachedCanvas.transform.Find("ArenaText")?.GetComponent<TextMeshProUGUI>();
            cachedMonsterImage = cachedCanvas.transform.Find("Battle/MonsterImage")?.GetComponent<UnityEngine.UI.Image>();

            // Load sprites once and cache them
            arenaSprites["1"] = Resources.Load<Sprite>("1");
            arenaSprites["2"] = Resources.Load<Sprite>("2");
            arenaSprites["3"] = Resources.Load<Sprite>("3");
        }

        [Command]
        public void CmdHandleButtonClick(string buttonId)
        {
            Debug.Log($"Button with ID {buttonId} was clicked by player {playerNumber}");

            if (connectionToClient == null)
            {
                Debug.LogError("connectionToClient is null!");
                return; // Exit the function
            }

            // Cancel any previous invocations to ensure we start fresh
            CancelInvoke("ExecuteArenaLogic");

            inArena = Convert.ToInt32(buttonId);

            // If inArena is greater than 0, start invoking. Otherwise, we've already stopped invoking above.
            if (inArena > 0)
            {
                if (arenaMaxHealths.ContainsKey(buttonId))
                {
                    maxMonsterHealth = arenaMaxHealths[buttonId];
                    monsterHealth = maxMonsterHealth;
                    UpdateHealthDisplay();
                }

                InvokeRepeating("ExecuteArenaLogic", 0f, 1f);
            }

            TargetUpdateArenaText(connectionToClient, buttonId);
        }

        private void ExecuteArenaLogic()
        {
            Debug.Log("running1");
            ushort damage = 9999;
            if (inArena == 1)
            {
                damage = (ushort)UnityEngine.Random.Range(1, 5);
                Debug.Log("arena 1");
            }
            else if (inArena == 2)
            {
                damage = (ushort)UnityEngine.Random.Range(7, 15);
            }
            else if (inArena == 3)
            {
                damage = (ushort)UnityEngine.Random.Range(20, 35);
            }
            else
            {
                damage = 999;
                Debug.Log("999 damage");
            }
            playerHealth = (ushort)Mathf.Max(playerHealth - damage, 0); // Ensure health doesn't go below 0

            if (playerHealth == 0)
            {
                Debug.Log("PlayerDied");
                inArena = 0;
                CancelInvoke("ExecuteArenaLogic");
                return;
            }
            else
            {
                maxMonsterHealth = arenaMaxHealths[inArena.ToString()];
                Debug.Log(maxMonsterHealth);
                ushort attack = (ushort)UnityEngine.Random.Range(4, 6);
                //damageAccumulated += attack;

                Debug.Log("running2");
                //UpdateHealthDisplay();
                monsterHealth = monsterHealth - attack;
                Debug.Log(monsterHealth);
                if (monsterHealth <= 0)
                {
                    Debug.Log("running3");
                    xp++;
                    if (xp >= 10 * level / 2)
                    {
                        level++;
                        xp = 0;
                    }
                    monsterHealth = maxMonsterHealth;
                    if (playFabManager != null)
                    {
                        playFabManager.SavePlayerDataToPlayFab();
                    }
                    else
                    {
                        Debug.LogError("playFabManager is null!");
                    }
                    Debug.Log("running4");
                }
            }
        }


        [TargetRpc]
        public void TargetUpdateArenaText(NetworkConnection target, string arenaName)
        {
            if (arenaSprites.ContainsKey(arenaName))
            {
                cachedMonsterImage.sprite = arenaSprites[arenaName];
            }

            if (arenaMaxHealths.ContainsKey(arenaName))
            {
                maxMonsterHealth = arenaMaxHealths[arenaName];
                //monsterHealth = maxMonsterHealth;
                //UpdateHealthDisplay();
            }

            if (cachedArenaText == null)
            {
                // ArenaText doesn't exist in the scene. Instantiate and set up.
                cachedArenaText = Instantiate(arenaText, cachedCanvas.transform);
                cachedArenaText.name = "ArenaText";
            }

            cachedArenaText.text = $"Current Arena: {arenaName}";
            inArena = Convert.ToUInt16(arenaName);
            Debug.Log("QQQQQQQQQ");
            Debug.Log(inArena);
        }

        void CacheHealthBarReference()
        {
            if (healthBar == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                healthBar = canvas.transform.Find("Battle/Health/HealthBarFill")?.GetComponent<UnityEngine.UI.Image>();

                if (healthBar == null)
                {
                    Debug.LogWarning("No 'HealthBar' image found on the canvas!");
                }
            }
            Debug.Log("done health bar");
        }

        void UpdateHealthDisplay()
        {
            Debug.Log("updatingHealth");
            if (healthBar != null)
            {
                if (monsterHealth <= 0)
                {
                    healthBar.fillAmount = 1;
                }
                else
                {
                    healthBar.fillAmount = (float)monsterHealth / maxMonsterHealth;
                }
            }
            else
            {
                CacheHealthBarReference();
            }
        }


        #region SyncVars

        [Header("SyncVars")]

        [SyncVar(hook = nameof(PlayerXpChanged))]
        public int xp = 0;

        [SyncVar(hook = nameof(PlayerLevelChanged))]
        public int level = 1;

        [SyncVar(hook = nameof(PlayerHealthChanged))]
        public int playerHealth = 100;

        /// <summary>
        /// This is appended to the player name text, e.g. "Player 01"
        /// </summary>
        [SyncVar(hook = nameof(PlayerNumberChanged))]
        public byte playerNumber = 0;

        /// <summary>
        /// Random color for the playerData text, assigned in OnStartServer
        /// </summary>
        [SyncVar(hook = nameof(PlayerColorChanged))]
        public Color32 playerColor = Color.white;

        /// <summary>
        /// This is updated by UpdateData which is called from OnStartServer via InvokeRepeating
        /// </summary>
        [SyncVar(hook = nameof(PlayerDataChanged))]
        public ushort playerData = 0;

        // This is called by the hook of playerNumber SyncVar above
        void PlayerNumberChanged(byte _, byte newPlayerNumber)
        {
            OnPlayerNumberChanged?.Invoke(newPlayerNumber);
        }

        // This is called by the hook of playerColor SyncVar above
        void PlayerColorChanged(Color32 _, Color32 newPlayerColor)
        {
            OnPlayerColorChanged?.Invoke(newPlayerColor);
        }

        // This is called by the hook of playerData SyncVar above
        void PlayerDataChanged(ushort _, ushort newPlayerData)
        {
            OnPlayerDataChanged?.Invoke(newPlayerData);
        }
        void PlayerXpChanged(int _, int newPlayerXp)
        {
            OnPlayerXpChanged?.Invoke(newPlayerXp);
        }

        void PlayerLevelChanged(int _, int newPlayerLevel)
        {
            OnPlayerLevelChanged?.Invoke(newPlayerLevel);
        }

        void PlayerHealthChanged(int _, int newPlayerHealth)
        {
            OnPlayerHealthChanged?.Invoke(newPlayerHealth);
        }

        #endregion

        #region Server

        /// <summary>
        /// This is invoked for NetworkBehaviour objects when they become active on the server.
        /// <para>This could be triggered by NetworkServer.Listen() for objects in the scene, or by NetworkServer.Spawn() for objects that are dynamically created.</para>
        /// <para>This will be called for objects on a "host" as well as for object on a dedicated server.</para>
        /// </summary>
        public override void OnStartServer()
        {
            base.OnStartServer();

            // Add this to the static Players List
            playersList.Add(this);

            // set the Player Color SyncVar
            playerColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.9f, 0.9f, 1f, 1f);

            // set the initial player data
            playerData = (ushort)UnityEngine.Random.Range(100, 1000);

            // Start generating updates
            InvokeRepeating(nameof(UpdateData), 1, 1);
        }

        // This is called from BasicNetManager OnServerAddPlayer and OnServerDisconnect
        // Player numbers are reset whenever a player joins / leaves
        [ServerCallback]
        internal static void ResetPlayerNumbers()
        {
            byte playerNumber = 0;
            foreach (Player player in playersList)
                player.playerNumber = playerNumber++;
        }

        // This only runs on the server, called from OnStartServer via InvokeRepeating
        [ServerCallback]
        void UpdateData()
        {
            playerData = (ushort)UnityEngine.Random.Range(100, 1000);
        }

        /// <summary>
        /// Invoked on the server when the object is unspawned
        /// <para>Useful for saving object data in persistent storage</para>
        /// </summary>
        public override void OnStopServer()
        {
            CancelInvoke();
            playersList.Remove(this);
        }

        #endregion

        #region Client

        /// <summary>
        /// Called on every NetworkBehaviour when it is activated on a client.
        /// <para>Objects on the host have this function called, as there is a local client on the host. The values of SyncVars on object are guaranteed to be initialized correctly with the latest state from the server when this function is called on the client.</para>
        /// </summary>
        public override void OnStartClient()
        {
            // Instantiate the player UI as child of the Players Panel
            playerUIObject = Instantiate(playerUIPrefab, CanvasUI.GetPlayersPanel());
            playerUI = playerUIObject.GetComponent<PlayerUI>();

            // wire up all events to handlers in PlayerUI
            OnPlayerNumberChanged = playerUI.OnPlayerNumberChanged;
            OnPlayerColorChanged = playerUI.OnPlayerColorChanged;
            OnPlayerDataChanged = playerUI.OnPlayerDataChanged;

            OnPlayerXpChanged = playerUI.OnXpChanged;
            OnPlayerLevelChanged = playerUI.OnLevelChanged;
            OnPlayerHealthChanged = playerUI.OnPlayerHealthChanged;

            // Invoke all event handlers with the initial data from spawn payload
            OnPlayerNumberChanged.Invoke(playerNumber);
            OnPlayerColorChanged.Invoke(playerColor);
            OnPlayerDataChanged.Invoke(playerData);

            OnPlayerXpChanged.Invoke(xp);
            OnPlayerLevelChanged.Invoke(level);
            OnPlayerHealthChanged.Invoke(playerHealth);
        }

        /// <summary>
        /// Called when the local player object has been set up.
        /// <para>This happens after OnStartClient(), as it is triggered by an ownership message from the server. This is an appropriate place to activate components or functionality that should only be active for the local player, such as cameras and input.</para>
        /// </summary>
        public override void OnStartLocalPlayer()
        {
            // Set isLocalPlayer for this Player in UI for background shading
            playerUI.SetLocalPlayer();

            // Activate the main panel
            CanvasUI.SetActive(true);

            if (isLocalPlayer)
            {
                Debug.Log("client");
                // Client-specific code
                base.OnStartLocalPlayer();
                PlayFabManager.instance.SetPlayer(this);

                PlayFabManager.instance.GetPlayerDataFromPlayFab();

                // Get reference to PlayFabManager using the singleton instance.
                playFabManager = PlayFabManager.instance;

                // Set the player in PlayFabManager so that it knows which player data to work with.
                playFabManager.SetPlayer(this);
            }
        }

        /// <summary>
        /// Called when the local player object is being stopped.
        /// <para>This happens before OnStopClient(), as it may be triggered by an ownership message from the server, or because the player object is being destroyed. This is an appropriate place to deactivate components or functionality that should only be active for the local player, such as cameras and input.</para>
        /// </summary>
        public override void OnStopLocalPlayer()
        {
            // Disable the main panel for local player
            CanvasUI.SetActive(false);
        }

        /// <summary>
        /// This is invoked on clients when the server has caused this object to be destroyed.
        /// <para>This can be used as a hook to invoke effects or do client specific cleanup.</para>
        /// </summary>
        public override void OnStopClient()
        {
            // disconnect event handlers
            OnPlayerNumberChanged = null;
            OnPlayerColorChanged = null;
            OnPlayerDataChanged = null;

            // Remove this player's UI object
            Destroy(playerUIObject);
        }

        #endregion
    }

}
