
using Godot;


[GlobalClass]
public partial class PlayerHealth : Node
{
    [Export] public float MaxHealth = 100.0f;

    public float CurrentHealth;

    public bool IsDead => CurrentHealth <= 0;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
		//GD.Print("player was attacked");

        if (IsDead)
            GD.Print("player lost");
    }
}
