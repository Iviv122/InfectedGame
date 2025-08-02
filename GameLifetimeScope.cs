using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // mechanics
        builder.Register<Infection>(Lifetime.Singleton);
        builder.Register<Cure>(Lifetime.Singleton);
        builder.RegisterEntryPoint<WorldTick>();


        //UI
        builder.RegisterComponentInHierarchy<CureProgressBar>();
        builder.RegisterComponentInHierarchy<InfectionProgressBar>();
        builder.RegisterComponentInHierarchy<CureCycleProgressBar>();
        builder.RegisterComponentInHierarchy<InfectionCycleProgressBar>();
        builder.RegisterComponentInHierarchy<SpawnOnGain>();
    }
}
