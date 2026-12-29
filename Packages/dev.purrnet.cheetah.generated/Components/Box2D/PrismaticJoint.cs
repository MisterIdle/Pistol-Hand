// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.PrismaticJoint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// <para>Purr's component Box2D.PrismaticJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/PrismaticJoint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class PrismaticJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float hertz = 0f;
        public float dampingRatio = 0f;
        public float targetTranslation = 0f;
        public float lowerTranslation = 0f;
        public float upperTranslation = 0f;
        public float maxMotorForce = 0f;
        public float motorSpeed = 0f;
        public bool enableSpring = false;
        public bool enableLimit = false;
        public bool enableMotor = false;

        public override string PurrName => "Box2D.PrismaticJoint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.hertz = v.hertz;
            this.dampingRatio = v.dampingRatio;
            this.targetTranslation = v.targetTranslation;
            this.lowerTranslation = v.lowerTranslation;
            this.upperTranslation = v.upperTranslation;
            this.maxMotorForce = v.maxMotorForce;
            this.motorSpeed = v.motorSpeed;
            this.enableSpring = v.enableSpring;
            this.enableLimit = v.enableLimit;
            this.enableMotor = v.enableMotor;
        }

        // Purr's component Box2D.PrismaticJoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.PrismaticJoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float hertz;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float dampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float targetTranslation;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float lowerTranslation;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float upperTranslation;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float maxMotorForce;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float motorSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public bool enableSpring;
            [global::System.Runtime.InteropServices.FieldOffset(29)] public bool enableLimit;
            [global::System.Runtime.InteropServices.FieldOffset(30)] public bool enableMotor;
        }
    }
}
