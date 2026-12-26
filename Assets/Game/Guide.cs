// Telling a stranger what to do: the goal line, tips, the glow on food, the food he is thinking of.
using System.Collections.Generic; using System.Linq; using UnityEngine; using Random = UnityEngine.Random;
/// Host: works out the one next step from what is really going on, four times a second.
public static class Guide {
    static float look, since, whyTill; static string shown = "", why = ""; public static int burned; // Things got rid of so far, all levels
    public static readonly Dictionary<string, string> Name = new Dictionary<string, string> { { "bananas", "bananas" }, { "strawberry_chocolate_cake", "cake" }, { "russian_food_cans_01", "tin cans" }, { "small_lpg_tank", "gas can" } };
    /// what comes out of him
    public static readonly Dictionary<string, string> Does = new Dictionary<string, string> { { "vomit", "vomit" }, { "scream", "scream" }, { "drool", "drool" }, { "fire", "fire" }, { "", "nothing" } };
    /// the colour of a food's glow, of his mouth when loaded, and of the crust on a boss that is now used to it
    public static readonly Dictionary<string, string> Hue = new Dictionary<string, string> { { "vomit", "#d6e02a" }, { "scream", "#ff5fa8" }, { "drool", "#39c6ff" }, { "fire", "#ff7a1a" }, { "food", "#b06a3a" } };
    public static string FoodName(Ent f) => f && Name.TryGetValue(f.Str("m"), out var n) ? n : "that"; static string FoodName(string power) => Name[BB.FoodFor(power)];
    public static void Reset() { shown = ""; look = 0; why = ""; whyTill = 0; }
    /// something just went wrong (or right): say it for a few seconds before the next step
    public static void Why(string s, float secs = 5) { why = s; whyTill = Time.time + secs; look = 0; }
    static Ent Nearest(string power) => BB.FoodNow.Where(f => f.Str("m") == BB.FoodFor(power) && f.holders.Count == 0).OrderBy(f => (f.pos - BB.baby.pos).sqrMagnitude).FirstOrDefault();
    static Ent Carried(string power) => BB.FoodNow.FirstOrDefault(f => f.holders.Count > 0 && (power == "" || f.Str("m") == BB.FoodFor(power)));
    static bool TorchHeld => BB.torches.Any(t => t && !t.gone && t.holders.Count > 0); static Ent FreeTorch => BB.torches.Where(t => t && !t.gone).OrderBy(t => (t.pos - BB.baby.pos).sqrMagnitude).FirstOrDefault();
    public static void Tick(float dt) {
        since += dt; if ((look -= dt) > 0) return; look = .25f; var (s, at, pos, now) = Next(); Jobs(s, at); if (whyTill > Time.time && !now) s = why; BB.brain.Idea = Idea(); if (s == shown || since < 1.8f && !now) { if (s == shown) Kit.Goal(s, at, pos); return; } shown = s; since = 0; Kit.Goal(s, at, pos);
    }
    /// which food belongs in the picture above his head
    static string Idea() { var b = BB.brain; if (BB.phase == 0) return b.want && !b.want.gone ? b.want.Str("m") : BB.stage.Lesson(out var m) ? m : ""; if (BB.phase == 1 && BB.stage.fighting && !Loaded) return BB.FoodFor(Need); return ""; }
    static bool Loaded => BB.brain.ammo > 0 && BB.brain.power != BB.learned && BB.stage.powers.Contains(BB.brain.power); static string Need => BB.stage.powers.FirstOrDefault(p => p != BB.learned && Carried(p)) ?? BB.stage.powers.Where(p => p != BB.learned).OrderBy(p => p == BB.stage.BotPower ? 0 : 1).First();
    static bool Seen(Thing t) => Kit.Up.Any(p => (t.e.pos - p.pos).magnitude < 12 && !Physics.Linecast(p.eye, t.e.pos + Vector3.up * 1.3f, 1 << 9, QueryTriggerInteraction.Ignore));
    static Player lead; static void Put(Player p, string s, Ent at = null) => p.ent.Set("job", s == "" ? "" : (at && !at.gone ? at.id : 0) + "|" + s);
    /// Everybody gets something to do. The one nearest to the goal does the goal; the others read their own line under it.
    static void Jobs(string goal, Ent at) {
        var b = BB.brain; var free = new List<Player>(); bool quiet = BB.phase >= 2 || Kit.players.Count < 2 || goal.StartsWith("Lights out") || goal.Contains("Run "), push = goal.StartsWith("Push"); string next = BB.phase != 1 ? "" : BB.stage.powers.FirstOrDefault(x => x != (Loaded ? b.power : Need)) ?? "";
        foreach (var p in Kit.players) { if (p.ent.gone) continue; if (quiet || !p.up || p.hold == BB.baby) Put(p, ""); else if (!p.hold) free.Add(p); else if (p.hold.kind == "torch") Put(p, BB.stage.Side(p) ?? "You have the light. Stay by the baby and shine it at monsters"); else if (p.hold.kind == "food" && !(push && (BB.phase != 0 || p.hold == b.want))) Put(p, BB.phase == 0 ? "" : p.hold.Str("m") == BB.FoodFor(next) ? $"Keep the {FoodName(p.hold)} ready. He needs {It(p.hold)} next" : ""); else Put(p, ""); }
        if (at && !at.gone && at.holders.Count == 0 && at.kind != "thing" && !push && free.Count > 0) { if (lead == null || !free.Contains(lead)) lead = free.OrderBy(p => (p.pos - at.pos).sqrMagnitude).First(); free.Remove(lead); Put(lead, ""); } else lead = null;
        bool torch = TorchHeld || at && at.kind == "torch", food = next == "" || Carried(next); foreach (var p in free) { if (!torch && FreeTorch) { torch = true; Put(p, "Your job: take the torch. Its light burns monsters", FreeTorch); continue; } var f = food ? null : Nearest(next); if (f) { food = true; Put(p, $"Your job: fetch {A(FoodName(f))}. He needs {It(f)} next", f); } else Put(p, BB.stage.Side(p) ?? "Your job: guard the baby. Throw things at monsters"); }
    }
    static string It(Ent f) => FoodName(f).EndsWith("s") ? "them" : "it";
    static (string, Ent, Vector3?, bool) Next() {
        var b = BB.brain; var st = BB.stage; if (BB.phase >= 2) return (st.won, null, null, true);
        var urgent = st.Say(); if (urgent.now) return (urgent.text, urgent.at, urgent.pos, true);
        var th = Thing.all.FirstOrDefault(t => t.hasBaby); if (th != null) return ("A monster is taking the baby! Grab him, or shine a torch at it", th.e, null, true);
        th = Thing.all.FirstOrDefault(t => t.prey != null); if (th != null && BB.N > 1) return ("A monster is dragging your friend! Run to them, or shine a torch at it", th.e, null, true);
        th = burned < 3 ? Thing.all.Where(t => (t.e.pos - BB.baby.pos).magnitude < 13 && Seen(t)).OrderBy(t => (t.e.pos - BB.baby.pos).sqrMagnitude).FirstOrDefault() : null; if (th != null) return TorchHeld ? ("Shine the torch on the monster until it burns away", th.e, null, false) : ("A monster! Pick up a torch. Light burns them", FreeTorch, null, false);
        if (b.cry && !b.Held && !b.lockMood) return ("The baby is crying, and that calls monsters. Pick him up to calm him", BB.baby, null, false);
        if (urgent.text != null) return (urgent.text, urgent.at, urgent.pos, false);
        if (BB.phase == 0) { if (!b.want || b.want.gone) return ("The baby is hungry. Watch what appears above his head", BB.baby, null, false); var n = FoodName(b.want); return b.want.holders.Count > 0 ? ($"Push the {n} into the baby's mouth", BB.baby, null, false) : ($"The baby wants {A(n)}. Carry {(n.EndsWith("s") ? "them" : "it")} to his mouth", b.want, null, false); }
        if (!Loaded) { var need = Need; var c = Carried(need); var n = FoodName(need); if (c) return ($"Push the {n} into the baby's mouth", BB.baby, null, false); var pre = b.ammo > 0 && b.power == BB.learned ? Worn(b.power) : BB.learned != "" ? Worn(BB.learned) : "The baby is empty"; return ($"{pre}. Feed him {A(n)} to make him {Verb(need)}", Nearest(need), null, false); }
        var aim = st.Aim(); return b.Held ? ($"Aim the baby's mouth at {aim.name} and press right mouse", null, aim.pos, false) : ($"The baby is ready to {Verb(b.power)}. Pick him up and aim him at {aim.name}", BB.baby, null, false);
    }
    public static string Tip(Player p, Ent e) {
        var b = BB.brain; if (b == null) return ""; if (shown.StartsWith("Lights out")) return "!Stand still"; var s = BB.stage.Tip(p, e); if (s != null) return s;
        if (p.hold == BB.baby) return b.asleep ? "!Shh. Carry him gently" : b.full > 0 ? "!Wait, he's still swallowing|E:throw him" : b.ammo > 0 ? b.power == BB.learned && BB.phase == 1 ? "!That bounces off now. Feed him something else" : $"!RMB:fire the {Does[b.power]} ({b.ammo} left)|E:throw him" : "!He's empty. Someone has to feed him|E:throw him";
        if (p.hold) switch (p.hold.kind) { case "food": return "!Push it into his mouth|RMB:throw"; case "torch": return p.hold.Num("on") > 0 ? "Its light burns monsters|RMB:switch off" : "!RMB:switch on"; case "player": return "RMB:throw your friend"; default: return "RMB:throw"; }
        if (!e || !e.grab) return ""; switch (e.kind) { case "baby": return b.ammo > 0 ? "LMB:pick up the baby and aim" : "LMB:pick up the baby"; case "food": return $"LMB:take the {FoodName(e)}, makes him {(BB.Foods.TryGetValue(e.Str("m"), out var fi) ? Verb(fi.power) : "happy")}"; case "torch": return "LMB:take the torch"; case "player": return ""; default: return "LMB:grab"; }
    }
    static string Worn(string power) { var f = BB.stage.foe.Replace(" is", "").Replace(" are", ""); return $"{Up(Does[power])} no longer works on {char.ToLower(f[0]) + f.Substring(1)}"; }
    static string A(string n) => n == "gas can" ? "a gas can" : n;
    static string Up(string s) => char.ToUpper(s[0]) + s.Substring(1);
    public static string Verb(string power) => power == "fire" ? "burp fire" : power == "" ? "happy" : power;
    /// the word under the marker
    public static string Label(Ent e) { if (!e) return Spot(Kit.goal); switch (e.kind) { case "baby": return "baby"; case "food": return FoodName(e); case "torch": return "torch"; case "thing": return "monster"; case "player": return "friend"; case "l5box": return "boombox"; case "l1clock": return "clock"; case "prop": return "throw this"; default: return Spot(Kit.goal); } }
    /// markers that point at a place: name it from what the goal line talks about
    static string Spot(string g) { bool Has(string w) => g.Contains(w); switch (Kit.level) { case 1: return Has("doorway") ? "doorway" : "clock"; case 2: return "nurse"; case 3: return Has("jumping") ? "he lands here" : Has("giant") ? "giant" : "coats"; case 4: return Has("woman") || Has("Good hit") ? "woman" : "giant baby"; default: return Has("away from") ? "carry him here" : Has("crib") ? "crib" : "hand"; } }
}
/// A soft glow facing the camera. One draw call each, no lights.
public class Halo : View {
    static Texture2D tex; static Mesh quad; static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>(); Transform q; public float size = 1, lift; public string hue; public bool on = true; float show; MeshRenderer r; Vector3 at; public bool still;
    public static Halo Add(Ent e, string hue, float size, float lift = 0) { var h = e.gameObject.AddComponent<Halo>(); h.size = size; h.lift = lift; h.Tint(hue); return h; }
    public void Tint(string c) { if (c == hue && q) return; hue = c; if (!q) { q = new GameObject("halo").transform; q.gameObject.AddComponent<MeshFilter>().sharedMesh = Quad(); r = q.gameObject.AddComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } r.sharedMaterial = Mat(c); }
    static Mesh Quad() { if (quad) return quad; quad = new Mesh(); quad.vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1) }; quad.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }; quad.triangles = new[] { 0, 2, 1, 0, 3, 2 }; quad.colors = Enumerable.Repeat(Color.white, 4).ToArray(); quad.RecalculateBounds(); return quad; }
    static Material Mat(string c) { if (mats.TryGetValue(c, out var m) && m) return m; const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var k = G.Hex(c); for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float dx = x / (N - 1f) * 2 - 1, dy = y / (N - 1f) * 2 - 1, d = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dy * dy)); t.SetPixel(x, y, new Color(k.r, k.g, k.b, d * d * d * .5f)); } t.Apply(); m = new Material(Resources.Load<Shader>("Puff")) { mainTexture = t }; m.SetFloat("_Add", 0); m.SetFloat("_Dst", 1); return mats[c] = m; }
    public override void Tick(float dt) { show = Mathf.MoveTowards(show, on ? 1 : 0, dt * 3); if (r.enabled != show > 0) r.enabled = show > 0; if (show <= 0 || !Kit.cam) return; var c = Kit.cam.transform; var p = transform.position + Vector3.up * lift; q.position = p + (c.position - p).normalized * .3f; q.rotation = c.rotation; q.localScale = Vector3.one * size * show * Mathf.Clamp01(((c.position - p).magnitude - .8f) / 2.2f) * (1 + .12f * Mathf.Sin(t * 2.4f)); }
    void OnDestroy() { if (q) Destroy(q.gameObject); }
}
/// The food he is thinking of, floating over his head. The real thing, small, turning.
public class IdeaView : View {
    GameObject o; string now = ""; Transform pivot; Halo halo; float grow;
    public override void Tick(float dt) {
        var m = e.Str("idea"); if (!pivot) { pivot = new GameObject("idea").transform; } if (m != now) { now = m; if (o) Destroy(o); o = null; grow = 0; if (m != "") { o = Art.Model(pivot, m, default, .62f, default, false); foreach (var r in o.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.sharedMaterials = r.sharedMaterials.Select(x => { var c = new Material(x); c.SetFloat("_Emit", .55f); return c; }).ToArray(); } var hue = BB.Foods.TryGetValue(m, out var f) && Guide.Hue.TryGetValue(f.power, out var h) ? h : "#ffffff"; if (!halo) halo = Halo.Add(e, hue, 1); else halo.Tint(hue); } if (halo) halo.on = m != ""; }
        float k = e.transform.localScale.x; grow = Mathf.MoveTowards(grow, 1, dt * 3); float up = e.Num("held") > 0 ? .9f * k + .55f : 1.25f * k + .5f; pivot.position = e.transform.position + Vector3.up * (up + .06f * Mathf.Sin(t * 2)); pivot.rotation = Quaternion.Euler(12, t * 60, 0); pivot.localScale = Vector3.one * Mathf.SmoothStep(0, 1, grow) * (.8f + .25f * k); if (halo) { halo.lift = up; halo.size = .75f * (.8f + .25f * k); }
    }
    void OnDestroy() { if (pivot) Destroy(pivot.gameObject); }
}
