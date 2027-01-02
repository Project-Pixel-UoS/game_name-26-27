using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections.Generic;
using System;

/// <summary>
/// A singleton to control the state and loading of rooms
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
public class RoomManager : MonoBehaviour
{
    public static RoomManager instance { get; private set; }
    public int roomCounter { get; private set; } = 1;
    public int areaCounter { get; private set; } = 1;
    public bool isCompleted { get; private set; } = false;


    // A list of the sequences and background maps for each area
    [SerializeField] private AreasData areasData;
    private Area currentArea;
    // Stores the loaded paths for this area
    private List<RoomType> pathA;
    private List<RoomType> pathB;
    private List<GameObject> bossOptions;
    private List<EnemySet> enemyOptions;

    // Stores the map for which background goes to which room type
    private Dictionary<RoomType, Sprite> backgroundMap = new Dictionary<RoomType, Sprite>();
    // Stores which room types link to which room prefab
    [SerializeField] private RoomToPrefab[] mappingList;
    // Stores the active room controller such as EnemySpawner
    private RoomCompletedCaller roomController;
    // Stores the scriptable object RoomData
    private RoomType roomType;
    private GameObject roomPrefab;
    

    /// <summary>
    /// setter function for the isCompleted variable.
    /// </summary>
    private void SetComplete() { isCompleted = true; Debug.Log("Room " + roomCounter + " completed."); }

    /// <summary>
    /// Returns room type.
    /// </summary>
    /// <returns>
    /// The name of the room type as a string
    /// </returns>
    public string GetRoomType()
    {
        if (roomType != RoomType.None)
        {
            return roomType.ToString();
        }

        return null;
    }

    /// <summary>
    /// Unsubscribe from the OnAllEnemiesKilled event when unloaded.
    /// </summary>
    private void OnDisable()
    {
        UnloadRoom();
    }

