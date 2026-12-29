// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.PogoJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box2D.PogoJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/PogoJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class PogoJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector2 normal = new global::UnityEngine.Vector2(0f, 1f);
        public float hertz = 1f;
        public float dampingRatio = 0.699999988f;
        public float restLength = 1f;
        public float maxTensionForce = 0f;
        public float maxCompressionForce = 9.99999996e+11f;
        public float impulse = 0f;
        public float velocity = 0f;

        public override string PurrName => "Box2D.PogoJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.normal = v.normal;
            this.hertz = v.hertz;
            this.dampingRatio = v.dampingRatio;
            this.restLength = v.restLength;
            this.maxTensionForce = v.maxTensionForce;
            this.maxCompressionForce = v.maxCompressionForce;
            this.impulse = v.impulse;
            this.velocity = v.velocity;
        }

        // Purr's component Box2D.PogoJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.PogoJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 36)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float hertz;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float dampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float restLength;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float maxTensionForce;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float maxCompressionForce;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float impulse;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float velocity;
        }
    }
}
