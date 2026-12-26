// 2: the abandoned ward. Boss: the Night Nurse, folded into the corridor on hands and knees. She only hunts what she hears.
using System.Collections.Generic; using System.Linq; using UnityEngine; using Random = UnityEngine.Random;
public class Level2 : Stage {
    enum S { Idle, Go, Listen, Recoil, Open, Hush } S state = S.Idle; Ent nurse; NurseView view; int hurt, sick; float z = 13, x, yaw = 180, until, sweepAt, snoreAt, patrolAt, feelAt, heardAt, droneAt; int side = -1; bool bait; Vector3 lure; bool Two => hurt >= Need; float hushAt, pend; string lastBait = ""; bool twice;
    class Loud { public Ent e; public string m; public Vector3 home; public float size, mass, held = -99; } readonly List<Loud> louds = new List<Loud>();
    static int Need => Mathf.Clamp(2 + BB.N / 2, 2, 5); static float Now => Time.time;
    public static float Fail; // 0 lights work .. 1 they are gone. Set on every machine by the nurse's synced view.
    const float Hgt = 4.5f, Half = 18, Cx = 3.5f, Ox = 11;
    public override void Kinds() {
        
        Kit.Kind("l2ward", e => { Gfx.Dist = 26; BB.Warm(); var t = e.transform; const string wall = "worn_plaster_wall@3*#a9b3a2", low = "long_white_tiles@2*#6f8a7c";
            void M(string m, float px, float y, float pz, float s, float ry = 0, bool solid = true, float rx = 0) => Art.Model(t, m, new Vector3(px, y, pz), s, new Vector3(rx, ry, 0), solid, true);
            H.Floor(t, new Vector3(0, -.12f, 0), 100, 100, "leaves_forest_ground@3", .3f, 20); H.Floor(t, default, Cx * 2, Half * 2, "dirty_tiles@2.5"); H.Floor(t, new Vector3(0, Hgt + .3f, 0), Ox * 2 + .4f, Half * 2 + .4f, "white_plaster_rough_01@3*#7d8078");
            foreach (int s in new[] { -1, 1 }) {
                H.Floor(t, new Vector3(s * (Cx + Ox) / 2, 0, 0), Ox - Cx, Half * 2, "old_linoleum_flooring_01@3*#6f6b60"); H.Wall(t, new Vector3(s * Cx, 0, -Half), new Vector3(s * Cx, 0, Half), Hgt, wall, 3.3f, (6, 2.4f), (18, 2.4f), (30, 2.4f)); H.Wall(t, new Vector3(s * Ox, 0, -Half), new Vector3(s * Ox, 0, Half), Hgt, wall, 2.8f, (6, 2.4f), (18, 2.4f), (30, 2.4f));
                H.Wall(t, new Vector3(-Ox, 0, s * Half), new Vector3(Ox, 0, s * Half), Hgt, wall); foreach (int w in new[] { -1, 1 }) H.Wall(t, new Vector3(w * Cx, 0, s * 6), new Vector3(w * Ox, 0, s * 6), Hgt, wall, 2.8f, (3.7f, 2.2f));
                foreach (var g in new[] { (-18f, -13.3f), (-10.7f, -6f), (-6f, -1.3f), (1.3f, 6f), (6f, 10.7f), (13.3f, 18f) }) { float m = (g.Item1 + g.Item2) / 2, l = g.Item2 - g.Item1; G.Box(t, new Vector3(s * Cx, .8f, m), new Vector3(.24f, 1.5f, l), low, false); G.Box(t, new Vector3(s * Cx, 1.58f, m), new Vector3(.3f, .08f, l), "rusty_metal_05*#8a8578", false); }
                G.Box(t, new Vector3(0, .8f, s * Half), new Vector3(Cx * 2, 1.5f, .24f), low, false);
                foreach (float rz in new[] { -12f, 0, 12 }) {
                    Level1.Window(t, new Vector3(s * Ox, 0, rz), -s * 90); G.Box(t, new Vector3(s * (Ox + .15f), 1.9f, rz), new Vector3(.1f, 2, 2.4f), wall).GetComponent<Renderer>().enabled = false;
                    foreach (int b in new[] { -1, 1 }) { float bz = rz + b * 3.6f; M("old_bed_frame", s * 9.5f, 0, bz, 2.2f, s * 90); G.Box(t, new Vector3(s * 9.5f, .62f, bz), new Vector3(1.9f, .16f, .85f), "quatrefoil_jacquard_fabric@1*#a8a290", true, new Vector3(0, b * 4, 0)); G.Box(t, new Vector3(s * 9.3f, 1.75f, bz - b * 1.25f), new Vector3(2.1f, 2.1f, .05f), "quatrefoil_jacquard_fabric@1.5*#5f776c", false, new Vector3(0, b * 5, 0)); G.Cyl(t, new Vector3(s * 9.3f, 2.85f, bz - b * 1.25f), .05f, 2.8f, "rusty_metal_05", false, new Vector3(0, 0, 90)); }
                    M("medical_box", s * 10.5f, 0, rz + 1.9f, .5f, 30 * s); M("vintage_crutches_01", s * 4.1f, 0, rz + 4.6f, 1.4f, s * 90, false); if (rz * s <= 0) M("metal_office_desk", s * 4.6f, 0, rz - 4.3f, 1.7f, s * 90); else M("wooden_bookshelf_worn", s * 4.2f, 0, rz - 4, 2, s * 90);
                    for (int i = 0; i < 6; i++) { float a = i * 2.4f + rz + s, d = .16f + i % 3 * .1f; G.Box(t, new Vector3(s * (4.4f + i % 2 * .5f), d * .3f, rz + 2.2f + Mathf.Sin(a) * .7f), new Vector3(d, d * .6f, d * 1.3f), i % 2 == 0 ? "white_plaster_rough_01*#8d8b80" : "brick_wall_001*#8a7468", false, new Vector3(i * 9, i * 57, i * 13)); }
                }
            }
            for (int i = 0; i < 26; i++) { float a = i * 2.39f, d = .1f + i % 4 * .07f; G.Box(t, new Vector3((i % 2 * 2 - 1) * (2.7f + .5f * Mathf.Sin(a)), d * .25f, -16.5f + i * 1.3f), new Vector3(d * 1.4f, d * .5f, d), i % 3 == 0 ? "long_white_tiles*#8a958c" : "white_plaster_rough_01*#85837a", false, new Vector3(i * 7 % 20, i * 71, i * 11 % 25)); }
            for (int i = 0; i < 7; i++) { bool on = i % 2 == 1; var p = new Vector3(i % 3 - 1, Hgt - .12f, -15 + i * 5); Art.Model(t, "mounted_fluorescent_lights", p, 1.4f, new Vector3(0, i * 90, i == 4 ? 14 : 0), false); if (on) Tube(t, p + Vector3.down * .14f, "#b9e6c4", 8, 12, i == 3); }
            foreach (int sd in new[] { -1, 1 }) for (int q = -1; q <= 1; q++) Tube(t, new Vector3(sd * 7.2f, 4.2f, q * 12), "#b4dcc6", (sd + q & 1) == 0 ? 6 : 4.5f, 10, false); // every ward has one tube still working
            foreach (int sd in new[] { -1, 1 }) for (int q = -1; q <= 1; q++) Level1.Practical(t, new Vector3(sd * 9.9f, .02f, q * 12 + (sd + q & 1) * 3.2f - 1.6f), 4.5f, 7);
            Level1.Practical(t, new Vector3(4.6f, .85f, -16.3f), 5, 9, true); Level1.Practical(t, new Vector3(-4.6f, .85f, -4.3f), 4, 8); Art.Model(t, "fire_alarm", new Vector3(-3.36f, 2.2f, -8), .3f, new Vector3(0, 90, 0), false); Art.Model(t, "korean_fire_extinguisher_01", new Vector3(3.15f, 0, 8.6f), .7f, default, false, true); H.Merge(t, 6, t.GetComponentsInChildren<TubeView>().Select(q => q.tube).ToArray()); });
        Kit.Kind("l2nurse", e => { var v = e.gameObject.AddComponent<NurseView>(); v.rig = Art.Human(e.transform, "Medical_Female_01", new Vector3(0, -2.4f, -2.2f), 9, default, "m_idle_breathe_01"); v.rig.Hitboxes(); v.glow = Art.Lamp(e.transform, new Vector3(0, 1.1f, 4.6f), "#c8ffd8", 1.5f, 8); Fail = 0; });
    }
    static void Tube(Transform t, Vector3 p, string col, float power, float range, bool shadows) { var l = Art.Lamp(t, p + Vector3.down * .25f, col, power, range, shadows); var v = l.gameObject.AddComponent<TubeView>(); v.l = l; v.power = power; v.seed = p.x * 3.1f + p.z * 1.7f; v.tube = G.Cyl(t, p, .06f, 1.2f, col, false, new Vector3(90, 0, 0), 3).GetComponent<Renderer>(); }
    class TubeView : View { public Light l; public float power, seed; public Renderer tube; public override void Tick(float dt) { float n = Mathf.PerlinNoise(t * 11, seed), bad = Mathf.Max(BabyView.Dark, Fail); float k = Mathf.Lerp(Mathf.PerlinNoise(t * .9f, seed + 5) > .62f && n > .45f ? .2f : 1, n > .7f ? .6f : Fail > .5f ? .08f : .32f, bad); l.intensity = power * k; if (tube) tube.enabled = k > .15f; } }
    void Noisy(string m, float px, float pz, float size, float mass, float yaw = 0) { var h = new Vector3(px, size * .5f + .15f, pz); louds.Add(new Loud { m = m, home = h, size = size, mass = mass, e = BB.Prop(m, h, size, mass, yaw) }); }
    public override void Build() {
        meals = 2; botRange = 7; Kit.Env("moonlit_golf", .85f, "#9db8ff", 26, 75, "#0a1010", 9, 52, .3f); Kit.spawn = new Vector3(0, 1.2f, -15); Kit.Spawn("l2ward", default, null, 0, "amb", "hospital:.35,unsettled:.25,groanwood*40:.25,creak*30:.2", "room", "hall", "floor", "concrete"); BB.SpawnBaby(new Vector3(0, 0, -9.5f), 2.1f);
        BB.Food("strawberry_chocolate_cake", new Vector3(-7, .6f, -10.5f)); BB.Food("bananas", new Vector3(7, .6f, -10.5f)); BB.Food("strawberry_chocolate_cake", new Vector3(7, .6f, 1.5f)); BB.Food("bananas", new Vector3(-7, .6f, 1.5f)); BB.Food("strawberry_chocolate_cake", new Vector3(-5.5f, .6f, -2)); BB.Food("bananas", new Vector3(5.2f, .6f, 2.6f));
        BB.Torch(new Vector3(-1, .5f, -12.5f), 20); BB.Torch(new Vector3(1.2f, .5f, -12.2f), 340); BB.Torch(new Vector3(2.2f, .5f, -8), 200);
        Noisy("brass_pot_01", -2, -11, .5f, 2); Noisy("alarm_clock_01", 2, -10.5f, .35f, 1.5f); Noisy("metal_trash_can", 2.6f, -3, .7f, 3); Noisy("brass_pot_01", -2.4f, -2, .5f, 2); Noisy("alarm_clock_01", -2.2f, 5, .35f, 1.5f); Noisy("metal_trash_can", -2.6f, 9, .7f, 3); Noisy("brass_pot_01", 2.4f, 4, .5f, 2); Noisy("brass_pot_01", 6, -1.5f, .5f, 2); Noisy("alarm_clock_01", -6, -13.5f, .35f, 1.5f);
        Noisy("wheelchair_01", -2.5f, -6.5f, 1.2f, 12, 50); Noisy("industrial_storage_cart", 2.6f, -14.8f, 1.3f, 14, 90); Noisy("wheelchair_01", 2.4f, 7.5f, 1.2f, 12, 200);
        nurse = Kit.Spawn("l2nurse", new Vector3(0, 0, z), Quaternion.Euler(0, yaw, 0), -1, "sleep", 1, "loop", "breath:.8:.5"); nurse.grab = false; view = nurse.GetComponent<NurseView>();
        foreach (float n in new[] { -15f, -12, -9, -6, -3, 0, 3, 6, 9, 12, 15 }) nodes.Add(new Vector3(0, 1, n)); foreach (int s in new[] { -1, 1 }) { foreach (float r in new[] { -12f, 0, 12 }) foreach (float px in new[] { 2.3f, 3.5f, 5.2f, 7.2f }) nodes.Add(new Vector3(s * px, 1, r)); foreach (float r in new[] { -6f, 6 }) foreach (float o in new[] { -1.5f, 0, 1.5f }) nodes.Add(new Vector3(s * 7.2f, 1, r + o)); }
    }
    Vector3 Fwd => Quaternion.Euler(0, yaw, 0) * Vector3.forward; Vector3 Head => view && view.Mouth ? view.Mouth.position : nurse.pos + Fwd * 3 + Vector3.up * 1.8f;
    public override string foe => "The nurse is";
    public override string BotPower => BB.learned == "scream" ? "vomit" : BB.learned == "vomit" ? "scream" : Two ? "vomit" : "scream";
    public override float roof => Hgt + .1f;
    public override Rect room => new Rect(-11.1f, -18.1f, 22.2f, 36.2f);
    int hushes; public override string won => "She's asleep. Tiptoe out";
    public override string Side(Player p) => BB.phase != 1 || p.hold ? null : Two ? "Your job: run around, away from the baby. The nurse follows loud steps" : "Your job: throw noisy things. The nurse follows noise";
    public override (string, Vector3) Aim() => (Two ? "the nurse's mouth" : "the nurse's ear", nurse ? Head : default);
    Ent NearNoise => louds.Where(l => l.e && !l.e.gone && l.mass < 5 && l.e.holders.Count == 0).OrderBy(l => (l.e.pos - BB.baby.pos).sqrMagnitude).Select(l => l.e).FirstOrDefault(); static bool Noisemaker(Ent e) => e && e.kind == "prop" && (e.Str("m") == "brass_pot_01" || e.Str("m") == "alarm_clock_01" || e.Str("m") == "metal_trash_can");
    public override (string, Ent, Vector3?, bool) Say() {
        if (BB.phase != 1 || !nurse) return default; var b = BB.brain; bool ok = b.ammo > 0 && b.power != BB.learned; if (state == S.Hush) return ("Lights out! Stand still. The nurse grabs whoever moves", null, null, true); if (!ok) return default;
        if (Targets().Any()) return (Two ? "Now! Fire into the nurse's open mouth" : "Now! Fire into the nurse's ear", null, Head, true);
        if (Two) return ("Hold him ready. The nurse comes to shush you: fire when her mouth opens", null, Head, false); if (state == S.Go && bait) return ("The nurse heard that! Hold him ready for when she listens", null, Head, false);
        return ("Now throw something noisy, so the nurse puts her ear down", NearNoise, null, false); }
    public override string Tip(Player p, Ent e) => p.hold && Noisemaker(p.hold) ? "!RMB:throw it to make a noise" : !p.hold && Noisemaker(e) ? "LMB:take it. The nurse comes to loud noises" : null;
    public override void Recover() { if (!Two) { hurt = Mathf.Max(0, hurt - 1); nurse.Set("hurt", (float)hurt / Need); } else { sick = Mathf.Max(0, sick - 1); nurse.Set("sick", (float)sick / Need); } }
    public override IEnumerable<(Vector3 pos, float r)> Danger() { if (nurse && pend > 0) yield return (Head, 4.4f); }
    public override IEnumerable<(Vector3 pos, float radius)> Targets() { if (nurse && BB.phase == 1 && (state == S.Listen && !Two || state == S.Open && Two)) yield return (Head, 1.4f); }
    void To(S s, float secs) { state = s; until = Now + secs; nurse.Set("listen", s == S.Listen ? 1 : 0); nurse.Set("open", s == S.Open ? 1 : 0); }
    public override void StartBoss() { nurse.Set("sleep", 0); Kit.Sound("creak", Head); Cues.Play("nurse_shh", Head); Kit.Fx("quake", default, .5f); Debug.Log("nurse phase 1"); lure = BB.baby.pos; bait = false; hushAt = Now + 14; To(S.Recoil, 2.5f); }
    public override void Noise(Vector3 at, float loud) {
        if (BB.phase != 1 || Two || state == S.Listen || state == S.Recoil || state == S.Hush) return; bool baby = (at - BB.brain.MouthPos).sqrMagnitude < .05f, thrown = !baby && louds.Any(l => l.e && !l.e.gone && Now - l.held < 5 && (l.e.pos - at).magnitude < 1.8f);
        if (thrown) { var lb = louds.Where(l => l.e && !l.e.gone && Now - l.held < 5).OrderBy(l => (l.e.pos - at).sqrMagnitude).First(); lastBait = lb.m; }
        if (!baby && !thrown && state == S.Go) return; lure = at; bait = thrown; heardAt = Now; To(S.Go, 14);
    }
    public override void Hit(string w, Vector3 at, float k, Player by) {
        if (!Two) { if (w != "scream" && w != "vomit" || state != S.Listen) return; hurt++; BB.Learn(w, () => Head); nurse.Set("hurt", (float)hurt / Need); Cues.Play("nurse_scream", at); Kit.Puff(at, "#b9b4a4", 1.2f, 14); Kit.Fx("quake", default, .6f); lure = BB.baby.pos; bait = false; To(S.Recoil, 1.8f);
            if (Two) { nurse.Set("ph", 2); Kit.Fx("flash", at, 20, "#d8ffe4"); Cues.Play("nurse_scream", at); Kit.Burst(at, "#d8ffe4", 40); Debug.Log("nurse phase 2 at " + BB.Since); until = Now + 3; } }
        else { if (w != "scream" && w != "vomit" || state != S.Open) return; sick++; BB.Learn(w, () => Head); nurse.Set("sick", Mathf.Min(1, (float)sick / Need)); nurse.Set("slip", sick); Kit.Sound("splat", at); Cues.Play("nurse_sick", at); Kit.Burst(at, "#a59b45", 40); Kit.Fx("quake", default, .7f); To(S.Recoil, 2.4f);
            if (sick >= Need) { nurse.Set("sleep", 1); Kit.Sound("thud", at); Kit.Puff(nurse.pos, "#8d8b80", 3, 24); Debug.Log("nurse asleep at " + BB.Since); BB.Win(9); } }
    }
    bool Crawl(float gap, float speed, float dt) {
        float dz = lure.z - z; if (dz * side < -1) side = -side; float want = side > 0 ? 0 : 180, tz = Mathf.Clamp(lure.z - side * gap, -13.5f, 13.5f); yaw = Mathf.MoveTowardsAngle(yaw, want, 130 * dt); x = Mathf.MoveTowards(x, Mathf.Clamp(lure.x * .3f, -.6f, .6f), dt);
        bool straight = Mathf.Abs(Mathf.DeltaAngle(yaw, want)) < 6; if (straight) z = Mathf.MoveTowards(z, tz, speed * dt); return straight && Mathf.Abs(tz - z) < .15f;
    }
    void Sweep(float r, bool force = false) {
        if (!force && Now < sweepAt) return; var h = Head; var near = Kit.Up.Where(p => BB.Flat(p.pos - h).magnitude < r).ToList(); if (pend <= 0 && !force) { if (near.Count == 0) return; pend = Now + .5f; Kit.Sound("creak", h); return; } if (!force && Now < pend) return; bool again = !twice && (Two || BB.N > 2); twice = again; pend = again ? Now + .55f : 0; sweepAt = again ? 0 : Now + 2.2f; if (again) Kit.Sound("creak", h); nurse.Set("sweep", nurse.Num("sweep") + 1); Kit.Sound("whoosh", h);
        foreach (var p in near) BB.Hurt(p, (BB.Flat(p.pos - h).normalized + Fwd).normalized * 11 + Vector3.up * 6, 1.6f);
    }
    void Shush() { nurse.Set("shush", nurse.Num("shush") + 1); Cues.Play("nurse_shh", Head); }
    public override void Tick(float dt) {
        foreach (var l in louds) { if (l.e && !l.e.gone) { if (l.e.holders.Count > 0) l.held = Now; var p = l.e.pos; if (p.y < -2 || Mathf.Abs(p.x) > Ox + .4f || Mathf.Abs(p.z) > Half + .4f) l.e.Remove(); } else l.e = BB.Prop(l.m, l.home, l.size, l.mass); }
        if (BB.phase != 1) { if (Now > snoreAt) { snoreAt = Now + 3.2f; Cues.Play("nurse_snore", Head, BB.phase == 0 ? .5f : 1); } return; }
        float was = z; if (pend > 0 && Now >= pend) Sweep(state == S.Hush ? 4 : 3.8f);
        if (Now > hushAt && (state == S.Go || state == S.Idle)) { hushAt = Now + (Two ? 17 : 21); bait = false; pend = 0; hushes++; Shush(); nurse.Set("hush", 1); To(S.Hush, 5.2f); Debug.Log("hush"); }
        switch (state) {
            case S.Recoil: if (Now > until) To(S.Go, 9); break;
            case S.Listen: if (Now > until) { Shush(); To(S.Idle, 0); patrolAt = Now + 4; } break;
            case S.Hush: // the lights go. She takes whoever moves.
                if (Now > until) { nurse.Set("hush", 0); To(S.Go, 6); lure = BB.baby.pos; break; } if (until - Now > (hushes < 2 ? 3 : 3.7f)) break; var mv = Kit.Up.Where(p => !BB.Safe(p) && BB.Flat(p.rb.linearVelocity).magnitude > 1.8f).OrderBy(p => (p.pos - Head).sqrMagnitude).FirstOrDefault(); if (mv != null) { lure = mv.pos; Crawl(3, 9, dt); if (BB.Flat(mv.pos - Head).magnitude < 3.4f) Sweep(3.6f, true); } break;
            case S.Open: if (Now > until) { Cues.Play("nurse_scream", Head); Sweep(6, true); if (sick > 0 && Random.value < .25f) { sick--; nurse.Set("sick", (float)sick / Need); } To(S.Idle, 0); patrolAt = Now + 3; } break;
            case S.Idle: if (Now > patrolAt) { patrolAt = Now + 6; lure = Two ? BB.baby.pos : new Vector3(0, 0, Random.Range(-11f, 11f)); bait = false; } if (Two) { To(S.Go, 6); break; } Crawl(2, 1.2f, dt); Sweep(2.4f); break;
            case S.Go:
                if (Two && Now > feelAt) { feelAt = Now + .4f; var r = Kit.Up.Where(p => p.grounded && BB.Flat(p.rb.linearVelocity).magnitude > 4).OrderBy(p => (p.pos - Head).sqrMagnitude).FirstOrDefault(); if (r != null) lure = r.pos; else if (Now - heardAt > 3) { heardAt = Now; lure = BB.baby.pos; } }
                bool there = Crawl(bait ? 2.6f : 5, Two ? 5.6f : 4.1f, dt); if (!bait || Two) Sweep(3.2f);
                if (Two) { if (there || Now > until) { Shush(); To(S.Open, 3.4f); } }
                else if (there && bait) { Kit.Sound("creak", Head); To(S.Listen, 4.2f); }
                else if (there || Now > until) { Shush(); Sweep(4.2f, true); To(S.Idle, 0); patrolAt = Now + 5; } break;
        }
        Kit.MoveTo(nurse, new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0)); if ((int)(was / 1.4f) != (int)(z / 1.4f)) { Cues.Play("nurse_step", nurse.pos, .8f); Kit.Fx("quake", default, .1f); }
    }
    // ---------- bots ----------
    Inp Hold(Player p, float dt) {
        var b = BB.baby; float k = b.transform.localScale.x; if (p.hold && p.hold != b) return new Inp { yaw = p.inp.yaw, pitch = p.inp.pitch }; if (p.hold != b) { var g = BB.I.Go(p, b.pos, 1.3f * k, b.pos, dt); g.grab = BB.Flat(b.pos - p.pos).magnitude < 3 + k * .5f && Now % .5f > .2f; return g; }
        var h = Head; float d = BB.Flat(h - p.pos).magnitude; var to = p.pos; if (d > 9) to = new Vector3(0, 1, h.z); else if (d < 5.5f) to = new Vector3(0, 1, Mathf.Clamp(p.pos.z - Mathf.Sign(h.z - p.pos.z) * 4, -16, 16)); var i = BB.I.Go(p, to, 1, h, dt); i.grab = true; return i;
    }
    float holdSince; Ent pick;
    public override Inp? BotOverride(Player p, float dt) {
        if (BB.phase != 1) return null; if (state == S.Hush && pend <= 0) return new Inp { yaw = p.inp.yaw, pitch = p.inp.pitch, grab = p.hold && p.inp.grab }; int k = Kit.players.IndexOf(p); if (k > 1) return null; bool solo = BB.N == 1, ready = BB.brain.power == BotPower && BB.brain.ammo > 0; if (!ready) return null; if (Targets().Any()) return null;
        if (Two) return Hold(p, dt); if (k == 1 || solo && (BB.brain.cry || state == S.Recoil || state == S.Go && bait)) return Hold(p, dt); if (state == S.Go && bait) return BB.I.Go(p, BB.baby.pos, 4, Head, dt);
        if (p.hold && p.hold != pick) { holdSince = Now; return new Inp { yaw = p.inp.yaw, pitch = p.inp.pitch }; }
        if (!pick || pick.gone || !p.hold && Now - holdSince > 12) { holdSince = Now; var h = Head; pick = louds.Where(l => l.e && !l.e.gone && l.mass < 5 && l.e != pick && (l.m != lastBait || BB.N == 1)).OrderBy(l => (l.e.pos - p.pos).magnitude + (BB.Flat(l.e.pos - h).magnitude < 4 ? 20 : 0)).Select(l => l.e).FirstOrDefault(); }
        if (!pick) return null; var i = BB.I.Fetch(p, pick, BB.baby.pos, dt, out bool there, 3.5f); if (p.hold != pick) return i; if (!there) { holdSince = Now; return i; }
        float dir = Mathf.Sign(Head.z - p.pos.z); var look = p.eye + new Vector3(Mathf.Abs(p.pos.x) > Cx ? -Mathf.Sign(p.pos.x) * 6 : 0, .4f, Mathf.Abs(p.pos.x) > Cx ? 0 : dir * 6); i = BB.I.Go(p, p.pos, 1, look, dt); i.grab = true;
        if (Now - holdSince > .6f && Vector3.Angle(p.aim, look - p.eye) < 8) { Kit.Release(p, 17); pick = null; holdSince = Now; i.grab = false; } return i;
    }
    // ---------- looks ----------
    class NurseView : View {
        public Rig rig; public Light glow; Transform mouth, head, pelvis; public Transform Mouth => mouth ? mouth : mouth = rig.Bone("MJaw") ?? rig.Bone("Head"); Vector3 last; float step, lis, sl = 1, open, pace, nSweep, nShush, nSlip, sweep = -9, shush = -9, slip = -9, drip;
        void LateUpdate() { if (!head) head = rig.Bone("Head"); if (head) head.localScale = Vector3.one * 1.4f; }
        void Pair(string s, Vector3 upper, Vector3 fore) { rig.Aim(s + " UpperArm", upper); rig.Aim(s + " Forearm", fore); }
        public override void Tick(float dt) {
            if (e.Num("sweep") != nSweep) { nSweep = e.Num("sweep"); sweep = t; } if (e.Num("shush") != nShush) { nShush = e.Num("shush"); shush = t; } if (e.Num("slip") != nSlip) { nSlip = e.Num("slip"); slip = t; }
            float hurt = e.Num("hurt"), sick = e.Num("sick"); bool two = e.Num("ph") > 1, asleep = e.Num("sleep") > 0; Fail = Mathf.MoveTowards(Fail, (two || e.Num("hush") > 0) && !asleep ? (e.Num("hush") > 0 ? 1 : .45f) : 0, dt * 1.2f);
            lis = Mathf.MoveTowards(lis, e.Num("listen"), dt * 2); sl = Mathf.MoveTowards(sl, asleep ? 1 : 0, dt * .8f); open = Mathf.MoveTowards(open, e.Num("open"), dt * 3); float a = Mathf.SmoothStep(0, 1, sl), sp = t - slip < 2.2f ? Mathf.Sin((t - slip) / 2.2f * 3.14f) : 0, low = Mathf.Max(a, sp * .7f);
            var v = transform.position - last; last = transform.position; pace = Mathf.Lerp(pace, Mathf.Clamp01(v.magnitude / Mathf.Max(dt, .001f) / 2), dt * 6); step += v.magnitude * 1.9f * Mathf.Sign(Vector3.Dot(v, transform.forward) + .0001f);
            if (!pelvis) pelvis = rig.Bone("Pelvis"); float hip = pelvis ? pelvis.position.y - rig.transform.position.y : 4.8f; rig.transform.localPosition = new Vector3(sp * .5f, Mathf.Lerp(2.35f, 1, low) + .08f * Mathf.Sin(step * 2) * pace - hip, -2.2f); rig.transform.localRotation = Quaternion.Euler(0, 0, sp * 16);
            Vector3 f = transform.forward, r = transform.right, u = Vector3.up; float s = Mathf.Sin(step) * .45f * pace, br = Mathf.Sin(t * 1.3f) * 2, shake = two ? Mathf.Sin(t * 23) * 2.5f : 0;
            // trunk first (parents before children)
            rig.Bend("Spine", new Vector3(Mathf.Lerp(80, 90, low) + lis * 14 + br, s * 8, 0)); rig.Bend("Spine1", new Vector3(12, 0, 0)); rig.Bend("Neck", new Vector3(Mathf.Lerp(-40 + hurt * 12 + sick * 10, -12, Mathf.Max(low, lis)) - open * 8, 0, 0)); rig.Bend("Head", new Vector3(Mathf.Lerp(-48 + hurt * 8, -70, Mathf.Max(low, lis)) + shake - open * 6, 9 * Mathf.Sin(t * .7f) * (1 - lis) * (1 - low), Mathf.Lerp(14 * Mathf.Sin(t * .5f) + hurt * 16, 72, Mathf.Max(a, lis))));
            rig.Jaw(asleep ? .35f + .2f * Mathf.Sin(t * 2) : Mathf.Max(open, t - slip < 1.5f ? 1 : 0, two ? .3f + sick * .3f : .06f + hurt * .15f));
            rig.Aim("L Thigh", Vector3.Lerp(-u + f * s, -r * .9f + f * .3f - u * .25f, low)); rig.Aim("R Thigh", Vector3.Lerp(-u - f * s, r * .9f + f * .3f - u * .25f, low)); rig.Aim("L Calf", -f + u * .04f - r * low * .3f); rig.Aim("R Calf", -f + u * .04f + r * low * .3f);
            Vector3 lu = Vector3.Lerp(-u - r * .25f - f * s, -r + f * .7f - u * .25f, Mathf.Max(low, lis * .8f)), lf = f - u * Mathf.Lerp(.6f, .1f, Mathf.Max(low, lis)), ru = Vector3.Lerp(-u + r * .25f + f * s, r + f * .7f - u * .25f, Mathf.Max(low, lis * .8f)), rf = lf;
            if (hurt > 0 && !asleep && lis < .3f && pace < .6f) { lu = -r * .7f + f * .8f + u * .1f; lf = Dir("L Forearm", r * .4f + f * .4f + u * .5f); } // a hand over the ear that hurts
            if (t - sweep < .8f) { float q = (t - sweep) / .8f; lu = Quaternion.AngleAxis(-80 + 150 * q, u) * f - u * .2f; lf = lu; }
            bool sh = t - shush < 1.8f && !asleep && lis < .3f; if (sh) { ru = f + r * .35f + u * .05f; rf = Dir("R Forearm", -r * .4f + f * .4f + u * .5f); } Pair("L", lu, lf); Pair("R", ru, rf);
            if (sh) { rig.Aim("R Hand", u - r * .1f); rig.Aim("R Finger1", u); foreach (var n in new[] { "R Finger2", "R Finger3", "R Finger4" }) rig.Aim(n, -f - u * .3f); } else foreach (var n in new[] { "R Hand", "R Finger1", "R Finger2", "R Finger3", "R Finger4" }) rig.Free(n);
            glow.intensity = asleep ? .5f : two ? 3 + 2 * open : 1.6f; glow.color = two ? new Color(1, .55f, .4f) : new Color(.78f, 1, .85f);
            if ((drip -= dt) < 0 && Mouth) { drip = .35f; if (hurt > 0 && !asleep && rig.Bone("Head")) Fx.Puff(rig.Bone("Head").position - r * .7f + u * .6f, new Color(.7f, .68f, .6f), 1, .3f + hurt * .5f, .6f); if (sick > 0) Fx.Burst(Mouth.position + f * .5f, G.Hex("#a59b45"), 2 + (int)(sick * 6), 1, .1f); }
        }
        // from the elbow towards the face, with a fallback while bones are missing
        Vector3 Dir(string bone, Vector3 fallback) { var b = rig.Bone(bone); return b && Mouth ? (Mouth.position + transform.forward * .7f - b.position).normalized : fallback; }
    }
}
