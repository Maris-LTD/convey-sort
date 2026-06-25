using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using UnityEngine;

namespace BallSort.Common.Command
{
    public class CommandManager : MonoBehaviour
    {
        public static CommandManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        private readonly Stack<ICommand> _undoStack = new();
        private readonly Stack<ICommand> _redoStack = new();

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        private void Start()
        {
            GameplayEventBus.Subscribe<MoverArrivedInHolderEvent>(OnMoverArrived);
        }

        private void OnDestroy()
        {
            GameplayEventBus.Unsubscribe<MoverArrivedInHolderEvent>(OnMoverArrived);
        }

        private void OnMoverArrived(MoverArrivedInHolderEvent evt)
        {
            if (evt.Holder == null) return;

            bool shouldClear = false;
            foreach (var cmd in _undoStack)
            {
                if (cmd is ReleaseMoverCommand releaseCmd && releaseCmd.SourceHolder == evt.Holder)
                {
                    shouldClear = true;
                    break;
                }
            }

            if (shouldClear)
            {
                Clear();
            }
        }

        /// <summary>
        /// Executes a command and adds it to the undo stack.
        /// Clears the redo stack.
        /// </summary>
        /// <param name="command">The command to execute.</param>
        public void ExecuteCommand(ICommand command)
        {
            if (command == null) return;
            
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
        }

        /// <summary>
        /// Undoes the last executed command.
        /// </summary>
        public bool Undo()
        {
            if (_undoStack.Count > 0)
            {
                var command = _undoStack.Pop();
                bool result = command.Undo();
                _redoStack.Push(command);
                return result;
            }

            return false;
        }

        /// <summary>
        /// Redoes the last undone command.
        /// </summary>
        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var command = _redoStack.Pop();
                command.Execute();
                _undoStack.Push(command);
            }
        }

        /// <summary>
        /// Clears all undo and redo history.
        /// </summary>
        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public ICommand GetFirstUndo()
        {
            return  _undoStack.Count > 0 ? _undoStack.Peek() : null;
        }
    }
}
