using System.Reflection;
using Centazio.Test.Lib.InMemRepos;

namespace Centazio.Test.Lib.CompareRepos;

public class ComparingCtlRepository(AbstractCtlRepository repo1, AbstractCtlRepository repo2, TimeProvider clock) : AbstractCtlRepository(clock) {

  
  public override async Task<SystemState?> GetSystemState(SystemName system, LifecycleStage stage) {
    var (result1, result2) = (await repo1.GetSystemState(system, stage), await repo2.GetSystemState(system, stage));
    return ValidateAndReturn(result1, result2);
  }

  public override async Task<SystemState> CreateSystemState(SystemName system, LifecycleStage stage) {
    var (result1, result2) = (await repo1.CreateSystemState(system, stage), await repo2.CreateSystemState(system, stage));
    return ValidateAndReturn(result1, result2);
  }

  public override async Task<SystemState> SaveSystemState(SystemState state) {
    var (result1, result2) = (await repo1.SaveSystemState(state), await repo2.SaveSystemState(state));
    return ValidateAndReturn(result1, result2);
  }

  public override async Task<ObjectState?> GetObjectState(SystemState system, ObjectName obj) {
    var (result1, result2) = (await repo1.GetObjectState(system, obj), await repo2.GetObjectState(system, obj));
    return ValidateAndReturn(result1, result2);
  }

  public override async Task<ObjectState> CreateObjectState(SystemState system, ObjectName obj, DateTime nextcheckpoint) {
    var (result1, result2) = (await repo1.CreateObjectState(system, obj, nextcheckpoint), await repo2.CreateObjectState(system, obj, nextcheckpoint));
    return ValidateAndReturn(result1, result2);
  }

  public override async Task<ObjectState> SaveObjectState(ObjectState state) {
    var (result1, result2) = (await repo1.SaveObjectState(state), await repo2.SaveObjectState(state));
    return ValidateAndReturn(result1, result2);
  }

  protected override Task<List<Map.Created>> CreateMapImpl(SystemName system, CoreEntityTypeName coretype, List<Map.Created> tocreate) => 
      InvokeBoth<Map.Created>(nameof(CreateMapImpl), () => [system, coretype, tocreate.Select(m => m with {}).ToList()]);

  protected override Task<List<Map.Updated>> UpdateMapImpl(SystemName system, CoreEntityTypeName coretype, List<Map.Updated> toupdate) => 
      InvokeBoth<Map.Updated>(nameof(UpdateMapImpl), () => [system, coretype, toupdate.Select(m => m with {}).ToList()]);

  protected override Task<List<Map.CoreToSysMap>> GetExistingMapsByIds<V>(SystemName system, CoreEntityTypeName coretype, List<V> ids) => 
      InvokeBoth<Map.CoreToSysMap>(nameof(GetExistingMapsByIds), () => [system, coretype, ids], typeof(V));

  protected override Task<List<EntityChange>> SaveEntityChangesImpl(List<EntityChange> batch) => 
      InvokeBoth<EntityChange>(nameof(SaveEntityChangesImpl), () => [batch]);

  public override async Task<List<EntityChange>> GetEntityChanges(CoreEntityTypeName coretype, DateTime after) {
    var (result1, result2) = (await repo1.GetEntityChanges(coretype, after), await repo2.GetEntityChanges(coretype, after));
    return ValidateAndReturn(result1, result2);
  }

  public override async Task<List<EntityChange>> GetEntityChanges(SystemName system, SystemEntityTypeName systype, DateTime after) {
    var (result1, result2) = (await repo1.GetEntityChanges(system, systype, after), await repo2.GetEntityChanges(system, systype, after));
    return ValidateAndReturn(result1, result2);
  }

  public override Task<IDbTransactionWrapper> BeginTransaction(IDbTransactionWrapper? reuse = null) => Task.FromResult<IDbTransactionWrapper>(new EmptyTransactionWrapper());
  public override Task<ICtlRepository> Initialise() => Task.FromResult<ICtlRepository>(this);

  public override async ValueTask DisposeAsync() {
    await repo1.DisposeAsync();
    await repo2.DisposeAsync();
  }
  
  private async Task<List<T>> InvokeBoth<T>(string method, Func<object[]> args, Type? generictype = null) {
    var (result1, result2) = (await Invoke<List<T>>(repo1, method, args(), generictype), await Invoke<List<T>>(repo2, method, args(), generictype));
    return ValidateAndReturn(result1, result2);
  }

  private static async Task<T> Invoke<T>(AbstractCtlRepository repo, string method, object[] args, Type? generictype) {
    var m = repo.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new Exception($"method [{method}] not found on [{repo.GetType().Name}]");
    if (generictype is not null) m = m.MakeGenericMethod(generictype);
    return await (Task<T>) (m.Invoke(repo, args) ?? throw new Exception($"method [{method}] on [{repo.GetType().Name}] returned null"));
  }
  
  private List<T> ValidateAndReturn<T>(List<T> a, List<T> b) {
    Json.ValidateJsonEqual(a.Cast<object>(), b.Cast<object>(), repo1.GetType().Name, repo2.GetType().Name);
    return a;
  }
  
  private T ValidateAndReturn<T>(T a, T b) {
    Json.ValidateJsonEqual(a, b, repo1.GetType().Name, repo2.GetType().Name);
    return a;
  }
  
}

