// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Body: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A rigid body. Its place and speeds are Box2D's after each step, and a system
    /// that writes them moves the body: the next step starts from what they say.
    /// What it is can be written too: a body that's `Dynamic` and is made
    /// `Kinematic` is that from the next step on, with the shapes it had.
    ///
    /// Whether it's asleep is Box2D's after each step too: at rest, and stepped no
    /// more until something wakes it. A system that writes `asleep` puts the body
    /// to sleep or wakes it, at the next step, and one spawned with it starts
    /// asleep. Box2D sleeps and wakes bodies an island at a time, the bodies that
    /// touch each other, so a body that's put to sleep takes what it touches with
    /// it, and one that's woken wakes what it fell asleep with. What code puts to
    /// sleep in a tick is asleep as that tick's step starts, whatever else it wrote
    /// into it or into the others that tick.
    ///
    /// Where it is and how it's turned are said to be that, for views: they see a
    /// body turn the short way between two ticks, as its angle goes from pi to -pi
    /// at half a turn, and when the server corrects where this machine had it, they
    /// see it get there over a few frames. Neither changes anything of the match.
    ///
    /// A body that's `paused` (Unity's Rigidbody2D.simulated false) is out of the
    /// world as an entity's that's off is (Off): nothing meets it, no query finds
    /// it, nothing moves it, and what it touched stops touching it. It keeps its
    /// speeds, which a speed written then sets, and when it's in again (`paused`
    /// false, its entity not off) it goes on from where its component says at
    /// them. An entity that's on again doesn't bring a paused body back.
    /// <para>Purr's component Box2D.Body, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Body")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Body : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::PurrNet.Cheetah.Game.Box2D.BodyType type = (global::PurrNet.Cheetah.Game.Box2D.BodyType)2;
        /// <summary>Where it is: in a sharded world, which shard has it</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector2 position = new global::UnityEngine.Vector2(0f, 0f);
        /// <summary>In radians, from -pi to pi</summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public float angle = 0f;
        public global::UnityEngine.Vector2 velocity = new global::UnityEngine.Vector2(0f, 0f);
        /// <summary>In radians a second</summary>
        public float spin = 0f;
        /// <summary>Given to the body at the next step, once</summary>
        public global::UnityEngine.Vector2 impulse = new global::UnityEngine.Vector2(0f, 0f);
        /// <summary>The same, around</summary>
        public float turn = 0f;
        public float gravityScale = 1f;
        public float linearDamping = 0f;
        public float angularDamping = 0f;
        /// <summary>It falls asleep once it has been slower than this for a while, in meters a second</summary>
        public float sleepSpeed = 0.0500000007f;
        /// <summary>
        /// The package's own: where the last step left the body, which is how
        /// what's written since is told, without asking Box2D
        /// </summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector2 stepPosition = new global::UnityEngine.Vector2(0f, 0f);
        [global::UnityEngine.HideInInspector] // Its package's own
        public float stepAngle = 0f;
        [global::UnityEngine.HideInInspector] // Its package's own
        public global::UnityEngine.Vector2 stepVelocity = new global::UnityEngine.Vector2(0f, 0f);
        [global::UnityEngine.HideInInspector] // Its package's own
        public float stepSpin = 0f;
        public bool fixedRotation = false;
        public bool bullet = false;
        /// <summary>At rest, and not stepped until something wakes it: never so for a static body</summary>
        public bool asleep = false;
        /// <summary>
        /// The package's own: whether the last step left it asleep, which is how
        /// an `asleep` that code wrote since is told
        /// </summary>
        [global::UnityEngine.HideInInspector] // Its package's own
        public bool stepAsleep = false;
        /// <summary>Opt this body and all its shapes into bounded collider history</summary>
        public bool rewind = false;
        /// <summary>It doesn't move along x, whatever pushes it: Unity's Freeze Position X</summary>
        public bool lockPositionX = false;
        /// <summary>...nor along y</summary>
        public bool lockPositionY = false;
        /// <summary>Out of the world, keeping its speeds (above): Unity's Rigidbody2D.simulated false</summary>
        public bool paused = false;
        /// <summary>The package's own: how long Box2D has seen the body still (for projections)</summary>
        public float stepSleepTime = 0f;

        public override string PurrName => "Box2D.Body";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.type = v.type;
            this.position = v.position;
            this.angle = v.angle;
            this.velocity = v.velocity;
            this.spin = v.spin;
            this.impulse = v.impulse;
            this.turn = v.turn;
            this.gravityScale = v.gravityScale;
            this.linearDamping = v.linearDamping;
            this.angularDamping = v.angularDamping;
            this.sleepSpeed = v.sleepSpeed;
            this.stepPosition = v.stepPosition;
            this.stepAngle = v.stepAngle;
            this.stepVelocity = v.stepVelocity;
            this.stepSpin = v.stepSpin;
            this.fixedRotation = v.fixedRotation;
            this.bullet = v.bullet;
            this.asleep = v.asleep;
            this.stepAsleep = v.stepAsleep;
            this.rewind = v.rewind;
            this.lockPositionX = v.lockPositionX;
            this.lockPositionY = v.lockPositionY;
            this.paused = v.paused;
            this.stepSleepTime = v.stepSleepTime;
        }

        // Purr's component Box2D.Body, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Body")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 104)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long id;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Game.Box2D.BodyType type;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector2 position;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float angle;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Vector2 velocity;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float spin;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public global::UnityEngine.Vector2 impulse;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float turn;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float gravityScale;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float linearDamping;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float angularDamping;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public float sleepSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public global::UnityEngine.Vector2 stepPosition;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public float stepAngle;
            [global::System.Runtime.InteropServices.FieldOffset(76)] public global::UnityEngine.Vector2 stepVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(84)] public float stepSpin;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public bool fixedRotation;
            [global::System.Runtime.InteropServices.FieldOffset(89)] public bool bullet;
            [global::System.Runtime.InteropServices.FieldOffset(90)] public bool asleep;
            [global::System.Runtime.InteropServices.FieldOffset(91)] public bool stepAsleep;
            [global::System.Runtime.InteropServices.FieldOffset(92)] public bool rewind;
            [global::System.Runtime.InteropServices.FieldOffset(93)] public bool lockPositionX;
            [global::System.Runtime.InteropServices.FieldOffset(94)] public bool lockPositionY;
            [global::System.Runtime.InteropServices.FieldOffset(95)] public bool paused;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public float stepSleepTime;
        }
    }
}
