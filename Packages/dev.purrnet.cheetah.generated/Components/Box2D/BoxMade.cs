// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.BoxMade: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Preserve the established ECS traversal order as bodies acquire shapes.
    /// Reconciliation reads the actual shape components even after a marker exists.
    /// <para>Purr's component Box2D.BoxMade, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    // Its package's own (its unity.json): no GameObject is given it in Unity
    [global::UnityEngine.AddComponentMenu("")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class BoxMade : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box2D.BoxMade";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box2D.BoxMade, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.BoxMade")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
