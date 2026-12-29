// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring
{
    // Purr's local singleton UnityScreen: its fields as authored, which the game's takes as it starts or this one's scene
    // loads, and its values in Play, which an edit there writes again (PurrSingletonComponent)
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/UnityScreen")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class UnityScreen : global::PurrNet.Cheetah.Unity.PurrSingletonComponent
    {
        public float screen0 = 0f;
        public float screen1 = 0f;
        public bool screen2 = false;
        public float screen3 = 0f;
        public global::UnityEngine.Vector2 screen4 = new global::UnityEngine.Vector2(0f, 0f);

        public override string PurrName => "UnityScreen";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.screen0 = v.screen0;
            this.screen1 = v.screen1;
            this.screen2 = v.screen2;
            this.screen3 = v.screen3;
            this.screen4 = v.screen4;
        }

        protected override unsafe void WriteValue(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = this.screen0;
            *(float*)(into + 4) = this.screen1;
            *(bool*)(into + 8) = this.screen2;
            *(float*)(into + 12) = this.screen3;
            *(global::UnityEngine.Vector2*)(into + 16) = this.screen4;
        }

        protected override uint ValueSize => 24u;

        // Purr's struct UnityScreen, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityScreen")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float screen0;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float screen1;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public bool screen2;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float screen3;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector2 screen4;
        }
    }
}
