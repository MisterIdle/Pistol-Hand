// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Capsule: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Additional native shapes. Polygon computes the convex hull of up to eight
    /// local vertices. A chain is one-sided, with its front to each edge's right.
    /// <para>Purr's component Box2D.Capsule, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Capsule")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrOutline(new[] { "a", "b" }, "radius", "", false, false)]
    public sealed partial class Capsule : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        [global::UnityEngine.Tooltip("In the GameObject's own space, with its scale")]
        public global::UnityEngine.Vector2 a = new global::UnityEngine.Vector2(0f, -0.5f);
        [global::UnityEngine.Tooltip("In the GameObject's own space, with its scale")]
        public global::UnityEngine.Vector2 b = new global::UnityEngine.Vector2(0f, 0.5f);
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float radius = 0.5f;
        public float density = 1f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool sensor = false;
        public bool off = false;

        public override string PurrName => "Box2D.Capsule";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.a = v.a;
            this.a = global::PurrNet.Cheetah.Unity.PurrParts.Points(this.a, this);
            this.b = v.b;
            this.b = global::PurrNet.Cheetah.Unity.PurrParts.Points(this.b, this);
            this.radius = v.radius;
            this.radius = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.radius, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.LargestScaleXY);
            this.density = v.density;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.sensor = v.sensor;
            this.off = v.off;
        }

        // Purr's component Box2D.Capsule, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Capsule")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 36)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 a;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 b;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(33)] public bool off;
        }
    }
}
