using UnityEngine;
namespace DungeonEscape
{
    [DefaultExecutionOrder(-40)]
    public sealed class ActorVisual : MonoBehaviour
    {
        public string ArtName = "hero";
        public Transform Body;
        SpriteRenderer renderer2D, aura; FacingSprites views; EnemyAI ai; Rigidbody2D physicsBody;
        PlayerAim playerAim; EnemyHealth enemyHealth; BossController boss;
        float flashEnd, attackEnd, deadAt = -1, nextStepDust; Vector2 facing = Vector2.down;
        Color baseTint = Color.white;
        void Awake()
        {
            renderer2D = Body.GetComponent<SpriteRenderer>(); physicsBody = GetComponent<Rigidbody2D>();
            playerAim = GetComponent<PlayerAim>(); enemyHealth = GetComponent<EnemyHealth>(); boss = GetComponent<BossController>();
            ai = GetComponent<EnemyAI>();
            views = new FacingSprites(ArtName);
            views.Apply(renderer2D, facing);
            var glowGo = new GameObject("Ambient aura");
            glowGo.transform.SetParent(transform, false);
            glowGo.transform.localPosition = new Vector3(0, -.05f, 0);
            bool isHero = ArtName == "hero";
            bool isBoss = ArtName == "guardian";
            glowGo.transform.localScale = Vector3.one * (isBoss ? 4.2f : (isHero ? 2.6f : 1.7f));
            aura = glowGo.AddComponent<SpriteRenderer>();
            aura.sprite = RuntimeSprite.Load("glow");
            aura.sortingOrder = 11;
            aura.color = isHero ? new Color(.2f, .85f, 1f, .22f) : isBoss ? new Color(.85f, .25f, .95f, .32f) : new Color(.9f, .3f, .4f, .1f);
        }
        public void SetEliteTint(Color tint)
        {
            baseTint = tint;
            if (aura) aura.color = new Color(tint.r, tint.g, tint.b, .35f);
        }
        public void Flash() { flashEnd = Time.time + .14f; }
        Vector2 strike;
        public void Attack() { Attack(Vector2.zero); }
        public void Attack(Vector2 direction)
        {
            attackEnd = Time.time + .18f;
            strike = direction;
        }
        Vector2 LookDirection(Vector2 movement)
        {
            if (playerAim) return playerAim.Direction;
            if (boss && (boss.Telegraphing || boss.Charging)) return boss.ChargeDirection;
            if (Time.time < attackEnd && strike.sqrMagnitude > .001f) return strike;
            var game = GameManager.Instance;
            if (ai && ai.State == AIState.Attack && game && game.Player)
                return game.Player.transform.position - transform.position;
            if (ai && ai.Motion.sqrMagnitude > .001f) return ai.Motion;
            return movement;
        }
        public void Die() { deadAt = Time.unscaledTime; if (aura) aura.enabled = false; }
        void LateUpdate()
        {
            // Chọn frame theo hướng nhìn và vận tốc; death/hit/attack được thể hiện bằng pose và màu.
            Vector2 move = physicsBody.linearVelocity;
            if (deadAt < 0 && GameManager.Instance && GameManager.Instance.IsPlaying)
            {
                Vector2 look = LookDirection(move);
                if (look.sqrMagnitude > .001f) facing = look;
                views.Apply(renderer2D, facing);
                if (playerAim) playerAim.SortWeapon(views.FacingAway, renderer2D.sortingOrder);
            }
            bool moving = move.sqrMagnitude > .05f;

            Color targetColor = baseTint;
            if (boss && boss.PhaseTwo) targetColor = Color.Lerp(baseTint, new Color(1f, .55f, .85f), .5f + Mathf.Sin(Time.time * 8) * .3f);
            renderer2D.color = Time.time < flashEnd ? new Color(1, .3f, .35f) : targetColor;

            float attackRatio = Time.time < attackEnd ? (attackEnd - Time.time) / .18f : 0;
            float sx = 1 + attackRatio * .22f + (moving ? Mathf.Sin(Time.time * 20) * .04f : 0);
            float sy = 1 - attackRatio * .12f + (moving ? -Mathf.Sin(Time.time * 20) * .04f : Mathf.Sin(Time.time * 3) * .025f);
            if (ArtName == "bat") sy += Mathf.Sin(Time.time * 18) * .18f;
            Body.localScale = new Vector3(sx, sy, 1);
            float tilt = moving ? Mathf.Clamp(-move.x, -4f, 4f) : 0;
            if (moving && ArtName != "bat") tilt += Mathf.Sin(Time.time * 10) * 2f;
            Body.localRotation = Quaternion.Euler(0, 0, tilt);
            Body.localPosition = Vector3.up * (moving ? Mathf.Abs(Mathf.Sin(Time.time * 10)) * .06f : Mathf.Sin(Time.time * 2.5f) * .02f);

            if (moving && Time.time >= nextStepDust && deadAt < 0)
            {
                nextStepDust = Time.time + (ArtName == "hero" ? .18f : .28f);
                EffectPool.Burst((Vector2)transform.position + Vector2.down * .35f, new Color(.65f, .72f, .85f, .45f), 1);
            }

            if (aura && deadAt < 0)
            {
                float pulse = 1 + Mathf.Sin(Time.time * 4) * .08f;
                if (boss && boss.Telegraphing) aura.color = new Color(1, .15f, .2f, .55f);
                else if (boss && boss.PhaseTwo) aura.color = new Color(1, .2f, .75f, .38f * pulse);
                else if (boss) aura.color = new Color(.85f, .25f, .95f, .32f);
            }

            if (deadAt >= 0)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - deadAt) / .45f);
                Body.localScale = new Vector3(1 + t * .2f, 1 - t * .85f, 1);
                Body.localRotation = Quaternion.Euler(0, 0, t * 88);
                renderer2D.color = new Color(1, .3f, .3f, 1 - t * .8f);
            }
        }
        void OnGUI()
        {
            if (!GameManager.Instance || !GameManager.Instance.IsPlaying || !UIManager.Instance || UIManager.Instance.BlocksShooting) return;
            if (!enemyHealth || enemyHealth.Dead || enemyHealth.Kind == EnemyKind.Guardian) return;
            bool showBar = enemyHealth.Current < enemyHealth.MaxHealth || enemyHealth.IsElite;
            if (!showBar) return;
            Vector3 p = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * (enemyHealth.IsElite ? 1.05f : .85f));
            if (p.z <= 0) return;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            float w = (enemyHealth.IsElite ? 54 : 44) * scale, h = (enemyHealth.IsElite ? 6 : 5) * scale;
            float x = p.x - w * .5f, y = Screen.height - p.y;
            GUI.color = new Color(.06f, .05f, .1f, .92f);
            GUI.DrawTexture(new Rect(x - 1, y - 1, w + 2, h + 2), Texture2D.whiteTexture);
            GUI.color = enemyHealth.IsElite ? new Color(1f, .72f, .2f) : new Color(.92f, .25f, .42f);
            GUI.DrawTexture(new Rect(x, y, w * enemyHealth.Current / enemyHealth.MaxHealth, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
