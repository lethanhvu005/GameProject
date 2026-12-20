using UnityEngine;
namespace DungeonEscape
{
    public sealed class PlayerAim : MonoBehaviour
    {
        public Transform Gun;
        public Vector2 Direction { get; private set; } = Vector2.right;
        public Vector2 Muzzle => (Vector2)Gun.position + Direction * .7f;
        Camera view;
        float recoil, flashTimer;
        SpriteRenderer muzzleFlash;
        void Start()
        {
            view = Camera.main;
            var flashGo = new GameObject("Muzzle flash");
            flashGo.transform.SetParent(Gun, false);
            flashGo.transform.localPosition = new Vector3(.55f, 0, 0);
            flashGo.transform.localScale = Vector3.one * 1.4f;
            muzzleFlash = flashGo.AddComponent<SpriteRenderer>();
            muzzleFlash.sprite = RuntimeSprite.Load("glow");
            muzzleFlash.sortingOrder = 25;
            muzzleFlash.color = new Color(1, .85f, .35f, 0);
        }
        public void Kick(bool empowered = false)
        {
            recoil = empowered ? .18f : .11f;
            flashTimer = Time.time + .065f;
            if (muzzleFlash)
            {
                muzzleFlash.color = empowered ? new Color(1f, .92f, .35f, .95f) : new Color(.45f, .95f, 1f, .85f);
                muzzleFlash.transform.localScale = Vector3.one * (empowered ? 2.1f : 1.4f);
            }
        }
        void Update()
        {
            if (!GameManager.Instance.IsPlaying) return;
            if (!view) view = Camera.main;
            Vector2 mouse = view.ScreenToWorldPoint(Input.mousePosition);
            Direction = (mouse - (Vector2)transform.position).normalized;
            if (Direction.sqrMagnitude < .1f) Direction = Vector2.right;
            recoil = Mathf.MoveTowards(recoil, 0, Time.deltaTime * 1.2f);
            Vector2 offset = Direction * (.22f - recoil);
            Gun.localPosition = new Vector3(offset.x, -.12f + Direction.y * .18f + offset.y * .2f, 0);
            Gun.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg);
            Gun.localScale = new Vector3(1, Direction.x < 0 ? -1 : 1, 1);
            if (muzzleFlash && Time.time >= flashTimer)
            {
                var c = muzzleFlash.color;
                c.a = Mathf.MoveTowards(c.a, 0, Time.deltaTime * 18f);
                muzzleFlash.color = c;
            }
        }
    }
}
