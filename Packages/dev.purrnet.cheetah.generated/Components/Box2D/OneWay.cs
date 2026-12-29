// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.OneWay: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A one-way platform (Unity's PlatformEffector2D): the entity's shapes are solid to a shape that touches them from
    /// within `arc` about their up, which is their body's up turned `angle` (both in radians, counterclockwise), edges
    /// included; one that comes at them from anywhere else passes through, and goes on passing through for as long as it
    /// still touches them, so a body that jumps up into a platform and falls back goes back down through it (Box2D keeps
    /// that of the touch, in the world's image). A touch within `sideArc` of their left or right, turned as their up, has
    /// no friction unless `sideFriction` and no bounce unless `sideBounce`. An arc of a whole turn is solid from everywhere.
    /// The shapes have it from the step it's given in; a shape already touching something takes it from that touch's end.
    /// `group`, where it isn't 0, has the shapes of every OneWay of one body with that number let another body through as one:
    /// while any shape of it passes through any of them, so do all of its shapes (Unity's Use One Way Grouping), from the step
    /// after the first passes
    /// <para>Purr's component Box2D.OneWay, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/OneWay")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class OneWay : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float angle = 0f;
        public float arc = 3.14159274f;
        public float sideArc = 0f;
        public bool sideFriction = true;
        public bool sideBounce = true;
        public int group = 0;

        public override string PurrName => "Box2D.OneWay";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.angle = v.angle;
            this.arc = v.arc;
            this.sideArc = v.sideArc;
            this.sideFriction = v.sideFriction;
            this.sideBounce = v.sideBounce;
            this.group = v.group;
        }

        // Purr's component Box2D.OneWay, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.OneWay")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 20)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float angle;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float arc;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float sideArc;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public bool sideFriction;
            [global::System.Runtime.InteropServices.FieldOffset(13)] public bool sideBounce;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int group;
        }
    }
}
