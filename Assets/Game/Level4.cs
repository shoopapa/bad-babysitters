// 4: a cabin in a foggy clearing. Boss: the Other Babysitter. She is ordinary, tired, and has a much bigger baby.
using System.Collections; using System.Collections.Generic; using System.Globalization; using System.Linq; using UnityEngine; using Random = UnityEngine.Random;
public class Level4 : Stage {
    // boss "st": 0 walk, 1 charge, 2 spew, 3 stagger, 4 big cry, 5 wind up, 6 sweep, 7 rest, 8 beaten
    Ent boss; int st, hits; bool p2; float tm = 3, amb = 4, foot, spew, swung, trail, over, babyHit; readonly Vector3 mouthAt = new Vector3(1.25f, 2.5f, 3.9f);
    int Need1 => 3 + BB.N / 2; int Need2 => 4 + (BB.N + 1) / 2; bool again; int turns; float dirn = 1; bool pounded;
    Vector3 F => boss.rb.rotation * Vector3.forward; Vector3 Mouth => boss.pos + boss.rb.rotation * mouthAt;
    static float shook = -9;

    public override void Kinds() {
        Kit.Kind("l4forest", Forest); Kit.Kind("l4cabin", Cabin);
        Kit.Kind("l4sitter", e => {
            var v = e.gameObject.AddComponent<SitterView>(); var c = e.gameObject.AddComponent<CapsuleCollider>(); c.radius = .55f; c.height = 3.6f; c.center = Vector3.up * 1.8f;
            v.her = Art.Human(e.transform, "Female_Adult_09", default, 3.6f, default, "m_idle_breathe_01");
            v.pivot = new GameObject("bigbaby").transform; v.pivot.SetParent(e.transform, false); v.him = Art.Human(v.pivot, "Business_Male_04", new Vector3(0, -3.7f, 0), 7, default, "m_idle_breathe_01");
            v.glow = Art.Lamp(v.pivot, new Vector3(0, 3.7f, .1f), "#c8d84a", 0, 11); v.face = Art.Lamp(v.pivot, new Vector3(0, 4.6f, .3f), "#c4d2ec", 5, 8); Art.Lamp(e.transform, new Vector3(-.6f, 3.4f, 1.9f), "#ffd2a0", 5, 7);
            var b = v.pivot.gameObject.AddComponent<CapsuleCollider>(); b.radius = .7f; b.height = 4.4f; b.center = Vector3.down * .4f; v.body = b; });
        Kit.OnFx("l4shake", (p, f, s) => { shook = Time.time; Kit.Quake(f); for (int i = 0; i < 26; i++) Fx.Burst(p + new Vector3(Random.Range(-14f, 14), Random.Range(5f, 9), Random.Range(-14f, 14)), G.Hex("#4a3a24"), 1, .6f, .13f); });
        Kit.OnFx("l4spew", (p, f, s) => { var a = s.Split('|'); float N(int i) => float.Parse(a[i], CultureInfo.InvariantCulture); Kit.I.StartCoroutine(Spew(p, new Vector3(N(0), N(1), N(2)), f)); });
        Sfx.Make("l4rise", 2.4f, (t, u) => (Sfx.Low(Sfx.Saw(Sfx.Osc(45 + 190 * u * u + 14 * Mathf.Sin(t * 60 * u))), .25f) + Sfx.Low(Sfx.Noise(), .08f)) * (.2f + u) * 1.1f);
        Sfx.Make("l4spew", 1.3f, (t, u) => (Sfx.Low(Sfx.Noise(), .16f) * 1.7f + Sfx.Low(Sfx.Saw(Sfx.Osc(58 + 18 * Mathf.Sin(t * 27))), .3f) * .7f) * Mathf.Sin(Mathf.Sqrt(u) * 3.14f) * 1.5f);
        Sfx.Make("l4cry", 1.9f, (t, u) => Sfx.Low(Sfx.Saw(Sfx.Osc(125 + 70 * Mathf.Sin(u * 3.1f) + 10 * Mathf.Sin(t * 38))), .3f) * Mathf.Sin(u * 3.14f) * 1.7f);
        Sfx.Make("l4fall", 4.5f, (t, u) => Sfx.Low(Sfx.Saw(Sfx.Osc(430 - 310 * u + 16 * Mathf.Sin(t * 34))), .3f) * (1 - u) * (1 - u) * 1.6f);
        Sfx.Make("l4sigh", 1.7f, (t, u) => (Sfx.Low(Sfx.Noise(), .12f - .07f * u) * 1.6f + Sfx.Low(Sfx.Saw(Sfx.Osc(235 - 80 * u)), .06f) * .7f) * Mathf.Sin(Mathf.Sqrt(u) * 3.14f));
    }
    static IEnumerator Spew(Vector3 p, Vector3 d, float len) {
        Fx.Light(p + d * 2, "#c8d84a", 20, 14); float t = 0; while (t < .9f) { t += Time.deltaTime; float reach = Mathf.Min(1, t / .35f) * len; for (int i = 0; i < 6; i++) { float r = reach * Random.value; var q = p + d * r + Random.insideUnitSphere * (.3f + r * .05f); Fx.Burst(q, G.Hex(Random.value < .5f ? "#a59b45" : "#c49a5a"), 4, 3, .16f); Fx.Puff(q, G.Hex("#8f8a48"), 1, 1.1f, .8f, .8f); } yield return null; }
    }
    static void Forest(Ent e) {
        var t = e.transform; var R = new System.Random(4); float Rn(float a, float b) => a + (float)R.NextDouble() * (b - a); Vector3 Ring(float deg, float r, float y = 0) => Quaternion.Euler(0, deg, 0) * Vector3.forward * r + Vector3.up * y;
        H.Floor(t, default, 96, 96, "forest_ground_04@3", .5f, 6); var v = e.gameObject.AddComponent<ForestView>();
        void Tree(Vector3 p, float d, bool solid) { var o = G.Cyl(t, p + Vector3.up * 21, d, 43, "bark_brown_02@2", solid, new Vector3(Rn(-4, 4), Rn(0, 360), Rn(-4, 4))); v.trees.Add((o.transform, o.transform.localRotation)); for (int q = 0; q < 9; q++) { float yy = 5 + q * 2.1f, len = 5.5f - q * .3f; var br = Quaternion.Euler(0, Rn(0, 360), 0); G.Cyl(t, p + Vector3.up * yy + br * new Vector3(0, -.35f, len * .48f), .09f, len, "bark_brown_02@2", false, (br * Quaternion.Euler(Rn(94, 112), 0, 0)).eulerAngles); } var m = G.Ball(t, p, 1, "leaves_forest_ground@2", false); m.transform.localScale = new Vector3(d * 3.4f, .55f, d * 3.4f); for (int i = 0; i < 2; i++) G.Cyl(t, p + new Vector3(Rn(-.7f, .7f), Rn(5, 9), Rn(-.7f, .7f)), .13f, 2.6f, "bark_brown_02", false, new Vector3(Rn(45, 80), Rn(0, 360), 0)); }
        for (int i = 0; i < 40; i++) Tree(Ring(i * 9 + Rn(-2, 2), Rn(28.5f, 31)), Rn(.7f, 1.5f), true); for (int i = 0; i < 34; i++) Tree(Ring(i * 10.6f + Rn(-3, 3), Rn(33, 41)), Rn(.8f, 1.7f), false);
        foreach (var p in new[] { new Vector3(-19, 0, -4), new Vector3(20, 0, 3), new Vector3(-14, 0, 17), new Vector3(15, 0, 19), new Vector3(14, 0, -18), new Vector3(-15, 0, -17), new Vector3(-24, 0, 7), new Vector3(23, 0, -10) }) Tree(p, Rn(.8f, 1.2f), true);
        for (int i = 0; i < 26; i++) { var m = G.Ball(t, Ring(i * 47, Rn(5, 26), -.02f), 1, "leaves_forest_ground@3", false); m.transform.localEulerAngles = new Vector3(0, Rn(0, 360), 0); m.transform.localScale = new Vector3(Rn(3, 7), Rn(.1f, .24f), Rn(2, 5)); }
        for (int i = 0; i < 12; i++) Art.Model(t, i % 3 == 0 ? "rock_moss_set_01" : "boulder_01", Ring(i * 30 + 12, Rn(26.5f, 29), -.3f), Rn(2.6f, 4.6f), new Vector3(0, Rn(0, 360), 0), true, true);
        for (int i = 0; i < 7; i++) Art.Model(t, i % 2 == 0 ? "dead_tree_trunk" : "dead_tree_trunk_02", Ring(i * 51 + 20, 24.5f, -.1f), Rn(4.5f, 7), new Vector3(0, i * 51 + 100, 0), true, true);
        foreach (var p in new[] { new Vector3(-9, 0, 2), new Vector3(11, 0, 10), new Vector3(-8, 0, 14), new Vector3(12, 0, -7) }) Art.Model(t, "tree_stump_01", p, 1.3f, new Vector3(0, p.x * 40, 0), true, true);
        for (int i = 0; i < 12; i++) Art.Model(t, "fern_02", Ring(i * 31 + 5, Rn(19, 26)), Rn(.8f, 1.3f), new Vector3(0, i * 70, 0), false, true);
        for (int i = 0; i < 20; i++) { var w = new GameObject("edge").AddComponent<BoxCollider>(); w.transform.SetParent(t, false); w.transform.localPosition = Ring(i * 18, 28.8f, 8); w.transform.localEulerAngles = new Vector3(0, i * 18, 0); w.size = new Vector3(10, 18, 1); }
        Art.Model(t, "stone_fire_pit", new Vector3(6, 0, -5), 1.7f, default, true, true); var f = new GameObject("fire").AddComponent<PitView>(); f.transform.SetParent(t, false); f.transform.localPosition = new Vector3(6, .35f, -5); H.Lamp(t, new Vector3(6, 1.3f, -5), "#ff8a3a", 9, 15, true);
        foreach (var p in new[] { new Vector3(-9, .75f, 2), new Vector3(11, .75f, 10) }) { Art.Model(t, "wooden_lantern_01", p, .45f, default, false, true); H.Lamp(t, p + Vector3.up * .5f, "#ffab5c", 4.5f, 9); }
    }
    static void Cabin(Ent e) {
        var t = e.transform; const string w = "wood_plank_wall@2.5", b = "weathered_planks@2"; const float X = 4.8f, Z = 3.6f; H.Floor(t, new Vector3(0, .1f, 0), X * 2, Z * 2, "dark_wooden_planks@2", .2f, 3); H.Floor(t, new Vector3(0, .1f, 5), X * 2, 2.8f, b, .2f, 3);
        H.Wall(t, new Vector3(-X, 0, Z), new Vector3(X, 0, Z), 3.6f, w, 3.1f, (X, 3.6f)); H.Wall(t, new Vector3(-X, 0, -Z), new Vector3(X, 0, -Z), 3.6f, w); foreach (int s in new[] { -1, 1 }) { H.Wall(t, new Vector3(s * X, 0, -Z), new Vector3(s * X, 0, Z), 3.6f, w, 2.8f, (Z, 2.4f)); Level1.Window(t, new Vector3(s * X, 0, 0), 90);
            G.Box(t, new Vector3(s * 2.7f, 4.5f, .9f), new Vector3(6.1f, .16f, 10.8f), "grey_roof_tiles@3", true, new Vector3(0, 0, -s * 21)); foreach (float x in new[] { 4.5f, 2.1f }) G.Cyl(t, new Vector3(s * x, 1.75f, 6.2f), .2f, 3.5f, "bark_brown_02"); foreach (float y in new[] { .55f, 1 }) G.Box(t, new Vector3(s * 3.3f, y, 6.2f), new Vector3(2.4f, .1f, .08f), b); }
        G.Box(t, new Vector3(0, 3.55f, 6.2f), new Vector3(9.6f, .2f, .2f), b, false); foreach (float z in new[] { Z, -Z }) for (int i = 0; i < 5; i++) G.Box(t, new Vector3(0, 3.75f + i * .34f, z), new Vector3(8.6f - i * 1.75f, .35f, .18f), w, false);
        void M(string m, float x, float y, float z, float s, float yaw, bool solid = true) => Art.Model(t, m, new Vector3(x, y, z), s, new Vector3(0, yaw, 0), solid, true);
        M("old_bed_frame", -3.5f, .1f, -2.1f, 2.1f, 90); M("WoodenTable_01", 2.9f, .1f, -2.5f, 1.8f, 0); M("WoodenChair_01", 1.3f, .1f, -2.4f, 1, 70); M("wooden_bucket_01", 4.2f, .1f, 4.2f, .5f, 0); M("Rockingchair_01", -3.5f, .1f, 4.9f, 1.2f, 20); M("wooden_crate_02", 4, .1f, 2.6f, .8f, 15);
        Level1.Practical(t, new Vector3(3.4f, .95f, -2.6f), 6, 10, true); Art.Model(t, "vintage_oil_lamp", new Vector3(2.1f, 2.5f, 6), .5f, default, false); H.Lamp(t, new Vector3(2.1f, 2.6f, 6.5f), "#ffab5c", 7, 13, true);
    }
    public override void Build() {
        meals = 3; botRange = 11; Kit.Env("moonlit_golf", .9f, "#a9c0ff", 24, 205, "#18212d", 5, 42, .3f); Kit.spawn = new Vector3(0, 1.3f, -19.5f); Kit.Spawn("l4forest", default, null, 0); Kit.Spawn("l4cabin", new Vector3(0, 0, -20), null, 0); BB.SpawnBaby(new Vector3(0, 0, -7), 3);
        void Fd(string m, float x, float z, float y = .6f) => BB.Food(m, new Vector3(x, y, z)); const string cake = "strawberry_chocolate_cake";
        Fd("lemon", 2.4f, -22.3f, 1.4f); Fd("lemon", -11, 6); Fd("lemon", 9, 5); Fd("lemon", -3, 12); Fd("lemon", 4, -10); Fd(cake, -9, 2, 1.5f); Fd(cake, 12, -7, 1.5f); Fd(cake, 1, 15); Fd("bananas", -6, -9); Fd("bananas", 11, 10, 1.5f); Fd("bananas", -8, 14, 1.5f); Fd("rubber_duck_toy", -3.4f, -14.6f);
        BB.Torch(new Vector3(-1.5f, .5f, -18.5f), 0); BB.Torch(new Vector3(1.5f, .5f, -18.5f), 20); BB.Torch(new Vector3(.8f, .5f, -15), 340); BB.Torch(new Vector3(-1, .5f, -11), 60); BB.Prop("wooden_crate_02", new Vector3(8, .6f, -9), .9f, 6, 20); BB.Prop("wooden_bucket_01", new Vector3(3.6f, .5f, -4), .5f, 2); BB.Prop("WoodenChair_01", new Vector3(7.8f, .7f, -3), 1, 5, 200);
        boss = Kit.Spawn("l4sitter", new Vector3(3, 0, 23), Quaternion.Euler(0, 180, 0), -1); boss.grab = false;
        foreach (var (x, z) in new[] { (0f, -21f), (0, -18), (0, -14.8f), (0, -11.5f), (-7, -11), (7.5f, -11), (0, -4), (-10, -3), (10, 0), (0, 5), (-12, 9), (6, 12), (-3, 18), (17, 9), (7, 21), (-20, 1), (18, -5) }) nodes.Add(new Vector3(x, 1, z));
    }
    void St(int s, float time) { st = s; tm = time; boss.Set("st", s); if (s != 0) Debug.Log("sitter state " + s + " at " + BB.Since.ToString("0")); }
    public override void StartBoss() { St(0, 2); Kit.Fx("l4shake", boss.pos, .4f); Kit.Sound("l4cry", Mouth); Debug.Log("sitter phase 1"); }
    public override string BotPower => BB.learned == "scream" ? "vomit" : BB.learned == "vomit" ? "scream" : p2 ? "vomit" : "scream";
    public override float heal => 15;
    public override Rect room => new Rect(-25, -25, 50, 50);
    public override void Recover() { hits = Mathf.Max(0, hits - 1); boss.Set("slime", (p2 ? 1 : .5f) * hits / (p2 ? Need2 : Need1)); Kit.Sound("l4sigh", boss.pos + Vector3.up * 3); }
    public override IEnumerable<(Vector3 pos, float r)> Danger() { if (!boss || boss.gone) yield break; if (st == 1 && tm < 1 || st == 2) for (int i = 0; i < 9; i++) yield return (boss.pos + BB.Flat(Mouth - boss.pos) + F * i * 2.4f, 3); if (st == 5 || st == 6 || st == 7 && !pounded) yield return (boss.pos, 9.2f); }
    public override IEnumerable<(Vector3 pos, float radius)> Targets() { if (!boss || boss.gone || st == 8) yield break; if (p2) yield return (boss.pos + Vector3.up * 2.2f, 1.3f); else { yield return (Mouth, 1.6f); yield return (boss.pos + Vector3.up * 2.4f, 1); } }
    public override void Hit(string w, Vector3 at, float k, Player by) {
        if (st == 8) return; if (!p2) { if ((w == "scream" || w == "vomit") && st == 1) { if (Early()) return; BB.Learn(w, () => Mouth); Backfire(); } else Kit.Sound("blab", at, .5f); return; }
        if (w != "vomit" && w != "scream" || st == 4) return; if (st < 5) { Kit.Sound("blab", at); return; } hits++; // her grip only slips while she swings BB.Learn(w, () => boss.pos + Vector3.up * 2.5f); boss.Set("slime", (float)hits / Need2); Kit.Sound("splat", at); Kit.Burst(at, "#a59b45", 40); Debug.Log($"sitter slimed {hits}/{Need2}"); if (hits >= Need2) Lose(); else if (st == 0) tm = 0; // she swings straight back
    }
    /// after the first time he keeps his mouth shut until the last moment (it lights up): too early only sets him off
    bool Early() { if (hits == 0 || tm < Open + .1f) return false; if (tm > .6f) { tm = .55f; Kit.Sound("burp", Mouth); Kit.Sound("l4rise", Mouth); Debug.Log("too early"); } return true; } const float Open = 1.25f;
    void Backfire() {
        hits++; Kit.Fx("boom", Mouth, 3); Kit.Burst(Mouth, "#a59b45", 70); Kit.Puff(boss.pos + Vector3.up * 2, "#8f8a48", 2, 18); Kit.Sound("burp", Mouth); Kit.Sound("ow", boss.pos + Vector3.up * 3); Kit.Fx("l4shake", boss.pos, .6f); boss.Set("slime", .5f * hits / Need1); Debug.Log($"sitter backfire {hits}/{Need1}"); St(3, 2.6f);
        if (hits >= Need1) { p2 = true; hits = 0; Debug.Log("sitter phase 2 at " + BB.Since); }
    }
    void Lose() { St(8, 0); over = 0; Kit.Sound("l4fall", boss.pos + Vector3.up * 5); Kit.Sound("whoosh", boss.pos); Kit.Fx("l4shake", boss.pos, .7f); Debug.Log("sitter lost her grip"); BB.Win(11); }
    void Turn(Vector3 to, float s) { to = BB.Flat(to); if (to.sqrMagnitude > .01f) Kit.MoveTo(boss, boss.pos, Quaternion.RotateTowards(boss.rb.rotation, Quaternion.LookRotation(to), s)); }
    void Walk(Vector3 dir, float sp, float dt, bool free = false) {
        dir = BB.Flat(dir).normalized; var p = boss.pos + dir * sp * dt; if (!free) { p = Vector3.ClampMagnitude(p, 23); p.z = Mathf.Max(p.z, -8); } p.y = 0; Kit.MoveTo(boss, p, Quaternion.RotateTowards(boss.rb.rotation, Quaternion.LookRotation(dir), 90 * dt)); if ((foot -= dt * sp) < 0) { foot = 1.7f; Kit.Sound("thud", boss.pos); if (!free) Kit.Fx("quake", default, .08f); }
    }
    public override void Tick(float dt) {
        if (!boss || boss.gone) return; if ((amb -= dt) < 0) { amb = 4.5f; Kit.Sound("drone", BB.baby.pos + Vector3.forward * 10, .5f); if (BB.phase == 0 && Random.value < .35f) Kit.Sound(Random.value < .5f ? "l4sigh" : "l4cry", Mouth, .6f); }
        var to = BB.Flat(BB.baby.pos - boss.pos); if (BB.phase == 0) { Turn(to, 30 * dt); return; }
        if (st == 8) { float was = over; over += dt; if (was < 3 && over >= 3) Kit.Sound("l4sigh", boss.pos + Vector3.up * 3.3f); if (over > 4.6f) Walk(boss.pos.sqrMagnitude > 4 ? boss.pos : Vector3.forward, 1.6f, dt, true); return; }
        if (BB.phase != 1) return; tm -= dt; babyHit -= dt; float dist = to.magnitude;
        switch (st) {
            case 0: float want = p2 ? 6.5f : 11; if (dist > want) Walk(to, p2 ? 4.4f : 3f, dt); else Turn(to, 80 * dt); if (tm < 0 && (dist < want + 1 || tm < -6)) { if (p2) { turns = hits * 2 < Need2 ? 1 : 2; dirn = Random.value < .5f ? 1 : -1; St(5, 1.2f); Kit.Sound("creak", boss.pos); Kit.Sound("l4cry", boss.pos); } else { again = hits > 0; St(1, 2.4f); Kit.Sound("l4rise", Mouth); } } break;
            case 1: if (tm <= Open && tm + dt > Open) { Kit.Fx("flash", Mouth, 20, "#ffb040"); Kit.Sound("ding", Mouth); } if (tm > .5f) Turn(BB.baby.pos - boss.pos - boss.rb.rotation * Vector3.right * mouthAt.x, 55 * dt);
                foreach (var f in BB.FoodNow.ToList()) if ((f.pos - Mouth).magnitude < 1.7f) { foreach (var h in f.holders.ToList()) Kit.Release(h); Debug.Log("fed the big baby " + f.Str("m")); Kit.Sound("gulp", Mouth); f.Remove(); if (BB.learned == "food") { Kit.Sound("burp", Mouth); Debug.Log("he spits it out"); return; } if (Early()) return; BB.Learn("food", () => Mouth); Backfire(); return; }
                if (tm < 0) { St(2, .9f); spew = 0; var d = Line; Kit.Sound("l4spew", Mouth); Kit.Fx("l4spew", Mouth, 22, Kit.S(d.x) + "|" + Kit.S(d.y) + "|" + Kit.S(d.z)); Kit.Fx("quake", default, .4f); } break;
            case 2: if ((spew -= dt) < 0) { spew = .12f; SpewHit(Mathf.Min(1, (1 - tm) / .4f) * 22); } if (tm < 0) { if (again) { again = false; St(1, 1.5f); Kit.Sound("l4rise", Mouth); } else St(0, 1.8f); } break;
            case 3: if (tm > 1.9f) Kit.MoveTo(boss, Vector3.ClampMagnitude(boss.pos - F * 3 * dt, 24)); if (tm < 0) { if (p2) { St(4, 3.8f); foot = 0; } else St(0, 2); } break;
            case 4: if ((foot -= dt) < 0) { foot = 1.7f; Kit.Sound("l4cry", Mouth); Kit.Fx("l4shake", boss.pos, .3f); } if (tm < 0) { boss.Set("p2", 1); St(0, 1); } break;
            case 5: Turn(boss.rb.rotation * Vector3.left * dirn, 25 * dt); if (tm < 0) { St(6, 9); swung = 0; Kit.Sound("whoosh", boss.pos); Kit.Fx("l4shake", boss.pos, .4f); } break;
            case 6: float a = Mathf.Min(190, 80 + swung) * dt; swung += a; if (dist <= 7) Kit.MoveTo(boss, boss.pos, boss.rb.rotation * Quaternion.Euler(0, a * dirn, 0)); if (dist > 7) Kit.MoveTo(boss, Yard(boss.pos + to.normalized * (hits * 2 < Need2 ? 1.2f : 2) * dt), boss.rb.rotation * Quaternion.Euler(0, a * dirn, 0)); SweepHit(); if ((trail -= dt) < 0) { trail = .22f; Kit.Puff(boss.pos + F * 7 + Vector3.up * .3f, "#4a4036", .9f, 3); Kit.Sound("whoosh", boss.pos + F * 5, .5f); } if (swung > 400) { if (--turns > 0) { dirn = -dirn; St(5, .8f); Kit.Sound("creak", boss.pos); } else { pounded = false; St(7, 4.4f); Kit.Sound("l4rise", boss.pos); } } break;
            case 7: if (!pounded && tm < 3.5f) { pounded = true; Kit.Sound("boom", boss.pos); Kit.Fx("l4shake", boss.pos, .8f); for (int i = 0; i < 12; i++) Kit.Puff(boss.pos + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 5, "#4a4036", 1.6f, 4); foreach (var p in Kit.Up.ToList()) if (p.grounded && BB.Flat(p.pos - boss.pos).magnitude < 8.5f) BB.Hurt(p, BB.Flat(p.pos - boss.pos).normalized * 10 + Vector3.up * 8, 1.7f); } if (tm < 0) St(0, .3f); break; // she brings him down flat: be in the air. Then she is winded: the best moment to hit her
        }
    }
    static Vector3 Yard(Vector3 p) { p = Vector3.ClampMagnitude(p, 23); p.z = Mathf.Max(p.z, -8); p.y = 0; return p; } // never into the cabin
    Vector3 Line => (F + Vector3.down * .09f).normalized;
    void SpewHit(float len) {
        var o = Mouth; var d = Line; bool In(Vector3 q) { var v = q - o; float a = Vector3.Dot(v, d); return a > -.5f && a < len && (v - d * a).magnitude < 1.9f + a * .03f && BB.Clear(o, q + Vector3.up * .5f); }
        foreach (var p in Kit.Up.ToList()) if (In(p.pos)) { BB.Hurt(p, d * 15 + Vector3.up * 6, 1.9f); Kit.Sound("splat", p.pos); }
        foreach (var x in Kit.Near(o, len + 2)) { if (x.player != null || !x.rb || x.rb.isKinematic || !In(x.pos)) continue; if (x == BB.baby) { if (babyHit > 0) continue; babyHit = 1.5f; foreach (var h in x.holders.ToList()) Kit.Release(h); BB.brain.Upset(.15f); } x.rb.AddForce(d * 9 + Vector3.up * 4, ForceMode.VelocityChange); }
    }
    void SweepHit() {
        var side = Vector3.Cross(Vector3.up, F); bool In(Vector3 q, float high) { var v = BB.Flat(q - boss.pos); return v.magnitude < 8.3f && v.magnitude > .8f && Vector3.Angle(v, F) < 13 && q.y < high; }
        foreach (var p in Kit.Up.ToList()) if (In(p.pos, 1.75f)) { BB.Hurt(p, side * 14 + F * 5 + Vector3.up * 8, 2); Kit.Sound("splat", p.pos); }
        if (babyHit <= 0 && In(BB.baby.pos, 2.4f)) { babyHit = 1.5f; foreach (var h in BB.baby.holders.ToList()) Kit.Release(h); BB.baby.rb.AddForce(side * 10 + F * 4 + Vector3.up * 5, ForceMode.VelocityChange); BB.brain.Upset(.15f); Kit.Sound("boing", BB.baby.pos); }
        foreach (var x in Kit.Near(boss.pos, 9)) if (x.player == null && x != BB.baby && x.rb && !x.rb.isKinematic && x.rb.linearVelocity.magnitude < 6 && In(x.pos, 1.8f)) x.rb.AddForce(side * 9 + Vector3.up * 5, ForceMode.VelocityChange);
    }
    public override Inp? BotOverride(Player p, float dt) {
        if (BB.phase != 1 || !boss || boss.gone) return null; if (p2) { if (p.hold == BB.baby && st < 5 && BB.brain.ammo > 0) { var w = BB.I.Go(p, boss.pos, 10, boss.pos + Vector3.up * 2.2f, dt); w.grab = true; return w; } return null; } bool ripe = st == 1 && (hits == 0 || tm < Open); int k = Kit.players.IndexOf(p);
        if (k % 4 == 3) { // lemon thrower: waits beside the line of fire
            var spot = boss.pos + boss.rb.rotation * new Vector3(6.5f, 1, 10.5f); if (!p.hold || p.hold == BB.baby) { if (p.hold) { Kit.Release(p); return default(Inp); } var l = BB.FoodNow.Where(f => f.Str("m") == "lemon" && f.holders.Count == 0).OrderBy(f => (f.pos - p.pos).sqrMagnitude).FirstOrDefault(); return l ? BB.I.Fetch(p, l, spot, dt, out _) : BB.I.Go(p, spot, 2, Mouth, dt); }
            float far = (Mouth - p.eye).magnitude, fly = far / 17; var aim = Mouth + Vector3.up * (10 * fly * fly); var i = BB.I.Go(p, spot, 1.5f, aim, dt); i.grab = true; if (ripe && tm < 2.1f && far < 13 && Vector3.Angle(p.aim, aim - p.eye) < 5) { Kit.Release(p, 17); i.grab = false; } return i; }
        if (p.hold == BB.baby && !ripe && BB.brain.ammo > 0 && BB.brain.power != "") { var i = BB.I.Go(p, Mouth, 9, Mouth, dt); i.grab = true; return i; } // save the scream for the charge
        return null;
    }
    class PitView : View { float n; public override void Tick(float dt) { if ((n -= dt) > 0) return; n = .07f; Fx.Fire(transform.position + Random.insideUnitSphere * .2f, 1, .38f, 1.1f); if (Random.value < .12f) Fx.Puff(transform.position + Vector3.up, G.Hex("#2a2c30"), 1, .6f, .8f, 2.5f); } }
    class ForestView : View { public readonly List<(Transform t, Quaternion q)> trees = new List<(Transform, Quaternion)>(); bool on;
        public override void Tick(float dt) { float a = Time.time - shook; if (a > 1.6f) { if (on) foreach (var x in trees) x.t.localRotation = x.q; on = false; return; } on = true; float s = (1.6f - a) * 1.1f; for (int i = 0; i < trees.Count; i++) trees[i].t.localRotation = Quaternion.Euler(Mathf.Sin(a * 19 + i) * s, 0, Mathf.Cos(a * 16 + i * 2) * s) * trees[i].q; } }
    class SitterView : View {
        public Rig her, him; public Transform pivot; public Light glow, face; public Collider body; int st = -1; float at, speed; Vector3 last, fly; bool init; readonly List<GameObject> slime = new List<GameObject>();
        public override void Tick(float dt) {
            int s = (int)e.Num("st"); if (s != st) { st = s; at = t; if (s == 8) fly = transform.right * 13 + transform.forward * 9 + Vector3.up * 15; } float k = t - at; bool swing = e.Num("p2") > 0; var T = transform; Vector3 f = T.forward, r = T.right, up = Vector3.up, dn = Vector3.down;
            if (!init) { init = true; last = T.position; } speed = Mathf.Lerp(speed, (T.position - last).magnitude / Mathf.Max(dt, .001f), dt * 6); last = T.position; bool walk = speed > .5f && st != 3 && st != 6; her.Play(walk ? "m_walk_slow_01" : "m_idle_breathe_01", .3f, walk ? Mathf.Clamp(speed * .55f, .6f, 1.6f) : 1); if (body) body.enabled = !swing && st != 8;
            // where he is
            if (st == 8) { if (pivot.gameObject.activeSelf) { fly += dn * 6 * dt; pivot.position += fly * dt; pivot.Rotate(new Vector3(150, 40, 210) * dt, Space.World); if (k > 4.5f) pivot.gameObject.SetActive(false); } }
            else { Vector3 p, d; if (swing) { float y = st == 5 ? Mathf.Min(1, k) * .45f : st == 6 ? 0 : -.09f; d = new Vector3(0, y, 1).normalized; p = new Vector3(0, st == 6 ? 1.15f : 1.35f, .9f) + d * 3.7f; } else if (st == 3) { d = new Vector3(.35f, .5f * Mathf.Max(0, 1 - k), 1).normalized; p = new Vector3(1.25f, 2 + .3f * Mathf.Sin(k * 20) * Mathf.Max(0, 1 - k), 0); } else { d = new Vector3(0, st == 1 ? .06f * Mathf.Sin(t * 24) * Mathf.Min(1, k / 2) : -.02f, 1).normalized; p = new Vector3(1.25f, 2.25f + .06f * Mathf.Sin(t * 2.4f), .3f - (st == 2 ? .5f : 0)); }
                var q = Quaternion.LookRotation(Vector3.Cross(Vector3.right, d) * -1 * Mathf.Sign(Vector3.Dot(Vector3.Cross(Vector3.right, d) * -1, Vector3.down)), d); float g = t < .2f ? 1 : Mathf.Min(1, dt * 7); pivot.localPosition = Vector3.Lerp(pivot.localPosition, p, g); pivot.localRotation = Quaternion.Slerp(pivot.localRotation, q, g); }
            // his limbs
            Vector3 u = pivot.up, br = pivot.right; float a1 = Mathf.Sin(t * 2.6f), a2 = Mathf.Sin(t * 2.1f + 1), cry = st == 4 || swing || st == 8 ? 1 : 0, w = Mathf.Sin(t * 11) * cry;
            if (swing && st != 8) { him.Aim("L Thigh", -u - br * .06f); him.Aim("R Thigh", -u + br * .06f); him.Aim("L Calf", -u); him.Aim("R Calf", -u); him.Aim("L UpperArm", u * .8f - br * (.7f + .3f * w)); him.Aim("R UpperArm", u * .8f + br * (.7f - .3f * w)); him.Aim("L Forearm", u - br * .3f * w); him.Aim("R Forearm", u - br * .3f * w); }
            else { him.Aim("L Thigh", -u + dn * (.22f + .06f * a1 + .3f * w) - br * .12f); him.Aim("R Thigh", -u + dn * (.22f - .06f * a1 - .3f * w) + br * .12f); him.Aim("L Calf", -u + dn * (.45f + .1f * a2)); him.Aim("R Calf", -u + dn * (.45f - .1f * a2)); him.Aim("L UpperArm", dn + u * (.35f + .5f * w) - br * .25f); him.Aim("R UpperArm", dn + u * (.35f - .5f * w) + br * .25f); him.Aim("L Forearm", dn * .5f - u * (.6f + .15f * a2)); him.Aim("R Forearm", dn * .5f - u * (.6f - .15f * a2)); }
            float ch = st == 1 ? Mathf.Clamp01(k / 2.3f) : 0; him.Bend("Head", new Vector3(st == 1 ? Mathf.Lerp(-58, -76, ch) : st == 2 ? -80 : -56 + 4 * a1, 0, 5 * a2 + ch * 5 * Mathf.Sin(t * 30))); him.Jaw(st == 1 ? .1f + ch * .9f : st == 2 ? 1 : cry > 0 ? .75f + .25f * Mathf.Sin(t * 8) : st == 3 ? .6f : .2f + .1f * a1);
            glow.intensity = Mathf.MoveTowards(glow.intensity, st == 1 ? 1 + ch * 13 * (.8f + .2f * Mathf.Sin(t * 34)) : st == 2 ? 14 : 0, dt * 40); if (st == 1 && Random.value < dt * 14 * ch) Fx.Burst(glow.transform.position, G.Hex("#a59b45"), 2, 1.2f, .07f);
            // her: mostly disappointed
            if (st == 8) { if (k < 4.6f) { foreach (var x in new[] { ("L ", -1f), ("R ", 1f) }) { her.Aim(x.Item1 + "UpperArm", dn + f * .5f + r * x.Item2 * .15f); her.Aim(x.Item1 + "Forearm", f + up * .35f - r * x.Item2 * .1f); } her.Bend("Head", new Vector3(k < .8f ? -10 : 32, k > .8f && k < 3 ? 12 * Mathf.Sin(k * 2.6f) : 0, k > 3 ? 8 : 0)); her.Bend("Spine", new Vector3(k > 3 ? 8 : 0, 0, 0)); } else { foreach (var b in new[] { "L UpperArm", "R UpperArm", "L Forearm", "R Forearm" }) her.Free(b); her.Bend("Head", new Vector3(24, 0, 0)); } }
            else if (swing) { float h = st == 5 ? .5f * Mathf.Min(1, k) : -.25f; her.Aim("L UpperArm", f + up * (h - .15f) + r * .25f); her.Aim("R UpperArm", f + up * (h - .15f) - r * .25f); her.Aim("L Forearm", f + up * h + r * .15f); her.Aim("R Forearm", f + up * h - r * .15f); her.Bend("Spine", new Vector3(st == 6 ? -16 : st == 7 ? 16 : -4, 0, 0)); her.Bend("Head", new Vector3(st == 7 ? 20 : 4, 0, 0)); }
            else { her.Aim("R UpperArm", dn * .7f + r * .8f - f * .1f); her.Aim("R Forearm", f * .7f + r * .5f + dn * .35f); if (st == 3) { her.Aim("L UpperArm", up * .5f - r); her.Aim("L Forearm", up - r * .3f); } else { her.Aim("L UpperArm", dn - r * .45f); her.Aim("L Forearm", dn * .35f + r * .8f + f * .45f); } her.Bend("Spine", new Vector3(st == 3 ? -18 * Mathf.Max(0, 1.6f - k) : 0, 0, -7)); her.Bend("Head", new Vector3(st == 4 ? 14 : 6, st == 4 ? 35 : 0, st == 3 ? 20 : 9 + 2 * Mathf.Sin(t * .7f))); }
            int want = Mathf.RoundToInt(e.Num("slime") * 12); while (slime.Count < want) { int i = slime.Count; var hand = her.Bone(i % 3 == 0 ? "Spine2" : i % 2 == 0 ? "L Forearm" : "R Forearm") ?? her.Bone("Head"); var o = G.Ball(T, default, .15f + i % 3 * .05f, "leaves_forest_ground*#c8b95a", false); o.transform.position = hand.position + f * .1f + Random.insideUnitSphere * .12f; o.transform.SetParent(hand, true); slime.Add(o); }
        }
    }
}
