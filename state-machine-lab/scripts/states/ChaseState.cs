using Godot;
using System;

public partial class ChaseState : State
{
	private EnemyHealth _health;
	public ChaseState(Enemy enemy, StateMachine stateMachine) : base(enemy, stateMachine)
	{
		_health = enemy.GetNode<EnemyHealth>("EnemyHealth");
	}
    public override void Enter()
    {
        GD.Print("current state: chase");
    }

    public override void Process(double delta)
    {
        if (!_enemy.IsPlayerDetected())
		{
			_stateMachine.ChangeState(new PatrolState(_enemy, _stateMachine));
			return;
		}

		if (_health.IsLowHealth)
		{
			_stateMachine.ChangeState(new RetreatState(_enemy,_stateMachine));
			return;
		}

		if (_enemy.GetDistanceToPlayer() <= 2.0f)
		{
			_stateMachine.ChangeState(new AttackState(_enemy,_stateMachine));
			return;
		}
		_enemy.MoveTowards(_enemy.Player,_enemy.MovementSpeed);
    }

    public override void Exit()
    {
        _enemy.StopMoving();
    }



}
