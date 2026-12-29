// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.CollisionFilter: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// What the entity's shapes meet: each category meets the other's mask, and equal nonzero groups override the masks
    /// (positive meet, negative don't). `off` turns its shapes off whatever the rest says: they meet nothing and no query
    /// finds them, until it is false again (Unity's Collider2D.enabled; a change of category or mask meanwhile keeps them off).
    /// `layered` has a pair of its shapes, where each category is one of Unity's 32 layers' bits, also meet as the game's
    /// own layer matrix says (UseLayerMatrix: Unity's Physics2D.IgnoreLayerCollision as the game runs)
    /// <para>Purr's component Box2D.CollisionFilter, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/CollisionFilter")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    public sealed partial class CollisionFilter : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        public long category = 1L;
        public long mask = -1L;
        public int group = 0;
        public bool off = false;
        public bool layered = false;

        public override string PurrName => "Box2D.CollisionFilter";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.category = v.category;
            this.mask = v.mask;
            this.group = v.group;
            this.off = v.off;
            this.layered = v.layered;
        }

        // Purr's component Box2D.CollisionFilter, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.CollisionFilter")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long mask;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int group;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public bool off;
            [global::System.Runtime.InteropServices.FieldOffset(21)] public bool layered;
        }
    }
}
