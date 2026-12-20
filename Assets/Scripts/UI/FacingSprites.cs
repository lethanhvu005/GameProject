using UnityEngine;

namespace DungeonEscape
{
    // Counterclockwise sectors starting at east. Only the west half needs mirroring.
    internal sealed class FacingSprites
    {
        readonly Sprite[] views;
        int sector;
        public bool FacingAway => sector > 0 && sector < views.Length / 2;
        public FacingSprites(string actor)
        {
            bool merchant = actor == "merchant";
            string fallback = merchant ? actor : actor + "_0";
            Sprite front = DungeonAtlas.Get(actor, fallback);
            Sprite back = DungeonAtlas.Get(actor == "hero" ? "back" : actor + "_back", merchant ? actor : actor + "_2");
            Sprite side = DungeonAtlas.Get(actor == "hero" ? "side" : actor + "_side", merchant ? actor : actor + "_4");
            if (merchant) views = new[] { side, back, side, front };
            else
            {
                Sprite near = DungeonAtlas.Get(actor + "_near", fallback);
                Sprite far = DungeonAtlas.Get(actor + "_far", actor + "_2");
                views = new[] { side, far, back, far, side, near, front, near };
            }
            sector = views.Length * 3 / 4;
        }

        public static int Select(Vector2 direction, int previous, int count)
        {
            if (direction.sqrMagnitude < .0001f) return previous;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float step = 360f / count;
            // A small margin avoids flickering between two poses along a boundary.
            if (Mathf.Abs(Mathf.DeltaAngle(angle, previous * step)) <= step * .5f + 4f) return previous;
            return (Mathf.RoundToInt(angle / step) + count) % count;
        }
        public void Apply(SpriteRenderer body, Vector2 direction)
        {
            sector = Select(direction, sector, views.Length);
            body.sprite = views[sector];
            body.flipX = sector > views.Length / 4 && sector < views.Length * 3 / 4;
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("Dungeon Escape/Validate direction sprites")]
        static void Validate()
        {
            var probe = new GameObject("Direction preview", typeof(SpriteRenderer));
            probe.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                var renderer = probe.GetComponent<SpriteRenderer>();
                foreach (string actor in new[] { "hero", "skeleton", "bat", "orc", "archer", "guardian", "merchant" })
                {
                    var set = new FacingSprites(actor);
                    int count = actor == "merchant" ? 4 : 8;
                    for (int i = 0; i < count; i++)
                    {
                        float angle = i * 2 * Mathf.PI / count;
                        Vector2 look = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                        set.Apply(renderer, look);
                        if (!renderer.sprite || renderer.flipX != (look.x < -.01f) ||
                            set.FacingAway != (look.y > .01f) || !renderer.sprite.texture.name.StartsWith("Dungeon"))
                            throw new System.InvalidOperationException($"Invalid {actor} direction {i}");
                        for (int previous = 0; previous < count; previous++)
                            if (Select(look, previous, count) != i || Select(Vector2.zero, previous, count) != previous)
                                throw new System.InvalidOperationException($"Unexpected turn from {previous} to {i}");
                    }
                }
                Debug.Log("Validated eight-way combat poses and four-way merchant poses.");
            }
            finally { Object.DestroyImmediate(probe); }
        }
#endif
    }
}
