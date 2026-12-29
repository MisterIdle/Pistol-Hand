// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.ColliderOnly: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Marks for a host whose objects have bodies and colliders apart, as Unity's do: a collider with no Rigidbody2D is in the
    /// match on a Static body all the same. Nothing here reads them. An object whose own code asks whether it has a body and
    /// that has none, only a collider, has a ColliderOnly; and one with a body of its own that is Static, or may be made so,
    /// has an OwnBody in a game whose code asks other objects, which tells it from scenery's.
    /// <para>Purr's component Box2D.ColliderOnly, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/ColliderOnly")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class ColliderOnly : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box2D.ColliderOnly";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box2D.ColliderOnly, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.ColliderOnly")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
