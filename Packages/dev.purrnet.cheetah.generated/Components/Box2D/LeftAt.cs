// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.LeftAt: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/LeftAt")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class LeftAt : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector3 at = new global::UnityEngine.Vector3(0f, 0f, 0f);
        public global::UnityEngine.Quaternion turn = new global::UnityEngine.Quaternion(0f, 0f, 0f, 1f);

        public override string PurrName => "Box2D.LeftAt";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.at = v.at;
            this.turn = v.turn;
        }

        // Purr's component Box2D.LeftAt, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.LeftAt")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 28)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 at;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion turn;
        }
    }
}
