// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A point where an entity's body touches another's, as the last step left it
    /// (Physics.Touching): the other, which shape of each touches as Touched names
    /// them (the entity itself for a shape of its own, or its part), where in the
    /// world, the way this entity is pushed there (from the other towards it), how
    /// far apart the two surfaces are (negative where they overlap), and how hard
    /// the step pushed the two apart there, over all its substeps, in newton
    /// seconds.
    /// <para>Purr's struct Box2D.TouchPoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct TouchPoint
    {
        public global::PurrNet.Cheetah.Entity other;
        public global::PurrNet.Cheetah.Entity part;
        public global::PurrNet.Cheetah.Entity otherPart;
        public global::Unity.Mathematics.float2 point;
        public global::Unity.Mathematics.float2 normal;
        public float separation;
        public float impulse;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A shape that touches a collider or a body, as the last step left them
    /// (Physics.Touches): the other's body's entity, which of the shapes asked
    /// about touches it (as Touched names them: the entity itself for a shape of
    /// its own, or its part), which of the other's it is, that shape's category
    /// bits (its CollisionFilter's, the layer of a Unity collider's), and whether
    /// one of the two is a sensor the other is in.
    /// <para>Purr's struct Box2D.Touch, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Touch
    {
        public global::PurrNet.Cheetah.Entity other;
        public global::PurrNet.Cheetah.Entity part;
        public global::PurrNet.Cheetah.Entity otherPart;
        public long layers;
        public bool sensor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// How far two colliders, or a body and a collider, are as the last step left
    /// them (Physics.Distance; Unity's ColliderDistance2D): `distance` between
    /// their nearest points, less than nothing by how deep they overlap; `pointA`
    /// on the first and `pointB` on the second; `normal` the way from pointB to
    /// pointA (where they overlap, from the first into the second); `valid` false
    /// where either has no shape on a body yet. Two that overlap as deep on either
    /// side have opposite normals, asked one way around and the other.
    /// <para>Purr's struct Box2D.Separation, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Separation
    {
        public global::Unity.Mathematics.float2 pointA;
        public global::Unity.Mathematics.float2 pointB;
        public global::Unity.Mathematics.float2 normal;
        public float distance;
        public bool overlapped;
        public bool valid;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// What a ray or a shape that's cast met first (Raycast, Cast).
    /// <para>Purr's struct Box2D.RayHit, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct RayHit
    {
        /// <summary>Whose body it met</summary>
        public global::PurrNet.Cheetah.Entity entity;
        /// <summary>...and which of its shapes: that entity for a shape on it, a part's for a part</summary>
        public global::PurrNet.Cheetah.Entity part;
        /// <summary>Where</summary>
        public global::Unity.Mathematics.float2 point;
        /// <summary>The way out of what was met, there: towards where the ray came from</summary>
        public global::Unity.Mathematics.float2 normal;
        /// <summary>How far along the way that was, from 0 at its start to 1 at its end</summary>
        public float fraction;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// An entity's sensors: Box2D's handle to each of its shapes that is one
    /// <para>Purr's struct Box2D.Sensors, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Sensors
    {
        public global::System.Collections.Generic.List<long> shapes;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.Contact, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Contact
    {
        public long a;
        public long b;
        public long shapeA;
        public long shapeB;
        public bool began;
        public bool sensor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A point where a body touches another, as C gives it (b2t_contacts)
    /// <para>Purr's struct Box2D.Contacted, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Contacted
    {
        public long other;
        public long shape;
        public long otherShape;
        public global::Unity.Mathematics.float2 point;
        public global::Unity.Mathematics.float2 normal;
        public float separation;
        public float impulse;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// What touches a collider or a body, as C gives it (b2t_touches_of)
    /// <para>Purr's struct Box2D.TouchedShape, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct TouchedShape
    {
        public long other;
        public long shape;
        public long otherShape;
        public long layers;
        public bool sensor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.Blow, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Blow
    {
        public long a;
        public long b;
        public long shapeA;
        public long shapeB;
        public global::Unity.Mathematics.float2 point;
        public global::Unity.Mathematics.float2 normal;
        public float speed;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// What a query found in C's world, by Box2D's own handles
    /// <para>Purr's struct Box2D.Met, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Met
    {
        public long body;
        public long shape;
        public global::Unity.Mathematics.float2 point;
        public global::Unity.Mathematics.float2 normal;
        public float fraction;
        public bool any;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A copy of another shard's body near this one's border, and when it was last seen
    /// <para>Purr's struct Box2D.Copy, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Copy
    {
        public long body;
        public int tick;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// The box a body's shapes cover, by Box's handle
    /// <para>Purr's struct Box2D.Span, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Span
    {
        public global::Unity.Mathematics.float2 lo;
        public global::Unity.Mathematics.float2 hi;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// ...and a part whose shapes are on a copy, and when it was last seen
    /// <para>Purr's struct Box2D.CopyPart, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct CopyPart
    {
        public global::PurrNet.Cheetah.Entity of;
        public long body;
        public int tick;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Immutable geometry records: local shape points and the body's pose.
    /// <para>Purr's struct Box2D.Collider, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Collider
    {
        public long body;
        public long shape;
        public global::PurrNet.Cheetah.Entity entity;
        public global::PurrNet.Cheetah.Entity part;
        public int snaps;
        public global::Unity.Mathematics.float2 position;
        public float angle;
        [global::PurrNet.Cheetah.Length(8)] public global::Unity.Mathematics.float2[] points;
        public int count;
        public float radius;
        public bool sensor;
        public int kind;
        public long category;
        public long mask;
        public int group;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.HistoryFrame, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct HistoryFrame
    {
        public int tick;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box2D.Collider> colliders;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.SceneBounds, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct SceneBounds
    {
        public global::Unity.Mathematics.float2 min;
        public global::Unity.Mathematics.float2 max;
        public bool valid;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.SceneNode, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct SceneNode
    {
        public global::Unity.Mathematics.float2 min;
        public global::Unity.Mathematics.float2 max;
        public int collider;
        public int next;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A detached read-only query scene. Preparing it never moves live bodies.
    /// <para>Purr's struct Box2D.Query, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Query
    {
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box2D.Collider> colliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box2D.SceneNode> nodes;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Temporary query results retain the collider key while sorting.
    /// <para>Purr's struct Box2D.SceneHit, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct SceneHit
    {
        /// <summary>Temporary query results retain the collider key while sorting.</summary>
        public long shape;
        /// <summary>Temporary query results retain the collider key while sorting.</summary>
        public global::PurrNet.Cheetah.Game.Box2D.RayHit hit;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.SceneLeaf, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct SceneLeaf
    {
        public global::PurrNet.Cheetah.Game.Box2D.SceneBounds bounds;
        public int collider;
        public float key;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.SceneBranch, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct SceneBranch
    {
        public int first;
        public int count;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.FixtureKey, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct FixtureKey
    {
        public global::PurrNet.Cheetah.Entity entity;
        public int kind;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.FixtureState, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct FixtureState
    {
        public long id;
        public long body;
        public long signature;
        public int kind;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.Fixture, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Fixture
    {
        public global::PurrNet.Cheetah.Game.Box2D.FixtureState state;
        public global::System.Collections.Generic.List<long> shapes;
        public global::System.Collections.Generic.List<byte> source;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A checked inline convex polygon at the C boundary; container handles never
    /// cross it inside records. Invalid counts remain invalid, rather than truncating.
    /// <para>Purr's struct Box2D.Hull, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Hull
    {
        [global::PurrNet.Cheetah.Length(8)] public global::Unity.Mathematics.float2[] points;
        public int count;
        public float radius;
        public float density;
        public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.Fixtures, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Fixtures
    {
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box2D.Fixture> shapes;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// `oneWay`: a ray or a cast goes through a OneWay's shapes from where they let bodies through, and through one it starts
    /// in, as a body moved by casts needs; otherwise it meets them from anywhere. Overlaps, and the rewound Query's, don't ask.
    /// <para>Purr's struct Box2D.QueryFilter, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct QueryFilter
    {
        /// <summary>-1, every category, asks nothing of a shape's own mask</summary>
        public long category;
        public long mask;
        public bool oneWay;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Two entities whose shapes never meet, sensors' too (Unity's Physics2D.IgnoreCollision): one of a list of a game's
    /// own, which IgnorePairs keeps, and which the game's code changes and reads as it likes, either way round.
    /// <para>Purr's struct Box2D.IgnoredPair, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct IgnoredPair
    {
        public global::PurrNet.Cheetah.Entity a;
        public global::PurrNet.Cheetah.Entity b;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's struct Box2D.FixtureChange, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct FixtureChange
    {
        public global::PurrNet.Cheetah.Entity entity;
        public global::PurrNet.Cheetah.Game.Box2D.FixtureState state;
        public int kind;
        public bool sensor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A rigid body. Its place and speeds are Box2D's after each step, and a system
    /// that writes them moves the body: the next step starts from what they say.
    /// What it is can be written too: a body that's `Dynamic` and is made
    /// `Kinematic` is that from the next step on, with the shapes it had.
    ///
    /// Whether it's asleep is Box2D's after each step too: at rest, and stepped no
    /// more until something wakes it. A system that writes `asleep` puts the body
    /// to sleep or wakes it, at the next step, and one spawned with it starts
    /// asleep. Box2D sleeps and wakes bodies an island at a time, the bodies that
    /// touch each other, so a body that's put to sleep takes what it touches with
    /// it, and one that's woken wakes what it fell asleep with. What code puts to
    /// sleep in a tick is asleep as that tick's step starts, whatever else it wrote
    /// into it or into the others that tick.
    ///
    /// Where it is and how it's turned are said to be that, for views: they see a
    /// body turn the short way between two ticks, as its angle goes from pi to -pi
    /// at half a turn, and when the server corrects where this machine had it, they
    /// see it get there over a few frames. Neither changes anything of the match.
    ///
    /// A body that's `paused` (Unity's Rigidbody2D.simulated false) is out of the
    /// world as an entity's that's off is (Off): nothing meets it, no query finds
    /// it, nothing moves it, and what it touched stops touching it. It keeps its
    /// speeds, which a speed written then sets, and when it's in again (`paused`
    /// false, its entity not off) it goes on from where its component says at
    /// them. An entity that's on again doesn't bring a paused body back.
    /// <para>Purr's component Box2D.Body, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Body : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>Box2D's own handle: 0 until the body's first step, and on a shard it came to</summary>
        public long id;
        public global::PurrNet.Cheetah.Game.Box2D.BodyType type;
        /// <summary>Where it is: in a sharded world, which shard has it</summary>
        public global::Unity.Mathematics.float2 position;
        /// <summary>In radians, from -pi to pi</summary>
        public float angle;
        public global::Unity.Mathematics.float2 velocity;
        /// <summary>In radians a second</summary>
        public float spin;
        /// <summary>Given to the body at the next step, once</summary>
        public global::Unity.Mathematics.float2 impulse;
        /// <summary>The same, around</summary>
        public float turn;
        [global::PurrNet.Cheetah.Default(1f)] public float gravityScale;
        public float linearDamping;
        public float angularDamping;
        /// <summary>It falls asleep once it has been slower than this for a while, in meters a second</summary>
        [global::PurrNet.Cheetah.Default(0.0500000007f)] public float sleepSpeed;
        /// <summary>
        /// The package's own: where the last step left the body, which is how
        /// what's written since is told, without asking Box2D
        /// </summary>
        public global::Unity.Mathematics.float2 stepPosition;
        public float stepAngle;
        public global::Unity.Mathematics.float2 stepVelocity;
        public float stepSpin;
        public bool fixedRotation;
        public bool bullet;
        /// <summary>At rest, and not stepped until something wakes it: never so for a static body</summary>
        public bool asleep;
        /// <summary>
        /// The package's own: whether the last step left it asleep, which is how
        /// an `asleep` that code wrote since is told
        /// </summary>
        public bool stepAsleep;
        /// <summary>Opt this body and all its shapes into bounded collider history</summary>
        public bool rewind;
        /// <summary>It doesn't move along x, whatever pushes it: Unity's Freeze Position X</summary>
        public bool lockPositionX;
        /// <summary>...nor along y</summary>
        public bool lockPositionY;
        /// <summary>Out of the world, keeping its speeds (above): Unity's Rigidbody2D.simulated false</summary>
        public bool paused;
        /// <summary>The package's own: how long Box2D has seen the body still (for projections)</summary>
        public float stepSleepTime;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A box on the entity's body, `size` wide and high around `offset`.
    /// <para>Purr's component Box2D.Box, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Box : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f, 1f)] public global::Unity.Mathematics.float2 size;
        public global::Unity.Mathematics.float2 offset;
        [global::PurrNet.Cheetah.Default(1f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        /// <summary>Bodies pass through it, and it sends Touched and Parted for the ones in it</summary>
        public bool sensor;
        /// <summary>Nothing meets it, no query finds it and it's no part of what its body weighs, until it's false again</summary>
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A circle on the entity's body.
    /// <para>Purr's component Box2D.Circle, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Circle : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(0.5f)] public float radius;
        public global::Unity.Mathematics.float2 offset;
        [global::PurrNet.Cheetah.Default(1f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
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
    public partial struct Part : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>The body it's part of</summary>
        public global::PurrNet.Cheetah.Entity of;
        /// <summary>The package's own: its shapes in Box2D, 0 until they're on the body</summary>
        public long box;
        /// <summary>The package's own: its shapes in Box2D, 0 until they're on the body</summary>
        public long circle;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Preserve the established ECS traversal order as bodies acquire shapes.
    /// Reconciliation reads the actual shape components even after a marker exists.
    /// <para>Purr's component Box2D.BoxMade, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct BoxMade : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.CircleMade, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct CircleMade : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Marks for a host whose objects have bodies and colliders apart, as Unity's do: a collider with no Rigidbody2D is in the
    /// match on a Static body all the same. Nothing here reads them. An object whose own code asks whether it has a body and
    /// that has none, only a collider, has a ColliderOnly; and one with a body of its own that is Static, or may be made so,
    /// has an OwnBody in a game whose code asks other objects, which tells it from scenery's.
    /// <para>Purr's component Box2D.ColliderOnly, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct ColliderOnly : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.OwnBody, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct OwnBody : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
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
    public partial struct Off : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A part whose entity is off (Off) while its body isn't, until it's on again: its shapes are turned off by their own `off`,
    /// so nothing meets them, no query finds them and they weigh nothing in the body. Kept beside it with which of them were on,
    /// a bit each, so that one the game had off stays off, and a part that never is costs nothing. A part of a body that's off
    /// is out of the world with it, its shapes as they are
    /// <para>Purr's component Box2D.PartOff, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct PartOff : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>
        /// A part whose entity is off (Off) while its body isn't, until it's on again: its shapes are turned off by their own `off`,
        /// so nothing meets them, no query finds them and they weigh nothing in the body. Kept beside it with which of them were on,
        /// a bit each, so that one the game had off stays off, and a part that never is costs nothing. A part of a body that's off
        /// is out of the world with it, its shapes as they are
        /// </summary>
        public int shapes;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Joints are entities with Joint and exactly one type's settings component.
    /// Anchors and rotations are local to the corresponding body's origin.
    /// <para>Purr's component Box2D.Joint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Joint : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>The bodies it joins, which in a sharded world are kept on one shard with it</summary>
        public global::PurrNet.Cheetah.Entity a;
        public global::PurrNet.Cheetah.Entity b;
        public global::Unity.Mathematics.float2 anchorA;
        public global::Unity.Mathematics.float2 anchorB;
        public float angleA;
        public float angleB;
        [global::PurrNet.Cheetah.Default(60f)] public float constraintHertz;
        [global::PurrNet.Cheetah.Default(2f)] public float constraintDampingRatio;
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
        public bool collideConnected;
        /// <summary>The package's own native handle, zero before attachment</summary>
        public long id;
        /// <summary>Read back after the step, in newtons</summary>
        public global::Unity.Mathematics.float2 force;
        /// <summary>Read back after the step, in newton meters</summary>
        public float torque;
        /// <summary>The package's own creation-only settings key</summary>
        public long configuration;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.DistanceJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct DistanceJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f)] public float length;
        [global::PurrNet.Cheetah.Default(-9.99999996e+11f)] public float lowerSpringForce;
        [global::PurrNet.Cheetah.Default(9.99999996e+11f)] public float upperSpringForce;
        public float hertz;
        public float dampingRatio;
        public float minLength;
        [global::PurrNet.Cheetah.Default(1000000f)] public float maxLength;
        public float maxMotorForce;
        public float motorSpeed;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.MotorJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct MotorJoint : global::PurrNet.Cheetah.IComponent
    {
        public global::Unity.Mathematics.float2 linearVelocity;
        public float angularVelocity;
        public float maxVelocityForce;
        public float maxVelocityTorque;
        public float linearHertz;
        public float linearDampingRatio;
        public float maxSpringForce;
        public float angularHertz;
        public float angularDampingRatio;
        public float maxSpringTorque;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.FilterJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct FilterJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(true)] public bool enabled;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.PrismaticJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct PrismaticJoint : global::PurrNet.Cheetah.IComponent
    {
        public float hertz;
        public float dampingRatio;
        public float targetTranslation;
        public float lowerTranslation;
        public float upperTranslation;
        public float maxMotorForce;
        public float motorSpeed;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.RevoluteJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct RevoluteJoint : global::PurrNet.Cheetah.IComponent
    {
        public float targetAngle;
        public float hertz;
        public float dampingRatio;
        public float lowerAngle;
        public float upperAngle;
        public float maxMotorTorque;
        public float motorSpeed;
        public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.WeldJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct WeldJoint : global::PurrNet.Cheetah.IComponent
    {
        public float linearHertz;
        public float angularHertz;
        public float linearDampingRatio;
        public float angularDampingRatio;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A joint that breaks: once the step has held its bodies by more than `breakForce` newtons, or by a torque of more
    /// than `breakTorque` newton meters (Joint.force and torque, read back above), its entity is destroyed, or with
    /// `disable` the joint is turned off (Joint.enabled). The step it broke in held, and the next holds nothing, as Unity's
    /// 2D joint breaks (its Break Force and Break Torque, its Break Action Destroy or Disable). A joint without it never
    /// breaks, and costs this nothing.
    /// <para>Purr's component Box2D.Breakable, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Breakable : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(3.40282347e+38f)] public float breakForce;
        [global::PurrNet.Cheetah.Default(3.40282347e+38f)] public float breakTorque;
        public bool disable;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.WheelJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct WheelJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f)] public float hertz;
        [global::PurrNet.Cheetah.Default(0.699999988f)] public float dampingRatio;
        public float lowerTranslation;
        public float upperTranslation;
        public float maxMotorTorque;
        public float motorSpeed;
        [global::PurrNet.Cheetah.Default(true)] public bool enableSpring;
        public bool enableLimit;
        public bool enableMotor;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.MoverJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct MoverJoint : global::PurrNet.Cheetah.IComponent
    {
        public global::Unity.Mathematics.float2 linearVelocity;
        public global::Unity.Mathematics.float2 maxVelocityForce;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.PogoJoint, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct PogoJoint : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(0f, 1f)] public global::Unity.Mathematics.float2 normal;
        [global::PurrNet.Cheetah.Default(1f)] public float hertz;
        [global::PurrNet.Cheetah.Default(0.699999988f)] public float dampingRatio;
        [global::PurrNet.Cheetah.Default(1f)] public float restLength;
        public float maxTensionForce;
        [global::PurrNet.Cheetah.Default(9.99999996e+11f)] public float maxCompressionForce;
        public float impulse;
        public float velocity;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Additional native shapes. Polygon computes the convex hull of up to eight
    /// local vertices. A chain is one-sided, with its front to each edge's right.
    /// <para>Purr's component Box2D.Capsule, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Capsule : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(0f, -0.5f)] public global::Unity.Mathematics.float2 a;
        [global::PurrNet.Cheetah.Default(0f, 0.5f)] public global::Unity.Mathematics.float2 b;
        [global::PurrNet.Cheetah.Default(0.5f)] public float radius;
        [global::PurrNet.Cheetah.Default(1f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.Polygon, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Polygon : global::PurrNet.Cheetah.IComponent
    {
        public global::System.Collections.Generic.List<global::Unity.Mathematics.float2> points;
        public float radius;
        [global::PurrNet.Cheetah.Default(1f)] public float density;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.Segment, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Segment : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(-0.5f, 0f)] public global::Unity.Mathematics.float2 a;
        [global::PurrNet.Cheetah.Default(0.5f, 0f)] public global::Unity.Mathematics.float2 b;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool sensor;
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's component Box2D.Chain, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Chain : global::PurrNet.Cheetah.IComponent
    {
        public global::System.Collections.Generic.List<global::Unity.Mathematics.float2> points;
        [global::PurrNet.Cheetah.Default(0.600000024f)] public float friction;
        public float bounce;
        public bool loop;
        public bool off;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// What the entity's shapes meet: each category meets the other's mask, and equal nonzero groups override the masks
    /// (positive meet, negative don't). `off` turns its shapes off whatever the rest says: they meet nothing and no query
    /// finds them, until it is false again (Unity's Collider2D.enabled; a change of category or mask meanwhile keeps them off).
    /// `layered` has a pair of its shapes, where each category is one of Unity's 32 layers' bits, also meet as the game's
    /// own layer matrix says (UseLayerMatrix: Unity's Physics2D.IgnoreLayerCollision as the game runs)
    /// <para>Purr's component Box2D.CollisionFilter, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct CollisionFilter : global::PurrNet.Cheetah.IComponent
    {
        public long category;
        public long mask;
        public int group;
        public bool off;
        public bool layered;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// On a Part whose CollisionFilter is its body's (a host where the body has the layers, as Godot's, whose shapes have
    /// none): the step has it say what the body's entity's says. A part without this has a filter of its own.
    /// <para>Purr's component Box2D.FiltersAsBody, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct FiltersAsBody : global::PurrNet.Cheetah.IComponent
    {
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// A one-way platform (Unity's PlatformEffector2D): the entity's shapes are solid to a shape that touches them from
    /// within `arc` about their up, which is their body's up turned `angle` (both in radians, counterclockwise), edges
    /// included; one that comes at them from anywhere else passes through, and goes on passing through for as long as it
    /// still touches them, so a body that jumps up into a platform and falls back goes back down through it (Box2D keeps
    /// that of the touch, in the world's image). A touch within `sideArc` of their left or right, turned as their up, has
    /// no friction unless `sideFriction` and no bounce unless `sideBounce`. An arc of a whole turn is solid from everywhere.
    /// The shapes have it from the step it's given in; a shape already touching something takes it from that touch's end.
    /// `group`, where it isn't 0, has the shapes of every OneWay of one body with that number let another body through as one:
    /// while any shape of it passes through any of them, so do all of its shapes (Unity's Use One Way Grouping), from the step
    /// after the first passes
    /// <para>Purr's component Box2D.OneWay, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct OneWay : global::PurrNet.Cheetah.IComponent
    {
        public float angle;
        [global::PurrNet.Cheetah.Default(3.14159274f)] public float arc;
        public float sideArc;
        [global::PurrNet.Cheetah.Default(true)] public bool sideFriction;
        [global::PurrNet.Cheetah.Default(true)] public bool sideBounce;
        public int group;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// What a body weighs, of its own (Unity's Rigidbody2D.mass and inertia, set and read): Box2D works a body's mass out of
    /// its shapes' densities whenever a shape comes, goes or changes, or its type or locks do, and a Weight outlives that.
    /// Its center is its shapes' whatever its mass. Only an entity that needs one has one: one that has none weighs what its
    /// shapes do and pays nothing for it (Weigh, below MoveTargets, finds no row).
    /// <para>Purr's component Box2D.Weight, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Weight : global::PurrNet.Cheetah.IComponent
    {
        /// <summary>In kilograms. 0 (or less, or not a number): what its shapes weigh</summary>
        public float mass;
        /// <summary>
        /// About its center of mass, in kilogram square meters. 0 (or less, or not a number): its shapes', made as heavy as
        /// the body (a box of 1 kg set to weigh 4 turns as one of 4), or 1 where nothing solid weighs anything (a body of
        /// sensors alone, or of no shape that weighs), as Unity's 2D physics has it. None where its turn is locked
        /// </summary>
        public float inertia;
        /// <summary>
        /// Its shapes' inertia for each kilogram, in square meters, as the body is made (the Unity bake's): what's read of
        /// the inertia before Box2D has the body, its mass times this; 0, 1 whatever its mass
        /// </summary>
        public float inertiaPerKilogram;
        /// <summary>It weighs what its shapes do (Unity's Use Auto Mass), `mass` being what they did as it was made</summary>
        public bool automatic;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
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
    public partial struct Target : global::PurrNet.Cheetah.IComponent
    {
        public global::Unity.Mathematics.float2 position;
        /// <summary>In radians</summary>
        public float angle;
        /// <summary>`position` is where the body is to be</summary>
        public bool moves;
        /// <summary>`angle` is how it's to be turned</summary>
        public bool turns;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// The scale in the world an entity's shapes were sized by
    /// <para>Purr's component Box2D.MadeAt, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct MadeAt : global::PurrNet.Cheetah.IComponent
    {
        [global::PurrNet.Cheetah.Default(1f, 1f, 1f)] public global::Unity.Mathematics.float3 scale;
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Box2D's world. In a sharded world each shard keeps its own ([Native]) of
    /// the bodies it owns, and a body that goes to another shard is made there anew
    /// from its Body; the settings are the world's, as a game sets them.
    /// <para>Purr's singleton Box2D.Physics, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public partial struct Physics : global::PurrNet.Cheetah.ISingleton
    {
        public global::Unity.Mathematics.float2 gravity;
        public int substeps;
        /// <summary>How the world is tuned. Each is Box2D's own default, and a change is the next step's.</summary>
        public float contactStiffness;
        /// <summary>...and how little they spring back: under 1 they bounce</summary>
        public float contactDamping;
        /// <summary>The fastest bodies that overlap are pushed apart, in meters a second</summary>
        public float contactSpeed;
        /// <summary>Shapes with `bounce` only bounce when they meet faster than this</summary>
        public float bounceSpeed;
        /// <summary>Bodies that meet faster than this send Hit</summary>
        public float hitSpeed;
        /// <summary>Bodies at rest fall asleep, and cost nothing until something wakes them</summary>
        public bool sleeping;
        /// <summary>Made so far</summary>
        public int bodies;
        public int shapes;
        /// <summary>Which state `image` is, by all that was ever done to the world: what C's world is told apart by</summary>
        public long stamp;
        /// <summary>The image's bytes</summary>
        public int size;
        /// <summary>The last tick stepped the world: nothing awake and nothing done to it, and it doesn't</summary>
        public bool moved;
        /// <summary>Bodies whose entities were destroyed before this tick's step: their parts go too</summary>
        public int dropped;
        /// <summary>Box2D's whole state after the last step</summary>
        public global::System.Collections.Generic.List<byte> image;
        /// <summary>Bodies whose entities were destroyed, until the next step</summary>
        public global::System.Collections.Generic.List<long> gone;
        /// <summary>...and the shapes of parts whose entities were</summary>
        public global::System.Collections.Generic.List<long> shed;
        /// <summary>Each body's entity</summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> owners;
        /// <summary>...and each part's shape's</summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> parts;
        /// <summary>The sensors of each entity that has any</summary>
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.Sensors> sensors;
        public float historyDt;
        public float historyLimit;
        public int historyTick;
        public global::System.Collections.Generic.Dictionary<long, bool> selected;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box2D.Collider> pending;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Game.Box2D.HistoryFrame> history;
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> joints;
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.Fixtures> fixtures;
        public global::System.Collections.Generic.List<byte> topology;
        /// <summary>Entities changed, or came or went: what's Box2D's is looked over</summary>
        public bool topologyChanged;
        /// <summary>How many entities came to this shard or left it, as the last tick had it (purr_shard_moves_now)</summary>
        public long shardMoves;
        /// <summary>
        /// In a sharded world: Box2D's copies of other shards' bodies near this
        /// one's border, by entity, and whose each copy is (CopyBodies)
        /// </summary>
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.Copy> copies;
        /// <summary>
        /// In a sharded world: Box2D's copies of other shards' bodies near this
        /// one's border, by entity, and whose each copy is (CopyBodies)
        /// </summary>
        public global::System.Collections.Generic.Dictionary<long, global::PurrNet.Cheetah.Entity> copyOf;
        /// <summary>
        /// In a sharded world: Box2D's copies of other shards' bodies near this
        /// one's border, by entity, and whose each copy is (CopyBodies)
        /// </summary>
        public global::System.Collections.Generic.Dictionary<global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.CopyPart> copiedParts;
    }
}
namespace PurrNet.Cheetah.Game.SceneLoads
{
    public partial struct Scenes : global::PurrNet.Cheetah.ISingleton
    {
        public int current;
        public float loadedAt;
        public global::System.Collections.Generic.Dictionary<int, global::PurrNet.Cheetah.Entity> loaded;
        public global::PurrNet.PlayerID starter;
        public bool started;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // What reads each data struct from the schema's bytes (PurrTypes.Data)
    static unsafe class PurrGameData
    {
        internal static global::PurrNet.Cheetah.Game.Box2D.TouchPoint Read0(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.TouchPoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.TouchPoint.Value*)bytes;
            var into = had;
            into.other = new global::PurrNet.Cheetah.Entity(v->other.birth, v->other.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.otherPart = new global::PurrNet.Cheetah.Entity(v->otherPart.birth, v->otherPart.lineage);
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.separation = v->separation;
            into.impulse = v->impulse;
            return into;
        }

        internal static void Put0(in global::PurrNet.Cheetah.Game.Box2D.TouchPoint value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.other.birth, lineage = value.other.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.otherPart.birth, lineage = value.otherPart.lineage };
            *(global::UnityEngine.Vector2*)(into + 48) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.point);
            *(global::UnityEngine.Vector2*)(into + 56) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.normal);
            *(float*)(into + 64) = value.separation;
            *(float*)(into + 68) = value.impulse;
        }

        internal static bool Same0(in global::PurrNet.Cheetah.Game.Box2D.TouchPoint a, in global::PurrNet.Cheetah.Game.Box2D.TouchPoint b)
        {
            if (!(a.other == b.other)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.otherPart == b.otherPart)) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.separation.Equals(b.separation))) return false;
            if (!(a.impulse.Equals(b.impulse))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Touch Read1(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Touch had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Touch.Value*)bytes;
            var into = had;
            into.other = new global::PurrNet.Cheetah.Entity(v->other.birth, v->other.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.otherPart = new global::PurrNet.Cheetah.Entity(v->otherPart.birth, v->otherPart.lineage);
            into.layers = v->layers;
            into.sensor = v->sensor;
            return into;
        }

        internal static void Put1(in global::PurrNet.Cheetah.Game.Box2D.Touch value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.other.birth, lineage = value.other.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.otherPart.birth, lineage = value.otherPart.lineage };
            *(long*)(into + 48) = value.layers;
            *(bool*)(into + 56) = value.sensor;
        }

        internal static bool Same1(in global::PurrNet.Cheetah.Game.Box2D.Touch a, in global::PurrNet.Cheetah.Game.Box2D.Touch b)
        {
            if (!(a.other == b.other)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.otherPart == b.otherPart)) return false;
            if (!(a.layers.Equals(b.layers))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Separation Read2(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Separation had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Separation.Value*)bytes;
            var into = had;
            into.pointA = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->pointA);
            into.pointB = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->pointB);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.distance = v->distance;
            into.overlapped = v->overlapped;
            into.valid = v->valid;
            return into;
        }

        internal static void Put2(in global::PurrNet.Cheetah.Game.Box2D.Separation value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.pointA);
            *(global::UnityEngine.Vector2*)(into + 8) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.pointB);
            *(global::UnityEngine.Vector2*)(into + 16) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.normal);
            *(float*)(into + 24) = value.distance;
            *(bool*)(into + 28) = value.overlapped;
            *(bool*)(into + 29) = value.valid;
        }

        internal static bool Same2(in global::PurrNet.Cheetah.Game.Box2D.Separation a, in global::PurrNet.Cheetah.Game.Box2D.Separation b)
        {
            if (!(a.pointA.Equals(b.pointA))) return false;
            if (!(a.pointB.Equals(b.pointB))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.distance.Equals(b.distance))) return false;
            if (!(a.overlapped.Equals(b.overlapped))) return false;
            if (!(a.valid.Equals(b.valid))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.RayHit Read3(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.RayHit had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.RayHit.Value*)bytes;
            var into = had;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.fraction = v->fraction;
            return into;
        }

        internal static void Put3(in global::PurrNet.Cheetah.Game.Box2D.RayHit value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(global::UnityEngine.Vector2*)(into + 32) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.point);
            *(global::UnityEngine.Vector2*)(into + 40) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.normal);
            *(float*)(into + 48) = value.fraction;
        }

        internal static bool Same3(in global::PurrNet.Cheetah.Game.Box2D.RayHit a, in global::PurrNet.Cheetah.Game.Box2D.RayHit b)
        {
            if (!(a.entity == b.entity)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.fraction.Equals(b.fraction))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Sensors Read4(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Sensors had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Sensors.Value*)bytes;
            var into = had;
            into.shapes = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v->shapes.handle, (e0, p0, r0) => e0, into.shapes);
            return into;
        }

        internal static void Put4(in global::PurrNet.Cheetah.Game.Box2D.Sensors value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<long>(value.shapes);
        }

        internal static bool Same4(in global::PurrNet.Cheetah.Game.Box2D.Sensors a, in global::PurrNet.Cheetah.Game.Box2D.Sensors b)
        {
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.shapes, b.shapes, (x0, y0) => x0.Equals(y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Contact Read5(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Contact had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Contact.Value*)bytes;
            var into = had;
            into.a = v->a;
            into.b = v->b;
            into.shapeA = v->shapeA;
            into.shapeB = v->shapeB;
            into.began = v->began;
            into.sensor = v->sensor;
            return into;
        }

        internal static void Put5(in global::PurrNet.Cheetah.Game.Box2D.Contact value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.a;
            *(long*)(into + 8) = value.b;
            *(long*)(into + 16) = value.shapeA;
            *(long*)(into + 24) = value.shapeB;
            *(bool*)(into + 32) = value.began;
            *(bool*)(into + 33) = value.sensor;
        }

        internal static bool Same5(in global::PurrNet.Cheetah.Game.Box2D.Contact a, in global::PurrNet.Cheetah.Game.Box2D.Contact b)
        {
            if (!(a.a.Equals(b.a))) return false;
            if (!(a.b.Equals(b.b))) return false;
            if (!(a.shapeA.Equals(b.shapeA))) return false;
            if (!(a.shapeB.Equals(b.shapeB))) return false;
            if (!(a.began.Equals(b.began))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Contacted Read6(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Contacted had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Contacted.Value*)bytes;
            var into = had;
            into.other = v->other;
            into.shape = v->shape;
            into.otherShape = v->otherShape;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.separation = v->separation;
            into.impulse = v->impulse;
            return into;
        }

        internal static void Put6(in global::PurrNet.Cheetah.Game.Box2D.Contacted value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.other;
            *(long*)(into + 8) = value.shape;
            *(long*)(into + 16) = value.otherShape;
            *(global::UnityEngine.Vector2*)(into + 24) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.point);
            *(global::UnityEngine.Vector2*)(into + 32) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.normal);
            *(float*)(into + 40) = value.separation;
            *(float*)(into + 44) = value.impulse;
        }

        internal static bool Same6(in global::PurrNet.Cheetah.Game.Box2D.Contacted a, in global::PurrNet.Cheetah.Game.Box2D.Contacted b)
        {
            if (!(a.other.Equals(b.other))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.otherShape.Equals(b.otherShape))) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.separation.Equals(b.separation))) return false;
            if (!(a.impulse.Equals(b.impulse))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.TouchedShape Read7(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.TouchedShape had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.TouchedShape.Value*)bytes;
            var into = had;
            into.other = v->other;
            into.shape = v->shape;
            into.otherShape = v->otherShape;
            into.layers = v->layers;
            into.sensor = v->sensor;
            return into;
        }

        internal static void Put7(in global::PurrNet.Cheetah.Game.Box2D.TouchedShape value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.other;
            *(long*)(into + 8) = value.shape;
            *(long*)(into + 16) = value.otherShape;
            *(long*)(into + 24) = value.layers;
            *(bool*)(into + 32) = value.sensor;
        }

        internal static bool Same7(in global::PurrNet.Cheetah.Game.Box2D.TouchedShape a, in global::PurrNet.Cheetah.Game.Box2D.TouchedShape b)
        {
            if (!(a.other.Equals(b.other))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.otherShape.Equals(b.otherShape))) return false;
            if (!(a.layers.Equals(b.layers))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Blow Read8(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Blow had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Blow.Value*)bytes;
            var into = had;
            into.a = v->a;
            into.b = v->b;
            into.shapeA = v->shapeA;
            into.shapeB = v->shapeB;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.speed = v->speed;
            return into;
        }

        internal static void Put8(in global::PurrNet.Cheetah.Game.Box2D.Blow value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.a;
            *(long*)(into + 8) = value.b;
            *(long*)(into + 16) = value.shapeA;
            *(long*)(into + 24) = value.shapeB;
            *(global::UnityEngine.Vector2*)(into + 32) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.point);
            *(global::UnityEngine.Vector2*)(into + 40) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.normal);
            *(float*)(into + 48) = value.speed;
        }

        internal static bool Same8(in global::PurrNet.Cheetah.Game.Box2D.Blow a, in global::PurrNet.Cheetah.Game.Box2D.Blow b)
        {
            if (!(a.a.Equals(b.a))) return false;
            if (!(a.b.Equals(b.b))) return false;
            if (!(a.shapeA.Equals(b.shapeA))) return false;
            if (!(a.shapeB.Equals(b.shapeB))) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.speed.Equals(b.speed))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Met Read9(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Met had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Met.Value*)bytes;
            var into = had;
            into.body = v->body;
            into.shape = v->shape;
            into.point = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->point);
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.fraction = v->fraction;
            into.any = v->any;
            return into;
        }

        internal static void Put9(in global::PurrNet.Cheetah.Game.Box2D.Met value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.body;
            *(long*)(into + 8) = value.shape;
            *(global::UnityEngine.Vector2*)(into + 16) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.point);
            *(global::UnityEngine.Vector2*)(into + 24) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.normal);
            *(float*)(into + 32) = value.fraction;
            *(bool*)(into + 36) = value.any;
        }

        internal static bool Same9(in global::PurrNet.Cheetah.Game.Box2D.Met a, in global::PurrNet.Cheetah.Game.Box2D.Met b)
        {
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.point.Equals(b.point))) return false;
            if (!(a.normal.Equals(b.normal))) return false;
            if (!(a.fraction.Equals(b.fraction))) return false;
            if (!(a.any.Equals(b.any))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Copy Read10(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Copy had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Copy.Value*)bytes;
            var into = had;
            into.body = v->body;
            into.tick = v->tick;
            return into;
        }

        internal static void Put10(in global::PurrNet.Cheetah.Game.Box2D.Copy value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.body;
            *(int*)(into + 8) = value.tick;
        }

        internal static bool Same10(in global::PurrNet.Cheetah.Game.Box2D.Copy a, in global::PurrNet.Cheetah.Game.Box2D.Copy b)
        {
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.tick.Equals(b.tick))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Span Read11(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Span had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Span.Value*)bytes;
            var into = had;
            into.lo = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->lo);
            into.hi = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->hi);
            return into;
        }

        internal static void Put11(in global::PurrNet.Cheetah.Game.Box2D.Span value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.lo);
            *(global::UnityEngine.Vector2*)(into + 8) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.hi);
        }

        internal static bool Same11(in global::PurrNet.Cheetah.Game.Box2D.Span a, in global::PurrNet.Cheetah.Game.Box2D.Span b)
        {
            if (!(a.lo.Equals(b.lo))) return false;
            if (!(a.hi.Equals(b.hi))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.CopyPart Read12(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.CopyPart had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.CopyPart.Value*)bytes;
            var into = had;
            into.of = new global::PurrNet.Cheetah.Entity(v->of.birth, v->of.lineage);
            into.body = v->body;
            into.tick = v->tick;
            return into;
        }

        internal static void Put12(in global::PurrNet.Cheetah.Game.Box2D.CopyPart value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.of.birth, lineage = value.of.lineage };
            *(long*)(into + 16) = value.body;
            *(int*)(into + 24) = value.tick;
        }

        internal static bool Same12(in global::PurrNet.Cheetah.Game.Box2D.CopyPart a, in global::PurrNet.Cheetah.Game.Box2D.CopyPart b)
        {
            if (!(a.of == b.of)) return false;
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.tick.Equals(b.tick))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Collider Read13(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Collider had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value*)bytes;
            var into = had;
            into.body = v->body;
            into.shape = v->shape;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.part = new global::PurrNet.Cheetah.Entity(v->part.birth, v->part.lineage);
            into.snaps = v->snaps;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->position);
            into.angle = v->angle;
            into.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(packet, runner, v->points, 8, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(e0), into.points);
            into.count = v->count;
            into.radius = v->radius;
            into.sensor = v->sensor;
            into.kind = v->kind;
            into.category = v->category;
            into.mask = v->mask;
            into.group = v->group;
            return into;
        }

        internal static void Put13(in global::PurrNet.Cheetah.Game.Box2D.Collider value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.body;
            *(long*)(into + 8) = value.shape;
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.part.birth, lineage = value.part.lineage };
            *(int*)(into + 48) = value.snaps;
            *(global::UnityEngine.Vector2*)(into + 52) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.position);
            *(float*)(into + 60) = value.angle;
            writer.Array<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.points, (into + 64), 8, (e0, w0) => { var x0 = default(global::UnityEngine.Vector2); *(global::UnityEngine.Vector2*)(byte*)&x0 = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(e0); return x0; });
            *(int*)(into + 128) = value.count;
            *(float*)(into + 132) = value.radius;
            *(bool*)(into + 136) = value.sensor;
            *(int*)(into + 140) = value.kind;
            *(long*)(into + 144) = value.category;
            *(long*)(into + 152) = value.mask;
            *(int*)(into + 160) = value.group;
        }

        internal static bool Same13(in global::PurrNet.Cheetah.Game.Box2D.Collider a, in global::PurrNet.Cheetah.Game.Box2D.Collider b)
        {
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(a.entity == b.entity)) return false;
            if (!(a.part == b.part)) return false;
            if (!(a.snaps.Equals(b.snaps))) return false;
            if (!(a.position.Equals(b.position))) return false;
            if (!(a.angle.Equals(b.angle))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.Array(a.points, b.points, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(a.count.Equals(b.count))) return false;
            if (!(a.radius.Equals(b.radius))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            if (!(a.kind.Equals(b.kind))) return false;
            if (!(a.category.Equals(b.category))) return false;
            if (!(a.mask.Equals(b.mask))) return false;
            if (!(a.group.Equals(b.group))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.HistoryFrame Read14(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.HistoryFrame had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.HistoryFrame.Value*)bytes;
            var into = had;
            into.tick = v->tick;
            into.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value, global::PurrNet.Cheetah.Game.Box2D.Collider>(packet, runner, v->colliders.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read13((byte*)&e0, p0, r0, h0), into.colliders);
            return into;
        }

        internal static void Put14(in global::PurrNet.Cheetah.Game.Box2D.HistoryFrame value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = value.tick;
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Game.Box2D.Collider, global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value>(value.colliders, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put13(e0, (byte*)&x0, w0); return x0; });
        }

        internal static bool Same14(in global::PurrNet.Cheetah.Game.Box2D.HistoryFrame a, in global::PurrNet.Cheetah.Game.Box2D.HistoryFrame b)
        {
            if (!(a.tick.Equals(b.tick))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.colliders, b.colliders, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same13(x0, y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.SceneBounds Read15(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.SceneBounds had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.SceneBounds.Value*)bytes;
            var into = had;
            into.min = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->min);
            into.max = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->max);
            into.valid = v->valid;
            return into;
        }

        internal static void Put15(in global::PurrNet.Cheetah.Game.Box2D.SceneBounds value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.min);
            *(global::UnityEngine.Vector2*)(into + 8) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.max);
            *(bool*)(into + 16) = value.valid;
        }

        internal static bool Same15(in global::PurrNet.Cheetah.Game.Box2D.SceneBounds a, in global::PurrNet.Cheetah.Game.Box2D.SceneBounds b)
        {
            if (!(a.min.Equals(b.min))) return false;
            if (!(a.max.Equals(b.max))) return false;
            if (!(a.valid.Equals(b.valid))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.SceneNode Read16(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.SceneNode had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.Value*)bytes;
            var into = had;
            into.min = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->min);
            into.max = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->max);
            into.collider = v->collider;
            into.next = v->next;
            return into;
        }

        internal static void Put16(in global::PurrNet.Cheetah.Game.Box2D.SceneNode value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.min);
            *(global::UnityEngine.Vector2*)(into + 8) = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.max);
            *(int*)(into + 16) = value.collider;
            *(int*)(into + 20) = value.next;
        }

        internal static bool Same16(in global::PurrNet.Cheetah.Game.Box2D.SceneNode a, in global::PurrNet.Cheetah.Game.Box2D.SceneNode b)
        {
            if (!(a.min.Equals(b.min))) return false;
            if (!(a.max.Equals(b.max))) return false;
            if (!(a.collider.Equals(b.collider))) return false;
            if (!(a.next.Equals(b.next))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Query Read17(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Query had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Query.Value*)bytes;
            var into = had;
            into.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value, global::PurrNet.Cheetah.Game.Box2D.Collider>(packet, runner, v->colliders.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read13((byte*)&e0, p0, r0, h0), into.colliders);
            into.nodes = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.Value, global::PurrNet.Cheetah.Game.Box2D.SceneNode>(packet, runner, v->nodes.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read16((byte*)&e0, p0, r0, h0), into.nodes);
            return into;
        }

        internal static void Put17(in global::PurrNet.Cheetah.Game.Box2D.Query value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<global::PurrNet.Cheetah.Game.Box2D.Collider, global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value>(value.colliders, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put13(e0, (byte*)&x0, w0); return x0; });
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Game.Box2D.SceneNode, global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.Value>(value.nodes, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put16(e0, (byte*)&x0, w0); return x0; });
        }

        internal static bool Same17(in global::PurrNet.Cheetah.Game.Box2D.Query a, in global::PurrNet.Cheetah.Game.Box2D.Query b)
        {
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.colliders, b.colliders, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same13(x0, y0)))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.nodes, b.nodes, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same16(x0, y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.SceneHit Read18(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.SceneHit had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.SceneHit.Value*)bytes;
            var into = had;
            into.shape = v->shape;
            into.hit = global::PurrNet.Cheetah.Authoring.PurrGameData.Read3((byte*)&v->hit, packet, runner, into.hit);
            return into;
        }

        internal static void Put18(in global::PurrNet.Cheetah.Game.Box2D.SceneHit value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.shape;
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put3(value.hit, (into + 8), writer);
        }

        internal static bool Same18(in global::PurrNet.Cheetah.Game.Box2D.SceneHit a, in global::PurrNet.Cheetah.Game.Box2D.SceneHit b)
        {
            if (!(a.shape.Equals(b.shape))) return false;
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same3(a.hit, b.hit))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.SceneLeaf Read19(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.SceneLeaf had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.SceneLeaf.Value*)bytes;
            var into = had;
            into.bounds = global::PurrNet.Cheetah.Authoring.PurrGameData.Read15((byte*)&v->bounds, packet, runner, into.bounds);
            into.collider = v->collider;
            into.key = v->key;
            return into;
        }

        internal static void Put19(in global::PurrNet.Cheetah.Game.Box2D.SceneLeaf value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put15(value.bounds, (into + 0), writer);
            *(int*)(into + 20) = value.collider;
            *(float*)(into + 24) = value.key;
        }

        internal static bool Same19(in global::PurrNet.Cheetah.Game.Box2D.SceneLeaf a, in global::PurrNet.Cheetah.Game.Box2D.SceneLeaf b)
        {
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same15(a.bounds, b.bounds))) return false;
            if (!(a.collider.Equals(b.collider))) return false;
            if (!(a.key.Equals(b.key))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.SceneBranch Read20(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.SceneBranch had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.SceneBranch.Value*)bytes;
            var into = had;
            into.first = v->first;
            into.count = v->count;
            return into;
        }

        internal static void Put20(in global::PurrNet.Cheetah.Game.Box2D.SceneBranch value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = value.first;
            *(int*)(into + 4) = value.count;
        }

        internal static bool Same20(in global::PurrNet.Cheetah.Game.Box2D.SceneBranch a, in global::PurrNet.Cheetah.Game.Box2D.SceneBranch b)
        {
            if (!(a.first.Equals(b.first))) return false;
            if (!(a.count.Equals(b.count))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.FixtureKey Read21(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.FixtureKey had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.FixtureKey.Value*)bytes;
            var into = had;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.kind = v->kind;
            return into;
        }

        internal static void Put21(in global::PurrNet.Cheetah.Game.Box2D.FixtureKey value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            *(int*)(into + 16) = value.kind;
        }

        internal static bool Same21(in global::PurrNet.Cheetah.Game.Box2D.FixtureKey a, in global::PurrNet.Cheetah.Game.Box2D.FixtureKey b)
        {
            if (!(a.entity == b.entity)) return false;
            if (!(a.kind.Equals(b.kind))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.FixtureState Read22(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.FixtureState had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.FixtureState.Value*)bytes;
            var into = had;
            into.id = v->id;
            into.body = v->body;
            into.signature = v->signature;
            into.kind = v->kind;
            return into;
        }

        internal static void Put22(in global::PurrNet.Cheetah.Game.Box2D.FixtureState value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.id;
            *(long*)(into + 8) = value.body;
            *(long*)(into + 16) = value.signature;
            *(int*)(into + 24) = value.kind;
        }

        internal static bool Same22(in global::PurrNet.Cheetah.Game.Box2D.FixtureState a, in global::PurrNet.Cheetah.Game.Box2D.FixtureState b)
        {
            if (!(a.id.Equals(b.id))) return false;
            if (!(a.body.Equals(b.body))) return false;
            if (!(a.signature.Equals(b.signature))) return false;
            if (!(a.kind.Equals(b.kind))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Fixture Read23(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Fixture had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Fixture.Value*)bytes;
            var into = had;
            into.state = global::PurrNet.Cheetah.Authoring.PurrGameData.Read22((byte*)&v->state, packet, runner, into.state);
            into.shapes = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v->shapes.handle, (e0, p0, r0) => e0, into.shapes);
            into.source = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->source.handle, (e0, p0, r0) => e0, into.source);
            return into;
        }

        internal static void Put23(in global::PurrNet.Cheetah.Game.Box2D.Fixture value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put22(value.state, (into + 0), writer);
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 32) = writer.List<long>(value.shapes);
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 40) = writer.List<byte>(value.source);
        }

        internal static bool Same23(in global::PurrNet.Cheetah.Game.Box2D.Fixture a, in global::PurrNet.Cheetah.Game.Box2D.Fixture b)
        {
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same22(a.state, b.state))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.shapes, b.shapes, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.source, b.source, (x0, y0) => x0.Equals(y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Hull Read24(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Hull had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Hull.Value*)bytes;
            var into = had;
            into.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(packet, runner, v->points, 8, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(e0), into.points);
            into.count = v->count;
            into.radius = v->radius;
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            return into;
        }

        internal static void Put24(in global::PurrNet.Cheetah.Game.Box2D.Hull value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            writer.Array<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(value.points, (into + 0), 8, (e0, w0) => { var x0 = default(global::UnityEngine.Vector2); *(global::UnityEngine.Vector2*)(byte*)&x0 = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::Unity.Mathematics.float2, global::UnityEngine.Vector2>(e0); return x0; });
            *(int*)(into + 64) = value.count;
            *(float*)(into + 68) = value.radius;
            *(float*)(into + 72) = value.density;
            *(float*)(into + 76) = value.friction;
            *(float*)(into + 80) = value.bounce;
            *(bool*)(into + 84) = value.sensor;
            *(bool*)(into + 85) = value.off;
        }

        internal static bool Same24(in global::PurrNet.Cheetah.Game.Box2D.Hull a, in global::PurrNet.Cheetah.Game.Box2D.Hull b)
        {
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.Array(a.points, b.points, (x0, y0) => x0.Equals(y0)))) return false;
            if (!(a.count.Equals(b.count))) return false;
            if (!(a.radius.Equals(b.radius))) return false;
            if (!(a.density.Equals(b.density))) return false;
            if (!(a.friction.Equals(b.friction))) return false;
            if (!(a.bounce.Equals(b.bounce))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            if (!(a.off.Equals(b.off))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Fixtures Read25(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Fixtures had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Fixtures.Value*)bytes;
            var into = had;
            into.shapes = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Fixture.Value, global::PurrNet.Cheetah.Game.Box2D.Fixture>(packet, runner, v->shapes.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read23((byte*)&e0, p0, r0, h0), into.shapes);
            return into;
        }

        internal static void Put25(in global::PurrNet.Cheetah.Game.Box2D.Fixtures value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<global::PurrNet.Cheetah.Game.Box2D.Fixture, global::PurrNet.Cheetah.Authoring.Box2D.Fixture.Value>(value.shapes, (e0, w0) => { var x0 = default(global::PurrNet.Cheetah.Authoring.Box2D.Fixture.Value); global::PurrNet.Cheetah.Authoring.PurrGameData.Put23(e0, (byte*)&x0, w0); return x0; });
        }

        internal static bool Same25(in global::PurrNet.Cheetah.Game.Box2D.Fixtures a, in global::PurrNet.Cheetah.Game.Box2D.Fixtures b)
        {
            if (!(global::PurrNet.Cheetah.Unity.PurrSame.List(a.shapes, b.shapes, (x0, y0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Same23(x0, y0)))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.QueryFilter Read26(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.QueryFilter had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.QueryFilter.Value*)bytes;
            var into = had;
            into.category = v->category;
            into.mask = v->mask;
            into.oneWay = v->oneWay;
            return into;
        }

        internal static void Put26(in global::PurrNet.Cheetah.Game.Box2D.QueryFilter value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = value.category;
            *(long*)(into + 8) = value.mask;
            *(bool*)(into + 16) = value.oneWay;
        }

        internal static bool Same26(in global::PurrNet.Cheetah.Game.Box2D.QueryFilter a, in global::PurrNet.Cheetah.Game.Box2D.QueryFilter b)
        {
            if (!(a.category.Equals(b.category))) return false;
            if (!(a.mask.Equals(b.mask))) return false;
            if (!(a.oneWay.Equals(b.oneWay))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.IgnoredPair Read27(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.IgnoredPair had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.IgnoredPair.Value*)bytes;
            var into = had;
            into.a = new global::PurrNet.Cheetah.Entity(v->a.birth, v->a.lineage);
            into.b = new global::PurrNet.Cheetah.Entity(v->b.birth, v->b.lineage);
            return into;
        }

        internal static void Put27(in global::PurrNet.Cheetah.Game.Box2D.IgnoredPair value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.a.birth, lineage = value.a.lineage };
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.b.birth, lineage = value.b.lineage };
        }

        internal static bool Same27(in global::PurrNet.Cheetah.Game.Box2D.IgnoredPair a, in global::PurrNet.Cheetah.Game.Box2D.IgnoredPair b)
        {
            if (!(a.a == b.a)) return false;
            if (!(a.b == b.b)) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.FixtureChange Read28(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.FixtureChange had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.FixtureChange.Value*)bytes;
            var into = had;
            into.entity = new global::PurrNet.Cheetah.Entity(v->entity.birth, v->entity.lineage);
            into.state = global::PurrNet.Cheetah.Authoring.PurrGameData.Read22((byte*)&v->state, packet, runner, into.state);
            into.kind = v->kind;
            into.sensor = v->sensor;
            return into;
        }

        internal static void Put28(in global::PurrNet.Cheetah.Game.Box2D.FixtureChange value, byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = new global::PurrNet.Cheetah.Unity.PurrEntityId { birth = value.entity.birth, lineage = value.entity.lineage };
            global::PurrNet.Cheetah.Authoring.PurrGameData.Put22(value.state, (into + 16), writer);
            *(int*)(into + 48) = value.kind;
            *(bool*)(into + 52) = value.sensor;
        }

        internal static bool Same28(in global::PurrNet.Cheetah.Game.Box2D.FixtureChange a, in global::PurrNet.Cheetah.Game.Box2D.FixtureChange b)
        {
            if (!(a.entity == b.entity)) return false;
            if (!(global::PurrNet.Cheetah.Authoring.PurrGameData.Same22(a.state, b.state))) return false;
            if (!(a.kind.Equals(b.kind))) return false;
            if (!(a.sensor.Equals(b.sensor))) return false;
            return true;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Body Read29(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Body had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Body.Value*)bytes;
            var into = had;
            into.id = v->id;
            into.type = v->type;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->position);
            into.angle = v->angle;
            into.velocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->velocity);
            into.spin = v->spin;
            into.impulse = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->impulse);
            into.turn = v->turn;
            into.gravityScale = v->gravityScale;
            into.linearDamping = v->linearDamping;
            into.angularDamping = v->angularDamping;
            into.sleepSpeed = v->sleepSpeed;
            into.stepPosition = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->stepPosition);
            into.stepAngle = v->stepAngle;
            into.stepVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->stepVelocity);
            into.stepSpin = v->stepSpin;
            into.fixedRotation = v->fixedRotation;
            into.bullet = v->bullet;
            into.asleep = v->asleep;
            into.stepAsleep = v->stepAsleep;
            into.rewind = v->rewind;
            into.lockPositionX = v->lockPositionX;
            into.lockPositionY = v->lockPositionY;
            into.paused = v->paused;
            into.stepSleepTime = v->stepSleepTime;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Box Read30(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Box had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Box.Value*)bytes;
            var into = had;
            into.size = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->size);
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->offset);
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Circle Read31(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Circle had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Circle.Value*)bytes;
            var into = had;
            into.radius = v->radius;
            into.offset = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->offset);
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Part Read32(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Part had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Part.Value*)bytes;
            var into = had;
            into.of = new global::PurrNet.Cheetah.Entity(v->of.birth, v->of.lineage);
            into.box = v->box;
            into.circle = v->circle;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.BoxMade Read33(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.BoxMade had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.BoxMade.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.CircleMade Read34(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.CircleMade had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.CircleMade.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.ColliderOnly Read35(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.ColliderOnly had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.ColliderOnly.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.OwnBody Read36(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.OwnBody had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.OwnBody.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Off Read37(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Off had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Off.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.PartOff Read38(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.PartOff had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.PartOff.Value*)bytes;
            var into = had;
            into.shapes = v->shapes;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Joint Read39(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Joint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Box2DJoint.Value*)bytes;
            var into = had;
            into.a = new global::PurrNet.Cheetah.Entity(v->a.birth, v->a.lineage);
            into.b = new global::PurrNet.Cheetah.Entity(v->b.birth, v->b.lineage);
            into.anchorA = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->anchorA);
            into.anchorB = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->anchorB);
            into.angleA = v->angleA;
            into.angleB = v->angleB;
            into.constraintHertz = v->constraintHertz;
            into.constraintDampingRatio = v->constraintDampingRatio;
            into.enabled = v->enabled;
            into.collideConnected = v->collideConnected;
            into.id = v->id;
            into.force = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->force);
            into.torque = v->torque;
            into.configuration = v->configuration;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.DistanceJoint Read40(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.DistanceJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.DistanceJoint.Value*)bytes;
            var into = had;
            into.length = v->length;
            into.lowerSpringForce = v->lowerSpringForce;
            into.upperSpringForce = v->upperSpringForce;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.minLength = v->minLength;
            into.maxLength = v->maxLength;
            into.maxMotorForce = v->maxMotorForce;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.MotorJoint Read41(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.MotorJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.MotorJoint.Value*)bytes;
            var into = had;
            into.linearVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->linearVelocity);
            into.angularVelocity = v->angularVelocity;
            into.maxVelocityForce = v->maxVelocityForce;
            into.maxVelocityTorque = v->maxVelocityTorque;
            into.linearHertz = v->linearHertz;
            into.linearDampingRatio = v->linearDampingRatio;
            into.maxSpringForce = v->maxSpringForce;
            into.angularHertz = v->angularHertz;
            into.angularDampingRatio = v->angularDampingRatio;
            into.maxSpringTorque = v->maxSpringTorque;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.FilterJoint Read42(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.FilterJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.FilterJoint.Value*)bytes;
            var into = had;
            into.enabled = v->enabled;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.PrismaticJoint Read43(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.PrismaticJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.PrismaticJoint.Value*)bytes;
            var into = had;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.targetTranslation = v->targetTranslation;
            into.lowerTranslation = v->lowerTranslation;
            into.upperTranslation = v->upperTranslation;
            into.maxMotorForce = v->maxMotorForce;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.RevoluteJoint Read44(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.RevoluteJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.RevoluteJoint.Value*)bytes;
            var into = had;
            into.targetAngle = v->targetAngle;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.lowerAngle = v->lowerAngle;
            into.upperAngle = v->upperAngle;
            into.maxMotorTorque = v->maxMotorTorque;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.WeldJoint Read45(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.WeldJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.WeldJoint.Value*)bytes;
            var into = had;
            into.linearHertz = v->linearHertz;
            into.angularHertz = v->angularHertz;
            into.linearDampingRatio = v->linearDampingRatio;
            into.angularDampingRatio = v->angularDampingRatio;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Breakable Read46(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Breakable had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Breakable.Value*)bytes;
            var into = had;
            into.breakForce = v->breakForce;
            into.breakTorque = v->breakTorque;
            into.disable = v->disable;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.WheelJoint Read47(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.WheelJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.WheelJoint.Value*)bytes;
            var into = had;
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.lowerTranslation = v->lowerTranslation;
            into.upperTranslation = v->upperTranslation;
            into.maxMotorTorque = v->maxMotorTorque;
            into.motorSpeed = v->motorSpeed;
            into.enableSpring = v->enableSpring;
            into.enableLimit = v->enableLimit;
            into.enableMotor = v->enableMotor;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.MoverJoint Read48(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.MoverJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.MoverJoint.Value*)bytes;
            var into = had;
            into.linearVelocity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->linearVelocity);
            into.maxVelocityForce = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->maxVelocityForce);
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.PogoJoint Read49(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.PogoJoint had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.PogoJoint.Value*)bytes;
            var into = had;
            into.normal = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->normal);
            into.hertz = v->hertz;
            into.dampingRatio = v->dampingRatio;
            into.restLength = v->restLength;
            into.maxTensionForce = v->maxTensionForce;
            into.maxCompressionForce = v->maxCompressionForce;
            into.impulse = v->impulse;
            into.velocity = v->velocity;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Capsule Read50(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Capsule had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Capsule.Value*)bytes;
            var into = had;
            into.a = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->a);
            into.b = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->b);
            into.radius = v->radius;
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Polygon Read51(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Polygon had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Polygon.Value*)bytes;
            var into = had;
            into.points = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(packet, runner, v->points.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(e0), into.points);
            into.radius = v->radius;
            into.density = v->density;
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Segment Read52(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Segment had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Segment.Value*)bytes;
            var into = had;
            into.a = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->a);
            into.b = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->b);
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.sensor = v->sensor;
            into.off = v->off;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Chain Read53(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Chain had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Chain.Value*)bytes;
            var into = had;
            into.points = global::PurrNet.Cheetah.Unity.PurrRead.List<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(packet, runner, v->points.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(e0), into.points);
            into.friction = v->friction;
            into.bounce = v->bounce;
            into.loop = v->loop;
            into.off = v->off;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.CollisionFilter Read54(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.CollisionFilter had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.CollisionFilter.Value*)bytes;
            var into = had;
            into.category = v->category;
            into.mask = v->mask;
            into.group = v->group;
            into.off = v->off;
            into.layered = v->layered;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.FiltersAsBody Read55(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.FiltersAsBody had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.FiltersAsBody.Value*)bytes;
            var into = had;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.OneWay Read56(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.OneWay had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.OneWay.Value*)bytes;
            var into = had;
            into.angle = v->angle;
            into.arc = v->arc;
            into.sideArc = v->sideArc;
            into.sideFriction = v->sideFriction;
            into.sideBounce = v->sideBounce;
            into.group = v->group;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Weight Read57(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Weight had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Weight.Value*)bytes;
            var into = had;
            into.mass = v->mass;
            into.inertia = v->inertia;
            into.inertiaPerKilogram = v->inertiaPerKilogram;
            into.automatic = v->automatic;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Target Read58(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Target had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Target.Value*)bytes;
            var into = had;
            into.position = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->position);
            into.angle = v->angle;
            into.moves = v->moves;
            into.turns = v->turns;
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.MadeAt Read59(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.MadeAt had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.MadeAt.Value*)bytes;
            var into = had;
            into.scale = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector3, global::Unity.Mathematics.float3>(v->scale);
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.Box2D.Physics Read60(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.Box2D.Physics had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.Box2D.Physics.Value*)bytes;
            var into = had;
            into.gravity = global::PurrNet.Cheetah.Unity.PurrConvert.Bits<global::UnityEngine.Vector2, global::Unity.Mathematics.float2>(v->gravity);
            into.substeps = v->substeps;
            into.contactStiffness = v->contactStiffness;
            into.contactDamping = v->contactDamping;
            into.contactSpeed = v->contactSpeed;
            into.bounceSpeed = v->bounceSpeed;
            into.hitSpeed = v->hitSpeed;
            into.sleeping = v->sleeping;
            into.bodies = v->bodies;
            into.shapes = v->shapes;
            into.stamp = v->stamp;
            into.size = v->size;
            into.moved = v->moved;
            into.dropped = v->dropped;
            into.image = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->image.handle, (e0, p0, r0) => e0, into.image);
            into.gone = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v->gone.handle, (e0, p0, r0) => e0, into.gone);
            into.shed = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v->shed.handle, (e0, p0, r0) => e0, into.shed);
            into.owners = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->owners.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.owners);
            into.parts = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->parts.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.parts);
            into.sensors = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box2D.Sensors.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.Sensors>(packet, runner, v->sensors.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read4((byte*)&e0, p0, r0, h0), into.sensors);
            into.historyDt = v->historyDt;
            into.historyLimit = v->historyLimit;
            into.historyTick = v->historyTick;
            into.selected = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, bool, long, bool>(packet, runner, v->selected.handle, (k0, p0, r0) => k0, (e0, p0, r0) => e0, into.selected);
            into.pending = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value, global::PurrNet.Cheetah.Game.Box2D.Collider>(packet, runner, v->pending.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read13((byte*)&e0, p0, r0, h0), into.pending);
            into.history = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.HistoryFrame.Value, global::PurrNet.Cheetah.Game.Box2D.HistoryFrame>(packet, runner, v->history.handle, (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read14((byte*)&e0, p0, r0, h0), into.history);
            into.joints = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->joints.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.joints);
            into.fixtures = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box2D.Fixtures.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.Fixtures>(packet, runner, v->fixtures.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read25((byte*)&e0, p0, r0, h0), into.fixtures);
            into.topology = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v->topology.handle, (e0, p0, r0) => e0, into.topology);
            into.topologyChanged = v->topologyChanged;
            into.shardMoves = v->shardMoves;
            into.copies = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box2D.Copy.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.Copy>(packet, runner, v->copies.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read10((byte*)&e0, p0, r0, h0), into.copies);
            into.copyOf = global::PurrNet.Cheetah.Unity.PurrRead.Map<long, global::PurrNet.Cheetah.Unity.PurrEntityId, long, global::PurrNet.Cheetah.Entity>(packet, runner, v->copyOf.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.copyOf);
            into.copiedParts = global::PurrNet.Cheetah.Unity.PurrRead.Map<global::PurrNet.Cheetah.Unity.PurrEntityId, global::PurrNet.Cheetah.Authoring.Box2D.CopyPart.Value, global::PurrNet.Cheetah.Entity, global::PurrNet.Cheetah.Game.Box2D.CopyPart>(packet, runner, v->copiedParts.handle, (k0, p0, r0, hk0) => new global::PurrNet.Cheetah.Entity(k0.birth, k0.lineage), (e0, p0, r0, h0) => global::PurrNet.Cheetah.Authoring.PurrGameData.Read12((byte*)&e0, p0, r0, h0), into.copiedParts);
            return into;
        }

        internal static global::PurrNet.Cheetah.Game.SceneLoads.Scenes Read61(byte* bytes, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, global::PurrNet.Cheetah.Game.SceneLoads.Scenes had)
        {
            var v = (global::PurrNet.Cheetah.Authoring.SceneLoads.Scenes.Value*)bytes;
            var into = had;
            into.current = v->current;
            into.loadedAt = v->loadedAt;
            into.loaded = global::PurrNet.Cheetah.Unity.PurrRead.Map<int, global::PurrNet.Cheetah.Unity.PurrEntityId, int, global::PurrNet.Cheetah.Entity>(packet, runner, v->loaded.handle, (k0, p0, r0) => k0, (e0, p0, r0) => new global::PurrNet.Cheetah.Entity(e0.birth, e0.lineage), into.loaded);
            into.starter = global::PurrNet.Cheetah.Unity.PurrConvert.Player(v->starter, runner);
            into.started = v->started;
            return into;
        }

    }
}
