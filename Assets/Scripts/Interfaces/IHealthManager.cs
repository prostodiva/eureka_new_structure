
public interface IHealthManager
{
    int CurrentHealth { get; }
    int MaxHealth { get; }

    void TakeDamage(int amount);
}