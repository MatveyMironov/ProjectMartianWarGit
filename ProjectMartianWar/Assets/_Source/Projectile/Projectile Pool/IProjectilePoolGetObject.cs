namespace ProjectileSystem.ProjectilePool
{
    public interface IProjectilePoolGetObject
    {
        public bool TryGetObject(out Projectile_MB projectile);
    }
}