    /// <summary>
    /// Ensures that there is only one instance of a RoomManager
    /// </summary>
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
            LoadNextArea();
        }
    }

    private void LoadNextArea()
    {
        // If there are no areas or all areas have been loaded
        if (areaCounter > areasData.areas.Count)
        {
            Debug.Log("There are no more areas to load");
            return;
        }

        currentArea = areasData.areas[areaCounter - 1];

        if (!LoadPaths())
        {
            return;
        }

        InsertSplitRooms();
        foreach (RoomType type in pathA)
        {
            Debug.Log(type.ToString());
        }

        bossOptions = currentArea.bossOptions.bosses; //SO.SO.list
        if (bossOptions.Count == 0)
        {
            Debug.LogError("No Boss options available to choose from");
            return;
        }

        if (!LoadEnemyOptions())
        {
            return;
        }

        backgroundMap.Clear();
        foreach (RoomTypeToBackground item in currentArea.backgroundOptions.mapping)
        {
            backgroundMap[item.roomType] = item.background;
        }

        LoadNextRoom(pathA[0]);
    }

    private bool LoadEnemyOptions()
    {
        enemyOptions = currentArea.enemySetOptions.enemySets;

        if (enemyOptions.Count == 0)
        {
            Debug.LogError("No enemy set options to choose from for this area");
            return false;
        }

        foreach (EnemySet set in enemyOptions)
        {
            if (set.enemyOption.Count == 0)
            {
                Debug.LogError("An enemy option is empty");
                return false;
            }
        }

        return true;
    }

    private Sequence LoadSequences()
    {
        var sequencesList = currentArea.sequences.sequencesList;

        if (sequencesList == null || sequencesList.Count == 0)
        {
            Debug.LogError("There are no available sequences for this area");
            return null;
        }

        int numSequences = currentArea.sequences.sequencesList.Count;
        Sequence sequence = currentArea.sequences.sequencesList[Random.Range(0, numSequences)];

        return sequence;
    }

    /// <summary>
    /// Inserts split rooms before every room apart from the first room for both paths.
    /// </summary>
    private void InsertSplitRooms()
    {
        // First go through pathA starting after the first fight room
        pathA = InsertSplits(pathA, pathB);

        // then go through pathB starting after the first fight room
        pathB = InsertSplits(pathB, pathA);
    }

    /// <summary>
    /// Takes a path and inserts split rooms between every room after the first one where the 
    /// other path's choice differs to the next room on the current path.
    /// </summary>
    /// <param name="mainPath">The main path that the splits are inserted between</param>
    /// <param name="subPath">The path that is compared</param>
    /// <returns>The new path built from mainPath</returns>
    private List<RoomType> InsertSplits(List<RoomType> mainPath, List<RoomType> subPath)
    {
        List<RoomType> newPath = new List<RoomType>() { mainPath[0] };
        for (int i = 1; i < mainPath.Count; i++)
        {
            if (subPath[i] != mainPath[i])
            {
                newPath.Add(RoomType.Split);
            }
            newPath.Add(mainPath[i]);
        }

        return newPath;
    }

    private bool LoadPaths()
    {
        Sequence currentSequence = LoadSequences();
        if (currentSequence == null) { return false; }

        if (currentSequence.first == null || currentSequence.second == null)
        {
            Debug.LogError("A path is missing from the sequence");
            return false;
        }

        pathA = currentSequence.first.rooms;
        pathB = currentSequence.second.rooms;

        int sizeA = pathA.Count;
        int sizeB = pathB.Count;

        if (sizeA == 0 || sizeB == 0)
        {
            Debug.LogError("At least one path is empty");
            return false;
        }

        if (sizeA != sizeB) 
        { 
            Debug.LogError("Paths are not equal size, trimming largest path to fit");
            return false;
        }

        if (pathA[^1] != RoomType.Boss || pathB[^1] != RoomType.Boss)
        {
            Debug.LogError("At least one path does not end in a Boss battle");
            return false;
        }

        if (pathA[0] != RoomType.Combat || pathB[0] != RoomType.Combat)
        {
            Debug.LogError("At least one path does not start with a fight room");
            return false;
        }
      
        return true;
    }

    /// <summary>
    /// Calls all processes to load the next room.
    /// </summary>
    private void LoadNextRoom(RoomType roomType)
    {
        // Reset the deck manager if it exists, otherwise rooms wouldnt load
        if (DeckManager.instance != null)
        {
            DeckManager.instance.ResetDecks();
        } else {
            Debug.LogWarning("DeckManager instance not found, skipping deck reset.");
        }

        if (roomType == RoomType.None)
        {
            this.roomType = pathA[roomCounter-1];
        } else
        {
            this.roomType = roomType;
        }
        
        if (!LoadPrefabRoom())
        {
            // Quit load if no prefab
            return;
        }

        if (!LoadRoomController())
        {
            // Warn if no room controller found
            Debug.LogWarning("No RoomCompletedCaller component found on prefab to set room completed.");
        }

        Debug.Log("Room " + roomCounter + " Loaded of type " + GetRoomType() + " Successfully.");
            
    }

    /// <summary>
    /// Attemps to find the event Caller
    /// </summary>
    /// <returns></returns>
    private bool LoadRoomController()
    {
        // fetch RoomFinishCaller and subscribe
        roomController = roomPrefab.GetComponent<RoomCompletedCaller>();

        if (roomController == null) { return false; }

        if (roomController is EnemySpawner)
        {
            EnemySpawner _roomController = (EnemySpawner)roomController;
            //_roomController.SetEnemyList(roomData.enemyTypes);
            _roomController.spawnEnemies(roomPrefab.transform);
        }
        
        // Subscribe to the room completed event
        roomController.OnRoomCompleted += SetComplete;
        return true;
    }

    /// <summary>
    /// Loads the corresponding room object for the current roomCounter.
    /// Logs a Warning if the room is not found.
    /// Sets room = null if not found.
    /// Invokes onRoomLoad event
    /// </summary>
    /// <returns>
    /// True if successful, False if not.
    /// </returns>
    private bool LoadRoomType()
    {
        return false;
    }

    /// <summary>
    /// Loads the prefab that corresponds to the room type from mapping list
    /// </summary>
    /// <returns>
    /// True if successful, False if not.
    /// </returns>
    private bool LoadPrefabRoom()
    {
        // Load Correct prefab
        string name = GetRoomType();

        foreach (RoomToPrefab mapping in mappingList)
        {
            if (mapping.type.ToString() == name)
            {
                roomPrefab = Instantiate(mapping.prefab);

                LoadBackground();

                return true;
            }
        }

        Debug.LogWarning(GetRoomType() + " Does not have an associated prefab, cannot load.");
        return false;
    }

    /// <summary>
    /// Loads the background image from the SO to the room prefab if background != null
    /// </summary>
    private void LoadBackground()
    {
        if (!backgroundMap.ContainsKey(roomType)) { return; }

        var bg = backgroundMap[roomType];

        if (roomPrefab.TryGetComponent<DisplayRoomBackground>(out DisplayRoomBackground background))
        {
            background.SetImage(bg);
        }
        else
        {
            // Create the background component if it does not exist on the room prefab
            var newBackground = roomPrefab.AddComponent<DisplayRoomBackground>();
            newBackground.SetImage(bg);
        }
    }

    /// <summary>
    /// Increments the room counter and triggers the load of the new room Data.
    /// If the last room was the last room in the path go to a new area.
    /// </summary>
    public void NextRoom(RoomType typeOfRoom = RoomType.None)
    {
        if (isCompleted)
        {
            UnloadRoom();
            roomCounter++;
            isCompleted = false;
            LoadNextRoom(typeOfRoom);
        } else
        {
            Debug.LogWarning("Room " + roomCounter + " not completed, cannot move to next room.");
        }
    }

    /// <summary>
    /// Unloads the current room prefab, unsubscribes from the completeing event and sets the event caller reference to null.
    /// </summary>
    private void UnloadRoom()
    {
        if (roomPrefab != null)
        {
            roomController.OnRoomCompleted -= SetComplete;
            roomType = RoomType.None;
            roomController = null;
            Destroy(roomPrefab);
        }
    }

}

[System.Serializable]
public struct RoomToPrefab
{
    public RoomType type;
    public GameObject prefab;
}
