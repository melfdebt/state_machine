using Godot;
using System;

public abstract partial class State : RefCounted
{
	protected Enemy _enemy;
	protected StateMachine _stateMachine;

	protected State(Enemy e, StateMachine sm)
	{
		_enemy = e;
		_stateMachine = sm;
	}

	public abstract void Exit();
	public abstract void Process(double delta);
	public abstract void Enter();

}
