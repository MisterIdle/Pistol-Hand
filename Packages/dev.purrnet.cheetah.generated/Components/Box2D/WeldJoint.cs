// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.WeldJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box2D.WeldJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/WeldJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class WeldJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float linearHertz = 0f;
        public float angularHertz = 0f;
        public float linearDampingRatio = 0f;
        public float angularDampingRatio = 0f;

        public override string PurrName => "Box2D.WeldJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.linearHertz = v.linearHertz;
            this.angularHertz = v.angularHertz;
            this.linearDampingRatio = v.linearDampingRatio;
            this.angularDampingRatio = v.angularDampingRatio;
        }

        // Purr's component Box2D.WeldJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.WeldJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float linearHertz;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float angularHertz;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float linearDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float angularDampingRatio;
        }
    }
}
