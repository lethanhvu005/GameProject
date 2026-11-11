using UnityEngine;
namespace DungeonEscape
{
    public sealed class PlayerAim : MonoBehaviour
    {
        public Transform Gun;
        public Vector2 Direction { get; private set; } = Vector2.right;
        public Vector2 Muzzle => (Vector2)Gun.position + Direction * .7f;
        Camera view;
        void Start() { view = Camera.main; }
        void Update()
        {
            if (!GameManager.Instance.IsPlaying) return;
            Vector2 mouse = view.ScreenToWorldPoint(Input.mousePosition);
            Direction = (mouse - (Vector2)transform.position).normalized;
            if (Direction.sqrMagnitude < .1f) Direction = Vector2.right;
            Gun.localPosition = new Vector3(Direction.x * .22f, -.12f + Direction.y * .18f, 0);
            Gun.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg);
            Gun.localScale = new Vector3(1, Direction.x < 0 ? -1 : 1, 1);
        }
    }
}
