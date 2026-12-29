// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.MoverJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box2D.MoverJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/MoverJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class MoverJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector2 linearVelocity = new global::UnityEngine.Vector2(0f, 0f);
        public global::UnityEngine.Vector2 maxVelocityForce = new global::UnityEngine.Vector2(0f, 0f);

        public override string PurrName => "Box2D.MoverJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.linearVelocity = v.linearVelocity;
            this.maxVelocityForce = v.maxVelocityForce;
        }

        // Purr's component Box2D.MoverJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.MoverJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 linearVelocity;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 maxVelocityForce;
        }
    }
}
