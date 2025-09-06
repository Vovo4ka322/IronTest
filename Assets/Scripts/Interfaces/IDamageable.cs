public interface IDamageable
{
    public int OwnerLayer { get; }
    
    public void ApplyDamage(int damage);
}