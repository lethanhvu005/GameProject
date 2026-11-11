using System;
using System.IO;
using UnityEngine;

public static class DungeonAudio
{
    const int Rate = 22050;
    public static void Generate()
    {
        string[] names = { "gun", "reload", "hit", "death", "playerhit", "coin", "pickup", "chest", "door", "boss", "dash", "victory", "gameover" };
        for (int n = 0; n < names.Length; n++)
        {
            int variant = n; float duration = n >= 11 ? 1.6f : n == 7 || n == 8 ? .55f : .18f;
            Write(names[n], duration, time =>
            {
                float f = new[] { 180, 380, 130, 90, 160, 950, 650, 440, 100, 70, 300, 523, 220 }[variant];
                if (variant == 11) f *= Mathf.Pow(2, Mathf.Floor(time * 5) / 12);
                else if (variant == 12) f *= Mathf.Pow(.8f, Mathf.Floor(time * 4));
                else f *= 1 + (variant == 5 || variant == 7 ? time * 2 : -time * .8f);
                float envelope = Mathf.Min(time * 150, 1) * Mathf.Pow(1 - time / duration, 2);
                float noise = variant < 5 ? (Mathf.PerlinNoise(time * 10000, variant * 3.1f) * 2 - 1) * .5f : 0;
                return (Mathf.Sin(time * f * Mathf.PI * 2) * .5f + noise) * envelope * .6f;
            });
        }
        foreach (bool boss in new[] { false, true })
        {
            Write(boss ? "boss_music" : "dungeon_music", 16, time =>
            {
                int[] melody = boss ? new[] { 0, 3, 7, 10, 7, 3, 1, 7 } : new[] { 0, 7, 12, 10, 3, 7, 2, 5 };
                float beat = boss ? .25f : .5f; int note = (int)(time / beat);
                float f = 110 * Mathf.Pow(2, melody[note % melody.Length] / 12f);
                float env = Mathf.Exp(-(time % beat) * (boss ? 9 : 5));
                float tone = Mathf.Sin(time * f * 2 * Mathf.PI) * .2f + Mathf.Sin(time * f * 4 * Mathf.PI) * .07f;
                float drone = Mathf.Sin(time * 55 * 2 * Mathf.PI) * .08f;
                float drum = Mathf.Sin(time * (65 - (time % .5f) * 70) * 2 * Mathf.PI) * Mathf.Exp(-(time % .5f) * 32) * .15f;
                float fade = Mathf.Min(1, time * 4, (16 - time) * 4);
                return (tone * env + drone + drum) * fade;
            });
        }
    }
    static void Write(string name, float duration, Func<float, float> sample)
    {
        int count = Mathf.CeilToInt(duration * Rate);
        using (var writer = new BinaryWriter(File.Create("Assets/Resources/Audio/" + name + ".wav")))
        {
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + count * 2);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
            writer.Write(Rate); writer.Write(Rate * 2); writer.Write((short)2); writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count * 2);
            for (int i = 0; i < count; i++) writer.Write((short)(Mathf.Clamp(sample(i / (float)Rate), -1, 1) * 32767));
        }
    }
}
