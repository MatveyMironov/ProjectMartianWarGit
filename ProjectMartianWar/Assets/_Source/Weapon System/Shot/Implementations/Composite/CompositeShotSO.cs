using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Composite
{
    [CreateAssetMenu(fileName = "New Composite Shot", menuName = "Weapon System/Shot/Composite")]
    public class CompositeShotSO : AShotSO
    {
        [SerializeField] private AShotSO[] parts;

        protected override IShot CreateShot()
        {
            return new CompositeShot(parts);
        }
    }
}