using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    public enum AIState { Idle, Chase, Attack, Dead }
    /// <summary>
    /// FSM điều khiển hành vi quái: Idle, Chase, Attack và Dead.
    /// Quái dùng GridNavigation để đi vòng vật cản thay vì đi xuyên tường.
    /// </summary>
    public sealed class EnemyAI : MonoBehaviour
    {
        // FSM của quái: Idle khi chưa thấy Player, Chase khi truy đuổi, Attack khi vào tầm, Dead khi chết.
        public float Speed = 2.5f, DetectionRange = 25, AttackDistance = .9f;
        public AIState State { get; private set; }
        public Vector2 Motion { get; private set; }
        Rigidbody2D body; EnemyHealth health; EnemyAttack attack; EnemyArcher archer; BossController boss;
        readonly List<Vector2> route = new List<Vector2>();
        int node; float repath; Vector2 targetDirection;
        void Awake()
        {
            body = GetComponent<Rigidbody2D>(); health = GetComponent<EnemyHealth>(); attack = GetComponent<EnemyAttack>();
            archer = GetComponent<EnemyArcher>(); boss = GetComponent<BossController>();
        }
        void Update()
        {
            var game = GameManager.Instance;
            if (!game.IsPlaying || !game.Player || health.Dead) { Motion = Vector2.zero; return; }
            Vector2 delta = game.Player.transform.position - transform.position;
            if (boss && boss.Charging) { Motion = boss.ChargeDirection * boss.ChargeSpeed; State = AIState.Attack; return; }
            if (boss && boss.Telegraphing) { Motion = Vector2.zero; State = AIState.Attack; return; }
            // Ngoài DetectionRange, quái đứng Idle và không chạy logic truy đuổi.
            if (delta.magnitude > DetectionRange) { State = AIState.Idle; Motion = Vector2.zero; return; }
            // Linecast kiểm tra đường nhìn trước khi chuyển từ Chase sang Attack.
            bool sight = !Physics2D.Linecast(transform.position, game.Player.transform.position, LayerMask.GetMask("Wall", "Destructible"));
            // Archer ưu tiên Attack tầm xa, lùi lại nếu Player tiến quá gần.
            if (archer && sight && delta.magnitude < 8)
            {
                State = AIState.Attack; archer.TryFire(delta.normalized);
                Motion = delta.magnitude < 4 ? -delta.normalized * Speed : Vector2.zero;
                if (Physics2D.CircleCast(transform.position, .4f, Motion.normalized, .7f, LayerMask.GetMask("Wall", "Destructible"))) Motion = Vector2.zero;
            }
            // Quái cận chiến chỉ tấn công khi đủ gần và có đường nhìn rõ ràng.
            else if (delta.magnitude <= AttackDistance && sight)
            { State = AIState.Attack; Motion = Vector2.zero; attack.TryAttack(game.Player); }
            else
            {
                State = AIState.Chase;
                // Repath theo chu kỳ thay vì BFS mỗi frame để giảm tải.
                if (Time.time >= repath)
                {
                    repath = Time.time + .45f + Random.value * .1f;
                    game.Rooms.Navigation.FindPath(transform.position, game.Player.transform.position, route); node = 0;
                }
                while (node < route.Count && Vector2.Distance(transform.position, route[node]) < .28f) node++;
                targetDirection = node < route.Count ? (route[node] - (Vector2)transform.position).normalized : (sight ? delta.normalized : Vector2.zero);
                Motion = targetDirection * Speed * (boss && boss.PhaseTwo ? 1.4f : 1);
            }
            if (boss && delta.magnitude < AttackDistance) attack.TryAttack(game.Player);
        }
        void FixedUpdate() { body.linearVelocity = GameManager.Instance.IsPlaying && !health.Dead ? Motion : Vector2.zero; }
        public void SetDead() { State = AIState.Dead; Motion = Vector2.zero; body.linearVelocity = Vector2.zero; }
    }
}
