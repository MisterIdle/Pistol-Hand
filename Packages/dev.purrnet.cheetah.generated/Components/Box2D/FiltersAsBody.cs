// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.FiltersAsBody: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// On a Part whose CollisionFilter is its body's (a host where the body has the layers, as Godot's, whose shapes have
    /// none): the step has it say what the body's entity's says. A part without this has a filter of its own.
    /// <para>Purr's component Box2D.FiltersAsBody, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/FiltersAsBody")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class FiltersAsBody : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box2D.FiltersAsBody";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box2D.FiltersAsBody, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.FiltersAsBody")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
