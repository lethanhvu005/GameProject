using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeonEscape
{
    public enum RunState { Menu, Playing, Paused, GameOver, Victory }
    /// <summary>
    /// State machine cấp run: Menu, Playing, Paused, GameOver, Victory.
    /// Đây là nơi tạo Player, chuyển scene, đóng băng Time.timeScale và kết thúc run.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public RunState State { get; private set; }
        public PlayerHealth Player { get; private set; }
        public RoomManager Rooms { get; private set; }
        public ScoreManager Score { get; private set; }
        public float TimePlayed { get; private set; }
        public bool IsPlaying => State == RunState.Playing;
        void Awake()
        {
            // GameManager là state machine cấp run: Menu, Playing, Paused, GameOver và Victory.
            Instance = this;
            Time.timeScale = 1;
            Score = GetComponent<ScoreManager>();
            Rooms = GetComponent<RoomManager>();
            State = SceneManager.GetActiveScene().name == "MainMenu" ? RunState.Menu : RunState.Playing;
        }
        void Start()
        {
            if (State == RunState.Playing)
            {
                Player = Instantiate(Resources.Load<GameObject>("Prefabs/Player")).GetComponent<PlayerHealth>();
                Rooms.EnterRoom(0);
                Camera.main.GetComponent<CameraFollow>().Target = Player.transform;
            }
            else Rooms.CreateBackdrop();
            AudioManager.Instance.SetBoss(false);
        }
        void Update() { if (IsPlaying) TimePlayed += Time.deltaTime; }
        public void Play() { Time.timeScale = 1; SceneManager.LoadScene("Game"); }
        public void MainMenu() { Time.timeScale = 1; SceneManager.LoadScene("MainMenu"); }
        public void Pause(bool paused)
        {
            if (State != RunState.Playing && State != RunState.Paused) return;
            State = paused ? RunState.Paused : RunState.Playing;
            Time.timeScale = paused ? 0 : 1;
        }
        public void Finish(bool victory)
        {
            // Kết thúc run lưu tổng điểm ranking một lần, sau đó đóng băng gameplay.
            if (!IsPlaying) return;
            State = victory ? RunState.Victory : RunState.GameOver;
            // Chỉ lưu ranking một lần với tổng điểm cuối cùng, tránh mỗi phòng tạo một kỷ lục riêng.
            SaveManager.SaveRun(Score.Points, Rooms.Index + 1);
            Time.timeScale = 0;
            AudioManager.Instance.Play(victory ? "victory" : "gameover");
        }
        void OnDestroy() { if (Instance == this) Instance = null; Time.timeScale = 1; }
    }
}
