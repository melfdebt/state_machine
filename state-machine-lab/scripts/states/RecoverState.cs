using Godot;
using System;

public partial class RecoverState : State
{
	private EnemyHealth _health;
	private const float RecoverSpeed = 15.0f;

	public RecoverState(Enemy enemy,StateMachine stateMachine) : base(enemy, stateMachine)
	{
		_health = enemy.GetNode<EnemyHealth>("EnemyHealth");
	}
    public override void Enter()
    {
        GD.Print("current state: recover");
		_enemy.StopMoving();
    }

    public override void Process(double delta)
    {
        _health.Heal(RecoverSpeed * (float)delta);


		if (_health.IsFullHealth)
		{
			if (_enemy.IsPlayerDetected())
			{
				_stateMachine.ChangeState(new ChaseState(_enemy,_stateMachine));
				return;
			}
			else
			{
				_stateMachine.ChangeState(new PatrolState(_enemy,_stateMachine));
				return;
			}
		}
		else
		{
			if (_enemy.IsPlayerDetected())
			{
				_stateMachine.ChangeState(new RetreatState(_enemy,_stateMachine));
				return;
			}
		}
		
    }

    public override void Exit()
    {
        _enemy.StopMoving();
    }



}
