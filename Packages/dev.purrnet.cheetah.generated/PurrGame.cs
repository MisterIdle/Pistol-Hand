// Packages/dev.purrnet.cheetah.generated is purr's: purr unity writes it of the game's types, and an edit here
// doesn't last. Where it doesn't compile after dev.purrnet.cheetah or purr changed, run
// `purr unity Assets -o Library/Purr --assets Assets` in the project's folder, with a purr built from the
// package's sources: it writes the folder again. Deleting the folder does too, where the project compiles without it.
#pragma warning disable
[assembly: global::UnityEngine.Scripting.AlwaysLinkAssembly]
namespace PurrNet.Cheetah.Game
{
    // What this game's C# was made from: a game of other types isn't read by it.
    public static class PurrGameSchema
    {
        public static string Hash => "A3F3907D0050DFB8";
        public const string Game = "";
        public static readonly string[] Scenes = {  };
        public static readonly string[] Prefabs = {  };
    }

    // The game's components, singletons and events as the package's classes, for the runner to read their values into
    static unsafe class PurrGameTypes
    {
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Owner", typeof(global::PurrNet.Cheetah.Authoring.Owner));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Body", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Body));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Box", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Box));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Circle", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Circle));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Part", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Part));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.BoxMade", typeof(global::PurrNet.Cheetah.Authoring.Box2D.BoxMade));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.CircleMade", typeof(global::PurrNet.Cheetah.Authoring.Box2D.CircleMade));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.ColliderOnly", typeof(global::PurrNet.Cheetah.Authoring.Box2D.ColliderOnly));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.OwnBody", typeof(global::PurrNet.Cheetah.Authoring.Box2D.OwnBody));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Off", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Off));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.PartOff", typeof(global::PurrNet.Cheetah.Authoring.Box2D.PartOff));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Joint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Box2DJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.DistanceJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.DistanceJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.MotorJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.MotorJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.FilterJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.FilterJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.PrismaticJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.PrismaticJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.RevoluteJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.RevoluteJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.WeldJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.WeldJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Breakable", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Breakable));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.WheelJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.WheelJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.MoverJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.MoverJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.PogoJoint", typeof(global::PurrNet.Cheetah.Authoring.Box2D.PogoJoint));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Capsule", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Capsule));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Polygon", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Polygon));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Segment", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Segment));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Chain", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Chain));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.CollisionFilter", typeof(global::PurrNet.Cheetah.Authoring.Box2D.CollisionFilter));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.FiltersAsBody", typeof(global::PurrNet.Cheetah.Authoring.Box2D.FiltersAsBody));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.OneWay", typeof(global::PurrNet.Cheetah.Authoring.Box2D.OneWay));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Weight", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Weight));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Target", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Target));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.MadeAt", typeof(global::PurrNet.Cheetah.Authoring.Box2D.MadeAt));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.LeftAt", typeof(global::PurrNet.Cheetah.Authoring.Box2D.LeftAt));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "UnityColliderPart", typeof(global::PurrNet.Cheetah.Authoring.UnityColliderPart));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "purr_far", typeof(global::PurrNet.Cheetah.Authoring.purr_far));
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Time", typeof(global::PurrNet.Cheetah.Authoring.Time), () => new global::PurrNet.Cheetah.Authoring.Time());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Physics", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Physics), () => new global::PurrNet.Cheetah.Authoring.Box2D.Physics());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "SceneLoads.Scenes", typeof(global::PurrNet.Cheetah.Authoring.SceneLoads.Scenes), () => new global::PurrNet.Cheetah.Authoring.SceneLoads.Scenes());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrEmbedPlayers", typeof(global::PurrNet.Cheetah.Authoring.PurrEmbedPlayers), () => new global::PurrNet.Cheetah.Authoring.PurrEmbedPlayers());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Spawned", typeof(global::PurrNet.Cheetah.Authoring.Spawned), () => new global::PurrNet.Cheetah.Authoring.Spawned());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Touched", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Touched), () => new global::PurrNet.Cheetah.Authoring.Box2D.Touched());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Parted", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Parted), () => new global::PurrNet.Cheetah.Authoring.Box2D.Parted());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "Box2D.Hit", typeof(global::PurrNet.Cheetah.Authoring.Box2D.Hit), () => new global::PurrNet.Cheetah.Authoring.Box2D.Hit());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrShown_Assembly_CSharp", typeof(global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp), () => new global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrShown_Assembly_CSharp_bool", typeof(global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_bool), () => new global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_bool());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrShown_Assembly_CSharp_float3_int", typeof(global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_float3_int), () => new global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_float3_int());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrShown_Assembly_CSharp_int", typeof(global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_int), () => new global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_int());
            global::PurrNet.Cheetah.Unity.PurrTypes.Register(PurrGameSchema.Hash, "PurrShown_Assembly_CSharp_int_int", typeof(global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_int_int), () => new global::PurrNet.Cheetah.Authoring.PurrShown_Assembly_CSharp_int_int());
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.TouchPoint>("Box2D.TouchPoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read0);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Touch>("Box2D.Touch", global::PurrNet.Cheetah.Authoring.PurrGameData.Read1);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Separation>("Box2D.Separation", global::PurrNet.Cheetah.Authoring.PurrGameData.Read2);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.RayHit>("Box2D.RayHit", global::PurrNet.Cheetah.Authoring.PurrGameData.Read3);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Sensors>("Box2D.Sensors", global::PurrNet.Cheetah.Authoring.PurrGameData.Read4);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Contact>("Box2D.Contact", global::PurrNet.Cheetah.Authoring.PurrGameData.Read5);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Contacted>("Box2D.Contacted", global::PurrNet.Cheetah.Authoring.PurrGameData.Read6);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.TouchedShape>("Box2D.TouchedShape", global::PurrNet.Cheetah.Authoring.PurrGameData.Read7);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Blow>("Box2D.Blow", global::PurrNet.Cheetah.Authoring.PurrGameData.Read8);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Met>("Box2D.Met", global::PurrNet.Cheetah.Authoring.PurrGameData.Read9);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Copy>("Box2D.Copy", global::PurrNet.Cheetah.Authoring.PurrGameData.Read10);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Span>("Box2D.Span", global::PurrNet.Cheetah.Authoring.PurrGameData.Read11);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.CopyPart>("Box2D.CopyPart", global::PurrNet.Cheetah.Authoring.PurrGameData.Read12);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Collider>("Box2D.Collider", global::PurrNet.Cheetah.Authoring.PurrGameData.Read13);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.HistoryFrame>("Box2D.HistoryFrame", global::PurrNet.Cheetah.Authoring.PurrGameData.Read14);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.SceneBounds>("Box2D.SceneBounds", global::PurrNet.Cheetah.Authoring.PurrGameData.Read15);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.SceneNode>("Box2D.SceneNode", global::PurrNet.Cheetah.Authoring.PurrGameData.Read16);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Query>("Box2D.Query", global::PurrNet.Cheetah.Authoring.PurrGameData.Read17);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.SceneHit>("Box2D.SceneHit", global::PurrNet.Cheetah.Authoring.PurrGameData.Read18);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.SceneLeaf>("Box2D.SceneLeaf", global::PurrNet.Cheetah.Authoring.PurrGameData.Read19);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.SceneBranch>("Box2D.SceneBranch", global::PurrNet.Cheetah.Authoring.PurrGameData.Read20);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.FixtureKey>("Box2D.FixtureKey", global::PurrNet.Cheetah.Authoring.PurrGameData.Read21);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.FixtureState>("Box2D.FixtureState", global::PurrNet.Cheetah.Authoring.PurrGameData.Read22);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Fixture>("Box2D.Fixture", global::PurrNet.Cheetah.Authoring.PurrGameData.Read23);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Hull>("Box2D.Hull", global::PurrNet.Cheetah.Authoring.PurrGameData.Read24);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Fixtures>("Box2D.Fixtures", global::PurrNet.Cheetah.Authoring.PurrGameData.Read25);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.QueryFilter>("Box2D.QueryFilter", global::PurrNet.Cheetah.Authoring.PurrGameData.Read26);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.IgnoredPair>("Box2D.IgnoredPair", global::PurrNet.Cheetah.Authoring.PurrGameData.Read27);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.FixtureChange>("Box2D.FixtureChange", global::PurrNet.Cheetah.Authoring.PurrGameData.Read28);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Body>("Box2D.Body", global::PurrNet.Cheetah.Authoring.PurrGameData.Read29);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Box>("Box2D.Box", global::PurrNet.Cheetah.Authoring.PurrGameData.Read30);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Circle>("Box2D.Circle", global::PurrNet.Cheetah.Authoring.PurrGameData.Read31);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Part>("Box2D.Part", global::PurrNet.Cheetah.Authoring.PurrGameData.Read32);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.BoxMade>("Box2D.BoxMade", global::PurrNet.Cheetah.Authoring.PurrGameData.Read33);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.CircleMade>("Box2D.CircleMade", global::PurrNet.Cheetah.Authoring.PurrGameData.Read34);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.ColliderOnly>("Box2D.ColliderOnly", global::PurrNet.Cheetah.Authoring.PurrGameData.Read35);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.OwnBody>("Box2D.OwnBody", global::PurrNet.Cheetah.Authoring.PurrGameData.Read36);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Off>("Box2D.Off", global::PurrNet.Cheetah.Authoring.PurrGameData.Read37);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.PartOff>("Box2D.PartOff", global::PurrNet.Cheetah.Authoring.PurrGameData.Read38);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Joint>("Box2D.Joint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read39);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.DistanceJoint>("Box2D.DistanceJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read40);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.MotorJoint>("Box2D.MotorJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read41);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.FilterJoint>("Box2D.FilterJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read42);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.PrismaticJoint>("Box2D.PrismaticJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read43);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.RevoluteJoint>("Box2D.RevoluteJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read44);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.WeldJoint>("Box2D.WeldJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read45);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Breakable>("Box2D.Breakable", global::PurrNet.Cheetah.Authoring.PurrGameData.Read46);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.WheelJoint>("Box2D.WheelJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read47);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.MoverJoint>("Box2D.MoverJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read48);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.PogoJoint>("Box2D.PogoJoint", global::PurrNet.Cheetah.Authoring.PurrGameData.Read49);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Capsule>("Box2D.Capsule", global::PurrNet.Cheetah.Authoring.PurrGameData.Read50);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Polygon>("Box2D.Polygon", global::PurrNet.Cheetah.Authoring.PurrGameData.Read51);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Segment>("Box2D.Segment", global::PurrNet.Cheetah.Authoring.PurrGameData.Read52);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Chain>("Box2D.Chain", global::PurrNet.Cheetah.Authoring.PurrGameData.Read53);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.CollisionFilter>("Box2D.CollisionFilter", global::PurrNet.Cheetah.Authoring.PurrGameData.Read54);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.FiltersAsBody>("Box2D.FiltersAsBody", global::PurrNet.Cheetah.Authoring.PurrGameData.Read55);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.OneWay>("Box2D.OneWay", global::PurrNet.Cheetah.Authoring.PurrGameData.Read56);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Weight>("Box2D.Weight", global::PurrNet.Cheetah.Authoring.PurrGameData.Read57);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Target>("Box2D.Target", global::PurrNet.Cheetah.Authoring.PurrGameData.Read58);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.MadeAt>("Box2D.MadeAt", global::PurrNet.Cheetah.Authoring.PurrGameData.Read59);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.Box2D.Physics>("Box2D.Physics", global::PurrNet.Cheetah.Authoring.PurrGameData.Read60);
            global::PurrNet.Cheetah.Unity.PurrTypes.Data<global::PurrNet.Cheetah.Game.SceneLoads.Scenes>("SceneLoads.Scenes", global::PurrNet.Cheetah.Authoring.PurrGameData.Read61);
        }
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum Prediction : int
    {
        Rollback = 0,
        Delay = 1,
        Owned = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum IOError : int
    {
        None = 0,
        NotFound = 1,
        AlreadyExists = 2,
        AccessDenied = 3,
        InvalidPath = 4,
        NotDirectory = 5,
        DirectoryNotEmpty = 6,
        OutOfSpace = 7,
        StorageUnavailable = 8,
        InvalidData = 9,
        Failed = 10,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum SessionState : int
    {
        Offline = 0,
        Connecting = 1,
        Connected = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum DisconnectReason : int
    {
        Left = 0,
        TimedOut = 1,
        WrongBuild = 2,
        ServerLeft = 3,
        Failed = 4,
        Ended = 5,
        Kicked = 6,
        Banned = 7,
        Full = 8,
        Closed = 9,
        Denied = 10,
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// Where the package's systems are in a tick: all of them are one stage, in
    /// the order they're written in here. A system of a game's that has to write
    /// into this tick's step says so with [Before(PhysicsStages.Step)]: it then
    /// runs before any of these, so what it writes into a body is what this tick
    /// steps from. Any other runs after them, as a package's files compile before
    /// the game's, and what it writes is the next tick's: but for the ones written
    /// above a system that's before the stage, which the default order then has
    /// before it too. [After(PhysicsStages.Step)] holds a system after.
    /// A [Tick] system, which a front end writes of a developer's method, needs
    /// neither: the components below that say [Before(PhysicsStages.Step)] put one
    /// that changes them before the step, as Physics puts one that asks for it.
    /// <para>Purr's enum Box2D.PhysicsStages, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public enum PhysicsStages : int
    {
        Step = 0,
    }
}
namespace PurrNet.Cheetah.Game.Box2D
{
    /// <summary>
    /// <para>Purr's enum Box2D.BodyType, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public enum BodyType : int
    {
        Static = 0,
        Kinematic = 1,
        Dynamic = 2,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum Phase : int
    {
        Lobby = 0,
        LoadingMap = 1,
        ReadyCountdown = 2,
        Playing = 3,
        RoundEnd = 4,
        MatchOver = 5,
    }
}
namespace PurrNet.Cheetah.Game
{
    public enum Prefab : int
    {
        no_prefab = 0,
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct ViewTime, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct ViewTime
    {
        public int tick;
        public float alpha;
        public bool valid;

        public static ViewTime From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, ViewTime had = default)
        {
            var s = had;
            s.tick = v.tick;
            s.alpha = v.alpha;
            s.valid = v.valid;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.tick = tick;
            v.alpha = alpha;
            v.valid = valid;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.tick;
            *(float*)(into + 4) = this.alpha;
            *(bool*)(into + 8) = this.valid;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct ViewTime, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("ViewTime")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 12)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int tick;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float alpha;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public bool valid;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct Vertex, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct Vertex
    {
        public global::UnityEngine.Vector2 position;
        public global::UnityEngine.Vector2 uv;
        public global::UnityEngine.Color color;

        public static Vertex From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Vertex had = default)
        {
            var s = had;
            s.position = v.position;
            s.uv = v.uv;
            s.color = v.color;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.uv = uv;
            v.color = color;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = this.position;
            *(global::UnityEngine.Vector2*)(into + 8) = this.uv;
            *(global::UnityEngine.Color*)(into + 16) = this.color;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Vertex, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Vertex")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 position;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 uv;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Color color;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct Vertex3, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct Vertex3
    {
        public global::UnityEngine.Vector3 position;
        public global::UnityEngine.Vector2 uv;
        public global::UnityEngine.Color color;

        public static Vertex3 From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Vertex3 had = default)
        {
            var s = had;
            s.position = v.position;
            s.uv = v.uv;
            s.color = v.color;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.uv = uv;
            v.color = color;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.position;
            *(global::UnityEngine.Vector2*)(into + 12) = this.uv;
            *(global::UnityEngine.Color*)(into + 20) = this.color;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Vertex3, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Vertex3")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 36)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector2 uv;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public global::UnityEngine.Color color;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.TouchPoint, as Unity code has it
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
    [global::System.Serializable]
    public unsafe partial struct TouchPoint
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public global::UnityEngine.Vector2 point;
        public global::UnityEngine.Vector2 normal;
        public float separation;
        public float impulse;

        public static TouchPoint From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, TouchPoint had = default)
        {
            var s = had;
            s.other = runner.GameObjectOf(v.other);
            s.part = runner.GameObjectOf(v.part);
            s.otherPart = runner.GameObjectOf(v.otherPart);
            s.point = v.point;
            s.normal = v.normal;
            s.separation = v.separation;
            s.impulse = v.impulse;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.other = writer.Entity(other);
            v.part = writer.Entity(part);
            v.otherPart = writer.Entity(otherPart);
            v.point = point;
            v.normal = normal;
            v.separation = separation;
            v.impulse = impulse;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.other != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.other);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            if (this.otherPart != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = writer.Entity(this.otherPart);
            *(global::UnityEngine.Vector2*)(into + 48) = this.point;
            *(global::UnityEngine.Vector2*)(into + 56) = this.normal;
            *(float*)(into + 64) = this.separation;
            *(float*)(into + 68) = this.impulse;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.TouchPoint, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.TouchPoint")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public float separation;
            [global::System.Runtime.InteropServices.FieldOffset(68)] public float impulse;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Touch, as Unity code has it
    /// <summary>
    /// A shape that touches a collider or a body, as the last step left them
    /// (Physics.Touches): the other's body's entity, which of the shapes asked
    /// about touches it (as Touched names them: the entity itself for a shape of
    /// its own, or its part), which of the other's it is, that shape's category
    /// bits (its CollisionFilter's, the layer of a Unity collider's), and whether
    /// one of the two is a sensor the other is in.
    /// <para>Purr's struct Box2D.Touch, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Touch
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public long layers;
        public bool sensor;

        public static Touch From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Touch had = default)
        {
            var s = had;
            s.other = runner.GameObjectOf(v.other);
            s.part = runner.GameObjectOf(v.part);
            s.otherPart = runner.GameObjectOf(v.otherPart);
            s.layers = v.layers;
            s.sensor = v.sensor;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.other = writer.Entity(other);
            v.part = writer.Entity(part);
            v.otherPart = writer.Entity(otherPart);
            v.layers = layers;
            v.sensor = sensor;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.other != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.other);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            if (this.otherPart != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = writer.Entity(this.otherPart);
            *(long*)(into + 48) = this.layers;
            *(bool*)(into + 56) = this.sensor;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Touch, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Touch")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public long layers;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Separation, as Unity code has it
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
    [global::System.Serializable]
    public unsafe partial struct Separation
    {
        public global::UnityEngine.Vector2 pointA;
        public global::UnityEngine.Vector2 pointB;
        public global::UnityEngine.Vector2 normal;
        public float distance;
        public bool overlapped;
        public bool valid;

        public static Separation From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Separation had = default)
        {
            var s = had;
            s.pointA = v.pointA;
            s.pointB = v.pointB;
            s.normal = v.normal;
            s.distance = v.distance;
            s.overlapped = v.overlapped;
            s.valid = v.valid;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.pointA = pointA;
            v.pointB = pointB;
            v.normal = normal;
            v.distance = distance;
            v.overlapped = overlapped;
            v.valid = valid;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = this.pointA;
            *(global::UnityEngine.Vector2*)(into + 8) = this.pointB;
            *(global::UnityEngine.Vector2*)(into + 16) = this.normal;
            *(float*)(into + 24) = this.distance;
            *(bool*)(into + 28) = this.overlapped;
            *(bool*)(into + 29) = this.valid;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Separation, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Separation")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 pointA;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 pointB;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float distance;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public bool overlapped;
            [global::System.Runtime.InteropServices.FieldOffset(29)] public bool valid;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.RayHit, as Unity code has it
    /// <summary>
    /// What a ray or a shape that's cast met first (Raycast, Cast).
    /// <para>Purr's struct Box2D.RayHit, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct RayHit
    {
        /// <summary>Whose body it met</summary>
        public global::UnityEngine.GameObject entity;
        /// <summary>...and which of its shapes: that entity for a shape on it, a part's for a part</summary>
        public global::UnityEngine.GameObject part;
        /// <summary>Where</summary>
        public global::UnityEngine.Vector2 point;
        /// <summary>The way out of what was met, there: towards where the ray came from</summary>
        public global::UnityEngine.Vector2 normal;
        /// <summary>How far along the way that was, from 0 at its start to 1 at its end</summary>
        public float fraction;

        public static RayHit From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, RayHit had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.point = v.point;
            s.normal = v.normal;
            s.fraction = v.fraction;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.point = point;
            v.normal = normal;
            v.fraction = fraction;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            *(global::UnityEngine.Vector2*)(into + 32) = this.point;
            *(global::UnityEngine.Vector2*)(into + 40) = this.normal;
            *(float*)(into + 48) = this.fraction;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.RayHit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.RayHit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float fraction;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Sensors, as Unity code has it
    /// <summary>
    /// An entity's sensors: Box2D's handle to each of its shapes that is one
    /// <para>Purr's struct Box2D.Sensors, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Sensors
    {
        public global::System.Collections.Generic.List<long> shapes;

        public static Sensors From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Sensors had = default)
        {
            var s = had;
            s.shapes = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v.shapes.handle, (e0, p0, r0) => e0, s.shapes);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.shapes = writer.List(shapes);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List(this.shapes);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Sensors, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Sensors")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList shapes;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Contact, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.Contact, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Contact
    {
        public long a;
        public long b;
        public long shapeA;
        public long shapeB;
        public bool began;
        public bool sensor;

        public static Contact From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Contact had = default)
        {
            var s = had;
            s.a = v.a;
            s.b = v.b;
            s.shapeA = v.shapeA;
            s.shapeB = v.shapeB;
            s.began = v.began;
            s.sensor = v.sensor;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.a = a;
            v.b = b;
            v.shapeA = shapeA;
            v.shapeB = shapeB;
            v.began = began;
            v.sensor = sensor;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.a;
            *(long*)(into + 8) = this.b;
            *(long*)(into + 16) = this.shapeA;
            *(long*)(into + 24) = this.shapeB;
            *(bool*)(into + 32) = this.began;
            *(bool*)(into + 33) = this.sensor;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Contact, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Contact")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long a;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long b;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long shapeA;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long shapeB;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public bool began;
            [global::System.Runtime.InteropServices.FieldOffset(33)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Contacted, as Unity code has it
    /// <summary>
    /// A point where a body touches another, as C gives it (b2t_contacts)
    /// <para>Purr's struct Box2D.Contacted, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Contacted
    {
        public long other;
        public long shape;
        public long otherShape;
        public global::UnityEngine.Vector2 point;
        public global::UnityEngine.Vector2 normal;
        public float separation;
        public float impulse;

        public static Contacted From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Contacted had = default)
        {
            var s = had;
            s.other = v.other;
            s.shape = v.shape;
            s.otherShape = v.otherShape;
            s.point = v.point;
            s.normal = v.normal;
            s.separation = v.separation;
            s.impulse = v.impulse;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.other = other;
            v.shape = shape;
            v.otherShape = otherShape;
            v.point = point;
            v.normal = normal;
            v.separation = separation;
            v.impulse = impulse;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.other;
            *(long*)(into + 8) = this.shape;
            *(long*)(into + 16) = this.otherShape;
            *(global::UnityEngine.Vector2*)(into + 24) = this.point;
            *(global::UnityEngine.Vector2*)(into + 32) = this.normal;
            *(float*)(into + 40) = this.separation;
            *(float*)(into + 44) = this.impulse;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Contacted, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Contacted")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long other;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long otherShape;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float separation;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public float impulse;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.TouchedShape, as Unity code has it
    /// <summary>
    /// What touches a collider or a body, as C gives it (b2t_touches_of)
    /// <para>Purr's struct Box2D.TouchedShape, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct TouchedShape
    {
        public long other;
        public long shape;
        public long otherShape;
        public long layers;
        public bool sensor;

        public static TouchedShape From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, TouchedShape had = default)
        {
            var s = had;
            s.other = v.other;
            s.shape = v.shape;
            s.otherShape = v.otherShape;
            s.layers = v.layers;
            s.sensor = v.sensor;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.other = other;
            v.shape = shape;
            v.otherShape = otherShape;
            v.layers = layers;
            v.sensor = sensor;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.other;
            *(long*)(into + 8) = this.shape;
            *(long*)(into + 16) = this.otherShape;
            *(long*)(into + 24) = this.layers;
            *(bool*)(into + 32) = this.sensor;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.TouchedShape, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.TouchedShape")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long other;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long otherShape;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long layers;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Blow, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.Blow, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Blow
    {
        public long a;
        public long b;
        public long shapeA;
        public long shapeB;
        public global::UnityEngine.Vector2 point;
        public global::UnityEngine.Vector2 normal;
        public float speed;

        public static Blow From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Blow had = default)
        {
            var s = had;
            s.a = v.a;
            s.b = v.b;
            s.shapeA = v.shapeA;
            s.shapeB = v.shapeB;
            s.point = v.point;
            s.normal = v.normal;
            s.speed = v.speed;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.a = a;
            v.b = b;
            v.shapeA = shapeA;
            v.shapeB = shapeB;
            v.point = point;
            v.normal = normal;
            v.speed = speed;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.a;
            *(long*)(into + 8) = this.b;
            *(long*)(into + 16) = this.shapeA;
            *(long*)(into + 24) = this.shapeB;
            *(global::UnityEngine.Vector2*)(into + 32) = this.point;
            *(global::UnityEngine.Vector2*)(into + 40) = this.normal;
            *(float*)(into + 48) = this.speed;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Blow, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Blow")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long a;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long b;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long shapeA;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public long shapeB;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float speed;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Met, as Unity code has it
    /// <summary>
    /// What a query found in C's world, by Box2D's own handles
    /// <para>Purr's struct Box2D.Met, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Met
    {
        public long body;
        public long shape;
        public global::UnityEngine.Vector2 point;
        public global::UnityEngine.Vector2 normal;
        public float fraction;
        public bool any;

        public static Met From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Met had = default)
        {
            var s = had;
            s.body = v.body;
            s.shape = v.shape;
            s.point = v.point;
            s.normal = v.normal;
            s.fraction = v.fraction;
            s.any = v.any;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.body = body;
            v.shape = shape;
            v.point = point;
            v.normal = normal;
            v.fraction = fraction;
            v.any = any;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.body;
            *(long*)(into + 8) = this.shape;
            *(global::UnityEngine.Vector2*)(into + 16) = this.point;
            *(global::UnityEngine.Vector2*)(into + 24) = this.normal;
            *(float*)(into + 32) = this.fraction;
            *(bool*)(into + 36) = this.any;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Met, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Met")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float fraction;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public bool any;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Copy, as Unity code has it
    /// <summary>
    /// A copy of another shard's body near this one's border, and when it was last seen
    /// <para>Purr's struct Box2D.Copy, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Copy
    {
        public long body;
        public int tick;

        public static Copy From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Copy had = default)
        {
            var s = had;
            s.body = v.body;
            s.tick = v.tick;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.body = body;
            v.tick = tick;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.body;
            *(int*)(into + 8) = this.tick;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Copy, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Copy")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int tick;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Span, as Unity code has it
    /// <summary>
    /// The box a body's shapes cover, by Box's handle
    /// <para>Purr's struct Box2D.Span, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Span
    {
        public global::UnityEngine.Vector2 lo;
        public global::UnityEngine.Vector2 hi;

        public static Span From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Span had = default)
        {
            var s = had;
            s.lo = v.lo;
            s.hi = v.hi;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.lo = lo;
            v.hi = hi;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = this.lo;
            *(global::UnityEngine.Vector2*)(into + 8) = this.hi;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Span, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Span")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 lo;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 hi;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.CopyPart, as Unity code has it
    /// <summary>
    /// ...and a part whose shapes are on a copy, and when it was last seen
    /// <para>Purr's struct Box2D.CopyPart, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct CopyPart
    {
        public global::UnityEngine.GameObject of;
        public long body;
        public int tick;

        public static CopyPart From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, CopyPart had = default)
        {
            var s = had;
            s.of = runner.GameObjectOf(v.of);
            s.body = v.body;
            s.tick = v.tick;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.of = writer.Entity(of);
            v.body = body;
            v.tick = tick;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.of != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.of);
            *(long*)(into + 16) = this.body;
            *(int*)(into + 24) = this.tick;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.CopyPart, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.CopyPart")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId of;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public int tick;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Collider, as Unity code has it
    /// <summary>
    /// Immutable geometry records: local shape points and the body's pose.
    /// <para>Purr's struct Box2D.Collider, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Collider
    {
        public long body;
        public long shape;
        public global::UnityEngine.GameObject entity;
        public global::UnityEngine.GameObject part;
        public int snaps;
        public global::UnityEngine.Vector2 position;
        public float angle;
        public global::UnityEngine.Vector2[] points;
        public int count;
        public float radius;
        public bool sensor;
        public int kind;
        public long category;
        public long mask;
        public int group;

        public static Collider From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Collider had = default)
        {
            var s = had;
            s.body = v.body;
            s.shape = v.shape;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.snaps = v.snaps;
            s.position = v.position;
            s.angle = v.angle;
            s.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(packet, runner, v.points, 8, (e0, p0, r0) => e0, s.points);
            s.count = v.count;
            s.radius = v.radius;
            s.sensor = v.sensor;
            s.kind = v.kind;
            s.category = v.category;
            s.mask = v.mask;
            s.group = v.group;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.body = body;
            v.shape = shape;
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.snaps = snaps;
            v.position = position;
            v.angle = angle;
            v.count = count;
            v.radius = radius;
            v.sensor = sensor;
            v.kind = kind;
            v.category = category;
            v.mask = mask;
            v.group = group;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.body;
            *(long*)(into + 8) = this.shape;
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 32) = writer.Entity(this.part);
            *(int*)(into + 48) = this.snaps;
            *(global::UnityEngine.Vector2*)(into + 52) = this.position;
            *(float*)(into + 60) = this.angle;
            writer.Array<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(this.points, (into + 64), 8, (e0, w0) => e0);
            *(int*)(into + 128) = this.count;
            *(float*)(into + 132) = this.radius;
            *(bool*)(into + 136) = this.sensor;
            *(int*)(into + 140) = this.kind;
            *(long*)(into + 144) = this.category;
            *(long*)(into + 152) = this.mask;
            *(int*)(into + 160) = this.group;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Collider, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Collider")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 168)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public int snaps;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public global::UnityEngine.Vector2 position;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public float angle;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public fixed byte points[64]; // float2[8]: its bytes
            [global::System.Runtime.InteropServices.FieldOffset(128)] public int count;
            [global::System.Runtime.InteropServices.FieldOffset(132)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(136)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(140)] public int kind;
            [global::System.Runtime.InteropServices.FieldOffset(144)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(152)] public long mask;
            [global::System.Runtime.InteropServices.FieldOffset(160)] public int group;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.HistoryFrame, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.HistoryFrame, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct HistoryFrame
    {
        public int tick;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider> colliders;

        public static HistoryFrame From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, HistoryFrame had = default)
        {
            var s = had;
            s.tick = v.tick;
            s.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value, global::PurrNet.Cheetah.Authoring.Box2D.Collider>(packet, runner, v.colliders.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box2D.Collider.From(e0, p0, r0), s.colliders);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.tick = tick;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.tick;
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider, global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value>(this.colliders, (e0, w0) => e0.PutLocal(w0));
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.HistoryFrame, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.HistoryFrame")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int tick;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList colliders;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.SceneBounds, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.SceneBounds, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneBounds
    {
        public global::UnityEngine.Vector2 min;
        public global::UnityEngine.Vector2 max;
        public bool valid;

        public static SceneBounds From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneBounds had = default)
        {
            var s = had;
            s.min = v.min;
            s.max = v.max;
            s.valid = v.valid;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.min = min;
            v.max = max;
            v.valid = valid;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = this.min;
            *(global::UnityEngine.Vector2*)(into + 8) = this.max;
            *(bool*)(into + 16) = this.valid;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.SceneBounds, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.SceneBounds")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 20)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 min;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 max;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public bool valid;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.SceneNode, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.SceneNode, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneNode
    {
        public global::UnityEngine.Vector2 min;
        public global::UnityEngine.Vector2 max;
        public int collider;
        public int next;

        public static SceneNode From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneNode had = default)
        {
            var s = had;
            s.min = v.min;
            s.max = v.max;
            s.collider = v.collider;
            s.next = v.next;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.min = min;
            v.max = max;
            v.collider = collider;
            v.next = next;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector2*)(into + 0) = this.min;
            *(global::UnityEngine.Vector2*)(into + 8) = this.max;
            *(int*)(into + 16) = this.collider;
            *(int*)(into + 20) = this.next;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.SceneNode, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.SceneNode")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 min;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::UnityEngine.Vector2 max;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int collider;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public int next;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Query, as Unity code has it
    /// <summary>
    /// A detached read-only query scene. Preparing it never moves live bodies.
    /// <para>Purr's struct Box2D.Query, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Query
    {
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider> colliders;
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box2D.SceneNode> nodes;

        public static Query From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Query had = default)
        {
            var s = had;
            s.colliders = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value, global::PurrNet.Cheetah.Authoring.Box2D.Collider>(packet, runner, v.colliders.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box2D.Collider.From(e0, p0, r0), s.colliders);
            s.nodes = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.Value, global::PurrNet.Cheetah.Authoring.Box2D.SceneNode>(packet, runner, v.nodes.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.From(e0, p0, r0), s.nodes);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<global::PurrNet.Cheetah.Authoring.Box2D.Collider, global::PurrNet.Cheetah.Authoring.Box2D.Collider.Value>(this.colliders, (e0, w0) => e0.PutLocal(w0));
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 8) = writer.List<global::PurrNet.Cheetah.Authoring.Box2D.SceneNode, global::PurrNet.Cheetah.Authoring.Box2D.SceneNode.Value>(this.nodes, (e0, w0) => e0.PutLocal(w0));
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Query, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Query")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList colliders;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrList nodes;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.SceneHit, as Unity code has it
    /// <summary>
    /// Temporary query results retain the collider key while sorting.
    /// <para>Purr's struct Box2D.SceneHit, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneHit
    {
        /// <summary>Temporary query results retain the collider key while sorting.</summary>
        public long shape;
        /// <summary>Temporary query results retain the collider key while sorting.</summary>
        public global::PurrNet.Cheetah.Authoring.Box2D.RayHit hit;

        public static SceneHit From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneHit had = default)
        {
            var s = had;
            s.shape = v.shape;
            s.hit = global::PurrNet.Cheetah.Authoring.Box2D.RayHit.From(v.hit, packet, runner, s.hit);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.shape = shape;
            v.hit = hit.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.shape;
            this.hit.PutLocal((into + 8), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.SceneHit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.SceneHit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long shape;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Authoring.Box2D.RayHit.Value hit;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.SceneLeaf, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.SceneLeaf, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneLeaf
    {
        public global::PurrNet.Cheetah.Authoring.Box2D.SceneBounds bounds;
        public int collider;
        public float key;

        public static SceneLeaf From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneLeaf had = default)
        {
            var s = had;
            s.bounds = global::PurrNet.Cheetah.Authoring.Box2D.SceneBounds.From(v.bounds, packet, runner, s.bounds);
            s.collider = v.collider;
            s.key = v.key;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.bounds = bounds.Pack(writer);
            v.collider = collider;
            v.key = key;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            this.bounds.PutLocal((into + 0), writer);
            *(int*)(into + 20) = this.collider;
            *(float*)(into + 24) = this.key;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.SceneLeaf, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.SceneLeaf")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 28)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Authoring.Box2D.SceneBounds.Value bounds;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public int collider;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float key;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.SceneBranch, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.SceneBranch, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct SceneBranch
    {
        public int first;
        public int count;

        public static SceneBranch From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, SceneBranch had = default)
        {
            var s = had;
            s.first = v.first;
            s.count = v.count;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.first = first;
            v.count = count;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.first;
            *(int*)(into + 4) = this.count;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.SceneBranch, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.SceneBranch")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int first;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int count;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.FixtureKey, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.FixtureKey, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct FixtureKey
    {
        public global::UnityEngine.GameObject entity;
        public int kind;

        public static FixtureKey From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, FixtureKey had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.kind = v.kind;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.kind = kind;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            *(int*)(into + 16) = this.kind;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.FixtureKey, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.FixtureKey")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int kind;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.FixtureState, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.FixtureState, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct FixtureState
    {
        public long id;
        public long body;
        public long signature;
        public int kind;

        public static FixtureState From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, FixtureState had = default)
        {
            var s = had;
            s.id = v.id;
            s.body = v.body;
            s.signature = v.signature;
            s.kind = v.kind;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.id = id;
            v.body = body;
            v.signature = signature;
            v.kind = kind;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.id;
            *(long*)(into + 8) = this.body;
            *(long*)(into + 16) = this.signature;
            *(int*)(into + 24) = this.kind;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.FixtureState, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.FixtureState")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long id;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long body;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public long signature;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public int kind;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Fixture, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.Fixture, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Fixture
    {
        public global::PurrNet.Cheetah.Authoring.Box2D.FixtureState state;
        public global::System.Collections.Generic.List<long> shapes;
        public global::System.Collections.Generic.List<byte> source;

        public static Fixture From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Fixture had = default)
        {
            var s = had;
            s.state = global::PurrNet.Cheetah.Authoring.Box2D.FixtureState.From(v.state, packet, runner, s.state);
            s.shapes = global::PurrNet.Cheetah.Unity.PurrRead.List<long, long>(packet, runner, v.shapes.handle, (e0, p0, r0) => e0, s.shapes);
            s.source = global::PurrNet.Cheetah.Unity.PurrRead.List<byte, byte>(packet, runner, v.source.handle, (e0, p0, r0) => e0, s.source);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.state = state.Pack(writer);
            v.shapes = writer.List(shapes);
            v.source = writer.List(source);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            this.state.PutLocal((into + 0), writer);
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 32) = writer.List(this.shapes);
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 40) = writer.List(this.source);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Fixture, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Fixture")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Authoring.Box2D.FixtureState.Value state;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrList shapes;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::PurrNet.Cheetah.Unity.PurrList source;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Hull, as Unity code has it
    /// <summary>
    /// A checked inline convex polygon at the C boundary; container handles never
    /// cross it inside records. Invalid counts remain invalid, rather than truncating.
    /// <para>Purr's struct Box2D.Hull, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Hull
    {
        public global::UnityEngine.Vector2[] points;
        public int count;
        public float radius;
        public float density;
        public float friction;
        public float bounce;
        public bool sensor;
        public bool off;

        public static Hull From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Hull had = default)
        {
            var s = had;
            s.points = global::PurrNet.Cheetah.Unity.PurrRead.Array<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(packet, runner, v.points, 8, (e0, p0, r0) => e0, s.points);
            s.count = v.count;
            s.radius = v.radius;
            s.density = v.density;
            s.friction = v.friction;
            s.bounce = v.bounce;
            s.sensor = v.sensor;
            s.off = v.off;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.count = count;
            v.radius = radius;
            v.density = density;
            v.friction = friction;
            v.bounce = bounce;
            v.sensor = sensor;
            v.off = off;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            writer.Array<global::UnityEngine.Vector2, global::UnityEngine.Vector2>(this.points, (into + 0), 8, (e0, w0) => e0);
            *(int*)(into + 64) = this.count;
            *(float*)(into + 68) = this.radius;
            *(float*)(into + 72) = this.density;
            *(float*)(into + 76) = this.friction;
            *(float*)(into + 80) = this.bounce;
            *(bool*)(into + 84) = this.sensor;
            *(bool*)(into + 85) = this.off;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Hull, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Hull")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 88)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public fixed byte points[64]; // float2[8]: its bytes
            [global::System.Runtime.InteropServices.FieldOffset(64)] public int count;
            [global::System.Runtime.InteropServices.FieldOffset(68)] public float radius;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public float density;
            [global::System.Runtime.InteropServices.FieldOffset(76)] public float friction;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public float bounce;
            [global::System.Runtime.InteropServices.FieldOffset(84)] public bool sensor;
            [global::System.Runtime.InteropServices.FieldOffset(85)] public bool off;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.Fixtures, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.Fixtures, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct Fixtures
    {
        public global::System.Collections.Generic.List<global::PurrNet.Cheetah.Authoring.Box2D.Fixture> shapes;

        public static Fixtures From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Fixtures had = default)
        {
            var s = had;
            s.shapes = global::PurrNet.Cheetah.Unity.PurrRead.List<global::PurrNet.Cheetah.Authoring.Box2D.Fixture.Value, global::PurrNet.Cheetah.Authoring.Box2D.Fixture>(packet, runner, v.shapes.handle, (e0, p0, r0) => global::PurrNet.Cheetah.Authoring.Box2D.Fixture.From(e0, p0, r0), s.shapes);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Unity.PurrList*)(into + 0) = writer.List<global::PurrNet.Cheetah.Authoring.Box2D.Fixture, global::PurrNet.Cheetah.Authoring.Box2D.Fixture.Value>(this.shapes, (e0, w0) => e0.PutLocal(w0));
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.Fixtures, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Fixtures")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrList shapes;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.QueryFilter, as Unity code has it
    /// <summary>
    /// `oneWay`: a ray or a cast goes through a OneWay's shapes from where they let bodies through, and through one it starts
    /// in, as a body moved by casts needs; otherwise it meets them from anywhere. Overlaps, and the rewound Query's, don't ask.
    /// <para>Purr's struct Box2D.QueryFilter, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct QueryFilter
    {
        /// <summary>-1, every category, asks nothing of a shape's own mask</summary>
        public long category;
        public long mask;
        public bool oneWay;

        public static QueryFilter From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, QueryFilter had = default)
        {
            var s = had;
            s.category = v.category;
            s.mask = v.mask;
            s.oneWay = v.oneWay;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.category = category;
            v.mask = mask;
            v.oneWay = oneWay;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(long*)(into + 0) = this.category;
            *(long*)(into + 8) = this.mask;
            *(bool*)(into + 16) = this.oneWay;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.QueryFilter, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.QueryFilter")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public long category;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public long mask;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public bool oneWay;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.IgnoredPair, as Unity code has it
    /// <summary>
    /// Two entities whose shapes never meet, sensors' too (Unity's Physics2D.IgnoreCollision): one of a list of a game's
    /// own, which IgnorePairs keeps, and which the game's code changes and reads as it likes, either way round.
    /// <para>Purr's struct Box2D.IgnoredPair, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct IgnoredPair
    {
        public global::UnityEngine.GameObject a;
        public global::UnityEngine.GameObject b;

        public static IgnoredPair From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, IgnoredPair had = default)
        {
            var s = had;
            s.a = runner.GameObjectOf(v.a);
            s.b = runner.GameObjectOf(v.b);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.a = writer.Entity(a);
            v.b = writer.Entity(b);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.a != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.a);
            if (this.b != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.b);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.IgnoredPair, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.IgnoredPair")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId a;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId b;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's struct Box2D.FixtureChange, as Unity code has it
    /// <summary>
    /// <para>Purr's struct Box2D.FixtureChange, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    [global::System.Serializable]
    public unsafe partial struct FixtureChange
    {
        public global::UnityEngine.GameObject entity;
        public global::PurrNet.Cheetah.Authoring.Box2D.FixtureState state;
        public int kind;
        public bool sensor;

        public static FixtureChange From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, FixtureChange had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.state = global::PurrNet.Cheetah.Authoring.Box2D.FixtureState.From(v.state, packet, runner, s.state);
            s.kind = v.kind;
            s.sensor = v.sensor;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.state = state.Pack(writer);
            v.kind = kind;
            v.sensor = sensor;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            this.state.PutLocal((into + 16), writer);
            *(int*)(into + 48) = this.kind;
            *(bool*)(into + 52) = this.sensor;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Box2D.FixtureChange, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.FixtureChange")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Authoring.Box2D.FixtureState.Value state;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public int kind;
            [global::System.Runtime.InteropServices.FieldOffset(52)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct UnityRaycastHit2D, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct UnityRaycastHit2D
    {
        public global::UnityEngine.GameObject entity;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.Vector2 point;
        public global::UnityEngine.Vector2 normal;
        public global::UnityEngine.Vector2 centroid;
        public float distance;
        public float fraction;

        public static UnityRaycastHit2D From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, UnityRaycastHit2D had = default)
        {
            var s = had;
            s.entity = runner.GameObjectOf(v.entity);
            s.part = runner.GameObjectOf(v.part);
            s.point = v.point;
            s.normal = v.normal;
            s.centroid = v.centroid;
            s.distance = v.distance;
            s.fraction = v.fraction;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.entity = writer.Entity(entity);
            v.part = writer.Entity(part);
            v.point = point;
            v.normal = normal;
            v.centroid = centroid;
            v.distance = distance;
            v.fraction = fraction;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            if (this.entity != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 0) = writer.Entity(this.entity);
            if (this.part != null) *(global::PurrNet.Cheetah.Unity.PurrEntityId*)(into + 16) = writer.Entity(this.part);
            *(global::UnityEngine.Vector2*)(into + 32) = this.point;
            *(global::UnityEngine.Vector2*)(into + 40) = this.normal;
            *(global::UnityEngine.Vector2*)(into + 48) = this.centroid;
            *(float*)(into + 56) = this.distance;
            *(float*)(into + 60) = this.fraction;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct UnityRaycastHit2D, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityRaycastHit2D")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId entity;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public global::UnityEngine.Vector2 centroid;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public float distance;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public float fraction;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrLensSent, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrLensSent
    {
        public int fieldOfView;
        public int aspect;
        public int nearClipPlane;
        public int farClipPlane;
        public int orthographicSize;
        public bool orthographic;

        public static PurrLensSent From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrLensSent had = default)
        {
            var s = had;
            s.fieldOfView = v.fieldOfView;
            s.aspect = v.aspect;
            s.nearClipPlane = v.nearClipPlane;
            s.farClipPlane = v.farClipPlane;
            s.orthographicSize = v.orthographicSize;
            s.orthographic = v.orthographic;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.fieldOfView = fieldOfView;
            v.aspect = aspect;
            v.nearClipPlane = nearClipPlane;
            v.farClipPlane = farClipPlane;
            v.orthographicSize = orthographicSize;
            v.orthographic = orthographic;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(int*)(into + 0) = this.fieldOfView;
            *(int*)(into + 4) = this.aspect;
            *(int*)(into + 8) = this.nearClipPlane;
            *(int*)(into + 12) = this.farClipPlane;
            *(int*)(into + 16) = this.orthographicSize;
            *(bool*)(into + 20) = this.orthographic;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrLensSent, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrLensSent")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int fieldOfView;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int aspect;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int nearClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int farClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int orthographicSize;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public bool orthographic;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrCameraSent, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrCameraSent
    {
        public global::UnityEngine.Vector3Int position;
        public global::UnityEngine.Vector3Int angles;
        public global::PurrNet.Cheetah.Authoring.PurrLensSent lens;

        public static PurrCameraSent From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrCameraSent had = default)
        {
            var s = had;
            s.position = v.position;
            s.angles = v.angles;
            s.lens = global::PurrNet.Cheetah.Authoring.PurrLensSent.From(v.lens, packet, runner, s.lens);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.angles = angles;
            v.lens = lens.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3Int*)(into + 0) = this.position;
            *(global::UnityEngine.Vector3Int*)(into + 12) = this.angles;
            this.lens.PutLocal((into + 24), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrCameraSent, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrCameraSent")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3Int position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Vector3Int angles;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::PurrNet.Cheetah.Authoring.PurrLensSent.Value lens;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrPlayerCamera, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrPlayerCamera
    {
        public global::UnityEngine.Vector3 position;
        public global::UnityEngine.Quaternion rotation;
        public float fieldOfView;
        public float aspect;
        public float nearClipPlane;
        public float farClipPlane;
        public bool orthographic;
        public float orthographicSize;

        public static PurrPlayerCamera From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrPlayerCamera had = default)
        {
            var s = had;
            s.position = v.position;
            s.rotation = v.rotation;
            s.fieldOfView = v.fieldOfView;
            s.aspect = v.aspect;
            s.nearClipPlane = v.nearClipPlane;
            s.farClipPlane = v.farClipPlane;
            s.orthographic = v.orthographic;
            s.orthographicSize = v.orthographicSize;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.position = position;
            v.rotation = rotation;
            v.fieldOfView = fieldOfView;
            v.aspect = aspect;
            v.nearClipPlane = nearClipPlane;
            v.farClipPlane = farClipPlane;
            v.orthographic = orthographic;
            v.orthographicSize = orthographicSize;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::UnityEngine.Vector3*)(into + 0) = this.position;
            *(global::UnityEngine.Quaternion*)(into + 12) = this.rotation;
            *(float*)(into + 28) = this.fieldOfView;
            *(float*)(into + 32) = this.aspect;
            *(float*)(into + 36) = this.nearClipPlane;
            *(float*)(into + 40) = this.farClipPlane;
            *(bool*)(into + 44) = this.orthographic;
            *(float*)(into + 48) = this.orthographicSize;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrPlayerCamera, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrPlayerCamera")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 52)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 position;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion rotation;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float fieldOfView;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public float aspect;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public float nearClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public float farClipPlane;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool orthographic;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public float orthographicSize;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Source
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Source")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
    public unsafe partial struct Source
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int asset;
        [global::System.Runtime.InteropServices.FieldOffset(4)] public int node;
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Layer
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Layer")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 4)]
    public unsafe partial struct Layer
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int value;
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Inactive
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Inactive")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
    public unsafe partial struct Inactive
    {
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's component UnityEngine.Dormant
    [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.Dormant")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
    public unsafe partial struct Dormant
    {
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's component Main
    [global::PurrNet.Cheetah.Unity.PurrType("Main")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
    public unsafe partial struct Main
    {
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's component Transform
    [global::PurrNet.Cheetah.Unity.PurrType("Transform")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
    public unsafe partial struct Transform
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector3 localPosition;
        [global::System.Runtime.InteropServices.FieldOffset(12)] public global::UnityEngine.Quaternion localRotation;
        [global::System.Runtime.InteropServices.FieldOffset(28)] public global::UnityEngine.Vector3 localScale;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's singleton Time, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    public sealed partial class Time : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public float dt;
        public int tick;
        public float t;
        public int tickRate;
        public float maxRewind;

        public override string PurrName => "Time";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.dt = v.dt;
            this.tick = v.tick;
            this.t = v.t;
            this.tickRate = v.tickRate;
            this.maxRewind = v.maxRewind;
        }

        // Purr's singleton Time, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Time")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 20)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float dt;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public int tick;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public float t;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public int tickRate;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float maxRewind;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct Session, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct Session
    {
        public global::PurrNet.Cheetah.Game.SessionState state;
        public uint player;
        public int ping;
        public bool server;
        public bool open;

        public static Session From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, Session had = default)
        {
            var s = had;
            s.state = v.state;
            s.player = v.player;
            s.ping = v.ping;
            s.server = v.server;
            s.open = v.open;
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.state = state;
            v.player = player;
            v.ping = ping;
            v.server = server;
            v.open = open;
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(global::PurrNet.Cheetah.Game.SessionState*)(into + 0) = this.state;
            *(uint*)(into + 4) = this.player;
            *(int*)(into + 8) = this.ping;
            *(bool*)(into + 12) = this.server;
            *(bool*)(into + 13) = this.open;
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct Session, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Session")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 16)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Game.SessionState state;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public uint player;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int ping;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public bool server;
            [global::System.Runtime.InteropServices.FieldOffset(13)] public bool open;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's singleton Box2D.Physics, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    /// <summary>
    /// Box2D's world. In a sharded world each shard keeps its own ([Native]) of
    /// the bodies it owns, and a body that goes to another shard is made there anew
    /// from its Body; the settings are the world's, as a game sets them.
    /// <para>Purr's singleton Box2D.Physics, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public sealed partial class Physics : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public global::UnityEngine.Vector2 gravity;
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

        public override string PurrName => "Box2D.Physics";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.gravity = v.gravity;
            this.substeps = v.substeps;
            this.contactStiffness = v.contactStiffness;
            this.contactDamping = v.contactDamping;
            this.contactSpeed = v.contactSpeed;
            this.bounceSpeed = v.bounceSpeed;
            this.hitSpeed = v.hitSpeed;
            this.sleeping = v.sleeping;
        }

        // Purr's singleton Box2D.Physics, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Physics")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 440)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::UnityEngine.Vector2 gravity;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public int substeps;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float contactStiffness;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public float contactDamping;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public float contactSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public float bounceSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(28)] public float hitSpeed;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public bool sleeping;
            [global::System.Runtime.InteropServices.FieldOffset(36)] public int bodies;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public int shapes;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public long stamp;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public int size;
            [global::System.Runtime.InteropServices.FieldOffset(60)] public bool moved;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public int dropped;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public global::PurrNet.Cheetah.Unity.PurrList image;
            [global::System.Runtime.InteropServices.FieldOffset(80)] public global::PurrNet.Cheetah.Unity.PurrList gone;
            [global::System.Runtime.InteropServices.FieldOffset(88)] public global::PurrNet.Cheetah.Unity.PurrList shed;
            [global::System.Runtime.InteropServices.FieldOffset(96)] public global::PurrNet.Cheetah.Unity.PurrMap owners;
            [global::System.Runtime.InteropServices.FieldOffset(128)] public global::PurrNet.Cheetah.Unity.PurrMap parts;
            [global::System.Runtime.InteropServices.FieldOffset(160)] public global::PurrNet.Cheetah.Unity.PurrMap sensors;
            [global::System.Runtime.InteropServices.FieldOffset(192)] public float historyDt;
            [global::System.Runtime.InteropServices.FieldOffset(196)] public float historyLimit;
            [global::System.Runtime.InteropServices.FieldOffset(200)] public int historyTick;
            [global::System.Runtime.InteropServices.FieldOffset(208)] public global::PurrNet.Cheetah.Unity.PurrMap selected;
            [global::System.Runtime.InteropServices.FieldOffset(240)] public global::PurrNet.Cheetah.Unity.PurrList pending;
            [global::System.Runtime.InteropServices.FieldOffset(248)] public global::PurrNet.Cheetah.Unity.PurrList history;
            [global::System.Runtime.InteropServices.FieldOffset(256)] public global::PurrNet.Cheetah.Unity.PurrMap joints;
            [global::System.Runtime.InteropServices.FieldOffset(288)] public global::PurrNet.Cheetah.Unity.PurrMap fixtures;
            [global::System.Runtime.InteropServices.FieldOffset(320)] public global::PurrNet.Cheetah.Unity.PurrList topology;
            [global::System.Runtime.InteropServices.FieldOffset(328)] public bool topologyChanged;
            [global::System.Runtime.InteropServices.FieldOffset(336)] public long shardMoves;
            [global::System.Runtime.InteropServices.FieldOffset(344)] public global::PurrNet.Cheetah.Unity.PurrMap copies;
            [global::System.Runtime.InteropServices.FieldOffset(376)] public global::PurrNet.Cheetah.Unity.PurrMap copyOf;
            [global::System.Runtime.InteropServices.FieldOffset(408)] public global::PurrNet.Cheetah.Unity.PurrMap copiedParts;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.SceneLoads
{
    // Purr's singleton SceneLoads.Scenes, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    public sealed partial class Scenes : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public int current;
        public float loadedAt;
        public global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> loaded;
        public uint starter;
        public bool started;

        public override string PurrName => "SceneLoads.Scenes";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.current = v.current;
            this.loadedAt = v.loadedAt;
            this.loaded = global::PurrNet.Cheetah.Unity.PurrRead.Map<int, global::PurrNet.Cheetah.Unity.PurrEntityId, int, global::UnityEngine.GameObject>(packet, runner, v.loaded.handle, (k0, p0, r0) => k0, (e0, p0, r0) => r0.GameObjectOf(e0), this.loaded);
            this.starter = v.starter;
            this.started = v.started;
        }

        // Purr's singleton SceneLoads.Scenes, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("SceneLoads.Scenes")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int current;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float loadedAt;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public global::PurrNet.Cheetah.Unity.PurrMap loaded;
            [global::System.Runtime.InteropServices.FieldOffset(40)] public uint starter;
            [global::System.Runtime.InteropServices.FieldOffset(44)] public bool started;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's singleton PurrEmbedPlayers, as Purr's views see it this frame: PurrRunner.Get (PurrSingleton)
    public sealed partial class PurrEmbedPlayers : global::PurrNet.Cheetah.Unity.PurrSingleton
    {
        public global::System.Collections.Generic.Dictionary<uint, int> numbers;
        public global::PurrNet.Cheetah.Unity.PurrSet<uint> present;

        public override string PurrName => "PurrEmbedPlayers";

        protected override unsafe void ReadLive(byte* values, byte* locals, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.numbers = global::PurrNet.Cheetah.Unity.PurrRead.Map<uint, int, uint, int>(packet, runner, v.numbers.handle, (k0, p0, r0) => k0, (e0, p0, r0) => e0, this.numbers);
            this.present = global::PurrNet.Cheetah.Unity.PurrRead.Set<uint, uint>(packet, runner, v.present.handle, (e0, p0, r0) => e0, this.present);
        }

        // Purr's singleton PurrEmbedPlayers, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrEmbedPlayers")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrMap numbers;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrMap present;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct PurrCameraNow, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct PurrCameraNow
    {
        public global::PurrNet.Cheetah.Authoring.PurrCameraSent camera;

        public static PurrCameraNow From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, PurrCameraNow had = default)
        {
            var s = had;
            s.camera = global::PurrNet.Cheetah.Authoring.PurrCameraSent.From(v.camera, packet, runner, s.camera);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.camera = camera.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            this.camera.PutLocal((into + 0), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct PurrCameraNow, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrCameraNow")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 48)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Authoring.PurrCameraSent.Value camera;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's singleton purr_command_state
    [global::PurrNet.Cheetah.Unity.PurrType("purr_command_state")]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 64)]
    public unsafe partial struct purr_command_state
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int seq0;
        [global::System.Runtime.InteropServices.FieldOffset(4)] public int seq1;
        [global::System.Runtime.InteropServices.FieldOffset(8)] public int seq2;
        [global::System.Runtime.InteropServices.FieldOffset(12)] public int seq3;
        [global::System.Runtime.InteropServices.FieldOffset(16)] public int seq4;
        [global::System.Runtime.InteropServices.FieldOffset(20)] public int seq5;
        [global::System.Runtime.InteropServices.FieldOffset(24)] public int seq6;
        [global::System.Runtime.InteropServices.FieldOffset(28)] public int seq7;
        [global::System.Runtime.InteropServices.FieldOffset(32)] public int seq8;
        [global::System.Runtime.InteropServices.FieldOffset(36)] public int seq9;
        [global::System.Runtime.InteropServices.FieldOffset(40)] public int seq10;
        [global::System.Runtime.InteropServices.FieldOffset(44)] public int seq11;
        [global::System.Runtime.InteropServices.FieldOffset(48)] public int seq12;
        [global::System.Runtime.InteropServices.FieldOffset(52)] public int seq13;
        [global::System.Runtime.InteropServices.FieldOffset(56)] public int seq14;
        [global::System.Runtime.InteropServices.FieldOffset(60)] public int seq15;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's local NetworkPlayer's local fields
    [global::PurrNet.Cheetah.Unity.PurrType("NetworkPlayer", true)]
    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
    public unsafe partial struct NetworkPlayerLocal
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int lastDisplayedHealth;
        [global::System.Runtime.InteropServices.FieldOffset(4)] public int lastDisplayedColor;
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's struct UnityInput, as Unity code has it
    [global::System.Serializable]
    public unsafe partial struct UnityInput
    {
        public float screen0;
        public float screen1;
        public bool screen2;
        public float screen3;
        public global::UnityEngine.Vector2 screen4;
        public global::PurrNet.Cheetah.Authoring.PurrCameraSent purrCamera;

        public static UnityInput From(Value v, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner, UnityInput had = default)
        {
            var s = had;
            s.screen0 = v.screen0;
            s.screen1 = v.screen1;
            s.screen2 = v.screen2;
            s.screen3 = v.screen3;
            s.screen4 = v.screen4;
            s.purrCamera = global::PurrNet.Cheetah.Authoring.PurrCameraSent.From(v.purrCamera, packet, runner, s.purrCamera);
            return s;
        }

        public Value Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.screen0 = screen0;
            v.screen1 = screen1;
            v.screen2 = screen2;
            v.screen3 = screen3;
            v.screen4 = screen4;
            v.purrCamera = purrCamera.Pack(writer);
            return v;
        }

        public unsafe void PutLocal(byte* into, global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            *(float*)(into + 0) = this.screen0;
            *(float*)(into + 4) = this.screen1;
            *(bool*)(into + 8) = this.screen2;
            *(float*)(into + 12) = this.screen3;
            *(global::UnityEngine.Vector2*)(into + 16) = this.screen4;
            this.purrCamera.PutLocal((into + 24), writer);
        }

        public unsafe Value PutLocal(global::PurrNet.Cheetah.Unity.PurrLocalWriter writer)
        {
            var v = new Value();
            PutLocal((byte*)&v, writer);
            return v;
        }

        // Purr's struct UnityInput, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityInput")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1308)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public float screen0;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public float screen1;
            [global::System.Runtime.InteropServices.FieldOffset(8)] public bool screen2;
            [global::System.Runtime.InteropServices.FieldOffset(12)] public float screen3;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::UnityEngine.Vector2 screen4;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public global::PurrNet.Cheetah.Authoring.PurrCameraSent.Value purrCamera;
            [global::System.Runtime.InteropServices.FieldOffset(72)] public fixed byte purr_dev[1236]; // Devices: its bytes
        }
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's command UnityEngine.OpenScene: PurrRunner.Send sends it, as local code's Send does (PurrCommand)
    public sealed partial class OpenScene : global::PurrNet.Cheetah.Unity.PurrCommand
    {
        public int asset = 0;
        public bool only = false;

        public override string PurrName => "UnityEngine.OpenScene";

        protected override void Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.asset = this.asset;
            v.only = this.only;
            writer.Value(v);
        }

        // Purr's command UnityEngine.OpenScene, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.OpenScene")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 8)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int asset;
            [global::System.Runtime.InteropServices.FieldOffset(4)] public bool only;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.UnityEngine
{
    // Purr's command UnityEngine.CloseScene: PurrRunner.Send sends it, as local code's Send does (PurrCommand)
    public sealed partial class CloseScene : global::PurrNet.Cheetah.Unity.PurrCommand
    {
        public int asset = 0;

        public override string PurrName => "UnityEngine.CloseScene";

        protected override void Pack(global::PurrNet.Cheetah.Unity.PurrCommandWriter writer)
        {
            var v = new Value();
            v.asset = this.asset;
            writer.Value(v);
        }

        // Purr's command UnityEngine.CloseScene, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("UnityEngine.CloseScene")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 4)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public int asset;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's event Spawned, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    public sealed partial class Spawned : global::PurrNet.Cheetah.Unity.PurrEvent
    {

        public override string PurrName => "Spawned";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
        }

        // Purr's event Spawned, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Spawned")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 1)]
        public unsafe partial struct Value
        {
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's event Box2D.Touched, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// Two bodies started touching, or stopped: sent to each body's entity, with
    /// the other's, once for each pair of their shapes. A shape that's a sensor
    /// stops nothing, and sends them for what comes into it and leaves it, to its
    /// own body's entity and to the other's; two sensors say nothing of each other.
    ///
    /// `part` is which of this body's shapes it was, and `otherPart` which of the
    /// other's: the body's own entity for a shape that's on it, and the part's
    /// entity for a part.
    ///
    /// `other` is no entity when the other one was destroyed while they touched:
    /// its parting still comes, from `default`. A part that was destroyed while it
    /// touched is `default` too, but its body still says whose it was.
    ///
    /// `sensor` says it was a sensor's: one of the two shapes is a sensor, and the
    /// other came into it or left it.
    /// <para>Purr's event Box2D.Touched, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public sealed partial class Touched : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public bool sensor;

        public override string PurrName => "Box2D.Touched";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.other = runner.GameObjectOf(v.other);
            this.part = runner.GameObjectOf(v.part);
            this.otherPart = runner.GameObjectOf(v.otherPart);
            this.sensor = v.sensor;
        }

        // Purr's event Box2D.Touched, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Touched")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's event Box2D.Parted, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// <para>Purr's event Box2D.Parted, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public sealed partial class Parted : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public bool sensor;

        public override string PurrName => "Box2D.Parted";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.other = runner.GameObjectOf(v.other);
            this.part = runner.GameObjectOf(v.part);
            this.otherPart = runner.GameObjectOf(v.otherPart);
            this.sensor = v.sensor;
        }

        // Purr's event Box2D.Parted, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Parted")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 56)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public bool sensor;
        }
    }
}
namespace PurrNet.Cheetah.Authoring.Box2D
{
    // Purr's event Box2D.Hit, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    /// <summary>
    /// Two bodies met faster than Physics.hitSpeed: sent to each body's entity,
    /// with the other's, in the tick whose step they met in. `point` is where,
    /// `normal` the way from this body into the other, and `speed` how fast they
    /// closed, in meters a second. For what shows and sounds of a collision: how
    /// hard it was, and where.
    /// <para>Purr's event Box2D.Hit, declared in the Box2D package's box2d.purr.</para>
    /// </summary>
    public sealed partial class Hit : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject other;
        public global::UnityEngine.GameObject part;
        public global::UnityEngine.GameObject otherPart;
        public global::UnityEngine.Vector2 point;
        public global::UnityEngine.Vector2 normal;
        public float speed;

        public override string PurrName => "Box2D.Hit";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.other = runner.GameObjectOf(v.other);
            this.part = runner.GameObjectOf(v.part);
            this.otherPart = runner.GameObjectOf(v.otherPart);
            this.point = v.point;
            this.normal = v.normal;
            this.speed = v.speed;
        }

        // Purr's event Box2D.Hit, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("Box2D.Hit")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 72)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId other;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public global::PurrNet.Cheetah.Unity.PurrEntityId part;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public global::PurrNet.Cheetah.Unity.PurrEntityId otherPart;
            [global::System.Runtime.InteropServices.FieldOffset(48)] public global::UnityEngine.Vector2 point;
            [global::System.Runtime.InteropServices.FieldOffset(56)] public global::UnityEngine.Vector2 normal;
            [global::System.Runtime.InteropServices.FieldOffset(64)] public float speed;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's event PurrShown_Assembly_CSharp, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    public sealed partial class PurrShown_Assembly_CSharp : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject self;
        public int line;

        public override string PurrName => "PurrShown_Assembly_CSharp";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.self = runner.GameObjectOf(v.self);
            this.line = v.line;
        }

        // Purr's event PurrShown_Assembly_CSharp, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrShown_Assembly_CSharp")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId self;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int line;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's event PurrShown_Assembly_CSharp_bool, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    public sealed partial class PurrShown_Assembly_CSharp_bool : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject self;
        public int line;
        public bool a0;

        public override string PurrName => "PurrShown_Assembly_CSharp_bool";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.self = runner.GameObjectOf(v.self);
            this.line = v.line;
            this.a0 = v.a0;
        }

        // Purr's event PurrShown_Assembly_CSharp_bool, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrShown_Assembly_CSharp_bool")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId self;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int line;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public bool a0;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's event PurrShown_Assembly_CSharp_float3_int, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    public sealed partial class PurrShown_Assembly_CSharp_float3_int : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject self;
        public int line;
        public global::UnityEngine.Vector3 a0;
        public int a1;

        public override string PurrName => "PurrShown_Assembly_CSharp_float3_int";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.self = runner.GameObjectOf(v.self);
            this.line = v.line;
            this.a0 = v.a0;
            this.a1 = v.a1;
        }

        // Purr's event PurrShown_Assembly_CSharp_float3_int, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrShown_Assembly_CSharp_float3_int")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId self;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int line;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public global::UnityEngine.Vector3 a0;
            [global::System.Runtime.InteropServices.FieldOffset(32)] public int a1;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's event PurrShown_Assembly_CSharp_int, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    public sealed partial class PurrShown_Assembly_CSharp_int : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject self;
        public int line;
        public int a0;

        public override string PurrName => "PurrShown_Assembly_CSharp_int";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.self = runner.GameObjectOf(v.self);
            this.line = v.line;
            this.a0 = v.a0;
        }

        // Purr's event PurrShown_Assembly_CSharp_int, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrShown_Assembly_CSharp_int")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId self;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int line;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public int a0;
        }
    }
}
namespace PurrNet.Cheetah.Authoring
{
    // Purr's event PurrShown_Assembly_CSharp_int_int, as this machine's local handlers hear it: PurrRunner.On, OnVerified (PurrEvent)
    public sealed partial class PurrShown_Assembly_CSharp_int_int : global::PurrNet.Cheetah.Unity.PurrEvent
    {
        public global::UnityEngine.GameObject self;
        public int line;
        public int a0;
        public int a1;

        public override string PurrName => "PurrShown_Assembly_CSharp_int_int";

        protected override unsafe void ReadLive(byte* values, global::PurrNet.Cheetah.Unity.PurrPacket packet, global::PurrNet.Cheetah.Unity.PurrRunner runner)
        {
            var v = *(Value*)values;
            this.self = runner.GameObjectOf(v.self);
            this.line = v.line;
            this.a0 = v.a0;
            this.a1 = v.a1;
        }

        // Purr's event PurrShown_Assembly_CSharp_int_int, as the game's C lays it out
        [global::PurrNet.Cheetah.Unity.PurrType("PurrShown_Assembly_CSharp_int_int")]
        [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 32)]
        public unsafe partial struct Value
        {
            [global::System.Runtime.InteropServices.FieldOffset(0)] public global::PurrNet.Cheetah.Unity.PurrEntityId self;
            [global::System.Runtime.InteropServices.FieldOffset(16)] public int line;
            [global::System.Runtime.InteropServices.FieldOffset(20)] public int a0;
            [global::System.Runtime.InteropServices.FieldOffset(24)] public int a1;
        }
    }
}
