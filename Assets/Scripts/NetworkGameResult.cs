using Mirror;
using UnityEngine;

public class NetworkGameResult : NetworkBehaviour
{
    [ClientRpc]
    public void RpcShowWin()
    {
        ClearDeathOverlays();
        FindObjectOfType<GameResultUI>()?.ShowWin();
    }

    [ClientRpc]
    public void RpcShowLose()
    {
        ClearDeathOverlays();
        FindObjectOfType<GameResultUI>()?.ShowLose();
    }

    private void ClearDeathOverlays()
    {
        foreach (Canvas c in FindObjectsOfType<Canvas>())
            if (c.gameObject.name == "DeathOverlay")
                Destroy(c.gameObject);
    }
}
