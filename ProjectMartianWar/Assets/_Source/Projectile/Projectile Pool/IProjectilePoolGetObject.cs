namespace ProjectileSystem.ProjectilePool
{
    public interface IProjectilePoolGetObject
    {
        public bool TryGetObject(out AProjectile_MB projectile);
    }
}