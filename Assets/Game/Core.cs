// BAD BABYSITTERS core: the baby, food, powers, crying, Things, torches, lamps, bots. Levels live in Level1.cs .. Level5.cs (class : Stage).
using System; using System.Collections.Generic; using System.Globalization; using System.Linq; using UnityEngine; using Random = UnityEngine.Random;

/// One level + its boss. Host only (except Kinds(), which runs once on every machine to register looks).
public abstract class Stage {
    public abstract void Kinds();                 // everyone, once: Kit.Kind / Kit.OnFx / Sfx.Make. Prefix your names with the level, e.g. "l2house"
    public abstract void Build();                 // host: Kit.Env, scenery, food (BB.Food), torches (BB.Torch), Kit.spawn, BB.SpawnBaby(pos, height), nodes
    public abstract void StartBoss();             // host: called once the baby has eaten `meals` wanted things
    public virtual void Tick(float dt) { }        // host, always
    public virtual void Hit(string power, Vector3 at, float strength, Player by) { }   // a baby power reached the boss (boss = anything for which Targets() gave a point)
    public virtual IEnumerable<(Vector3 pos, float radius)> Targets() { yield break; } // where powers can hit the boss right now
    public virtual string Side(Player p) => null; // a job for someone who has nothing to do (or who has the torch)
    public virtual string foe => "It is";            // "... used to scream now"
    public virtual float roof => 99;
    public virtual Rect hall => room;             // x/z people and food must stay inside
    public virtual Rect room => new Rect(-99, -99, 198, 198); // x/z the baby must stay inside
    // ---- telling people what to do (Guide.cs) ----
    public virtual string[] powers => new[] { "vomit", "scream" }; // what this level's two foods make him do; the boss gets used to one at a time
    public virtual bool fighting => true;         // is firing him what they should be doing right now?
    public virtual bool Ready => BB.brain.eaten >= meals; // time for the boss?
    public virtual string won => "You did it!";
    public virtual (string text, Ent at, Vector3? pos, bool now) Say() => default; // this level's own next step. now = more important than anything else
    public virtual (string name, Vector3 pos) Aim() => ("it", Targets().Select(t => t.pos).DefaultIfEmpty(BB.baby.pos).First());
    public virtual string Tip(Player p, Ent e) => null;
    public virtual bool Lesson(out string food) { food = ""; return false; }
    public virtual bool wants => true;            // may he point at food before the boss?
    public virtual bool things => true;           // may Things come yet?
    public virtual void Fired(string power, Func<Vector3, float, bool> hits, Vector3 dir) { } // he was fired, boss or not
    public virtual float heal => 99999;            // seconds unhurt before it recovers a step
    public virtual void Recover() { }              // host: nobody has hurt the boss for a long while, it gets a step back
    public virtual IEnumerable<(Vector3 pos, float r)> Danger() { yield break; } // where a telegraphed attack is about to land (bots run)
    public virtual void Noise(Vector3 at, float loud) { }  // something loud (0..1+): crying, thrown stuff, powers
    public virtual string BotPower => "vomit";    // which power a bot should feed the baby for right now
    public virtual Inp? BotOverride(Player p, float dt) => null; // special bot behaviour for your mechanic, null = the default
    public int meals = 3; public float botRange = 7;
    public readonly List<Vector3> nodes = new List<Vector3>(); // bot walking points at height 1 (doorways, room centres); links are found by raycast
}
public class BB : GameBase {
    public static BB I; public static Stage stage; public static Ent baby; public static BabyBrain brain; public static int phase; /* 0 feeding, 1 boss, 2 won */ static float wonFor; static Stage[] stages;
    public override string Title => "BAD BABYSITTERS"; public override string Blurb => "Look after a very big baby, and survive the night. Feed him, pick him up, and fire him at whatever comes for him.";
    public override string[] HowTo => new[] { "The man in the suit is the baby. Feed him what he wants.", "Food loads him: lift him, aim, press right mouse to fire.", "Bosses get used to a food. Then give him the other one.", "If he cries, lift him. Torchlight burns small monsters." };
    public override (string key, string does)[] Keys => new[] { ("RIGHT MOUSE", "fire the baby, throw things, switch a torch"), ("E", "throw the baby to a friend") };
    public override (string name, string line) Card(int l) => l == 1 ? ("The house", "He's hungry, and something is ticking") : l == 2 ? ("The hospital", "She can't see you. She can hear you") : l == 3 ? ("The theatre", "Those coats are not empty") : l == 4 ? ("The cabin", "Somebody else is babysitting out here") : ("Home", "His parents are back early");
    public override void Frame(float dt) { Cues.Heart(dt); if (!Kit.cam) return; if (!lantern) { lantern = Art.Lamp(Kit.cam.transform, new Vector3(0, .3f, -1.5f), "#cfd8ff", 2, 12); Kit.Label = Guide.Label; Kit.HoldAt = Carry; } Shade(); }
    static float shadeAt; static readonly Dictionary<Light, LightShadows> casters = new Dictionary<Light, LightShadows>();
    /// only the lamps nearest to you throw shadows (every shadow lamp draws the room six more times)
    static void Shade() {
        if (Time.time < shadeAt) return; shadeAt = Time.time + .4f; var eye = Kit.cam.transform.position; foreach (var l in casters.Keys.Where(l => !l).ToList()) casters.Remove(l);
        if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset a) { int want = Gfx.tier == 0 ? 1 : Kit.level == 4 || Kit.level == 5 ? Gfx.tier == 2 ? 3 : 2 : Gfx.tier == 2 ? 2 : 1; if (a.shadowCascadeCount != want) a.shadowCascadeCount = want; }
        float lod = (Gfx.tier == 2 ? 1.5f : Gfx.tier == 1 ? 2 : 3) * (Kit.level == 2 ? 1.6f : Kit.level == 3 ? 1.25f : 1); if (QualitySettings.meshLodThreshold != lod) QualitySettings.meshLodThreshold = lod;
        foreach (var l in UnityEngine.Object.FindObjectsByType<Light>()) if (l.type == LightType.Directional) l.shadows = Kit.level == 3 ? LightShadows.None : LightShadows.Soft; else if (l.shadows != LightShadows.None && !casters.ContainsKey(l)) casters[l] = l.shadows;
        int points = Gfx.tier == 2 ? 2 : 1, spots = Gfx.tier == 0 ? 1 : 2; foreach (var c in casters.OrderBy(c => (c.Key.transform.position - eye).magnitude - c.Key.range * .5f - (c.Key.shadows != LightShadows.None ? 1.5f : 0))) { bool on = c.Key.isActiveAndEnabled && c.Key.intensity > .05f && (c.Key.type == LightType.Point ? points-- > 0 : spots-- > 0); var s = on ? c.Value : LightShadows.None; if (c.Key.shadows != s) c.Key.shadows = s; }
    }
    static bool warm; /// loads everybody and everything that turns up later while the title card is showing, so nothing stutters in a fight
    public static void Warm() {
        if (warm) return; warm = true; var o = new GameObject("warm").transform; o.position = Vector3.down * 60; foreach (var n in new[] { "Male_Adult_10", "Female_Adult_05", "Business_Female_01", "Medical_Male_01" }) Art.Human(o, n, default, 2, default, "m_walk_drunk"); foreach (var n in Foods.Keys.Where(k => k != "food").Concat(new[] { "wooden_crate_02", "cardboard_box_01", "WoodenChair_01", "wooden_bucket_01" })) Art.Model(o, n, default, .4f, default, false); foreach (var a in new[] { "m_idle_breathe_01", "m_run_neutral", "m_walk_neutral", "m_walk_slow_01" }) Art.Clip(a); UnityEngine.Object.Destroy(o.gameObject, .5f);
    }
    static readonly Dictionary<Ent, (Vector3 mid, float size)> bulk = new Dictionary<Ent, (Vector3, float)>();
    static readonly Dictionary<Player, (Ent e, float t)> snag = new Dictionary<Player, (Ent, float)>();
    /// carried things ride low on the right, further off the bigger they are, so you always see past them
    static Vector3? Carry(Player p, Ent e) {
        if (!e || e.kind != "food" && e.kind != "prop" && e.kind != "torch" && e.kind != "l5box") return null;
        if (!bulk.TryGetValue(e, out var z)) { var cs = e.GetComponentsInChildren<Collider>(); if (cs.Length == 0) return null; var b = cs[0].bounds; foreach (var c in cs) b.Encapsulate(c.bounds); foreach (var x in bulk.Keys.Where(x => !x).ToList()) bulk.Remove(x); bulk[e] = z = (e.transform.InverseTransformPoint(b.center), Mathf.Clamp(Mathf.Max(b.size.x, b.size.y, b.size.z), .2f, 1.6f)); }
        bool torch = e.kind == "torch"; p.holdLocal = torch ? Vector3.zero : z.mid; p.holdDist = .85f + z.size * (z.size > 1 ? 1.15f : .75f); if (torch) p.holdDist = .85f;
        var arm = Quaternion.Euler(-Mathf.Clamp(p.inp.pitch, -38, 60), p.inp.yaw, 0) * (torch ? new Vector3(.27f, -.3f, .85f) : new Vector3(.3f + z.size * .4f, -.26f - z.size * .35f, p.holdDist)); float len = arm.magnitude, r = Mathf.Min(.2f, z.size * .4f); arm /= len;
        if (Physics.SphereCast(p.eye, r, arm, out var wall, len, 1 << 9, QueryTriggerInteraction.Ignore)) len = Mathf.Max(.35f, wall.distance); var to = p.eye + arm * len; // never on the far side of a wall
        var mid = e.transform.TransformPoint(p.holdLocal); snag.TryGetValue(p, out var s); if (s.e != e) s = (e, 0); s.t = Physics.Linecast(p.eye, mid, 1 << 9, QueryTriggerInteraction.Ignore) || (mid - to).magnitude > 1.3f ? s.t + Time.fixedDeltaTime : 0; if (s.t > .7f && !Physics.CheckSphere(to, .1f, 1 << 9, QueryTriggerInteraction.Ignore)) { s.t = 0; Kit.MoveTo(e, e.pos + to - mid); e.rb.linearVelocity = p.rb.linearVelocity; } snag[p] = s; // caught on a door frame: back into your hands
        return to;
    }
    static Light lantern; // a little light round your own eyes, so nothing near you is ever plain black
    public override string Tip(Player p, Ent e) => baby && stage != null && brain != null ? Guide.Tip(p, e) : "";
    // food model -> power, size. Every one is a real scanned prop.
    public static readonly Dictionary<string, (string power, float size)> Foods = new Dictionary<string, (string, float)> { { "bananas", ("vomit", .42f) }, { "strawberry_chocolate_cake", ("scream", .4f) }, { "russian_food_cans_01", ("drool", .4f) }, { "small_lpg_tank", ("fire", .5f) }, { "food", ("", .3f) } };
    public static string FoodFor(string power) => Foods.First(f => f.Value.power == power).Key;
    public static int N => Mathf.Max(1, Kit.players.Count);
    public override void Register() {
        if (Kit.Test && Auto.Arg("-fast") is string fast) Time.timeScale = float.Parse(fast, CultureInfo.InvariantCulture); // tests only
        I = this; Kit.Skins = new[] { "Female_Adult_01", "Male_Adult_05", "Chef_Female_01", "Female_Adult_09", "Construction_Male_01", "Female_Party_01", "Male_Adult_14", "Business_Male_04" };
        Kit.Kind("baby", BabyView.Build); Kit.Kind("food", e => { var m = e.Str("m"); Art.Model(e.transform, m, default, e.Num("s", .4f)); if (Foods.TryGetValue(m, out var f) && Guide.Hue.TryGetValue(f.power, out var h)) Halo.Add(e, h, .85f, .12f); });
        Kit.Kind("prop", e => Art.Model(e.transform, e.Str("m"), default, e.Num("s", 1), default, true, e.Num("stand") > 0));
        Kit.Kind("torch", e => { Art.Model(e.transform, "pastic_torch_6v", default, .3f); var l = Spot(e.transform, new Vector3(0, 0, .2f), "#ffe3b0", 26, 24, 58); l.shadows = LightShadows.Soft; e.gameObject.AddComponent<TorchView>().l = l; });
        Kit.Kind("thing", ThingView.Build); Kit.Kind("weight", e => { });
        Kit.OnFx("hurt", (p, f, s) => { var c = Guide.Hue.TryGetValue(s, out var h) ? h : "#ffffff"; Fx.Light(p, c, 45, 22); Fx.Burst(p, G.Hex(c), 34, 7, .09f); Fx.Puff(p, G.Hex(c), 12, 1.6f, 4, 1.2f); Kit.Quake(.45f); });
        Kit.OnFx("bounce", (p, f, s) => { var c = G.Hex(Guide.Hue.TryGetValue(s, out var h) ? h : "#ffffff"); Fx.Light(p, "#ffffff", 14, 9); var o = Kit.ents.Values.FirstOrDefault(e => e.kind == "baby"); var to = o ? (o.transform.position - p).normalized : Vector3.up; for (int i = 0; i < 26; i++) Fx.Puff(p + (to + Random.insideUnitSphere * .5f) * Random.value * 4, c, 1, .5f, 2, .8f); });
        Kit.OnFx("crust", (p, f, s) => { var c = G.Hex(Guide.Hue.TryGetValue(s, out var h) ? h : "#ffffff"); for (int i = 0; i < 3; i++) Fx.Puff(p + Random.onUnitSphere * 1.1f, c, 1, .55f, .3f, 1.1f); });
        Kit.OnFx("power", PowerFx); Cues.Register(); Kit.OnFx("crumbs", (p, f, s) => Fx.Burst(p, G.Hex("#8a6a3c"), 18, 2, .018f)); Kit.OnFx("quake", (p, f, s) => Kit.Quake(f)); Kit.OnFx("flash", (p, f, s) => Fx.Light(p, string.IsNullOrEmpty(s) ? "#cfe0ff" : s, f, f * 1.5f));
        
        
        
        stages = new Stage[] { new Level1(), new Level2(), new Level3(), new Level4(), new Level5() }; foreach (var s in stages) try { s.Kinds(); } catch (Exception x) { Debug.LogException(x); }
    }
    public static Light Spot(Transform p, Vector3 at, string col, float power, float range, float angle) { var l = Art.Lamp(p, at, col, power, range); l.type = LightType.Spot; l.spotAngle = angle; l.innerSpotAngle = angle * .35f; return l; }
    public override void Load(int lv) { Art.Grade(1.35f, 10, -10); phase = 0; wonFor = 0; Thing.all.Clear(); Thing.next = 14; torches.Clear(); upAt.Clear(); Unlearn(); Guide.Reset(); hurts = 0; foods.Clear(); links = null; baby = null; brain = null; shelf.Clear(); loadedAt = Time.time; stage = (Stage)Activator.CreateInstance(stages[lv - 1].GetType()); Kit.speed = 6; stage.Build(); foreach (var p in Kit.players) p.speedMul = 1; }
    // ---------- hurting, fairly ----------
    static readonly Dictionary<Player, float> upAt = new Dictionary<Player, float>(); public static readonly List<Ent> torches = new List<Ent>(); public static int hurts;
    public static bool Safe(Player p) => p.down > 0 || upAt.TryGetValue(p, out var t) && Time.time - t < 1.6f;
    /// knock a player over, unless they're already down or only just got up
    public static bool Hurt(Player p, Vector3 v, float secs) { if (p == null || !p.ent || p.ent.gone || Safe(p)) return false; Kit.Knock(p, v, secs); hurts++; return true; }
    // ---------- bosses learn ----------
    public static string learned = ""; static float learnedAt, crust, lastHit; static Func<Vector3> learner; static Dictionary<string, string> crusts => Guide.Hue;
    /// the boss was just hurt by w: the same thing bounces off until something else hurts it (or 25 s). Everyone sees the crust it grew.
    public static void Learn(string w, Func<Vector3> where) { learned = w; learnedAt = lastHit = Time.time; learner = where; crust = 0; Kit.Fx("hurt", where(), 1, w); Debug.Log($"hurt by {w} at {Since:0.0}"); } public static void Unlearn() { learned = ""; learner = null; }
    public static bool Bounce(string w, Vector3 at) { if (w == "" || w != learned) return false; Cues.Play("bounce", at); Kit.Fx("bounce", at, brain.e.transform.localScale.x, w); Guide.Why($"It bounced off! The same food never works twice in a row"); foreach (var p in brain.e.holders.ToList()) Hurt(p, Flat(p.pos - at).normalized * 9 + Vector3.up * 5, 1.3f); brain.Upset(.08f); Debug.Log("bounced " + w); return true; }
    static void Learning(float dt) { if (phase != 1) { lastHit = Time.time; return; } if (learned != "" && Time.time - learnedAt > 25) Unlearn(); if (learned != "" && learner != null && (crust -= dt) < 0) { crust = .22f; try { Kit.Fx("crust", learner(), 1, learned); } catch { Unlearn(); } } if (Time.time - lastHit > stage.heal * (N == 1 ? 2.4f : N == 2 ? 1.6f : 1)) { lastHit = Time.time; stage.Recover(); Debug.Log("boss recovers at " + Since.ToString("0")); } }
    static float loadedAt, dbg; public static float Since => Time.time - loadedAt;
    // ---------- food ----------
    static readonly List<Ent> foods = new List<Ent>(); static readonly List<(string m, Vector3 p, Ent e, float gone)> shelf = new List<(string, Vector3, Ent, float)>();
    public static IEnumerable<Ent> FoodNow => foods.Where(f => f && !f.gone);
    /// food that comes back at this spot 7 s after it's eaten or lost
    public static void Food(string model, Vector3 pos) => shelf.Add((model, pos, MakeFood(model, pos), 0));
    public static Ent MakeFood(string m, Vector3 pos) { var e = Kit.Spawn("food", pos, Quaternion.Euler(0, Random.value * 360, 0), 1.5f, "m", m, "s", Foods.TryGetValue(m, out var f) ? f.size : .4f); foods.Add(e); e.onHit = Loud; return e; }
    public static Ent Prop(string m, Vector3 pos, float size, float mass, float yaw = 0) { var e = Kit.Spawn("prop", pos, Quaternion.Euler(0, yaw, 0), mass, "m", m, "s", size); e.onHit = Loud; return e; }
    static void Loud(Ent o, float s, Vector3 p) { if (s > 7 && Since > 3) { stage?.Noise(p, Mathf.Clamp(s / 18, .3f, 1)); Thing.next -= s * .06f; } }
    public static Ent Torch(Vector3 pos, float yaw = 0) { var e = Kit.Spawn("torch", pos, Quaternion.Euler(0, yaw, 0), 1.2f, "on", 1); torches.Add(e); e.onUse = p => { e.Set("on", e.Num("on") > 0 ? 0 : 1); Kit.Sound("torchclick", e.pos); return true; }; e.onTick = (x, dt) => { var p = x.holders.FirstOrDefault(); if (p != null) { x.rb.angularVelocity = Vector3.zero; float far = Physics.Raycast(p.eye, p.aim, out var hit, 14, 1 << 9, QueryTriggerInteraction.Ignore) ? Mathf.Max(2, hit.distance) : 14; x.rb.MoveRotation(Quaternion.Slerp(x.rb.rotation, Quaternion.LookRotation(p.eye + p.aim * far - x.pos), .4f)); p.holdLocal = Vector3.zero; p.holdDist = 1.05f; } }; return e; }
    // ---------- baby ----------
    public static Ent SpawnBaby(Vector3 pos, float height) { baby = Kit.Spawn("baby", pos + Vector3.up * height * .35f, Quaternion.Euler(0, 180, 0), 20, "mood", 1); Kit.Scale(baby, height / 1.8f); brain = new BabyBrain(baby); return baby; }
    // ---------- flow ----------
    public override void Tick(float dt) {
        if (stage == null || !baby) return; foods.RemoveAll(f => !f || f.gone);
        for (int i = 0; i < shelf.Count; i++) { var s = shelf[i]; if (s.e && !s.e.gone) { if (s.e.pos.y < -8) s.e.Remove(); continue; } s.gone += dt; if (s.gone > 4) { s.e = MakeFood(s.m, s.p); s.gone = 0; } shelf[i] = s; }
        if (Kit.Test && (dbg -= dt) < 0) { dbg = 8; Debug.Log($"t{Since:0} ph{phase} baby {baby.pos:0.0} {brain.power}{brain.ammo} mood {brain.mood:0.0} want {(brain.want ? brain.want.pos.ToString("0.0") + "h" + brain.want.holders.Count : "-")} | " + string.Join(" | ", Kit.players.Take(3).Select(p => $"{p.pos:0.0} {(p.hold ? p.hold.kind + p.hold.Str("m") : "-")} d{p.down:0}"))); }
        foreach (var p in Kit.players) if (p.down > 0) upAt[p] = Time.time; Learning(dt); brain.Tick(dt); Guide.Tick(dt); Thing.TickAll(dt); stage.Tick(dt); Fence(dt);
        if (phase == 0 && stage.Ready) { phase = 1; Cues.Play("dread", baby.pos); Debug.Log("BOSS " + Kit.level + " starts at " + Since); stage.StartBoss(); }
        if (phase == 2 && (wonFor -= dt) < 0) { phase = 3; Kit.Next(Kit.level % 5 + 1); }
    }
    /// nobody and nothing useful gets stuck outside the walls
    static readonly Dictionary<Ent, float> lost = new Dictionary<Ent, float>(); float fence;
    void Fence(float dt) {
        if ((fence -= dt) > 0) return; fence = .25f; foreach (var f in foods.Concat(torches).ToList()) Unstick(f); var r = stage.hall; Vector2 F(Vector3 v) => new Vector2(v.x, v.z);
        foreach (var e in Kit.players.Select(p => p.ent).Concat(foods).Concat(torches).ToList()) { if (!e || e.gone || !e.rb || (e.pos.y > 8 && Kit.level == 5) || r.Contains(F(e.pos)) && e.pos.y < stage.roof) { if (e) lost.Remove(e); continue; } lost.TryGetValue(e, out float s); lost[e] = s += .25f; if (s < 1 || e.holders.Count > 0) continue; lost.Remove(e);
            var to = stage.nodes.Count > 0 ? stage.nodes.OrderBy(n => (n - e.pos).sqrMagnitude).First() : baby.pos + Vector3.up; Kit.MoveTo(e, to + Vector3.up * .3f); e.rb.linearVelocity = Vector3.zero; Debug.Log("back inside: " + e.kind); }
    }
    static readonly Dictionary<Ent, (Vector3 at, float tried, float wall)> jam = new Dictionary<Ent, (Vector3, float, float)>(); static readonly Collider[] inside = new Collider[8];
    /// in a wall, or lying where people stand right next to it and still can't take it: hop to where they can
    void Unstick(Ent f) {
        if (!f || f.gone) return; var mid = f.GetComponentInChildren<Collider>() is Collider body ? body.bounds.center : f.pos; jam.TryGetValue(f, out var j); if ((f.pos - j.at).sqrMagnitude > .09f) j = (f.pos, 0, 0); bool inWall = false;
        int n = f.holders.Count > 0 ? 0 : Physics.OverlapSphereNonAlloc(mid, .01f, inside, 1 << 9, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) { var o = inside[i].GetComponentInParent<Ent>(); if (o && o.isFixed && o != f) inWall = true; }
        var near = Kit.Closest(f.pos); bool by = near != null && (near.pos - f.pos).magnitude < 2.8f; if (by && near.inp.grab && (near.hold == null || near.hold == f && ((Carry(near, f) ?? f.pos) - f.pos).magnitude > .9f)) j.tried += .25f; j.wall = inWall || by && Physics.Linecast(near.eye, mid, 1 << 9) ? j.wall + .25f : 0; jam[f] = j; if (j.tried < 4 && j.wall < 4) return;
        jam.Remove(f); foreach (var p in f.holders.ToList()) Kit.Release(p);
        var to = near != null && (near.pos - f.pos).magnitude < 8 ? near.pos + Flat(baby.pos - near.pos).normalized * .8f + Vector3.up * .4f : (stage.nodes.Count > 0 ? stage.nodes.OrderBy(q => (q - f.pos).sqrMagnitude).First() : baby.pos + Vector3.up * 2); Kit.MoveTo(f, to); f.rb.linearVelocity = Vector3.up * 2; Debug.Log("unstuck " + f.kind + f.Str("m") + " from " + f.pos);
    }
    public static void Win(float wait = 7) { if (phase == 2) return; phase = 2; wonFor = wait; Guide.Reset(); brain.mood = 1; brain.cry = false; foreach (var t in Thing.all) t.Kill(Vector3.up * 3); Debug.Log("BEATEN boss " + Kit.level + " at " + Since + " knockdowns " + hurts); }
    public override void Joined(Player p) { }
    public override bool Use(Player p) { if (p.hold && p.hold == baby) { brain.Fire(p); return true; } return false; }
    public override void Key(Player p, KeyCode k) { if (k == KeyCode.E && p.hold == baby && baby) { var a = p.aim; Kit.Release(p); baby.rb.linearVelocity = a * 11 + Vector3.up * 3; Kit.Sound("whoosh", p.pos); } }
    static void PowerFx(Vector3 p, float f, string s) { // s = power|dx|dy|dz
        var a = s.Split('|'); float F(int i) => float.Parse(a[i], CultureInfo.InvariantCulture); var d = new Vector3(F(1), F(2), F(3)); Kit.I.StartCoroutine(Spray(a[0], p, d, f)); }
    static System.Collections.IEnumerator Spray(string w, Vector3 p, Vector3 d, float size) {
        if (w == "fire") Cues.Local("flame", p); Cues.Local(w == "vomit" ? "vomit" : w == "scream" ? "wail" : w == "drool" ? "drool" : "burp", p, 1, Mathf.Clamp(1 / Mathf.Sqrt(size), .75f, 1)); if (w == "") { Fx.Puff(p + d * .4f, new Color(.6f, .65f, .5f), 5, .4f, 1); yield break; }
        float t = 0; var o = Kit.ents.Values.FirstOrDefault(e => e.kind == "baby"); if (w == "scream" || w == "fart") Kit.Quake(.3f); if (w == "fire") Fx.Light(p + d * 2, "#ff8a3a", 40, 25);
        while (t < .55f) { t += Time.deltaTime; if (o) { var b = o.GetComponent<BabyView>(); if (b && b.Mouth != null) p = b.Mouth.position + d * .15f * size; } float r = t / .55f * 11 * size;
            if (w == "vomit") for (int i = 0; i < 4; i++) { var q = p + d * r * Random.Range(.6f, 1f) + Vector3.down * r * r * .008f + Random.insideUnitSphere * (.1f + r * .06f); Fx.Burst(q, Random.value < .5f ? G.Hex("#8f8438") : G.Hex("#94703c"), 7, 2.5f, .035f * size); Fx.Puff(q, G.Hex("#8f8a48"), 1, .5f * size, .6f, .7f); }
            else if (w == "fire") { Fx.Fire(p + d * r, 6, .4f + r * .16f, 2); Fx.Fire(p + d * r * .5f, 3, .3f + r * .08f, 2); }
            else if (w == "scream") { for (int i = 0; i < 10; i++) { var q = Quaternion.LookRotation(d) * Quaternion.Euler(0, 0, i * 36) * Vector3.up; Fx.Puff(p + d * r + q * r * .3f, new Color(.8f, .85f, .9f, .4f), 1, .5f * size, .5f, .35f); } }
            else if (w == "drool") for (int i = 0; i < 5; i++) Fx.Burst(p + d * r * Random.value + Vector3.down * .1f, G.Hex("#c9d8dc"), 2, .5f, .05f * size);
            else if (w == "fart") Fx.Puff(p - d * (1.6f * size + r * .3f), G.Hex("#7d7a3c"), 3, .9f * size, 2, 1.4f); yield return null; }
    }
    // ---------- bots ----------
    static Dictionary<int, List<int>> links; readonly Dictionary<Player, (float stuck, Vector3 last, float side)> stuck = new Dictionary<Player, (float, Vector3, float)>();
    readonly Dictionary<Player, (Vector3 at, float idle, float detour, int node)> trip = new Dictionary<Player, (Vector3, float, float, int)>();
    public static bool Clear(Vector3 a, Vector3 b) { var d = b - a; if (d.magnitude < .3f) return true; foreach (var h in Physics.SphereCastAll(a, .3f, d.normalized, d.magnitude, ~(1 << 8), QueryTriggerInteraction.Ignore)) { var e = h.collider.GetComponentInParent<Ent>(); if (e && e.isFixed && h.distance > 0) return false; } return true; }
    public static Vector3 StepTo(Vector3 a, Vector3 b) => Step(a, b);
    static Vector3 Step(Vector3 from, Vector3 to) { from.y = to.y = 1.1f; var ns = stage.nodes; if (ns.Count == 0 || Clear(from, to)) return to; if (links == null) { links = new Dictionary<int, List<int>>(); for (int i = 0; i < ns.Count; i++) links[i] = Enumerable.Range(0, ns.Count).Where(j => j != i && Clear(ns[i], ns[j])).ToList(); }
        var cost = new Dictionary<int, float>(); var prev = new Dictionary<int, int>(); var open = new List<int>(); for (int i = 0; i < ns.Count; i++) if (Clear(from, ns[i])) { cost[i] = Vector3.Distance(from, ns[i]); prev[i] = -1; open.Add(i); } int best = -1; float bc = 1e9f; while (open.Count > 0) { int i = open.OrderBy(x => cost[x]).First(); open.Remove(i); float end = cost[i] + Vector3.Distance(ns[i], to); if (end < bc && Clear(ns[i], to)) { bc = end; best = i; } foreach (int j in links[i]) { float c = cost[i] + Vector3.Distance(ns[i], ns[j]); if (!cost.TryGetValue(j, out var o) || c < o - .01f) { cost[j] = c; prev[j] = i; if (!open.Contains(j)) open.Add(j); } } }
        if (best < 0) return to; while (prev[best] >= 0) best = prev[best]; if ((ns[best] - from).magnitude < .5f) return to; return ns[best]; }
    /// Walk to a spot around walls while looking at `look`. stop = distance to stop at.
    public Inp Go(Player p, Vector3 to, float stop, Vector3 look, float dt) {
        var i = new Inp(); var d = look - p.eye; i.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; i.pitch = Mathf.Clamp(Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg, -80, 80); var g = to - p.pos; g.y = 0; stuck.TryGetValue(p, out var s); trip.TryGetValue(p, out var tr); // no progress for 3.5 s: wander to some doorway and try again
        if (tr.detour > 0) { tr.detour -= dt; if (g.magnitude > stop && stage.nodes.Count > 0) { to = stage.nodes[tr.node % stage.nodes.Count]; if (Flat(to - p.pos).magnitude < .8f) tr.detour = 0; } } else if (g.magnitude < stop || (p.pos - tr.at).magnitude > 1.2f) { tr.at = p.pos; tr.idle = 0; } else if ((tr.idle += dt) > 3.5f) { tr.idle = 0; tr.detour = 2.5f; int bn = 0; float bd = 99; for (int q = 0; q < stage.nodes.Count; q++) { float dd = Flat(stage.nodes[q] - p.pos).magnitude; if (dd > 1.2f && dd * Random.Range(.6f, 1.4f) < bd) { bd = dd; bn = q; } } tr.node = bn; } trip[p] = tr;
        if (g.magnitude > stop) { var w = Step(p.pos, to) - p.pos; w.y = 0; w.Normalize(); if (s.stuck > .7f) { w = Quaternion.Euler(0, s.side, 0) * w; i.jump = s.stuck > 1.1f; } w = Quaternion.Euler(0, -i.yaw, 0) * w; i.f = w.z; i.s = w.x; s.stuck = (p.pos - s.last).magnitude < .012f ? s.stuck + dt : Mathf.Max(0, s.stuck - dt * .4f); if (s.stuck > 1.8f) { s.stuck = 0; s.side = Random.value < .5f ? 80 : -80; } } s.last = p.pos; if (s.side == 0) s.side = 70; stuck[p] = s; return i; }
    /// Fetch a thing and carry it to `to`; true once it's held and within `near`.
    public Inp Fetch(Player p, Ent it, Vector3 to, float dt, out bool there, float near = 1.8f) { there = false; if (!it) return default; if (p.hold && p.hold != it) return new Inp { yaw = p.inp.yaw, pitch = p.inp.pitch }; if (p.hold == it) { var i = Go(p, to, near * .6f, to, dt); i.grab = true; there = (Flat(p.pos - to)).magnitude < near; return i; } var k = Go(p, it.pos, 1.1f, it.pos, dt); k.grab = Flat(it.pos - p.pos).magnitude < 2.6f && Time.time % .5f > .2f; if (Flat(it.pos - p.pos).magnitude < 2.6f && Time.time % 4 > 3.3f) k.jump = true; return k; }
    public static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    readonly Dictionary<Player, float> shot = new Dictionary<Player, float>();
    /// Pick the baby up, walk to within range of `target`, aim and fire.
    public Inp Shoot(Player p, Vector3 target, float range, float dt) { if (p.hold && p.hold != baby) return new Inp { yaw = p.inp.yaw }; if (p.hold != baby) { var k = Go(p, baby.pos, 1.3f * baby.transform.localScale.x, baby.pos, dt); k.grab = Flat(baby.pos - p.pos).magnitude < 3 + baby.transform.localScale.x * .5f && Time.time % .5f > .2f; return k; }
        var i = Go(p, target, range, target, dt); shot.TryGetValue(p, out var l); i.grab = Time.time - l < 9 || (Time.time + p.index * 1.3f) % 8 > .3f; /* let go now and then if it isn't working */  var mouth = brain.MouthPos; if (Time.time - l > 1.3f && (target - mouth).magnitude < range + 4 && (Vector3.Angle(brain.Dir, target - mouth) < 14 || Time.time - l > 3 && (Vector3.Angle(brain.Dir, target - mouth) < 45 || (target - baby.pos).magnitude < 1.6f * baby.transform.localScale.x))) { shot[p] = Time.time; Kit.DoUse(p); } return i; }
    static readonly bool carryTest = Array.IndexOf(Environment.GetCommandLineArgs(), "-carry") >= 0; static int carried = -1; static List<Ent> loads;
    // -carry: the first player stands still and holds one of everything, 4 s each, looking ahead and then down
    static Inp CarryTest(Player p) {
        if (loads == null) loads = Kit.ents.Values.Where(e => e && !e.gone && e.grab && e.rb && !e.rb.isKinematic && (e.kind == "food" || e.kind == "prop" || e.kind == "torch" || e.kind == "l5box" || e.kind == "baby")).GroupBy(e => e.kind + e.Str("m")).Select(g => g.First()).ToList();
        brain.full = 99; int k = Mathf.Min((int)(Since / 4), loads.Count - 1); var i = new Inp { yaw = 0, pitch = Since % 4 < 2 ? -4 : -55, grab = true }; if (k != carried) { carried = k; Kit.Release(p); var e = loads[k]; if (e.gone) return i; Kit.MoveTo(e, p.eye + Vector3.forward * 1.5f); p.hold = e; p.holdDist = 1.5f; e.holders.Add(p); p.ent.Set("hold", e.id); Debug.Log($"CARRY {k} {e.kind} {e.Str("m")}"); } return i; }
    public override Inp Bot(Player p, float dt) {
        if (carryTest && Kit.players.IndexOf(p) == 0 && baby) return CarryTest(p);
        var i = Think(p, dt); if (!baby || stage == null || phase != 1 || !p.up) return i; foreach (var d in stage.Danger()) { var v = Flat(p.pos - d.pos); if (v.magnitude > d.r) continue; v = Quaternion.Euler(0, -i.yaw, 0) * (v.sqrMagnitude < .01f ? Vector3.right : v.normalized); i.f = v.z; i.s = v.x; break; } return i; }
    public static void Relink() => links = null; public Inp Torchbearer(Player p, float dt) {
        if (p.hold && p.hold.kind != "torch") return new Inp { yaw = p.inp.yaw }; if (!p.hold) { var t = torches.Where(x => x && !x.gone && x.holders.Count == 0).OrderBy(x => (x.pos - p.pos).sqrMagnitude).FirstOrDefault(); return t ? Fetch(p, t, baby.pos, dt, out _) : Go(p, baby.pos, 3, baby.pos, dt); }
        var th = Thing.all.OrderBy(t => (t.hasBaby || t.prey != null ? 0 : 100) + (t.e.pos - baby.pos).magnitude).FirstOrDefault(); var i = th != null ? Go(p, th.e.pos, Physics.Linecast(p.eye, th.e.pos + Vector3.up * 1.2f, 1 << 9) ? 2 : 6, th.e.pos + Vector3.up * 1.2f, dt) : Go(p, baby.pos, 4, phase == 1 && stage.Targets().Any() ? stage.Targets().First().pos : baby.pos, dt); i.grab = true; return i; }
    static bool Taken(Ent f, Player p) => f.holders.Any(h => h != p && (p.hold != f || h.index < p.index)); // one carries it, the others keep out of the way
    Inp Think(Player p, float dt) {
        if (!baby || stage == null || !p.up) return default; var o = stage.BotOverride(p, dt); if (o != null) return o.Value; int k = Kit.players.IndexOf(p);
        if (phase >= 2) return Go(p, baby.pos, 3, baby.pos + Vector3.up, dt);
        bool ok = brain.power == stage.BotPower && brain.ammo > 0; if (phase < 2 && k % 4 == 3) return Torchbearer(p, dt); var thief = Thing.all.FirstOrDefault(t => t.hasBaby); if (thief != null && !p.hold) { var r = Go(p, baby.pos, 1.3f * baby.transform.localScale.x, baby.pos, dt); r.grab = Time.time % 2.5f > .2f; return r; }
        if (p.hold == baby && brain.ammo > 0 && brain.power != "") { var th = Thing.all.FirstOrDefault(t => (t.e.pos - p.pos).magnitude < (phase == 1 && brain.power == stage.BotPower ? 3 : 6)); if (th != null) return Shoot(p, th.e.pos + Vector3.up, 4, dt); }
        if (phase == 1 && k % 4 == 2 && !ok) { if (p.hold && p.hold != baby) return new Inp { yaw = p.inp.yaw }; var g = Go(p, baby.pos, 1.3f * baby.transform.localScale.x, baby.pos, dt); g.grab = p.hold == baby || Time.time % .5f > .2f; return g; }
        if (phase == 1 && k % 4 == 2 && false) { var f0 = FoodNow.Where(f => f.Str("m") == FoodFor(stage.BotPower)).OrderBy(f => (f.pos - p.pos).sqrMagnitude).FirstOrDefault(); if (f0 && brain.ammo < 3) return Fetch(p, f0, baby.pos, dt, out _, .7f * baby.transform.localScale.x); return Go(p, baby.pos, 4, baby.pos, dt); }
        if (phase == 1) { bool ready = brain.power == stage.BotPower && brain.ammo > 0; if (ready) { var ts = stage.Targets().ToList(); if (ts.Count == 0) return Go(p, baby.pos, 3, baby.pos, dt); if (k > 2) return Go(p, baby.pos, 4, ts[0].pos, dt); return Shoot(p, ts.OrderBy(t => (t.pos - p.pos).sqrMagnitude).First().pos, stage.botRange, dt); } }
        if (k > 3) { var near = Thing.all.FirstOrDefault(); if (near != null) return Go(p, near.e.pos, 4, near.e.pos, dt); }
        string want = phase == 1 ? FoodFor(stage.BotPower) : null; if (phase == 0 && brain.want && !brain.want.gone && !Taken(brain.want, p)) return Fetch(p, brain.want, baby.pos, dt, out _, .7f * baby.transform.localScale.x);
        var f1 = want == null ? null : FoodNow.Where(f => f.Str("m") == want && !Taken(f, p)).OrderBy(f => (f.pos - p.pos).sqrMagnitude).FirstOrDefault(); if (f1) return Fetch(p, f1, baby.pos, dt, out _, .7f * baby.transform.localScale.x); return Go(p, baby.pos, 2.5f, baby.pos, dt);
    }
}
/// Host brain of the baby.
public class BabyBrain {
    public readonly Ent e; public float mood = 1; public float H => 1.8f * e.transform.localScale.x; public bool cry, asleep; public int eaten, ammo; public string power = ""; public Ent want; float lost, outside, behind; public float full; public string Idea = ""; Vector3 good; float next = .8f, cryFor, thing = 5, cool, sob, grip, peek; string last = ""; public bool lockMood; readonly HashSet<Player> had = new HashSet<Player>();
    public BabyBrain(Ent b) { e = b; e.rb.angularDamping = 3; e.onHit = (o, s, p) => { if (s > 11 && !asleep) { Upset(.25f); Kit.Sound("thud", p); } }; }
    public bool Held => e.holders.Count > 0; public Vector3 Dir => Held ? e.transform.up : e.transform.forward; public Vector3 MouthPos => Held ? e.pos + e.transform.up * H * .45f : e.pos + e.transform.up * H * .33f + e.transform.forward * H * .12f;
    public void Upset(float a) { mood = Mathf.Clamp01(mood - a); } public void Soothe(float a) { mood = Mathf.Clamp01(mood + a); }
    public void Feed(Ent f, Player by) {
        var m = f.Str("m"); bool right = f == want || want && want.Str("m") == m; if (!BB.Foods.TryGetValue(m, out var info)) info = ("vomit", .3f); foreach (var p in f.holders.ToList()) Kit.Release(p); f.Remove(); Kit.Sound("gulp", MouthPos); Cues.Play("chew", MouthPos); Kit.Fx("crumbs", MouthPos); if (info.power != "") { power = info.power; ammo = 3; full = BB.phase == 1 ? 3 : 0; e.Set("power", power); e.Set("ammo", ammo); } e.Set("chew", e.Num("chew") + 1);
        if (right) { eaten++; last = m; mood = 1; want = null; next = 2; Cues.Play("happy", MouthPos); Debug.Log($"ate {m} {eaten}/{BB.stage.meals} at {BB.Since:0}"); } else { Soothe(.2f); if (BB.phase == 0 && want) Guide.Why($"That's not the one he wants. Look above his head"); } Kit.Scale(e, Mathf.Min(e.transform.localScale.x * 1.035f, 4)); Kit.Puff(MouthPos, "#8a8f5a", .5f, 4);
    }
    public void Fire(Player by) {
        if (cool > 0 || asleep) return; cool = .7f; var d = Dir; var o = MouthPos; float k = e.transform.localScale.x; string w = ammo > 0 ? power : ""; if (w == "") Guide.Why("He's empty, nothing came out", 4); if (ammo > 0) { ammo--; e.Set("ammo", ammo); } e.Set("fire", e.Num("fire") + 1);
        Kit.Fx("power", o, k, string.Join("|", w, Kit.S(d.x), Kit.S(d.y), Kit.S(d.z))); BB.stage.Noise(o, w == "scream" ? 1.5f : .5f); if (w == "") { e.Set("power", ""); return; } float range = 11 * k, ang = w == "scream" ? 32 : w == "fart" ? 40 : 15;
        if (w == "fart") { foreach (var p in e.holders.ToList()) { p.rb.linearVelocity += d * 15 + Vector3.up * 6; } e.rb.linearVelocity += d * 12 + Vector3.up * 5; d = -d; range = 8 * k; }
        bool In(Vector3 q, float r) { var v = q - o; var sg = o - e.pos; var c = e.pos + sg * Mathf.Clamp01(Vector3.Dot(q - e.pos, sg) / Mathf.Max(.01f, sg.sqrMagnitude)); if ((q - c).magnitude < r + .45f * k) return true; /* pressed right up against him */ return v.magnitude < range + r && (v.magnitude < r + .5f || Vector3.Angle(d, v) < ang + Mathf.Atan2(r, v.magnitude) * Mathf.Rad2Deg); }
        foreach (var t in Thing.all.ToList()) if (!(t.tame && Time.time - t.e.born < 4) && In(t.e.pos + Vector3.up, .6f)) t.Kill((w == "drool" ? -d : d) * 13 + Vector3.up * 5);
        foreach (var x in Kit.Near(o, range)) { if (x == e || !x.rb || x.rb.isKinematic || !In(x.pos, .3f)) continue; if (x.player != null) { if (e.holders.Contains(x.player)) continue; BB.Hurt(x.player, (w == "drool" ? -d * 9 : d * (w == "scream" ? 15 : 9)) + Vector3.up * 5, 1.6f); } else x.rb.AddForce((w == "drool" ? (o - x.pos).normalized * 12 : d * 9) + Vector3.up * 3, ForceMode.VelocityChange); }
        if (BB.phase == 1) foreach (var t in BB.stage.Targets().ToList()) if (In(t.pos, t.radius)) { if (BB.Bounce(w, t.pos)) break; BB.stage.Hit(w, t.pos, k, by); break; } BB.stage.Fired(w, In, d);
    }
    public void Tick(float dt) {
        cool -= dt; float k = e.transform.localScale.x; var hs = e.holders.ToList(); int need = k < 1.3f ? 2 : k < 1.8f ? 3 : 4; need = Mathf.Min(need, Mathf.Max(1, BB.N)); foreach (var p in had.ToList()) if (!hs.Contains(p)) { had.Remove(p); if (p.ent) { p.speedMul = 1; Ignore(p, false); } }
        e.Set("held", hs.Count); e.Set("cry", cry ? 1 : 0); e.Set("sleep", asleep ? 1 : 0); e.Set("mood", Mathf.Round(mood * 10) / 10); e.Set("idea", Idea); e.Set("want", want && !want.gone ? want.id : 0);
        if (hs.Count > 0) {
            Vector3 c = default, a = default, v = default; foreach (var p in hs) { if (had.Add(p)) Ignore(p, true); p.speedMul = Mathf.Lerp(.55f, 1, hs.Count / (float)need) * (k > 1.8f ? .75f : 1); var r = Quaternion.Euler(0, p.inp.yaw, 0) * Vector3.right; a += p.aim; v += p.rb.linearVelocity; c += p.eye + p.aim * (.75f * k) + r * (.46f + .24f * k) * (hs.Count == 1 ? 1 : hs.IndexOf(p) % 2 == 0 ? 1 : -1) + Vector3.down * .42f * Mathf.Min(k, 1.5f); } int n = hs.Count; c /= n; a = a.sqrMagnitude < .01f ? hs[0].aim : a.normalized; v /= n;
            float floor = .32f * k; if (Physics.Raycast(e.pos + Vector3.up * .1f, Vector3.down, out var h, floor + .3f, 1 << 9)) c.y = Mathf.Max(c.y, h.point.y + floor); grip = Mathf.Min(1, grip + dt * 3); e.rb.useGravity = false;
            behind = hs.All(p => Physics.Linecast(p.eye, e.pos, 1 << 9, QueryTriggerInteraction.Ignore)) ? behind + dt : 0; if (behind > 1.2f) { behind = 0; var q0 = hs[0]; var to = Physics.Linecast(q0.eye, c, 1 << 9, QueryTriggerInteraction.Ignore) ? q0.eye + Vector3.up * .2f : c; Kit.MoveTo(e, to); e.rb.linearVelocity = Vector3.zero; Debug.Log("baby pulled out from behind a wall"); return; } e.rb.linearVelocity = Vector3.ClampMagnitude(v + (c - e.pos) * 11 * grip, 16);
            float dr = Mathf.Sin(Time.time * 2.3f) * 3; var q = Quaternion.LookRotation(Vector3.Cross(Vector3.Cross(a, Vector3.up), a) * -1, a) * Quaternion.Euler(0, dr, 0); Turn(q, hs.Count > 1 ? 11 : 8 / Mathf.Max(1, k * .6f)); foreach (var p in hs) { p.holdLocal = e.transform.InverseTransformPoint(p.eye + p.aim * p.holdDist); if ((e.pos - p.pos).magnitude > 3.2f + k * 1.5f) Kit.Release(p); }
        } else { grip = 0; e.rb.useGravity = true; var f = BB.Flat(want && !want.gone ? want.pos - e.pos : e.transform.forward); if (f.sqrMagnitude < .1f) f = Vector3.forward; if (Mathf.Abs(e.rb.linearVelocity.y) < 2) { var up = Quaternion.LookRotation(f.normalized); Turn(up, 5); var vv = e.rb.linearVelocity; e.rb.linearVelocity = new Vector3(vv.x * .93f, vv.y, vv.z * .93f); } }
        if (e.pos.y < -6) { Kit.MoveTo(e, Kit.spawn + Vector3.up); e.rb.linearVelocity = Vector3.zero; }
        var rm = BB.stage.room; if (e.pos.y < 4 && !rm.Contains(new Vector2(e.pos.x, e.pos.z))) { if ((outside += dt) > .7f) { outside = 0; foreach (var p in e.holders.ToList()) Kit.Release(p); Kit.Puff(e.pos, "#8a8f5a", 1, 8); Kit.MoveTo(e, new Vector3(Mathf.Clamp(e.pos.x, rm.xMin + 1.8f, rm.xMax - 1.8f), 1.4f, Mathf.Clamp(e.pos.z, rm.yMin + 1.8f, rm.yMax - 1.8f))); e.rb.linearVelocity = Vector3.zero; Cues.Play("happy", e.pos); Debug.Log("baby back indoors"); } } else outside = 0;
        if ((peek -= dt) < 0) { var at = e.pos; at.y = 1.1f; var ns = BB.stage.nodes; // flung through a window or behind something nobody can reach: he crawls back
            if (e.pos.y > -1 && e.pos.y < 3 && (ns.Count == 0 || ns.Any(q => BB.Clear(new Vector3(q.x, 1.1f, q.z), at)))) { good = e.pos; lost = 0; } else if (!Held && good != default && (lost += .7f) > 3) { lost = 0; Kit.Puff(e.pos, "#8a8f5a", 1, 8); Kit.MoveTo(e, good + Vector3.up * .3f); e.rb.linearVelocity = Vector3.zero; Cues.Play("happy", good); Debug.Log("baby crawls back"); }
            peek = .7f; }
        // eat whatever is pushed into his face
        if (!asleep && (full -= dt) <= 0) foreach (var f in BB.FoodNow.ToList()) { float d = Mathf.Min((f.pos - MouthPos).magnitude, (f.pos - e.pos).magnitude); if (d < .55f + .5f * k && (f.holders.Count > 0 || f.rb.linearVelocity.magnitude > 3.5f) && BB.Since > 2 && Time.time - f.born > 1) { Feed(f, f.holders.FirstOrDefault()); break; } }
        if (BB.phase == 0 && !want && BB.stage.wants) { next -= dt; if (next < 0) { var l = BB.FoodNow.Where(f => f.pos.y > -2).OrderBy(f => (last == f.Str("m") ? 100 : 0) + (f.pos - e.pos).magnitude).ToList(); if (l.Count > 0) { want = l[0];  Debug.Log("wants " + want.Str("m") + " " + want.pos); Cues.Play("happy", MouthPos); } } } if (want && want.gone) want = null; if (BB.phase != 0) want = null;
        if (lockMood || BB.phase >= 2) { if (BB.phase >= 2) cry = false; return; } mood -= dt * (want ? 1 / 34f : BB.phase == 1 ? 1 / 55f : 0) * (Held ? .45f : 1); if (Held && !cry) mood += dt * .004f; if (cry && Held) mood += dt * .1f; mood = Mathf.Clamp01(mood); if (!cry && mood < .12f) { cry = true; Cues.Play("sad", MouthPos); Debug.Log("cry"); } if (cry && mood > .45f) { cry = false; Cues.Play("happy", MouthPos); }
        if (cry) { cryFor += dt; if ((sob -= dt) < 0) { sob = 2.4f; Cues.Play("sad", MouthPos); BB.stage.Noise(MouthPos, 1); } if (!Held) mood = Mathf.Min(1, mood + dt * .012f); } else { cryFor = 0; thing = 3; }
    }
    void Ignore(Player p, bool on) { foreach (var a in e.GetComponentsInChildren<Collider>()) foreach (var b in p.ent.GetComponentsInChildren<Collider>()) if (a && b) Physics.IgnoreCollision(a, b, on); }
    void Turn(Quaternion q, float s) { (q * Quaternion.Inverse(e.rb.rotation)).ToAngleAxis(out var a, out var ax); if (a > 180) a -= 360; if (float.IsInfinity(ax.x) || Mathf.Abs(a) < .1f) { e.rb.angularVelocity = Vector3.zero; return; } e.rb.angularVelocity = Vector3.ClampMagnitude(ax * a * Mathf.Deg2Rad * s, 14); }
}
/// A businessman who is a baby. Looks only.
public class BabyView : View {
    public static BabyView now; public Rig rig; public Transform Mouth; float drip, pt, fire = -9, chew = -9, nf, nc, held; Light mouth; public static float Dark; /* 0 calm .. 1 crying: every LampView reads it */
    public static void Build(Ent e) { var c = e.gameObject.AddComponent<CapsuleCollider>(); c.radius = .27f; c.height = 1.15f; c.sharedMaterial = new PhysicsMaterial { dynamicFriction = .5f, staticFriction = .5f, bounciness = .2f }; var v = e.gameObject.AddComponent<BabyView>(); v.rig = Art.Human(e.transform, "Business_Male_01", new Vector3(0, -1.4f, 0), 1.8f, default, "m_idle_breathe_01"); v.Mouth = v.rig.Bone("MJaw") ?? v.rig.Bone("Head"); v.mouth = Art.Lamp(e.transform, new Vector3(0, .9f, .5f), "#ffd9a8", 1.6f, 5); now = v; e.gameObject.AddComponent<IdeaView>(); }
    public override void Tick(float dt) {
        now = this; bool cry = e.Num("cry") > 0, sleep = e.Num("sleep") > 0; Dark = Mathf.MoveTowards(Dark, cry ? 1 : 0, dt * 1.2f); if (e.Num("fire") != nf) { nf = e.Num("fire"); fire = t; } if (e.Num("chew") != nc) { nc = e.Num("chew"); chew = t; }
        held = Mathf.MoveTowards(held, e.Num("held") > 0 ? 1 : 0, dt * 5); var T = e.transform; Vector3 u = T.up, f = T.forward, r = T.right; rig.transform.localPosition = new Vector3(0, Mathf.Lerp(-1.23f, -.95f, held), 0); float s = Mathf.Sin(t * 3), s2 = Mathf.Sin(t * 2.3f + 1); bool load = e.Num("ammo") > 0; if (load && Guide.Hue.TryGetValue(e.Str("power"), out var hue)) { mouth.color = G.Hex(hue); mouth.intensity = .8f + .25f * s; if ((drip -= dt) < 0 && Mouth) { drip = .35f; Fx.Puff(Mouth.position, G.Hex(hue), 1, .16f * e.transform.localScale.x, .25f, .8f); } } else { mouth.color = G.Hex("#ffd9a8"); mouth.intensity = cry ? .25f : .55f; }
        float jaw = t - fire < .6f ? 1 : t - chew < 1.6f ? .4f + .4f * Mathf.Sin(t * 16) : sleep ? .25f + .1f * s : cry ? .75f + .25f * Mathf.Sin(t * 9) : .12f + .1f * s; rig.Jaw(jaw);
        if (held > .5f) { var dn = Vector3.down; rig.Aim("L Thigh", -u + dn * (.35f + .12f * s) - r * .15f); rig.Aim("R Thigh", -u + dn * (.35f - .12f * s) + r * .15f); rig.Aim("L Calf", -u + dn * (.9f + .2f * s2)); rig.Aim("R Calf", -u + dn * (.9f - .2f * s2)); rig.Aim("L UpperArm", u * .35f + dn - r * .2f + f * .15f * s); rig.Aim("R UpperArm", u * .35f + dn + r * .2f - f * .15f * s); rig.Aim("L Forearm", dn + u * (.3f + .2f * s2)); rig.Aim("R Forearm", dn + u * (.3f - .2f * s2)); rig.Bend("Head", new Vector3(t - fire < .5f ? -75 : -62 + 5 * s, 0, 6 * s2)); return; }
        if (sleep) { rig.Aim("L Thigh", f + u * .5f - r * .4f); rig.Aim("R Thigh", f + u * .5f + r * .4f); rig.Aim("L Calf", f * .4f - u); rig.Aim("R Calf", f * .4f - u); rig.Aim("L UpperArm", -u + f * .5f); rig.Aim("R UpperArm", -u + f * .7f); rig.Aim("R Forearm", u + f * .3f - r * .3f); rig.Aim("L Forearm", f - u * .3f + r * .5f); rig.Bend("Head", new Vector3(32 + 4 * s * .5f, 0, 18)); return; }
        float kick = cry ? .45f * Mathf.Sin(t * 13) : .1f * s; rig.Aim("L Thigh", f + u * Mathf.Max(0, kick) - r * .45f); rig.Aim("R Thigh", f + u * Mathf.Max(0, -kick) + r * .45f); rig.Aim("L Calf", f - u * .1f + r * .35f); rig.Aim("R Calf", f - u * .1f - r * .35f);
        Ent w = null; int id = (int)e.Num("want"); if (id > 0) Kit.ents.TryGetValue(id, out w); if (cry) { rig.Aim("L UpperArm", -r + u * (.4f + .7f * Mathf.Sin(t * 12))); rig.Aim("R UpperArm", r + u * (.4f - .7f * Mathf.Sin(t * 12))); rig.Aim("L Forearm", u - r * .3f); rig.Aim("R Forearm", u + r * .3f); rig.Bend("Head", new Vector3(-22 + 6 * Mathf.Sin(t * 9), 10 * s, 0)); return; }
        rig.Aim("L UpperArm", -u + f * (.7f + .3f * s) - r * .3f); rig.Aim("L Forearm", f + u * (.4f + .5f * s2)); if (w) { var d = (w.transform.position - T.position).normalized; float g = .06f * Mathf.Sin(t * 14); rig.Aim("R UpperArm", d + u * (.2f + g)); rig.Aim("R Forearm", d + u * (.15f + g * 2)); rig.Bend("Head", new Vector3(-4, 0, 8 * s2)); } else { rig.Aim("R UpperArm", -u + f * (.7f - .3f * s) + r * .3f); rig.Aim("R Forearm", f + u * (.4f - .5f * s2)); rig.Bend("Head", new Vector3(8 + 4 * s, 22 * s2, 10 * s)); }
    }
}
/// A lamp that fails when he cries. H.Lamp makes them.
public class LampView : View { public Light l; public float power, seed; public bool wobble = true; public override void Tick(float dt) { float d = BabyView.Dark, n = Mathf.PerlinNoise(t * 9, seed); l.intensity = power * Mathf.Lerp(1 - .06f * n, n > .62f ? .7f : .3f, d) * (wobble && Mathf.PerlinNoise(t * 1.3f, seed + 7) > .8f && n > .5f ? .35f : 1); } }
public class TorchView : View { public Light l; public override void Tick(float dt) => l.intensity = e.Num("on") > 0 ? 26 * (1 - .75f * BabyView.Dark * Mathf.PerlinNoise(t * 12, 3)) : 0; }
/// People with their heads on wrong. They come when he cries, when something is loud, and sooner or later anyway. They take him, or a friend, away into the dark. Torchlight stops them; so does anything thrown hard, or him.
public class Thing {
    public static readonly List<Thing> all = new List<Thing>(); public static float next = 14; public Ent e; public Player prey; public bool hasBaby, tame; /* tame: the one in the lesson only stands and stares */ float slap = 1, lit, tug, stun, hold, think; bool dead; Vector3 den; Player want; bool wantBaby;
    public static int Max => 1 + BB.N / 3 + (Kit.level > 3 || BB.brain.cry ? 1 : 0);
    public static Thing Spawn(Vector3 at) { at.y = Ground(at); var e = Kit.Spawn("thing", at, null, -1, "loop", "whisper:.7", "ix", 1); var t = new Thing { e = e, tame = true }; all.Add(t); Cues.Play("monster", at, .6f); return t; }
    public static void Spawn() { var b = BB.baby.pos; Vector3 best = b + Vector3.forward * 9; float bd = 0; var c = BB.stage.nodes.Count > 0 ? BB.stage.nodes : new List<Vector3> { best }; foreach (var n in c.OrderBy(_ => Random.value)) { float d = BB.Flat(n - b).magnitude; if (d > 7 && d < 26 && !Kit.players.Any(p => (p.pos - n).magnitude < 6)) { best = n; bd = d; break; } if (d > bd) { bd = d; best = n; } } best.y = Ground(best); var e = Kit.Spawn("thing", best, null, -1, "loop", "whisper:.7", "ix", Random.Range(0, 4)); all.Add(new Thing { e = e }); Kit.Sound("creak", best); Cues.Play("monster", best, .4f); Debug.Log("a Thing comes"); }
    static float Ground(Vector3 p) => Physics.Raycast(p + Vector3.up, Vector3.down, out var h, 30, 1 << 9) ? h.point.y : 0;
    public static bool Lit(Vector3 at) { foreach (var t in BB.torches) { if (!t || t.gone || t.Num("on") <= 0) continue; var p = t.holders.FirstOrDefault(); var from = p != null ? p.eye : t.pos; var v = at - from; if (v.magnitude < 13 && Vector3.Angle(p != null ? p.aim : t.transform.forward, v) < 25 && !Physics.Linecast(from, at, 1 << 9, QueryTriggerInteraction.Ignore)) return true; } return false; }
    public static void TickAll(float dt) { if (BB.phase < 2 && BB.stage.things && BB.Since > 6 && (next -= dt * (BB.brain.cry ? 1.4f : 1)) < 0) { next = Mathf.Max(14, 29 - Kit.level * 2.5f - BB.N * 1.2f) + (BB.N == 1 ? 6 : 0); if (all.Count < Max) Spawn(); } foreach (var t in all.ToList()) t.Tick(dt); all.RemoveAll(t => t.dead || !t.e || t.e.gone); }
    void Drop(float s) { if (hasBaby || prey != null) Cues.Play("drops", e.pos); hasBaby = false; prey = null; stun = s; tug = 0; hold = 0; e.Set("drag", 0); e.Set("loop", "whisper:.7"); }
    void Tick(float dt) {
        if (dead || !e || e.gone) return; var baby = BB.baby; var here = e.pos + Vector3.up * 1.2f; slap -= dt; stun -= dt; if (BB.phase >= 2) { Kill(Vector3.up * 3); return; }
        if (!tame) foreach (var x in Kit.Near(here, 1.5f)) if (x.player == null && x != baby && x.rb && !x.rb.isKinematic && x.holders.Count == 0 && x.rb.linearVelocity.magnitude > 7) { Kill(x.rb.linearVelocity * .8f); return; }
        bool light = Lit(here); e.Set("lit", light ? 1 : 0); if (light) { if (lit <= 0) Kit.Sound("creak", here); lit += dt; if (hasBaby || prey != null) Drop(.6f); if (lit > 1.7f) { Kit.Fx("hurt", here, 1, "fire"); Cues.Play("burnt", here); Kit.Puff(here, "#15151a", 1.4f, 12); dead = true; next = Mathf.Max(next, 9); Guide.burned++; e.Remove(); } e.Set("go", 0); return; } lit = Mathf.Max(0, lit - dt * .5f); if (stun > 0) { e.Set("go", 0); return; }
        if (tame) { var g = baby.pos; if (BB.Flat(g - e.pos).magnitude > 4.5f) Walk(g, 1.3f, dt); else e.Set("go", 0); return; }
        if (hasBaby) { if (baby.holders.Count > 0) { tug += dt * baby.holders.Count; if (tug > .8f) { Drop(2); return; } } hold += dt; BB.brain.Upset(dt * .035f); if (BB.Flat(den - e.pos).magnitude > 1) Walk(den, 2.1f, dt); var at = e.pos - e.transform.forward * (1 + .4f * baby.transform.localScale.x) + Vector3.up * .45f * baby.transform.localScale.x; if ((baby.pos - at).magnitude > 6) { Drop(1); return; } baby.rb.linearVelocity = Vector3.ClampMagnitude((at - baby.pos) * 6, 6); return; }
        if (prey != null) { hold += dt; bool saved = !Kit.players.Contains(prey) || prey.ent.holders.Count > 0 || Kit.Up.Any(p => p != prey && (p.pos - e.pos).magnitude < 1.5f); if (saved || hold > 4.5f) { if (Kit.players.Contains(prey)) prey.down = Mathf.Min(prey.down, .3f); Drop(saved ? 2.2f : 1.2f); slap = 5; return; } prey.down = .6f; Walk(den, 2.8f, dt); var at = e.pos - e.transform.forward * 1.2f + Vector3.up * .5f; prey.rb.linearVelocity = Vector3.ClampMagnitude((at - prey.pos) * 7, 8); return; }
        if (want != null && !Kit.players.Contains(want)) { want = null; think = 0; } // they left the game
        if ((think -= dt) < 0) { think = .5f; float D(Player p) => (p.pos - e.pos).magnitude - (Kit.Up.Any(q => q != p && (q.pos - p.pos).magnitude < 4) ? 0 : 5); want = Kit.Up.Where(p => !BB.Safe(p)).OrderBy(D).FirstOrDefault(); wantBaby = !BB.brain.Held && !all.Any(t => t != this && t.hasBaby) && (BB.brain.cry || want == null || (baby.pos - e.pos).magnitude < (want.pos - e.pos).magnitude + 4); }
        if (!wantBaby && want == null) { e.Set("go", 0); return; } var goal = wantBaby ? baby.pos : want.pos; float dist = BB.Flat(goal - e.pos).magnitude; if (dist > (wantBaby ? 1 + .3f * baby.transform.localScale.x : 1.2f)) { Walk(goal, 2.5f + .2f * Kit.level + (BB.brain.cry ? 1 : 0), dt); return; } e.Set("go", 0); if (slap > 0) return;
        den = (BB.stage.nodes.Count > 0 ? BB.stage.nodes : new List<Vector3> { e.pos + e.transform.forward * -9 }).Where(n => (n - e.pos).magnitude < 24).OrderByDescending(n => Kit.players.Min(p => (p.pos - n).magnitude)).DefaultIfEmpty(e.pos).First(); e.Set("hit", e.Num("hit") + 1);
        if (wantBaby) { if (BB.brain.Held) return; hasBaby = true; hold = tug = 0; e.Set("drag", 1); e.Set("loop", "drag:.8"); Cues.Play("monster", baby.pos); Cues.Play("sad", baby.pos); Debug.Log("a Thing takes the baby"); return; }
        slap = 3; if (want.hold && want.hold.kind == "food") { var f = want.hold; Kit.Release(want); f.Remove(); Kit.Sound("gulp", here); Debug.Log("a Thing eats the food"); }
        if (BB.Hurt(want, BB.Flat(want.pos - e.pos).normalized * (BB.N > 1 ? 2 : 9) + Vector3.up * 4, 1.6f) && BB.N > 1 && !all.Any(t => t != this && t.prey == want)) { prey = want; hold = 0; e.Set("drag", 1); e.Set("loop", "drag:.8"); Cues.Play("monster", want.pos); Debug.Log("a Thing takes a player"); }
    }
    void Walk(Vector3 to, float sp, float dt) { e.Set("go", 1); var from = e.pos; var d = BB.Flat(BB.StepTo(from, to) - from).normalized; if (d.sqrMagnitude < .01f) return; var p = from + d * sp * dt; p.y = Ground(from + Vector3.up * .3f); Kit.MoveTo(e, p, Quaternion.Slerp(e.transform.rotation, Quaternion.LookRotation(d), .12f)); }
    public void Kill(Vector3 v) { if (dead) return; Drop(0); dead = true; next = Mathf.Max(next, 9); e.Set("vx", v.x); e.Set("vz", v.z); e.Set("dead", 1); e.Set("loop", ""); Kit.Sound("ow", e.pos); var x = e; float t = 5; e.onTick = (q, dt) => { if ((t -= dt) < 0) x.Remove(); }; }
}
public class ThingView : View { Rig rig; bool gone; float smoke, hit = -9, nh; public static void Build(Ent e) { var v = e.gameObject.AddComponent<ThingView>(); Halo.Add(e, "#ff2a1a", 1.2f, 1.5f); v.rig = Art.Human(e.transform, new[] { "Male_Adult_10", "Female_Adult_05", "Business_Female_01", "Medical_Male_01" }[(int)e.Num("ix") % 4], default, 2.15f, default, "m_idle_breathe_01"); }
    public override void Tick(float dt) { if (gone) return; if (e.Num("dead") > 0) { gone = true; rig.Rag(true, false, new Vector3(e.Num("vx"), 5, e.Num("vz"))); return; } if (e.Num("hit") != nh) { nh = e.Num("hit"); hit = t; } bool go = e.Num("go") > 0; rig.Play(go ? "m_walk_drunk" : "m_idle_breathe_01", .3f, go ? 1.2f : .5f); rig.Bend("Head", new Vector3(0, 0, 165 + 8 * Mathf.Sin(t * 1.7f))); rig.Jaw(1); if (e.Num("lit") > 0) { if ((smoke -= dt) < 0) { smoke = .12f; var sp = e.transform.position + Vector3.up * Random.Range(.6f, 1.9f) + Random.insideUnitSphere * .3f; Fx.Puff(sp, G.Hex("#2a2422"), 1, .55f, .7f, .8f); Fx.Burst(sp, G.Hex("#ff8a3a"), 3, 1.6f, .03f); } foreach (var q in new[] { "L", "R" }) { rig.Aim(q + " UpperArm", e.transform.forward + Vector3.up * .5f); rig.Aim(q + " Forearm", Vector3.up + e.transform.right * (q == "L" ? .7f : -.7f)); } } else if (e.Num("drag") > 0) { foreach (var q in new[] { "L", "R" }) { rig.Aim(q + " UpperArm", -e.transform.forward + Vector3.down * .8f); rig.Aim(q + " Forearm", -e.transform.forward + Vector3.down * .5f); } } else if (t - hit < .5f) rig.Aim("R UpperArm", e.transform.forward + Vector3.up * (1 - (t - hit) * 4)); else { rig.Aim("L UpperArm", Vector3.down + e.transform.forward * .9f); rig.Aim("R UpperArm", Vector3.down + e.transform.forward * 1.1f); } } }
