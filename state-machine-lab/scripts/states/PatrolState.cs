using Godot;
using System;

public partial class PatrolState : State
{
	private int _currentPointIdx=0;
	public PatrolState(Enemy enemy,StateMachine stateMachine):base(enemy,stateMachine)
	{
		
	}

    public override void Enter()
    {
        GD.Print("current state: patrol");
    }

    public override void Process(double delta)
    {
        if (_enemy.IsPlayerDetected())
		{
			_stateMachine.ChangeState(new ChaseState(_enemy,_stateMachine));
			return;
		}
		if (_enemy.PatrolPoints==null || _enemy.PatrolPoints.Count == 0)
		{
			_enemy.StopMoving();
			return;
		}

		Node3D target = _enemy.PatrolPoints[_currentPointIdx];
		_enemy.MoveTowards(target,_enemy.MovementSpeed);

		if (_enemy.GlobalPosition.DistanceTo(target.GlobalPosition) < 0.5f)
		{
			_currentPointIdx= (_currentPointIdx +1) %_enemy.PatrolPoints.Count;
		}
    }

    public override void Exit()
    {
        _enemy.StopMoving();
    }



}
