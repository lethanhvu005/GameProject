using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Camera top-down bám Target bằng SmoothDamp và clamp trong biên phòng.
    /// Shake được cộng tạm thời khi shotgun/Boss attack để tạo feedback.
    /// </summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform Target;
        [SerializeField] float smoothTime = .15f;
        Vector3 velocity; static float shake;
        public static void Shake(float strength) { shake = Mathf.Max(shake, strength); }
        void FitViewport()
        {
            Camera cam = GetComponent<Camera>();
            if (!cam) return;
            // Ensure the entire 31x19 room + top/bottom HUD docks fit comfortably without HUD covering the walls.
            float minHalfWidth = 16.2f;
            float minHalfHeight = 11.25f;
            cam.orthographicSize = Mathf.Max(minHalfHeight, minHalfWidth / Mathf.Max(.5f, cam.aspect));
        }
        Vector3 Destination()
        {
            FitViewport();
            Camera cam = GetComponent<Camera>(); float halfY = cam.orthographicSize, halfX = halfY * cam.aspect;
            Vector3 p = Target ? Target.position : Vector3.zero;
            p.x = Mathf.Clamp(p.x, -Mathf.Max(0, 15.5f - halfX), Mathf.Max(0, 15.5f - halfX));
            p.y = Mathf.Clamp(p.y, -Mathf.Max(0, 9.5f - halfY), Mathf.Max(0, 9.5f - halfY)); p.z = -10; return p;
        }
        public void Snap() { transform.position = Destination(); velocity = Vector3.zero; }
        void LateUpdate()
        {
            // Camera SmoothDamp bám Player và Clamp vị trí để không vượt khỏi biên map.
            if (Time.timeScale == 0) { FitViewport(); return; }
            Vector3 destination = Destination();
            transform.position = Vector3.SmoothDamp(transform.position, destination, ref velocity, smoothTime);
            if (UIManager.Instance && UIManager.Instance.ReducedMotion) shake = 0;
            if (shake > 0) { transform.position += (Vector3)(Random.insideUnitCircle * shake); shake = Mathf.MoveTowards(shake, 0, Time.deltaTime); }
        }
    }
}
