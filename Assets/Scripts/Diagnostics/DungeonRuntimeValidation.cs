#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

namespace DungeonEscape
{
    public sealed class DungeonRuntimeValidation : MonoBehaviour
    {
        bool finished;
        readonly List<string> passed = new List<string>();
        readonly List<string> errors = new List<string>();
        int oldHigh, oldRoom; float oldVolume;
        void Awake()
        {
            DontDestroyOnLoad(gameObject); Application.logMessageReceived += Log;
            oldHigh = SaveManager.HighScore; oldRoom = SaveManager.HighestRoom; oldVolume = SaveManager.Volume;
        }
        void Log(string message, string stack, LogType type)
        {
            // Unity 6.5 Search index can throw on a new headless project; it is Editor-only.
            if (stack.Contains("UnityEditor.Search.SearchDatabase")) { Debug.LogWarning("Editor Search indexing issue excluded from gameplay errors."); return; }
            if (type == LogType.Exception || type == LogType.Error) errors.Add(message);
        }
        IEnumerator Start()
        {
            yield return null;
            IEnumerator sequence = Exercise();
            while (true)
            {
                object current = null; bool next = false;
                try { next = sequence.MoveNext(); if (next) current = sequence.Current; }
                catch (Exception e) { Fail(e.ToString()); yield break; }
                if (!next) break;
                yield return current;
            }
            if (errors.Count > 0) { Fail(string.Join("\n", errors)); yield break; }
            finished = true; RestorePrefs();
            System.IO.Directory.CreateDirectory("Logs");
            System.IO.File.WriteAllLines("Logs/runtime-results.txt", passed);
            Debug.Log("DUNGEON_RUNTIME_VALIDATION_SUCCESS\n" + string.Join("\n", passed));
            EditorApplication.Exit(0);
        }
        void Check(bool condition, string description)
        { if (!condition) throw new Exception("FAILED: " + description); passed.Add("PASS: " + description); }
        void Teleport(PlayerHealth player, Vector2 position)
        {
            player.transform.position = position;
            var body = player.GetComponent<Rigidbody2D>(); body.position = position; body.linearVelocity = Vector2.zero; body.WakeUp(); Physics2D.SyncTransforms();
        }
        void KillRoom()
        {
            foreach (var enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)) if (!enemy.Dead) enemy.Damage(100000);
        }
        IEnumerator Exercise()
        {
            yield return new WaitForSeconds(.25f);
            var g = GameManager.Instance; var p = g.Player; var w = p.GetComponent<WeaponManager>();
            Check(g.IsPlaying && p.Current == 100 && g.Rooms.EnemiesRemaining == 3, "Game scene starts with 100 HP and three skeletons");
            Check(!g.Rooms.Cleared, "Exit remains locked while enemies survive");
            foreach (var e in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None)) { e.enabled = false; e.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; }
            var target = FindFirstObjectByType<EnemyHealth>(); target.transform.position = new Vector3(3, 0); target.GetComponent<Rigidbody2D>().position = new Vector2(3, 0);
            Teleport(p, Vector2.zero); Physics2D.SyncTransforms();
            Bullet.Spawn(new Vector2(.7f, 0), Vector2.right, 22, 20, false);
            yield return new WaitForSeconds(.25f);
            Check(target.Current == 30, "Swept player projectile deals exactly 20 damage to skeleton");
            int hp = p.Current;
            Bullet.Spawn(new Vector2(2, 0), Vector2.left, 12, 15, true);
            yield return new WaitForSeconds(.3f);
            Check(p.Current == hp - 15, "Enemy projectile hits player through real physics query");
            var wallProbe = Physics2D.CircleCast(new Vector2(0, 8), .09f, Vector2.up, 4, LayerMask.GetMask("Wall"));
            Check(wallProbe.collider != null, "North wall is present in physics queries");
            var wallBullet = Bullet.Spawn(new Vector2(0, 8), Vector2.up, 22, 20, false);
            yield return new WaitForSeconds(.15f);
            Check(!wallBullet.gameObject.activeSelf, "Projectile returns to pool after wall impact; position=" + wallBullet.transform.position + ", wall=" + wallProbe.collider.bounds);
            Teleport(p, new Vector2(13.7f, 4)); p.GetComponent<PlayerMovement>().enabled = false;
            p.GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * 5;
            yield return new WaitForSeconds(.5f);
            Check(p.transform.position.x < 14.2f, "Solid east wall blocks player movement");
            p.GetComponent<PlayerMovement>().enabled = true; Teleport(p, Vector2.zero);
            int reserve = w.Reserve; w.Consume(); w.Consume();
            Check(w.Ammo == 10 && w.Reload(), "Partial magazine reload begins");
            yield return new WaitForSeconds(1.65f);
            Check(w.Ammo == 12 && w.Reserve == reserve - 2, "Reload transfers only missing rounds from reserve");
            for (int i = 0; i < 12; i++) w.Consume();
            Check(!w.Consume(), "Empty magazine cannot shoot");
            w.Reload(); yield return new WaitForSeconds(1.65f);
            w.Unlock(1); Check(w.Current.Damage == 10 && w.Ammo == 30, "SMG unlock and magazine");
            w.Unlock(2); Check(w.Current.Pellets == 6 && w.Ammo == 6, "Shotgun has six pellets and six shells");
            w.Select(0);
            p.Heal(100); Check(p.Current == 100, "Healing clamps to maximum HP");
            yield return new WaitForSeconds(.7f);
            p.GetComponent<PlayerDash>().TryDash(); p.Damage(25);
            Check(p.Current == 100 && !p.GetComponent<PlayerDash>().TryDash(), "Dash grants invulnerability and enforces cooldown");
            yield return new WaitForSeconds(.3f); Teleport(p, Vector2.zero);
            int coins = g.Score.Coins; Pickup.Create(PickupType.Coin, p.transform.position, 3); Physics2D.SyncTransforms();
            yield return new WaitForSeconds(.12f);
            Check(g.Score.Coins == coins + 3, "Coin trigger collects on actual player overlap");
            p.Damage(30); Pickup.Create(PickupType.Health, p.transform.position); Physics2D.SyncTransforms();
            yield return new WaitForSeconds(.15f);
            Check(p.Current == 95, "Potion trigger restores 25 HP");
            int ammunition = w.Reserve; Pickup.Create(PickupType.Ammo, p.transform.position); Physics2D.SyncTransforms();
            yield return new WaitForSeconds(.12f);
            Check(w.Reserve == ammunition + 30, "Ammo trigger adds thirty reserve rounds");
            Chest chest = FindFirstObjectByType<Chest>(); int score = g.Score.Points; chest.Open(); chest.Open();
            Check(g.Score.Points == score + 300, "Chest reward is granted exactly once");
            var route = new List<Vector2>(); g.Rooms.Navigation.FindPath(new Vector2(-7, 3), new Vector2(0, 3), route);
            Check(route.Count > 0 && route.Exists(v => Mathf.Abs(v.y - 3) > .5f), "Navigation routes around blocking pillar");
            g.Pause(true); float pausedTime = Time.time;
            yield return new WaitForSecondsRealtime(.2f);
            Check(Time.timeScale == 0 && Mathf.Abs(Time.time - pausedTime) < .001f, "Pause freezes scaled gameplay time");
            g.Pause(false); Check(Time.timeScale == 1, "Resume restores gameplay time");
            KillRoom(); yield return null;
            Check(g.Rooms.Cleared && g.Score.RoomsCleared == 1, "Final enemy death clears room and unlocks gate");
            Teleport(p, new Vector2(13.4f, 0)); yield return null; yield return null;
            Check(g.Rooms.Index == 1 && g.Rooms.EnemiesRemaining == 4, "Crossing open gate enters room two with four enemies");
            KillRoom(); g.Rooms.EnterRoom(2); KillRoom(); g.Rooms.EnterRoom(3); yield return null;
            Check(g.Rooms.IsShop && g.Rooms.Cleared, "Shop is a safe room with open exit");
            Teleport(p, new Vector2(0, 1)); g.Score.AddCoins(200); var shop = g.GetComponent<ShopManager>();
            float damage = w.DamageMultiplier; Check(shop.Buy(4) && w.DamageMultiplier > damage, "Shop spends coins and upgrades damage");
            int max = p.Maximum; Check(shop.Buy(6) && p.Maximum == max + 20, "Max health purchase increases cap by twenty");
            int balance = g.Score.Coins; Check(!shop.Buy(2) && balance == g.Score.Coins, "Owned weapon cannot charge coins twice");
            g.Rooms.EnterRoom(4); yield return null; Check(g.Rooms.EnemiesRemaining == 8, "Final normal room spawns eight enemies"); KillRoom();
            g.Rooms.EnterRoom(5); yield return null;
            var boss = g.Rooms.Boss; Check(boss.Current == 2000, "Dungeon Guardian starts with 2000 HP");
            boss.Damage(1001); Check(boss.GetComponent<BossController>().PhaseTwo, "Guardian enters phase two below half HP");
            p.UpgradeHealth(10000); Teleport(p, new Vector2(-11, -6));
            yield return new WaitForSeconds(8.3f);
            Check(g.Rooms.EnemiesRemaining >= 4, "Boss summons skeleton reinforcements");
            Check(FindObjectsByType<Bullet>(FindObjectsSortMode.None).Length > 0, "Boss emits projectiles during combat");
            boss.Damage(2000);
            Check(g.State == RunState.Victory && Time.timeScale == 0 && g.Score.RoomsCleared == 5, "Guardian death awards victory and five combat rooms");
            Check(SaveManager.HighScore >= g.Score.Points && SaveManager.HighestRoom == 6, "High score and deepest room are saved");
            g.Play(); yield return null; yield return new WaitForSeconds(.25f);
            g = GameManager.Instance; Check(g.IsPlaying && g.Score.Points == 0 && g.Player.Current == 100, "Restart creates clean run state");
            g.Player.Damage(1000); Check(g.State == RunState.GameOver && Time.timeScale == 0, "Fatal damage enters Game Over and freezes gameplay");
            g.MainMenu(); yield return null; yield return null;
            Check(GameManager.Instance.State == RunState.Menu && SceneManager.GetActiveScene().name == "MainMenu", "Main menu navigation works after Game Over");
        }
        void RestorePrefs()
        {
            PlayerPrefs.SetInt("DungeonEscape.HighScore", oldHigh); PlayerPrefs.SetInt("DungeonEscape.HighestRoom", oldRoom);
            PlayerPrefs.SetFloat("DungeonEscape.Volume", oldVolume); PlayerPrefs.Save();
        }
        void Fail(string error) { finished = true; RestorePrefs(); Debug.LogError("DUNGEON_RUNTIME_VALIDATION_FAILED: " + error); EditorApplication.Exit(1); }
        void Update() { if (!finished && Time.realtimeSinceStartup > 180) Fail("Validation timeout"); }
        void OnDestroy() { Application.logMessageReceived -= Log; }
    }
}
#endif
