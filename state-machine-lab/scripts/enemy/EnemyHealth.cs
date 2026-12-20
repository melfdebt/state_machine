using Godot;
using System;

[GlobalClass]
public partial class EnemyHealth : Node
{
	[Export] public float MaxHealth=100f;
	private float _currentHealth;
	[Export(PropertyHint.Range, "0,1,0.05")]
    public float LowHealthThreshold { get; set; } = 0.3f;

	public bool IsLowHealth => _currentHealth <= MaxHealth * LowHealthThreshold;

	public bool IsFullHealth => _currentHealth >= MaxHealth;

	public bool IsDead => _currentHealth <= 0;

    public override void _Ready()
    {
        _currentHealth = MaxHealth;
    }

	public void TakeDamage(float damage)
	{
		if (IsDead || damage<= 0) return;
		_currentHealth = Mathf.Max(0,_currentHealth-damage);
		if (IsDead)
		{
			GetParent().QueueFree();
		}
	}

	public void Heal(float h)
	{
		if (IsDead||h<=0) return;
		_currentHealth = Mathf.Min(MaxHealth,_currentHealth+h);
	}

}
