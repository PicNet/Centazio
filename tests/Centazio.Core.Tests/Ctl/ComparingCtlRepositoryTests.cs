using Centazio.Test.Lib.CompareRepos;

namespace Centazio.Core.Tests.Ctl;

public class ComparingCtlRepositoryTests {

  private FakeTimeProvider clock = null!;
  private TestingInMemoryBaseCtlRepository repo1 = null!;
  private TestingInMemoryBaseCtlRepository repo2 = null!;
  private ComparingCtlRepository ctl = null!;

  [SetUp] public void SetUp() {
    clock = F.Clock();
    (repo1, repo2) = (new TestingInMemoryBaseCtlRepository(clock), new TestingInMemoryBaseCtlRepository(clock));
    ctl = new ComparingCtlRepository(repo1, repo2, clock);
  }

  [TearDown] public async Task TearDown() => await ctl.DisposeAsync();

  [Test] public async Task Test_created_maps_are_written_to_both_repositories() {
    var created = await ctl.CreateSysMap(C.System1Name, C.CoreEntityName, [NewMap()]);

    Assert.That(Json.ValidateJsonEquivalent(await repo1.GetAllMaps(), created));
    Assert.That(Json.ValidateJsonEquivalent(await repo2.GetAllMaps(), created));
  }

  [Test] public async Task Test_maps_only_in_second_repository_are_detected() {
    await repo2.CreateSysMap(C.System1Name, C.CoreEntityName, [NewMap()]);

    Assert.ThrowsAsync<Exception>(() => ctl.GetMapsFromSystemIds(C.System1Name, C.CoreEntityName, [C.Sys1Id1]));
  }

  [Test] public async Task Test_entity_changes_are_written_to_both_repositories() {
    await ctl.SaveEntityChanges([NewChange()]);

    var changes = await ctl.GetEntityChanges(C.CoreEntityName, DateTime.MinValue);

    Assert.That(changes, Has.Count.EqualTo(1));
    Assert.That(Json.ValidateJsonEquivalent(await repo2.GetEntityChanges(C.CoreEntityName, DateTime.MinValue), changes));
  }

  [Test] public async Task Test_entity_changes_only_in_second_repository_are_detected() {
    await repo2.SaveEntityChanges([NewChange()]);

    Assert.ThrowsAsync<Exception>(() => ctl.GetEntityChanges(C.CoreEntityName, DateTime.MinValue));
    Assert.ThrowsAsync<Exception>(() => ctl.GetEntityChanges(C.System1Name, C.SystemEntityName, DateTime.MinValue));
  }

  private Map.Created NewMap() {
    var core = F.NewCoreEntity("first", "last", clock.UtcNow(), C.CoreE1Id1);
    return Map.Create(C.System1Name, core.CoreEntity, clock.UtcNow()).SuccessCreate(C.Sys1Id1, new("checksum"));
  }

  private EntityChange NewChange() =>
      EntityChange.Create(C.CoreEntityName, C.CoreE1Id1, C.System1Name, C.SystemEntityName, C.Sys1Id1, null, F.NewCoreEntity("first", "last", clock.UtcNow(), C.CoreE1Id1).CoreEntity, clock.Tick());
}
