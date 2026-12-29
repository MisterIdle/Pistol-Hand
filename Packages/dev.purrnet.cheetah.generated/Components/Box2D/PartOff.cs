// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.PartOff: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A part whose entity is off (Off) while its body isn't, until it's on again: its shapes are turned off by their own `off`,
    /// so nothing meets them, no query finds them and they weigh nothing in the body. Kept beside it with which of them were on,
    /// a bit each, so that one the game had off stays off, and a part that never is costs nothing. A part of a body that's off
    /// is out of the world with it, its shapes as they are
    /// <para>Purr's component Box2D.PartOff, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/PartOff")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class PartOff : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>
        /// A part whose entity is off (Off) while its body isn't, until it's on again: its shapes are turned off by their own `off`,
        /// so nothing meets them, no query finds them and they weigh nothing in the body. Kept beside it with which of them were on,
        /// a bit each, so that one the game had off stays off, and a part that never is costs nothing. A part of a body that's off
        /// is out of the world with it, its shapes as they are
        /// </summary>
        public int shapes = 0;

        public override string PurrName => "Box2D.PartOff";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.shapes = v.shapes;
        }

        // Purr's component Box2D.PartOff, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.PartOff")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 4)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int shapes;
        }
    }
}
