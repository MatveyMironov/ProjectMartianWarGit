namespace WeaponSystem.Shooter.Implementations.Sequence
{
    public class SequenceShooter : IShooter
    {
        private readonly IShooter[] _shooters;

        public SequenceShooter(IShooter[] shooters)
        {
            _shooters = shooters ?? throw new System.ArgumentNullException(nameof(shooters));
        }

        private int _currentShooter = 0;

        public void Shoot()
        {
            _shooters[_currentShooter].Shoot();

            _currentShooter++;
            if (_currentShooter >= _shooters.Length)
            {
                _currentShooter = 0;
            }
        }
    }
}