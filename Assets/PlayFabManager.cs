using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using Mirror.Examples.Basic;

public class PlayFabManager : MonoBehaviour
{
    public Player playerReference; // Drag and drop the GameObject with the Player script attached in the inspector
    private string playFabId;

    public static PlayFabManager instance;

    private void Awake()
    {
        Debug.Log("PlayFabManager Awake");
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // other initialization code
    }

    private void Start()
    {
        // Login or authenticate the user here, 
        // for simplicity, I'll use a custom ID based on the Unity device ID
        LoginWithCustomID();
    }

    void LoginWithCustomID()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    void OnLoginSuccess(LoginResult result)
    {
        Debug.Log($"Successfully logged in to PlayFab with ID: {result.PlayFabId}");
        playFabId = result.PlayFabId;
    }

    void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError($"Error logging in to PlayFab: {error.ErrorMessage}");
    }

    public void SavePlayerDataToPlayFab()
    {
        if (playFabId == null)
        {
            Debug.LogError("Not logged in to PlayFab");
            return;
        }

        int xpToSave = playerReference.xp;
        int levelToSave = playerReference.level;
        int timeToSave = playerReference.playerData;
        string nameToSave = playerReference.name;
        Color32 colorToSave = playerReference.playerColor;

        var request = new UpdateUserDataRequest
        {
            Data = new System.Collections.Generic.Dictionary<string, string>
            {
                {"XP", xpToSave.ToString() },
                {"Level", levelToSave.ToString() },
                {"Time", timeToSave.ToString() },
                {"Name", nameToSave },
                {"ColorR", colorToSave.r.ToString() },
                {"ColorG", colorToSave.g.ToString() },
                {"ColorB", colorToSave.b.ToString() },
                {"ColorA", colorToSave.a.ToString() }
            }
        };

        PlayFabClientAPI.UpdateUserData(request, OnDataUpdateSuccess, OnDataUpdateFailure);
    }

    void OnDataUpdateSuccess(UpdateUserDataResult result)
    {
        Debug.Log("Successfully updated player data on PlayFab");
    }

    void OnDataUpdateFailure(PlayFabError error)
    {
        Debug.LogError($"Error updating player data on PlayFab: {error.ErrorMessage}");
    }

    public void GetPlayerDataFromPlayFab()
    {
        var request = new GetUserDataRequest();

        PlayFabClientAPI.GetUserData(request, OnDataReceived, OnError);
    }

    void OnDataReceived(GetUserDataResult result)
    {
        if (result.Data != null)
        {
            // Score (XP)
            if (result.Data.ContainsKey("XP"))
            {
                playerReference.xp = ushort.Parse(result.Data["XP"].Value);
            }

            // Level
            if (result.Data.ContainsKey("Level"))
            {
                playerReference.level = ushort.Parse(result.Data["Level"].Value);
            }

            // Time
            if (result.Data.ContainsKey("Time"))
            {
                playerReference.playerData = ushort.Parse(result.Data["Time"].Value);
            }

            // Name
            if (result.Data.ContainsKey("Name"))
            {
                playerReference.name = result.Data["Name"].Value;
            }

            // Color
            if (result.Data.ContainsKey("ColorR") &&
                result.Data.ContainsKey("ColorG") &&
                result.Data.ContainsKey("ColorB") &&
                result.Data.ContainsKey("ColorA"))
            {
                byte r = byte.Parse(result.Data["ColorR"].Value);
                byte g = byte.Parse(result.Data["ColorG"].Value);
                byte b = byte.Parse(result.Data["ColorB"].Value);
                byte a = byte.Parse(result.Data["ColorA"].Value);
                playerReference.playerColor = new Color32(r, g, b, a);
            }
        }
        else
        {
            Debug.LogWarning("No user data available.");
        }
    }

    void OnError(PlayFabError error)
    {
        Debug.LogError("PlayFab Error: " + error.ErrorMessage);
    }


    public void SetPlayer(Player player)
    {
        playerReference = player;
        Debug.Log(playerReference);
    }

}
