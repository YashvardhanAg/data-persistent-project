using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.IO;

public class GameManager : MonoBehaviour
{
    public class ToSaveData
    {
        public string playerName;
        public int highscore;
        public string highscorePlayerName;
    }
    public static GameManager Instance;

    public TMP_InputField playerInput;
    public TextMeshProUGUI scoreText;

    public string playerName;
    private string highScorePlayerName;
    private int highscore;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    private void Start()
    {
        scoreText.text = "Best Score : " + highScorePlayerName + " : " + highscore.ToString();
        playerInput.text = playerName;
    }
    public void SaveData(int highscore, string name)
    {
        ToSaveData data = new ToSaveData();
        data.highscore = highscore;
        data.highscorePlayerName = name;
        data.playerName = playerName;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadData()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            ToSaveData data = JsonUtility.FromJson<ToSaveData>(json);

            playerName = data.playerName;
            highscore = data.highscore;
            highScorePlayerName = data.highscorePlayerName;
        }
    }
    public void SaveText()
    {
        playerName = playerInput.text;
        playerName = playerName.Trim();
        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "Anonymous";
        }
    }
}
