using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static void LoadLobby()      => SceneManager.LoadScene("LobbyScene");
    public static void LoadRoom()       => SceneManager.LoadScene("MultiMode");
    public static void LoadInRoom()     => SceneManager.LoadScene("InRoomScene");
    public static void LoadSingleMode() => SceneManager.LoadScene("SingleMode");
    public static void LoadGame()       => SceneManager.LoadScene("GameScene");
    public static void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);
}
