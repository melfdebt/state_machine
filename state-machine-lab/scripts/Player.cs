using Godot;

public partial class Player : CharacterBody3D
{
    [Export] public float MovementSpeed { get; set; } = 5.0f;

    [Export] public float AttackDamage { get; set; } = 20.0f;

    [Export] public float AttackRange { get; set; } = 2.0f;

    [Export] public Enemy Enemy { get; set; }

    private PlayerHealth _health;

    public override void _Ready()
    {
        _health = GetNode<PlayerHealth>("Health");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_health.IsDead)
        {
            Velocity = Vector3.Zero;
            return;
        }

        MovePlayer();

        if (Input.IsActionJustPressed("attack"))
            AttackEnemy();
    }

    private void MovePlayer()
    {
        Vector2 input = Input.GetVector(
            "ui_left",
            "ui_right",
            "ui_up",
            "ui_down"
        );

        Vector3 direction = new Vector3(input.X, 0, input.Y);

        Velocity = direction * MovementSpeed;
        MoveAndSlide();
    }

    private void AttackEnemy()
    {
        if (Enemy == null || !IsInstanceValid(Enemy))
            return;

        if (GlobalPosition.DistanceTo(Enemy.GlobalPosition) > AttackRange)
            return;

        Enemy.GetNode<EnemyHealth>("EnemyHealth").TakeDamage(AttackDamage);

        GD.Print("player attacked");
    }
}
