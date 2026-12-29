// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Off: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// An entity that is off (Unity's object turned off, `SetActive(false)`): its body is out of the world while it has
    /// this. Nothing meets it, no query finds it, nothing moves it, and what it touched stops touching it, which sends
    /// Parted. When it's in again it's where its component says, awake and still, as Unity's 2D physics has it, and what it
    /// touches starts touching it. While it's out its component says no speed, as Unity's reads none, and a speed written
    /// into it then is gone at the step. A body that's `paused` stays out when its entity is on again, until it isn't. On a
    /// Part, its own shapes are out of its body, which goes on without them (TakePartsOff). An entity that's never off pays
    /// nothing for it.
    /// <para>Purr's component Box2D.Off, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    // Its package's own (its unity.json): no GameObject is given it in Unity
    [global::UnityEngine.AddComponentMenu("")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Off : global::PurrNet.Cheetah.Unity.PurrComponent
    {

        public override string PurrName => "Box2D.Off";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's component Box2D.Off, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Off")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
