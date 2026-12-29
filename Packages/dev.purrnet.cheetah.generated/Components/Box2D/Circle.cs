// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's component Box2D.Circle: its fields as authored outside Play, its entity's values in Play (PurrComponent)
    /// <summary>
    /// A circle on the entity's body.
    /// <para>Purr's component Box2D.Circle, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::UnityEngine.AddComponentMenu("PurrNet Cheetah/Box2D/Circle")]
    [global::UnityEngine.DisallowMultipleComponent]
    [global::UnityEngine.Icon(global::PurrNet.Cheetah.Unity.PurrIcon.Component)]
    [global::PurrNet.Cheetah.Unity.PurrShape("circle", "radius", "offset", "")]
    public sealed partial class Circle : global::PurrNet.Cheetah.Unity.PurrComponent
    {
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public float radius = 0.5f;
        [global::UnityEngine.Tooltip("By the GameObject's scale, as a collider's size is")]
        public global::UnityEngine.Vector2 offset = new global::UnityEngine.Vector2(0f, 0f);
        public float density = 1f;
        public float friction = 0.600000024f;
        public float bounce = 0f;
        public bool sensor = false;
        public bool off = false;

        public override string PurrName => "Box2D.Circle";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.radius = v.radius;
            this.radius = global::PurrNet.Cheetah.Unity.PurrScale.Unscale(this.radius, transform, global::PurrNet.Cheetah.Unity.PurrScale.By.LargestScaleXY);
            this.offset = v.offset;
            this.offset = global::PurrNet.Cheetah.Unity.PurrParts.Placed(this.offset, this, global::PurrNet.Cheetah.Unity.PurrScale.By.Scale);
            this.density = v.density;
            this.friction = v.friction;
            this.bounce = v.bounce;
            this.sensor = v.sensor;
            this.off = v.off;
        }

        // Purr's component Box2D.Circle, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Circle")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 28)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public global::UnityEngine.Vector2 offset;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(25)] public bool off;
        }
    }
}
