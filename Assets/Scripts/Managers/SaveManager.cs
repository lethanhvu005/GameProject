using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Lớp persistence dùng PlayerPrefs: High Score, Highest Room, Volume và Top 5 Ranking.
    /// SaveProgress chỉ lưu tiến độ/kỷ lục tạm; SaveRun mới chèn tổng điểm vào Ranking.
    /// </summary>
    public static class SaveManager
    {
        const string Prefix = "DungeonEscape.";
        public static int HighScore => PlayerPrefs.GetInt(Prefix + "HighScore", 0);
        public static int HighestRoom => PlayerPrefs.GetInt(Prefix + "HighestRoom", 0);
        public static float Volume => PlayerPrefs.GetFloat(Prefix + "Volume", .65f);
        public static int RankingScore(int index)
        {
            if (index < 0 || index >= 5) return 0;
            int saved = PlayerPrefs.GetInt(Prefix + "Ranking.Score." + index, -1);
            return saved >= 0 ? saved : index == 0 ? HighScore : 0;
        }
        public static int RankingRoom(int index)
        {
            if (index < 0 || index >= 5) return 0;
            int saved = PlayerPrefs.GetInt(Prefix + "Ranking.Room." + index, -1);
            return saved >= 0 ? saved : index == 0 ? HighestRoom : 0;
        }
        public static int CurrentRank(int score)
        {
            int rank = 1;
            for (int i = 0; i < 5; i++)
                if (RankingScore(i) > score) rank++;
            return rank;
        }
        public static void SaveRun(int score, int room)
        {
            // PlayerPrefs lưu kỷ lục cá nhân, phòng sâu nhất và chèn tổng điểm vào Top 5.
            PlayerPrefs.SetInt(Prefix + "HighScore", Mathf.Max(score, HighScore));
            PlayerPrefs.SetInt(Prefix + "HighestRoom", Mathf.Max(room, HighestRoom));
            SaveRanking(score, room);
            PlayerPrefs.Save();
        }
        public static void SaveProgress(int score, int room)
        {
            PlayerPrefs.SetInt(Prefix + "HighScore", Mathf.Max(score, HighScore));
            PlayerPrefs.SetInt(Prefix + "HighestRoom", Mathf.Max(room, HighestRoom));
            PlayerPrefs.Save();
        }
        static void SaveRanking(int score, int room)
        {
            // Chèn điểm mới vào vị trí phù hợp rồi dồn các vị trí thấp hơn xuống dưới.
            if (score <= 0) return;
            int insert = -1;
            for (int i = 0; i < 5; i++) if (score > RankingScore(i)) { insert = i; break; }
            if (insert < 0) return;
            for (int i = 4; i > insert; i--)
            {
                PlayerPrefs.SetInt(Prefix + "Ranking.Score." + i, RankingScore(i - 1));
                PlayerPrefs.SetInt(Prefix + "Ranking.Room." + i, RankingRoom(i - 1));
            }
            PlayerPrefs.SetInt(Prefix + "Ranking.Score." + insert, score);
            PlayerPrefs.SetInt(Prefix + "Ranking.Room." + insert, room);
        }
        public static void SetVolume(float volume)
        {
            PlayerPrefs.SetFloat(Prefix + "Volume", Mathf.Clamp01(volume));
            PlayerPrefs.Save(); AudioListener.volume = Volume;
        }
    }
}
