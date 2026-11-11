using UnityEngine;
namespace DungeonEscape
{
    public sealed class TorchFlame : MonoBehaviour
    {
        SpriteRenderer glow; float seed, nextDust;
        void Start()
        {
            seed = Random.value * 20;
            var go = new GameObject("Warm light"); go.transform.SetParent(transform, false); go.transform.localScale = Vector3.one * 4;
            glow = go.AddComponent<SpriteRenderer>(); glow.sprite = RuntimeSprite.Load("glow"); glow.sortingOrder = -5;
        }
        void Update()
        {
            float flicker = .13f + Mathf.PerlinNoise(seed, Time.time * 5) * .12f;
            glow.color = new Color(1, .47f, .12f, flicker);
            if (Time.time > nextDust)
            { nextDust = Time.time + .65f; EffectPool.Burst((Vector2)transform.position + Random.insideUnitCircle * 2, new Color(.85f, .65f, .3f, .3f), 1); }
        }
    }
}
