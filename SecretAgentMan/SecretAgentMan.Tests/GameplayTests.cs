using BroncoSettingsParser;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using RetroGame.Input;
using SecretAgentMan.Scenes.Rooms;
using SecretAgentMan.Sprites;
using GameScene = SecretAgentMan.Scenes.IngameScene;

[assembly: DoNotParallelize]

namespace SecretAgentMan.Tests;

[TestClass]
public sealed class GameplayTests
{
    [TestInitialize]
    public void SetUp()
    {
        Game1.Random = new Random(123);
        Game1.Settings = new Parser(new FileInfo(Path.Combine(AppContext.BaseDirectory, "config.bronco"))).Parse().Settings;
    }

    private static RoomList CreateRooms(Player player, FireList fire, int level) =>
        new(player, fire, level, static (index, name) => new Room(index, name, new RoomBackground()));

    private static T Read<T>(object instance, string field) =>
        (T)instance.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(instance)!;

    private static void Set(object instance, string field, object value) =>
        instance.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(instance, value);

    [TestMethod]
    public void ResumingSceneKeepsPlayerAmmoAndNpcTargetReferences()
    {
        var scene = new GameScene(null!, 0, CreateRooms);
        var player = Read<Player>(scene, "_player");
        player.BulletsLeft = 3;
        player.AmmoBoxes = 2;
        player.X = 200;
        scene.BeginScene();
        scene.BeginScene();
        Assert.AreSame(player, Read<Player>(scene, "_player"));
        Assert.AreEqual(3, player.BulletsLeft);
        Assert.AreEqual(2, player.AmmoBoxes);
        Assert.AreEqual(200f, player.X);
        var rooms = Read<RoomList>(scene, "_roomList");
        for (var i = 0; i < rooms.Count; i++)
            foreach (var npc in rooms.GetRoom(i).Npcs.Where(n => n.Status == Npc.StatusSpyUndetected))
                Assert.AreSame(player, Read<Player>(npc, "_player"));
    }

    [TestMethod]
    public void NewLevelResetsLevelProgressButPreservesGameScoreAndPlayerIdentity()
    {
        var scene = new GameScene(null!, 0, CreateRooms) { Score = 321 };
        var player = Read<Player>(scene, "_player");
        Set(scene, "_currentRoomIndex", 7);
        Set(scene, "_killedSpyCount", 999);
        Set(scene, "_killsRequired", -1);
        scene.StartLevel(1);
        Assert.AreSame(player, Read<Player>(scene, "_player"));
        Assert.AreEqual(0, Read<int>(scene, "_currentRoomIndex"));
        Assert.AreEqual(0, Read<int>(scene, "_killedSpyCount"));
        Assert.IsGreaterThan(0, Read<int>(scene, "_killsRequired"));
        Assert.AreEqual(321, scene.Score);
        Assert.AreEqual((float)Player.PlayerStartX, player.X);
        Assert.AreEqual((float)Player.PlayerStartY, player.Y);
    }

