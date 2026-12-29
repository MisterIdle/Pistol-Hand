// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring
{
    // Purr's component UnityColliderPart: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/UnityColliderPart")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class UnityColliderPart : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public int collider = 0;
        public int piece = 0;

        public override string PurrName => "UnityColliderPart";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.collider = v.collider;
            this.piece = v.piece;
        }

        // Purr's component UnityColliderPart, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityColliderPart")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int collider;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int piece;
        }
    }
}
