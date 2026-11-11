using UnityEngine;
namespace DungeonEscape
{
    public static class SaveManager
    {
        const string Prefix = "DungeonEscape.";
        public static int HighScore => PlayerPrefs.GetInt(Prefix + "HighScore", 0);
        public static int HighestRoom => PlayerPrefs.GetInt(Prefix + "HighestRoom", 0);
        public static float Volume => PlayerPrefs.GetFloat(Prefix + "Volume", .65f);
        public static void SaveRun(int score, int room)
        {
            PlayerPrefs.SetInt(Prefix + "HighScore", Mathf.Max(score, HighScore));
            PlayerPrefs.SetInt(Prefix + "HighestRoom", Mathf.Max(room, HighestRoom));
            PlayerPrefs.Save();
        }
        public static void SetVolume(float volume)
        {
            PlayerPrefs.SetFloat(Prefix + "Volume", Mathf.Clamp01(volume));
            PlayerPrefs.Save(); AudioListener.volume = Volume;
        }
    }
}
