// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Joint: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Joints are entities with Joint and exactly one type's settings component.
    /// Anchors and rotations are local to the corresponding body's origin.
    /// <para>Purr's component Box2D.Joint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Joint")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrJoint("a", "b", "anchorA", "anchorB", "angleA", "angleB")]
    public sealed partial class Box2DJoint : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>The bodies it joins, which in a sharded world are kept on one shard with it</summary>
        public global::UnityEngine.GameObject a;
        public global::UnityEngine.GameObject b;
        public global::UnityEngine.Vector2 anchorA = new global::UnityEngine.Vector2(0f, 0f);
        public global::UnityEngine.Vector2 anchorB = new global::UnityEngine.Vector2(0f, 0f);
        public float angleA = 0f;
        public float angleB = 0f;
        public float constraintHertz = 60f;
        public float constraintDampingRatio = 2f;
        public bool enabled = true;
        public bool collideConnected = false;
        /// <summary>Read back after the step, in newtons</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public global::UnityEngine.Vector2 force;
        /// <summary>Read back after the step, in newton meters</summary>
        [global::System.NonSerialized, global::PurrNet.Cheetah.Unity.PurrReadBack] public float torque;

        public override string PurrName => "Box2D.Joint";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.a = runner.GameObjectOf(v.a);
            this.b = runner.GameObjectOf(v.b);
            this.anchorA = v.anchorA;
            this.anchorB = v.anchorB;
            this.angleA = v.angleA;
            this.angleB = v.angleB;
            this.constraintHertz = v.constraintHertz;
            this.constraintDampingRatio = v.constraintDampingRatio;
            this.enabled = v.enabled;
            this.collideConnected = v.collideConnected;
            this.force = v.force;
            this.torque = v.torque;
        }

        // Purr's component Box2D.Joint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Joint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 104)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId a;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId b;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector2 anchorA;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Vector2 anchorB;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float angleA;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public float angleB;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float constraintHertz;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public float constraintDampingRatio;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public bool enabled;
            [global::System.Runtime.InteropServices.FieldOffset(65)] public bool collideConnected;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public long id;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public global::UnityEngine.Vector2 force;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public float torque;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public long configuration;
        }
    }
}
