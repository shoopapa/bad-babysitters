// What this game sounds like. Every cue is a real recording (Assets/Resources/Sfx); big creatures are the same recordings slowed down.
using System.Collections.Generic; using System.Globalization; using System.Linq; using UnityEngine;
public static class Cues {
    /// cue -> recording, pitch, volume
    static readonly Dictionary<string, (string file, float pitch, float vol)> Map = new Dictionary<string, (string, float, float)> {
        { "bong", ("bell", .62f, 1) }, { "rewind", ("windup", .8f, 1) }, { "smash", ("smash", 1, 1) }, { "monster", ("choke", .85f, 1) }, { "dread", ("thunderfar", .8f, .9f) }, { "drops", ("choke", 1.05f, .8f) }, { "burnt", ("burn", 1, 1) },
        { "happy", ("happy", 1, .9f) }, { "sad", ("cry", .82f, 1) }, { "whimper", ("whine", 1, .8f) }, { "wail", ("wail", .95f, 1) }, { "vomit", ("retch", .9f, 1) }, { "flame", ("flame", .9f, 1) }, { "drool", ("slurp", .85f, 1) }, { "chew", ("chew", .95f, .9f) }, { "bounce", ("ding", .8f, .9f) }, { "light", ("ding", 1, .6f) },
        { "nurse_shh", ("shh", .6f, 1) }, { "nurse_scream", ("scream_f", .55f, 1) }, { "nurse_snore", ("snore", .5f, 1) }, { "nurse_step", ("stomp", .8f, .8f) }, { "nurse_sick", ("retch", .55f, 1) },
        { "rattle", ("rattle", .9f, .9f) }, { "bones", ("bones", .85f, 1) }, { "crowd", ("groan", .65f, 1) }, { "cloth", ("cloth", .8f, 1) },
        { "inhale", ("inhale", .5f, 1) }, { "bigspew", ("retch", .5f, 1) }, { "bigcry", ("cry", .55f, 1) }, { "sigh", ("exhale", .75f, .9f) }, { "bigburp", ("burp", .5f, 1) }, { "swing", ("whoosh", .5f, 1) },
        { "slam", ("stomp", .55f, 1) }, { "stomp", ("stomp", .75f, .9f) }, { "giant", ("groan_m", .5f, 1) }, { "aww", ("mumble_f", .55f, 1) }, { "roof", ("roofrip", .75f, 1) }, { "door", ("knock", .6f, 1) }, { "house", ("groanwood", .8f, .9f) } };
    public static void Register() { Kit.OnFx("cue", (p, v, n) => Local(n, p, v)); Sfx.Reach["bell"] = 140; Sfx.Reach["stomp"] = 160; Sfx.Reach["wail"] = 110; Sfx.Reach["cry"] = 90; Sfx.Reach["choke"] = 60; Sfx.Reach["heartbeat"] = 40; Sfx.Reach["musicbox"] = 55; Sfx.Reach["whisper"] = 22; Sfx.Gain["whisper"] = .6f; Sfx.Reach["groan"] = 140; Sfx.Reach["roofrip"] = 200; Sfx.Reach["ticking"] = 26; Sfx.Reach["drag"] = 35; Sfx.Ducks.Add("bell"); }
    /// host: everybody hears it
    public static void Play(string cue, Vector3 p, float vol = 1) => Kit.Fx("cue", p, vol, cue);
    /// this machine only
    public static void Local(string cue, Vector3 p, float vol = 1, float pitch = 1) { if (cue == "giant") { Map.TryGetValue(cue, out var g); Sfx.Play(Sfx.Has("groan_m") ? g.file : "groan", p, vol, g.pitch); return; } if (Map.TryGetValue(cue, out var m)) Sfx.Play(m.file, p, vol * m.vol, m.pitch * pitch); else Sfx.Play(cue, p, vol, pitch); }
    static Sfx.Handle heart; static float near;
    /// your own heart, when something is close
    public static void Heart(float dt) { if (!Kit.cam || !Kit.me) return; float d = 99; var c = Kit.cam.transform.position; foreach (var e in Kit.ents.Values) if (e && e.kind == "thing" && e.Num("dead") <= 0) d = Mathf.Min(d, (e.transform.position - c).magnitude); near = Mathf.Lerp(near, Mathf.Clamp01((13 - d) / 10), dt * 2); if (near > .03f && (heart == null || !heart.playing)) heart = Sfx.Loop("heartbeat", Kit.cam.transform, 0, 1); if (heart != null) { heart.volume = near * .8f; heart.pitch = .9f + near * .45f; if (near < .02f && heart.playing) { heart.Stop(.5f); heart = null; } } }
}
