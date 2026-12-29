// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Weight: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// What a body weighs, of its own (Unity's Rigidbody2D.mass and inertia, set and read): Box2D works a body's mass out of
    /// its shapes' densities whenever a shape comes, goes or changes, or its type or locks do, and a Weight outlives that.
    /// Its center is its shapes' whatever its mass. Only an entity that needs one has one: one that has none weighs what its
    /// shapes do and pays nothing for it (Weigh, below MoveTargets, finds no row).
    /// <para>Purr's component Box2D.Weight, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Weight")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Weight : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        /// <summary>In kilograms. 0 (or less, or not a number): what its shapes weigh</summary>
        public float mass = 0f;
        /// <summary>
        /// About its center of mass, in kilogram square meters. 0 (or less, or not a number): its shapes', made as heavy as
        /// the body (a box of 1 kg set to weigh 4 turns as one of 4), or 1 where nothing solid weighs anything (a body of
        /// sensors alone, or of no shape that weighs), as Unity's 2D physics has it. None where its turn is locked
        /// </summary>
        public float inertia = 0f;
        /// <summary>
        /// Its shapes' inertia for each kilogram, in square meters, as the body is made (the Unity bake's): what's read of
        /// the inertia before Box2D has the body, its mass times this; 0, 1 whatever its mass
        /// </summary>
        public float inertiaPerKilogram = 0f;
        /// <summary>It weighs what its shapes do (Unity's Use Auto Mass), `mass` being what they did as it was made</summary>
        public bool automatic = false;

        public override string PurrName => "Box2D.Weight";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.mass = v.mass;
            this.inertia = v.inertia;
            this.inertiaPerKilogram = v.inertiaPerKilogram;
            this.automatic = v.automatic;
        }

        // Purr's component Box2D.Weight, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Weight")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float mass;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float inertia;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float inertiaPerKilogram;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public bool automatic;
        }
    }
}
