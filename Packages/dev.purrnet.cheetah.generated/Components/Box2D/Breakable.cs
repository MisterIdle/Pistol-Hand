// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Breakable: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A joint that breaks: once the step has held its bodies by more than `breakForce` newtons, or by a torque of more
    /// than `breakTorque` newton meters (Joint.force and torque, read back above), its entity is destroyed, or with
    /// `disable` the joint is turned off (Joint.enabled). The step it broke in held, and the next holds nothing, as Unity's
    /// 2D joint breaks (its Break Force and Break Torque, its Break Action Destroy or Disable). A joint without it never
    /// breaks, and costs this nothing.
    /// <para>Purr's component Box2D.Breakable, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Breakable")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Breakable : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public float breakForce = 3.40282347e+38f;
        public float breakTorque = 3.40282347e+38f;
        public bool disable = false;

        public override string PurrName => "Box2D.Breakable";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.breakForce = v.breakForce;
            this.breakTorque = v.breakTorque;
            this.disable = v.disable;
        }

        // Purr's component Box2D.Breakable, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Breakable")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 12)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float breakForce;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float breakTorque;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public bool disable;
        }
    }
}
