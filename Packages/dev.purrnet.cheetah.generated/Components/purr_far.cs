// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring
{
    // Purr's component purr_far: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/purr_far")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class purr_far : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "purr_far";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component purr_far, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("purr_far")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
