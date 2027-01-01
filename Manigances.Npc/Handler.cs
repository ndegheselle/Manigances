using Godot;

namespace Manigances.Npc;

public record EntityState
{
}

public abstract partial class Handler : Node
{
    public List<EntityState> Entities { get; init; }

    /// <summary>
    /// Apply current behavior of the entity based on state
    /// </summary>
    public override void _PhysicsProcess(double delta)
    {
        foreach (var entity in Entities)
            Sense(entity);
        foreach (var entity in Entities)
            Behave(entity);
    }
    
    /// <summary>
    /// Check for collision, how the entities view things, and so on
    /// </summary>
    protected abstract void Sense(EntityState entity);
    /// <summary>
    /// Represent complex behavior like tree with if and nested actions calls
    /// </summary>
    protected abstract void Behave(EntityState entity);
}