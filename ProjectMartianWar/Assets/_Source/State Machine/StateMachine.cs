using System;
using System.Collections.Generic;
using Unity.VisualScripting;

namespace HierarchicalStateMachine
{
    public class StateMachine
    {
        private IState _currentState;

        private readonly Dictionary<Type, List<Transition>> _transitions = new();
        private List<Transition> _currentTransitions = new();
        private readonly List<Transition> _anyTransitions = new();

        private readonly static List<Transition> EmptyTransitions = new(0);

        public void Tick()
        {
            if (TryGetTransition(out Transition transition))
            {
                SetState(transition.To);
            }

            _currentState?.Update();
        }

        public void SetState(IState state)
        {
            if (state == null) { return; }
            if (state == _currentState) { return; }

            _currentState?.Exit();
            _currentState = state;

            _transitions.TryGetValue(_currentState.GetType(), out _currentTransitions);
            _currentTransitions ??= EmptyTransitions;

            _currentState?.Enter();
        }

        public void AddTransition(IState from, IState to, Func<bool> predicate)
        {
            if (_transitions.TryGetValue(from.GetType(), out var transitions) == false)
            {
                transitions = new List<Transition>();
                _transitions[from.GetType()] = transitions;
            }

            transitions.Add(new Transition(to, predicate));
        }

        public void AddAnyTransition(IState state, Func<bool> predicate)
        {
            _anyTransitions.Add(new Transition(state, predicate));
        }

        private class Transition
        {
            public Func<bool> Condition { get; }
            public IState To { get; }

            public Transition(IState to, Func<bool> condition)
            {
                To = to;
                Condition = condition;
            }
        }

        private bool TryGetTransition(out Transition transition)
        {
            foreach (var anyTransition in _anyTransitions)
            {
                if (anyTransition.To == _currentState) { continue; }

                if (anyTransition.Condition())
                {
                    transition = anyTransition;
                    return true;
                }
            }

            foreach (var currentTransition in _currentTransitions)
            {
                if (currentTransition.To == _currentState) { continue; }

                if (currentTransition.Condition())
                {
                    transition = currentTransition;
                    return true;
                }
            }

            transition = null;
            return false;
        }
    }
}