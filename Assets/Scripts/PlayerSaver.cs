using System.IO; //gives us file handling shortcuts
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Saves the player stats to a JSON file in resources and checks whether a save exists
/// </summary>
/// <remarks>
/// Maintained by: Ayaan Hossain    
/// </remarks>
[RequireComponent(typeof(PlayerStats))] //ensures PlayerSaver also has PlayerStats with it
public class PlayerSaver : MonoBehaviour
{
    private const string SaveFileName = "SaveData"; //name of file

    private PlayerStats playerStats;

    [System.Serializable]
    private class PlayerSaveData //holds data we choose to save
    {
        public double currentHealth;
        public double maxHealth;
        public int currentEnergy;
        public int maxEnergy;
        public double currentDefence;
        public double currentMoney;
    }

    private void Awake() //finds PlayerStats on same object so SaveGame can read from it
    {
        playerStats = GetComponent<PlayerStats>();
    }

    [ContextMenu("Save Game")] //adds right click button to inspector for saving game in testing 
    public void SaveGame()
    {
        PlayerSaveData data = new PlayerSaveData //creates object from blueprint and gets all data 
        {
            currentHealth = playerStats.GetCurrentHealth(),
            maxHealth = playerStats.GetMaxHealth(),
            currentEnergy = playerStats.GetCurrentEnergy(),
            maxEnergy = playerStats.GetMaxEnergy(),
            currentDefence = playerStats.GetCurrentDefence(),
            currentMoney = playerStats.GetCurrentMoney()
        };

        string folder = Path.Combine(Application.dataPath, "Resources"); //combines folder path -> ...Assets/Resources
        Directory.CreateDirectory(folder); //makes folder if doesn't exist
        File.WriteAllText(Path.Combine(folder, SaveFileName + ".json"), JsonUtility.ToJson(data, true)); //creates and writes to a json file in that directory

#if UNITY_EDITOR
        AssetDatabase.Refresh(); //refresh database after file made
#endif
        Debug.Log("Game saved."); //remove later 
    }

    public static bool SaveExists() //returns true if save file exists 
    {
#if UNITY_EDITOR
        return File.Exists(Path.Combine(Application.dataPath, "Resources", SaveFileName + ".json"));
#else
        return Resources.Load<TextAsset>(SaveFileName) != null;
#endif
    }
}