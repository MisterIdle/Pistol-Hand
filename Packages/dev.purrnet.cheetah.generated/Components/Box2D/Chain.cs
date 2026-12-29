// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Chain: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box2D.Chain, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Chain")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrOutline(new[] { "points" }, "", "loop", false, false)]
    public sealed partial class Chain : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        [global::UnityEngine.Tooltip("In the GameObject's own space, with its scale")]
        public global::System.Collections.Generic.List<global::UnityEngine.Vector2> points = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool loop = false;
        public bool off = false;

        public override string PurrName => "Box2D.Chain";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.points = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(packet, runner, v.points.handle, (e0, p0, r0) => e0, this.points);
            this.points = global::PurrNet.Cheetah.Unity.PurrParts.Points(this.points, this);
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.loop = v.loop;
            this.off = v.off;
        }

        // Purr's component Box2D.Chain, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Chain")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList points;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public bool loop;
            [global::System.Runtime.InteropServices.FieldOffset(17)] public bool off;
        }
    }
}
