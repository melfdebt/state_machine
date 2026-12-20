using Godot;
using System;

public partial class Enemy : CharacterBody3D
{
	[Export] public float MovementSpeed = 3.0f;
	[Export] public Node3D Player;
	[Export] public float RetreatSpeed=4.0f;
	[Export] public Godot.Collections.Array<Node3D> PatrolPoints;
	private StateMachine _stateMachine;
	private Area3D _detectionArea;
	private PlayerHealth _playerHealth;

	public StateMachine StateMachine => _stateMachine;


    public override void _Ready()
    {
        _detectionArea = GetNode<Area3D>("detectionArea");
		_stateMachine = GetNode<StateMachine>("stateMachine");
		if (Player!= null) _playerHealth = Player.GetNode<PlayerHealth>("Health");

		_stateMachine.Initialize( new PatrolState(this, _stateMachine));

    }

    public override void _PhysicsProcess(double delta)
    {
        _stateMachine.UpdateState(delta);
		MoveAndSlide();
    }

	public bool IsPlayerDetected()
	{
		if (Player==null || _playerHealth == null) return false;
		if (_playerHealth.IsDead) return false;
		return _detectionArea.OverlapsBody(Player);
	}

	public float GetDistanceToPlayer()
	{
		if (Player==null) return float.MaxValue;

		return GlobalPosition.DistanceTo(Player.GlobalPosition);

	}


	public void MoveTowards(Node3D target, float speed)
	{
		if (target == null)
		{
			StopMoving();
			return;
		}

		Vector3 direction  = target.GlobalPosition - GlobalPosition;
		direction.Y =0;

		if (direction.LengthSquared() >= 0.001f)
		{
			direction = direction.Normalized();
			Velocity = direction*speed;
		}
		else StopMoving();
	}

	public void MoveAwayFrom(Node3D target)
	{
		if (target == null)
		{
			StopMoving();
			return;
		}

		Vector3 direction  = GlobalPosition - target.GlobalPosition;
		direction.Y=0;
		
		if (direction.LengthSquared() > 0.001f)
		{
			Velocity = direction.Normalized()*RetreatSpeed;
		}
		else StopMoving();
	}

	public void StopMoving()
	{
		Velocity = Vector3.Zero;
	}


}
