using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    public sealed class EffectPool : MonoBehaviour
    {
        static readonly Queue<EffectPool> Pool = new Queue<EffectPool>();
        SpriteRenderer visual; Vector2 velocity; float end, life;
        public static void Burst(Vector2 position, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                EffectPool effect = null;
                while (Pool.Count > 0 && !effect) effect = Pool.Dequeue();
                if (!effect)
                {
                    var go = new GameObject("Pooled spark"); effect = go.AddComponent<EffectPool>();
                    effect.visual = go.AddComponent<SpriteRenderer>(); effect.visual.sprite = RuntimeSprite.Load("spark"); effect.visual.sortingOrder = 60;
                }
                effect.transform.position = position; effect.transform.localScale = Vector3.one * Random.Range(.5f, 1.5f);
                effect.velocity = Random.insideUnitCircle * 4; effect.life = Random.Range(.2f, .55f); effect.end = Time.time + effect.life;
                effect.visual.color = color; effect.gameObject.SetActive(true);
            }
        }
        void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime); velocity *= 1 - Time.deltaTime * 3;
            var c = visual.color; c.a = Mathf.Clamp01((end - Time.time) / life); visual.color = c;
            if (Time.time >= end) { gameObject.SetActive(false); Pool.Enqueue(this); }
        }
    }
}
