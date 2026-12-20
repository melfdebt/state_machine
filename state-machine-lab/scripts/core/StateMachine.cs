using Godot;
using System;

[GlobalClass]
public partial class StateMachine : Node
{
	public State CurrentHealth{get; private set;}
	public void Initialize(State startingState)
	{
		CurrentHealth = startingState;
		CurrentHealth?.Enter();
	}

	public void ChangeState(State newState)
	{
		if (newState==null || newState==CurrentHealth) return ;

		CurrentHealth?.Exit();
		CurrentHealth = newState;
		CurrentHealth?.Enter();
	}

	public void UpdateState(double delta)
	{
		CurrentHealth?.Process(delta);
	}
}