/// Building helpers. Use inside kind builders (runs on every machine). Fixed scenery Ents only.
public static class H {
    /// Joins the still, simple shapes of a set into a few big meshes (per material and per cell of so many metres). Colliders stay. keep = things that move or change.
    public static void Merge(Transform root, float cell = 7, params Renderer[] keep) {
        var inv = root.worldToLocalMatrix; var sets = new Dictionary<(Material, UnityEngine.Rendering.ShadowCastingMode, Vector3Int), List<MeshFilter>>();
        foreach (var f in root.GetComponentsInChildren<MeshFilter>()) { var r = f.GetComponent<MeshRenderer>(); if (!r || !r.enabled || !f.sharedMesh || !f.sharedMesh.isReadable || f.sharedMesh.vertexCount > 700 || keep.Contains(r)) continue; var ms = r.sharedMaterials; if (ms.Length != 1 || !ms[0] || ms[0].shader.name != "Goofy/Real" || f.GetComponentInParent<View>() is View v && v.transform != root) continue;
            var c = inv.MultiplyPoint3x4(r.bounds.center) / cell; var k = (ms[0], r.shadowCastingMode, Vector3Int.FloorToInt(c)); if (!sets.TryGetValue(k, out var l)) sets[k] = l = new List<MeshFilter>(); l.Add(f); }
        foreach (var s in sets) { if (s.Value.Count < 2) continue; var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, name = "merged" }; m.CombineMeshes(s.Value.Select(f => new CombineInstance { mesh = f.sharedMesh, transform = inv * f.transform.localToWorldMatrix }).ToArray(), true, true);
            var o = new GameObject("merged"); o.transform.SetParent(root, false); o.AddComponent<MeshFilter>().sharedMesh = m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = s.Key.Item1; r.shadowCastingMode = s.Key.Item2; foreach (var f in s.Value) { UnityEngine.Object.Destroy(f.GetComponent<MeshRenderer>()); UnityEngine.Object.Destroy(f); } }
        Shades(root, cell, keep);
    }
    /// Scanned props throw their shadow through one rough stand-in per cell instead of every triangle of every prop, in every face of every lamp.
    static void Shades(Transform root, float cell, Renderer[] keep) {
        var inv = root.worldToLocalMatrix; var sets = new Dictionary<Vector3Int, (List<Vector3> v, List<int> t)>();
        foreach (var f in root.GetComponentsInChildren<MeshFilter>()) { var r = f.GetComponent<MeshRenderer>(); var m = f.sharedMesh; if (!r || !r.enabled || !m || r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.On || m.vertexCount <= 300 || m.name == "merged" || !m.isReadable || keep.Contains(r) || f.GetComponentInParent<View>() is View v && v.transform != root) continue;
            if (r.sharedMaterials.Any(x => x && x.HasProperty("_Clip") && x.GetFloat("_Clip") > .5f)) { if (r.bounds.size.magnitude < 1.4f) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; continue; }
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (r.bounds.size.magnitude < .45f) continue; int lod = 0; while (lod < m.lodCount - 1 && Enumerable.Range(0, m.subMeshCount).Sum(s => m.GetTriangles(s, lod, true).Length) > 1500) lod++;
            var k = Vector3Int.FloorToInt(inv.MultiplyPoint3x4(r.bounds.center) / cell); if (!sets.TryGetValue(k, out var d)) sets[k] = d = (new List<Vector3>(), new List<int>()); var mx = inv * f.transform.localToWorldMatrix; var vs = m.vertices; var map = new Dictionary<int, int>();
            for (int s = 0; s < m.subMeshCount; s++) foreach (int i in m.GetTriangles(s, lod, true)) { if (!map.TryGetValue(i, out int j)) { map[i] = j = d.v.Count; d.v.Add(mx.MultiplyPoint3x4(vs[i])); } d.t.Add(j); } }
        foreach (var d in sets.Values) { var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, name = "merged" }; m.SetVertices(d.v); m.SetTriangles(d.t, 0); m.RecalculateNormals(); m.RecalculateBounds(); var o = new GameObject("shade"); o.transform.SetParent(root, false); o.AddComponent<MeshFilter>().sharedMesh = m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = Art.Mat("#808080"); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; }
    }
    /// Leaves, paper or splinters lying about, thick in the middle of each spot and thin at its edge. spots: x, z, radius, how many.
    public static void Litter(Transform root, float y, float size, float shape, string[] looks, IEnumerable<Vector4> spots) {
        var R = new System.Random(7); float Rn(float a, float b) => a + (float)R.NextDouble() * (b - a); var vs = looks.Select(_ => new List<Vector3>()).ToArray(); var list = spots.ToList();
        for (int k = 0; k < looks.Length; k++) { var v = vs[k]; foreach (var s in list) for (int i = 0; i < s.w / looks.Length; i++) { float a = Rn(0, 6.283f), d = (Rn(0, 1) + Rn(0, 1)) * .5f * Rn(.3f, 1) * s.z * 1.4f; var p = new Vector3(s.x + Mathf.Cos(a) * d, y + Rn(.012f, .05f), s.y + Mathf.Sin(a) * d); var q = Quaternion.Euler(Rn(-22, 22), Rn(0, 360), Rn(-22, 22)); float z = size * Rn(.6f, 1.3f), w = z * shape; v.Add(p + q * new Vector3(0, 0, -z)); v.Add(p + q * new Vector3(-w, z * .12f, 0)); v.Add(p + q * new Vector3(0, 0, z)); v.Add(p + q * new Vector3(w, z * .12f, 0)); }
            var ix = new int[v.Count / 4 * 6]; for (int i = 0; i < v.Count / 4; i++) { int o6 = i * 6, o4 = i * 4; ix[o6] = o4; ix[o6 + 1] = o4 + 1; ix[o6 + 2] = o4 + 2; ix[o6 + 3] = o4; ix[o6 + 4] = o4 + 2; ix[o6 + 5] = o4 + 3; }
            var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, name = "litter" }; m.SetVertices(v); m.SetTriangles(ix, 0); m.RecalculateNormals(); m.RecalculateBounds(); var o = new GameObject("litter"); o.transform.SetParent(root, false); o.AddComponent<MeshFilter>().sharedMesh = m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = Art.Mat(looks[k]); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
    }
    /// floor or ceiling cut into tiles so each piece gets its own 8 nearest lamps. top = height of the walkable surface
    public static void Floor(Transform p, Vector3 centre, float w, float d, string look, float thick = .3f, float tile = 4) { int a = Mathf.CeilToInt(w / tile), b = Mathf.CeilToInt(d / tile); for (int i = 0; i < a; i++) for (int j = 0; j < b; j++) G.Box(p, centre + new Vector3((i + .5f) * w / a - w / 2, -thick / 2, (j + .5f) * d / b - d / 2), new Vector3(w / a, thick, d / b), look); }
    /// wall from a to b (y = floor), with skirting. doors: (metres along from a to door centre, door width). Openings are 2.4 high unless doorH given.
    public static void Wall(Transform p, Vector3 a, Vector3 b, float h, string look, float doorH = 2.4f, params (float at, float w)[] doors) { var d = b - a; float len = d.magnitude; d /= len; var rot = new Vector3(0, Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg, 0); void Piece(float s, float e, float y0, float y1) { if (e - s < .02f || y1 - y0 < .02f) return; int n = Mathf.CeilToInt((e - s) / 5); for (int i = 0; i < n; i++) { float m = s + (i + .5f) * (e - s) / n; G.Box(p, a + d * m + Vector3.up * (y0 + y1) / 2, new Vector3((e - s) / n, y1 - y0, .2f), look, true, rot); if (y0 == 0) G.Box(p, a + d * m + Vector3.up * .07f, new Vector3((e - s) / n, .14f, .25f), "wood_planks*#6b5a4a", false, rot); } }
        float x = 0; foreach (var o in doors.OrderBy(q => q.at)) { Piece(x, o.at - o.w / 2, 0, h); Piece(o.at - o.w / 2, o.at + o.w / 2, doorH, h); foreach (int s in new[] { -1, 1 }) G.Box(p, a + d * (o.at + s * o.w / 2) + Vector3.up * doorH / 2, new Vector3(.12f, doorH, .28f), "wood_planks*#6b5a4a", false, rot); G.Box(p, a + d * o.at + Vector3.up * doorH, new Vector3(o.w + .12f, .12f, .28f), "wood_planks*#6b5a4a", false, rot); x = o.at + o.w / 2; } Piece(x, len, 0, h); }
    /// practical lamp that fails when he cries. Put a lamp model there too.
    public static Light Lamp(Transform p, Vector3 pos, string col = "#ffb56b", float power = 5, float range = 9, bool shadows = false) { var l = Art.Lamp(p, pos, col, power, range, shadows); var v = l.gameObject.AddComponent<LampView>(); v.l = l; v.power = power; v.seed = pos.x * 3.1f + pos.z * 1.7f; return l; }
}
