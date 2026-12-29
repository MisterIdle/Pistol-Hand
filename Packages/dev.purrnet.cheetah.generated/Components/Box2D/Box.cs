// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Box: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A box on the entity's body, `size` wide and high around `offset`.
    /// <para>Purr's component Box2D.Box, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Box")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrShape("rect", "size", "offset", "")]
    public sealed partial class Box : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector2 size = new global::UnityEngine.Vector2(1f, 1f);
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector2 offset = new global::UnityEngine.Vector2(0f, 0f);
        public float density = 1f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        /// <summary>Bodies pass through it, and it sends Touched and Parted for the ones in it</summary>
        public bool sensor = false;
        /// <summary>Nothing meets it, no query finds it and it's no part of what its body weighs, until it's false again</summary>
        public bool off = false;

        public override string PurrName => "Box2D.Box";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.size = v.size;
            this.size = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.size, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.AbsScale);
            this.offset = v.offset;
            this.offset = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.offset, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.density = v.density;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.sensor = v.sensor;
            this.off = v.off;
        }

        // Purr's component Box2D.Box, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Box")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 size;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 offset;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(29)] public bool off;
        }
    }
}
