using Mirror.Examples.Basic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHandler : MonoBehaviour, IPointerClickHandler
{
    public string buttonIdentifier; // A unique identifier for each button, set this in the inspector

    public void OnPointerClick(PointerEventData eventData)
    {
        //Debug.Log("Button was clicked");
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Player localPlayer = FindLocalPlayer();
            if (localPlayer != null)
            {
                //localPlayer.CmdHandleButtonClick(buttonIdentifier);
                //Debug.Log("click");
                if (localPlayer.isOwned)
                {
                    Debug.Log("Has authority to call command");
                    localPlayer.CmdHandleButtonClick(buttonIdentifier);
                }
                else
                {
                    Debug.Log("Doesn't have authority to call command");
                }
            }
        }
    }

    private Player FindLocalPlayer()
    {
        // Assuming there's only one local player in the scene
        foreach (var player in FindObjectsOfType<Player>())
        {
            if (player.isLocalPlayer)
            {
                //Debug.Log("This is the local player");
                return player;
            }
            else
            {
                //Debug.Log("This is NOT the local player");
            }
        }
        return null;
    }
}
