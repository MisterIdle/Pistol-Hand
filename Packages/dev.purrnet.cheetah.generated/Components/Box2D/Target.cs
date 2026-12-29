// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Target: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// Where a body is to be after the next step, which takes it there (Unity's Rigidbody2D.MovePosition and MoveRotation),
    /// as Unity's 2D does: the body is given the speeds that take it from where it is to there over the step, whatever its
    /// type, and gets the ones it had back once the step has taken it. A kinematic body goes there pushing what's in its
    /// way and carrying what rides it, and is put there to the bit after the step; a dynamic one goes as the step takes
    /// it, pulled by gravity and stopped by what's in its way (targets.inc). `moves` and `turns` say which of the two the
    /// code set, and the step spends them: what it doesn't say goes on as it was, a body only turned keeping its speed and
    /// one only moved its spin. An entity that's to be moved this way is spawned with one, set when it's to move: an entity
    /// that has none pays nothing for any of it, and one that has one moves to no other archetype for it.
    /// <para>Purr's component Box2D.Target, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Target")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class Target : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public global::UnityEngine.Vector2 position = new global::UnityEngine.Vector2(0f, 0f);
        /// <summary>In radians</summary>
        public float angle = 0f;
        /// <summary>`position` is where the body is to be</summary>
        public bool moves = false;
        /// <summary>`angle` is how it's to be turned</summary>
        public bool turns = false;

        public override string PurrName => "Box2D.Target";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.position = v.position;
            this.angle = v.angle;
            this.moves = v.moves;
            this.turns = v.turns;
        }

        // Purr's component Box2D.Target, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Target")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 position;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float angle;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public bool moves;
            [global::System.Runtime.InteropServices.FieldOffset(13)] public bool turns;
        }
    }
}
