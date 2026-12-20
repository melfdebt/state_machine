using Godot;
using System;

public partial class RetreatState : State
{

	private const float SafeDistance = 8.0f;
	public RetreatState(Enemy enemy,StateMachine stateMachine): base(enemy, stateMachine)
	{
		
	}

    public override void Enter()
    {
		GD.Print("current state: retreat");
    }

    public override void Process(double delta)
    {
        if (!_enemy.IsPlayerDetected())
		{
			_stateMachine.ChangeState(new RecoverState(_enemy,_stateMachine));
			return;
		}
		if (_enemy.GetDistanceToPlayer()>= SafeDistance)
		{
			_stateMachine.ChangeState(new RecoverState(_enemy,_stateMachine));
			return;
		}
		_enemy.MoveAwayFrom(_enemy.Player);
    }


    public override void Exit()
    {
        _enemy.StopMoving();
    }


}
