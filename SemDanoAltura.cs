using Game;
using GameEntitySystem;

public class SemDanoAlturaModLoader : ModLoader
{
    public override void __ModInitialize()
    {
        ModsManager.RegisterHook("OnEntityAdd", this);
    }

    public override void OnEntityAdd(Entity entity)
    {
        if (entity.FindComponent<ComponentPlayer>() == null) return;
        ComponentHealth vida = entity.FindComponent<ComponentHealth>();
        if (vida != null) vida.VoidDamageFactor = 0f;
    }
}