    [TestMethod]
    public void RoomCrossingUpdatesTheNewRoomInTheSameTick()
    {
        var scene = new GameScene(null!, 0, CreateRooms);
        var rooms = Read<RoomList>(scene, "_roomList");
        for (var i = 0; i < rooms.Count; i++)
        {
            rooms.GetRoom(i).Coins.Clear();
            rooms.GetRoom(i).Ammos.Clear();
            rooms.GetRoom(i).Briefcase = null;
            rooms.GetRoom(i).Bomb = null;
        }
        var player = Read<Player>(scene, "_player");
        player.X = 615;
        var keyboard = (KeyboardStateChecker)typeof(RetroGame.Scene.IngameScene)
            .GetProperty("Keyboard", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        typeof(KeyboardStateChecker).GetProperty("KeyboardState", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(keyboard, new KeyboardState(Keys.Right));
        scene.Update(new GameTime(), 12);
        Assert.AreEqual(1, Read<int>(scene, "_currentRoomIndex"));
        Assert.AreEqual(0, Read<int>(rooms.GetRoom(0).Npcs[0], "_ticksSinceGunToggle"));
        Assert.AreEqual(1, Read<int>(rooms.GetRoom(1).Npcs[0], "_ticksSinceGunToggle"));
    }

    [TestMethod]
    public void BriefcasesAndBombReservePositionsInTheirOwnRooms()
    {
        for (var seed = 0; seed < 10; seed++)
        {
            Game1.Random = new Random(seed);
            var rooms = CreateRooms(new Player([]), [], 0);
            var briefcases = 0;
            var bombs = 0;
            for (var i = 0; i < rooms.Count; i++)
            {
                var room = rooms.GetRoom(i);
                var item = (RetroGame.Sprites.Sprite?)room.Briefcase ?? room.Bomb;
                if (item == null)
                    continue;
                Assert.AreNotEqual(0, i);
                Assert.AreEqual(item.IntX, room.ObjectPositions[room.ObjectPositions.Count - 1].X);
                Assert.AreEqual(item.IntY, room.ObjectPositions[room.ObjectPositions.Count - 1].Y);
                Assert.IsTrue(room.ObjectPositions.Take(room.ObjectPositions.Count - 1)
                    .All(position => position.DistanceIsAcceptable(item.IntX, item.IntY)));
                if (room.Briefcase != null) briefcases++;
                if (room.Bomb != null) bombs++;
            }
            Assert.AreEqual(4, briefcases);
            Assert.AreEqual(1, bombs);
        }
    }

    [TestMethod]
    public void BombExpiryDependsOnUpdatesRatherThanDrawCalls()
    {
        var bomb = new Bomb(0, 0, 0) { FlashState = true };
        for (var i = 0; i < 10; i++) bomb.Draw(null!);
        Assert.IsFalse(bomb.IsFinished);
        bomb.Act(1);
        bomb.Act(2);
        Assert.IsFalse(bomb.IsFinished);
        bomb.Act(3);
        Assert.IsTrue(bomb.IsFinished);
    }

    [TestMethod]
    public void AllExpiredProjectilesAreRemovedFromBothLists()
    {
        var fire = new IngameFire();
        fire.PlayerFire.Add(new Fire(true, false, 640, 0));
        fire.PlayerFire.Add(new Fire(true, false, -26, 0));
        var survivor = new Fire(true, false, 100, 0);
        fire.PlayerFire.Add(survivor);
        fire.EnemyFire.Add(new Fire(false, true, -30, 0));
        fire.RemoveDeadFire();
        Assert.HasCount(1, fire.PlayerFire);
        Assert.AreSame(survivor, fire.PlayerFire[0]);
        Assert.IsEmpty(fire.EnemyFire);
    }

    [TestMethod]
    public void ReusedDrawOrderIsStableAndDoesNotChangeSimulationOrder()
    {
        var first = Npc.CreateBonus(0); first.Y = 20;
        var second = Npc.CreateBonus(1); second.Y = 10;
        var third = Npc.CreateBonus(2); third.Y = 20;
        var npcs = new NpcList { first, second, third };
        var ordered = npcs.YSorted();
        CollectionAssert.AreEqual(new[] { second, first, third }, ordered);
        CollectionAssert.AreEqual(new[] { first, second, third }, npcs);
        second.Y = 30;
        Assert.AreSame(ordered, npcs.YSorted());
        CollectionAssert.AreEqual(new[] { first, third, second }, ordered);
    }

    [TestMethod]
    public void BonusTimerStartsOnActivationAndUsesOnlyGameTime()
    {
        var scene = new SecretAgentMan.Scenes.BonusLevelScene(null!, 0, points => points);
        Set(scene, "_elapsed", TimeSpan.FromSeconds(1000));
        Game1.BonusRoundSeconds = 20;
        scene.BeginScene();
        Assert.AreEqual(TimeSpan.Zero, Read<TimeSpan>(scene, "_elapsed"));
        scene.Coins.Clear();
        var npcs = (NpcList)scene.GetType().GetProperty("Npcs", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        npcs.Clear();
        var fire = Read<IngameFire>(scene, "_fire");
        fire.PlayerFire.Add(new Fire(true, false, 640, 0));
        scene.Update(new GameTime(TimeSpan.FromSeconds(500), TimeSpan.FromSeconds(0.5)), 1);
        Assert.AreEqual(0, Read<int>(scene, "_secondsPassed"));
        Assert.IsEmpty(fire.PlayerFire);
        scene.Update(new GameTime(TimeSpan.FromSeconds(501), TimeSpan.FromSeconds(0.5)), 2);
        Assert.AreEqual(1, Read<int>(scene, "_secondsPassed"));
    }

    [TestMethod]
    public void StartSceneConsumesCompletedHighscoreTaskAndAnimatesOnlyWhenVisible()
    {
        var result = new sam_online_highscore_toolkit.GlobalHighscoreList();
        var scene = new SecretAgentMan.Scenes.IntroductionScenes.StartScene(null!, 0, 0, Task.FromResult(result));
        scene.Update(new GameTime(), 1);
        Assert.AreSame(result, Game1.GlobalHighscores);
        var before = Read<int>(Game1.HighScore, "_listY");
        scene.Update(new GameTime(), 11);
        Assert.AreEqual(before, Read<int>(Game1.HighScore, "_listY"));
        Set(scene, "_state", SecretAgentMan.Scenes.IntroductionScenes.StartSceneState.HighScore);
        scene.Update(new GameTime(), 12);
        Assert.AreEqual(before - 1, Read<int>(Game1.HighScore, "_listY"));
    }

    [TestMethod]
    public void NonQualifyingHighscoreCanExitAndStillAnimates()
    {
        var scene = new SecretAgentMan.Scenes.HighScoreScene(null!, -1,
            SecretAgentMan.Scenes.GameOverScenes.GameOverReason.PlayerDied);
        scene.Update(new GameTime(), 3);
        Assert.IsTrue(Read<RetroGame.GameEventPointer>(scene, "_editEnded").Occured);
        var before = Read<int>(Game1.HighScore, "_listY");
        scene.Update(new GameTime(), 4);
        Assert.AreEqual(before - 1, Read<int>(Game1.HighScore, "_listY"));
    }

    [TestMethod]
    public void LevelSettingsAreReadOnceAndInvalidCountsAreRejected()
    {
        var calls = new Dictionary<string, int>();
        string? Setting(string key)
        {
            calls[key] = (calls.TryGetValue(key, out var count) ? count : 0) + 1;
            if (key.EndsWith("RoomNames")) return "a;b;c;d;e;f;g;h;i;j";
            return "1,2,3,4,5,6,7,8,9,10";
        }
        var config = LevelConfiguration.Load(1, Setting, new Random(1));
        Assert.AreEqual(10, config.Spies[9]);
        Assert.IsTrue(calls.All(pair => pair.Value == 1 && pair.Key.StartsWith("Level2")));
        Assert.Throws<FormatException>(() => LevelConfiguration.ParseCounts("test", "1,2"));
        Assert.Throws<FormatException>(() => LevelConfiguration.ParseCounts("test", "1,1,1,1,1,1,1,1,1,-1"));
    }
}
