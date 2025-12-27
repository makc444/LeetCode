using System;
using System.Collections.Generic;

internal class Program
{
    public static void Main(string[] args)
    {
        var player = new Player();
        var runState = new RunState(player);
        var jumpState = new JumpState(player);

        var stateContainer = new StateContainer(new Dictionary<Type, IState>()
        {
            { typeof(RunState), runState },
            { typeof(JumpState), jumpState },
        });

        var stateMachine = new StateMachine(stateContainer);

        // Пример использования
        stateMachine.ChangeState<RunState>();
        stateMachine.ChangeState<JumpState>();
        stateMachine.ChangeState<RunState>();
    }
}

// Игрок
public interface ITransformable
{
    int X { get; set; }
    int Y { get; set; }
}

public class Player : ITransformable
{
    public int X { get; set; }
    public int Y { get; set; }
}

// Состояния
public class RunState : IState
{
    private readonly Player _player;

    public RunState(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Enter()
    {
        Console.WriteLine("Бежит");
        for (int i = 0; i < 10; i++)
            _player.X += 10;
    }

    public void Exit()
    {
        Console.WriteLine("Перестал бежать");
    }
}

public class JumpState : IState
{
    private readonly Player _player;

    public JumpState(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Enter()
    {
        Console.WriteLine("Прыгнул");
        for (int i = 0; i < 10; i++)
            _player.Y += 10;
    }

    public void Exit()
    {
        Console.WriteLine("Приземлился");
    }
}

// Контейнер состояний
public class StateContainer
{
    private readonly Dictionary<Type, IState> _states;

    public StateContainer(Dictionary<Type, IState> states)
    {
        _states = states ?? new Dictionary<Type, IState>();
    }

    public T Get<T>() where T : IState
    {
        if (_states.TryGetValue(typeof(T), out var state))
            return (T)state;

        throw new KeyNotFoundException($"State of type {typeof(T).Name} not found");
    }
}

// Машина состояний
public class StateMachine
{
    private readonly StateContainer _stateContainer;
    private IState _currentState;

    public StateMachine(StateContainer stateContainer)
    {
        _stateContainer = stateContainer ?? throw new ArgumentNullException(nameof(stateContainer));
    }

    // Меняем состояние по типу
    public void ChangeState<T>() where T : IState
    {
        _currentState?.Exit();                 // Выход из текущего состояния
        _currentState = _stateContainer.Get<T>(); // Получаем новое состояние
        _currentState.Enter();                 // Вход в новое состояние
    }

    // Меняем состояние напрямую
    public void ChangeState(IState state)
    {
        _currentState?.Exit();
        _currentState = state;
        _currentState.Enter();
    }

    public IState CurrentState => _currentState;
}

public interface IState
{
    void Enter();
    void Exit();
}
