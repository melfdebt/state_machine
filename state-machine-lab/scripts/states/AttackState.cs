using Godot;
using System;

public partial class AttackState : State
{
	private EnemyHealth _enemyHealth;
	private PlayerHealth _playerHealth;
	private float _attackCooldown=1.0f;
	private float _attackTimer=0.0f;
	private const float AttackDamage = 10f;
	private const float AttackRange = 5.0f;


	public AttackState(Enemy enemy,StateMachine stateMachine): base(enemy, stateMachine)
	{
		_enemyHealth = enemy.GetNode<EnemyHealth>("EnemyHealth");
		_playerHealth = enemy.Player.GetNode<PlayerHealth>("Health"); 
	}

    public override void Enter()
    {
        GD.Print("current state: attack");
    }

    public override void Process(double delta)
    {
        if (!_enemy.IsPlayerDetected())
		{
			_stateMachine.ChangeState(new PatrolState(_enemy,_stateMachine));
			return;
		}
		if (_enemyHealth.IsLowHealth)
		{
			_stateMachine.ChangeState(new RetreatState(_enemy,_stateMachine));
			return;
		}
		if (_enemy.GetDistanceToPlayer() > AttackRange)
		{
			_stateMachine.ChangeState(new ChaseState(_enemy,_stateMachine));
			return;
		}
		_enemy.StopMoving();
		_attackTimer+=(float)delta;
		if (_attackTimer >= _attackCooldown)
		{
			_playerHealth.TakeDamage(AttackDamage);
			GD.Print("enemy attacked player");
			_attackTimer = 0.0f;
		}
    }

    public override void Exit()
    {
        _enemy.StopMoving();
    }



}
