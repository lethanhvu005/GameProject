using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    public sealed class EffectPool : MonoBehaviour
    {
        enum Mode { Spark, Ring, Ghost, Shell, Decal, Slash }
        static readonly Queue<EffectPool> Pool = new Queue<EffectPool>();
        SpriteRenderer visual;
        Vector2 velocity;
        float end, life, startScale, endScale, spin, baseAlpha = 1f;
        Mode mode;

        static EffectPool Acquire(string spriteName, int order)
        {
            EffectPool effect = null;
            while (Pool.Count > 0 && !effect) effect = Pool.Dequeue();
            if (!effect)
            {
                var go = new GameObject("Pooled FX");
                effect = go.AddComponent<EffectPool>();
                effect.visual = go.AddComponent<SpriteRenderer>();
            }
            effect.visual.sprite = RuntimeSprite.Load(spriteName);
            effect.visual.flipX = false;
            effect.visual.sortingOrder = order;
            effect.transform.rotation = Quaternion.identity;
            effect.spin = 0;
            effect.baseAlpha = 1f;
            return effect;
        }

        public static void Burst(Vector2 position, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var effect = Acquire("spark", 60);
                effect.mode = Mode.Spark;
                effect.transform.position = position;
                effect.startScale = Random.Range(.55f, 1.45f);
                effect.endScale = effect.startScale * .15f;
                effect.transform.localScale = Vector3.one * effect.startScale;
                effect.velocity = Random.insideUnitCircle * Random.Range(2.2f, 5.5f);
                effect.life = Random.Range(.22f, .55f);
                effect.end = Time.time + effect.life;
                effect.spin = Random.Range(-360f, 360f);
                effect.baseAlpha = color.a;
                effect.visual.color = color;
                effect.gameObject.SetActive(true);
            }
        }

        public static void Shockwave(Vector2 position, Color color, float maxScale = 2.8f, float duration = .32f)
        {
            var effect = Acquire("ring", 58);
            effect.mode = Mode.Ring;
            effect.transform.position = position;
            effect.startScale = .25f;
            effect.endScale = maxScale;
            effect.transform.localScale = Vector3.one * effect.startScale;
            effect.velocity = Vector2.zero;
            effect.life = duration;
            effect.end = Time.time + duration;
            effect.baseAlpha = color.a > 0 ? color.a : .85f;
            effect.visual.color = color;
            effect.gameObject.SetActive(true);
        }

        public static void Ghost(Sprite sprite, Vector2 position, Vector3 scale, Color color, float duration = .22f, bool flipX = false)
        {
            if (!sprite) return;
            var effect = Acquire("spark", 14);
            effect.visual.sprite = sprite;
            effect.visual.flipX = flipX;
            effect.mode = Mode.Ghost;
            effect.transform.position = position;
            effect.startScale = scale.x;
            effect.endScale = scale.x * .88f;
            effect.transform.localScale = scale;
            effect.velocity = Vector2.zero;
            effect.life = duration;
            effect.end = Time.time + duration;
            effect.baseAlpha = color.a;
            effect.visual.color = color;
            effect.gameObject.SetActive(true);
        }

        public static void Shell(Vector2 position, Vector2 ejectDirection)
        {
            var effect = Acquire("shell", 45);
            effect.mode = Mode.Shell;
            effect.transform.position = position;
            effect.startScale = .95f;
            effect.endScale = .95f;
            effect.transform.localScale = Vector3.one * .95f;
            effect.velocity = ejectDirection.normalized * Random.Range(2.4f, 4.2f) + Vector2.up * Random.Range(1.2f, 2.2f);
            effect.life = .55f;
            effect.end = Time.time + effect.life;
            effect.spin = Random.Range(420f, 840f) * (Random.value > .5f ? 1 : -1);
            effect.baseAlpha = 1f;
            effect.visual.color = Color.white;
            effect.gameObject.SetActive(true);
        }

        public static void Slash(Vector2 position, Vector2 direction, Color color, float scale = 1.6f)
        {
            var effect = Acquire("slash", 62);
            effect.mode = Mode.Slash;
            effect.transform.position = position;
            effect.startScale = scale * .7f;
            effect.endScale = scale * 1.25f;
            effect.transform.localScale = Vector3.one * effect.startScale;
            effect.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            effect.velocity = direction.normalized * 2.5f;
            effect.life = .18f;
            effect.end = Time.time + effect.life;
            effect.baseAlpha = .95f;
            effect.visual.color = color;
            effect.gameObject.SetActive(true);
        }

        public static void Decal(Vector2 position, string spriteName, Color color, float scale = 1f, float duration = 5f)
        {
            var effect = Acquire(spriteName, -18);
            effect.mode = Mode.Decal;
            effect.transform.position = position;
            effect.startScale = scale;
            effect.endScale = scale;
            effect.transform.localScale = Vector3.one * scale;
            effect.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            effect.velocity = Vector2.zero;
            effect.life = duration;
            effect.end = Time.time + duration;
            effect.baseAlpha = color.a;
            effect.visual.color = color;
            effect.gameObject.SetActive(true);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float remain = end - Time.time;
            float progress = 1f - Mathf.Clamp01(remain / life);

            if (mode == Mode.Shell)
            {
                velocity.y -= 9.5f * dt;
                velocity *= 1f - dt * 2.5f;
                transform.position += (Vector3)(velocity * dt);
                transform.Rotate(0, 0, spin * dt);
            }
            else if (mode == Mode.Spark || mode == Mode.Slash)
            {
                transform.position += (Vector3)(velocity * dt);
                velocity *= 1f - dt * 3.2f;
                if (spin != 0) transform.Rotate(0, 0, spin * dt);
                float s = Mathf.Lerp(startScale, endScale, progress);
                transform.localScale = Vector3.one * s;
            }
            else if (mode == Mode.Ring)
            {
                float ease = 1f - Mathf.Pow(1f - progress, 2.2f);
                float s = Mathf.Lerp(startScale, endScale, ease);
                transform.localScale = Vector3.one * s;
            }
            else if (mode == Mode.Ghost)
            {
                float s = Mathf.Lerp(startScale, endScale, progress);
                transform.localScale = Vector3.one * s;
            }

            var c = visual.color;
            c.a = mode == Mode.Decal
                ? baseAlpha * Mathf.Clamp01(remain / 1.2f)
                : baseAlpha * Mathf.Clamp01(1f - progress);
            visual.color = c;

            if (Time.time >= end)
            {
                gameObject.SetActive(false);
                Pool.Enqueue(this);
            }
        }
    }
}
