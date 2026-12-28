using NUnit.Framework;

public class ProgressionSaveTests
{
    [Test]
    public void RecordWin_UnlocksNextLevel()
    {
        ProgressSaveService service = new ProgressSaveService(new MemoryProgressStore());
        Assert.IsTrue(service.Data.IsUnlocked(1));
        Assert.IsFalse(service.Data.IsUnlocked(2));

        service.RecordWin(1, 800, 2, 2);

        Assert.IsTrue(service.Data.IsUnlocked(2));
        Assert.AreEqual(800, service.Data.GetOrCreate(1).bestScore);
        Assert.AreEqual(2, service.Data.GetOrCreate(1).bestStars);
    }

    [Test]
    public void SaveAndLoad_RestoresProgress()
    {
        MemoryProgressStore store = new MemoryProgressStore();
        ProgressSaveService writer = new ProgressSaveService(store);
        writer.RecordWin(1, 1200, 3, 2);

        ProgressSaveService reader = new ProgressSaveService(store);
        Assert.AreEqual(ProgressData.CurrentVersion, reader.Data.version);
        Assert.IsTrue(reader.Data.IsUnlocked(2));
        Assert.AreEqual(1200, reader.Data.GetOrCreate(1).bestScore);
        Assert.AreEqual(3, reader.Data.GetOrCreate(1).bestStars);
    }

    [Test]
    public void Replay_DoesNotReduceBestScoreOrStars()
    {
        ProgressSaveService service = new ProgressSaveService(new MemoryProgressStore());
        service.RecordWin(1, 1500, 3, 2);
        service.RecordWin(1, 700, 1, 2);

        LevelProgressRecord record = service.Data.GetOrCreate(1);
        Assert.AreEqual(1500, record.bestScore);
        Assert.AreEqual(3, record.bestStars);
        Assert.IsTrue(service.Data.IsUnlocked(2));
    }

    [Test]
    public void CorruptOrMissingSave_FallsBackToSafeDefault()
    {
        ProgressData empty = ProgressSaveService.Parse(null);
        ProgressData garbage = ProgressSaveService.Parse("{ this is not valid json");
        ProgressData future = ProgressSaveService.Parse("{\"version\":99,\"highestUnlockedLevelId\":8}");
        ProgressData zeroUnlock = ProgressSaveService.Parse("{\"version\":1,\"highestUnlockedLevelId\":0}");

        Assert.AreEqual(1, empty.highestUnlockedLevelId);
        Assert.AreEqual(1, garbage.highestUnlockedLevelId);
        Assert.AreEqual(1, future.highestUnlockedLevelId);
        Assert.AreEqual(1, zeroUnlock.highestUnlockedLevelId);
        Assert.IsTrue(empty.IsUnlocked(1));
        Assert.IsFalse(empty.IsUnlocked(2));
    }
}
