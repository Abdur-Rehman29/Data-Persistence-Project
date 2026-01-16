using System;
using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public string _currentPlayerName;
    public string _bestPlayerName;
    public int _highScore;
    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadHighScore();
    }

    [Serializable]
    class StoreData
    {
        public string _playerName;
        public int _score;
    }

    public void SaveHighScore(string newName, int newScore)
    {
        StoreData data = new StoreData();
        data._playerName = newName;
        data._score = newScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/SaveData.json", json);
        // Update the MainManager's local variables too
        _bestPlayerName = newName;
        _highScore = newScore;
    }

    public void LoadHighScore()
    {
        string path = Application.persistentDataPath + "/Savedata.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            StoreData data = JsonUtility.FromJson<StoreData>(json);

            _bestPlayerName = data._playerName;
            _highScore = data._score;
        }
    }
}
