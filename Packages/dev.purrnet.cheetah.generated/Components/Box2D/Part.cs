// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Part: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A shape on another entity's body. An entity has one Box and one Circle at
    /// the most, so a body of more shapes than that has the others as entities of
    /// their own, each with its Box or its Circle and this, which names the entity
    /// whose Body it's on: Spawn(Box { offset = float2(0, 1) }, Part { of = brick }).
    /// The shape is on the body from the next step, like any shape. Destroying the
    /// part's entity takes that one shape off, and destroying the body's takes its
    /// parts with it. A part whose entity names none with a Body is destroyed.
    /// <para>Purr's component Box2D.Part, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Part")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrPart("of")]
    public sealed partial class Part : global::PurrNet.Cheetah.Unity.PurrComponent, global::PurrNet.Cheetah.Unity.IPurrPart
    {
        /// <summary>The body it's part of</summary>
        public global::UnityEngine.GameObject of;

        public override string PurrName => "Box2D.Part";

        // The GameObject of the body its entity is a part of, for the shapes beside it (PurrParts)
        global::UnityEngine.GameObject global::PurrNet.Cheetah.Unity.IPurrPart.PurrPartOf => of;

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.of = runner.GameObjectOf(v.of);
        }

        // Purr's component Box2D.Part, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Part")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId of;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long box;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long circle;
        }
    }
}
