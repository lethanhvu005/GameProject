using UnityEngine;
namespace DungeonEscape
{
    public sealed class TorchFlame : MonoBehaviour
    {
        SpriteRenderer glow, core; float seed, nextDust;
        void Start()
        {
            seed = Random.value * 20;
            var go = new GameObject("Warm light"); go.transform.SetParent(transform, false); go.transform.localScale = Vector3.one * 4.5f;
            glow = go.AddComponent<SpriteRenderer>(); glow.sprite = RuntimeSprite.Load("glow"); glow.sortingOrder = -5;

            var inner = new GameObject("Flame core"); inner.transform.SetParent(transform, false); inner.transform.localPosition = new Vector3(0, .12f, 0);
            inner.transform.localScale = Vector3.one * 1.6f;
            core = inner.AddComponent<SpriteRenderer>(); core.sprite = RuntimeSprite.Load("glow"); core.sortingOrder = 9;
        }
        void Update()
        {
            bool steady = UIManager.Instance && UIManager.Instance.ReducedMotion;
            float n = steady ? .5f : Mathf.PerlinNoise(seed, Time.time * 6.5f);
            float flicker = .16f + n * .14f;
            glow.color = new Color(1, .5f, .14f, flicker);
            glow.transform.localScale = Vector3.one * (4.2f + n * .8f);
            if (core)
            {
                core.color = new Color(1f, .88f, .35f, .35f + n * .25f);
                core.transform.localScale = Vector3.one * (1.3f + n * .45f);
            }
            if (!steady && Time.time > nextDust)
            {
                nextDust = Time.time + .45f;
                EffectPool.Burst((Vector2)transform.position + Vector2.up * .2f + Random.insideUnitCircle * .35f, new Color(1f, .72f, .25f, .65f), 1);
            }
        }
    }
}
