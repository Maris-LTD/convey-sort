using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Common.Command
{
    public class CommandManager : MonoBehaviour, ICommandManager
    {
        [Inject] private readonly IEventBus _eventBus;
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
                return;
            }

            EjectService<ICommandManager>.Register(this);
        }

        private readonly Stack<ICommand> _undoStack = new();
        private readonly Stack<ICommand> _redoStack = new();

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public event Action<int> UndoStackChanged;

        private void NotifyUndoStackChanged()
        {
            UndoStackChanged?.Invoke(_undoStack.Count);
        }

        private void Start()
        {
            _eventBus.Subscribe<MoverArrivedInHolderEvent>(OnMoverArrived);
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<MoverArrivedInHolderEvent>(OnMoverArrived);

            if (Instance == this)
            {
                EjectService<ICommandManager>.Unregister();
                Instance = null;
            }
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
            NotifyUndoStackChanged();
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
                NotifyUndoStackChanged();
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
                NotifyUndoStackChanged();
            }
        }

        /// <summary>
        /// Clears all undo and redo history.
        /// </summary>
        public void Clear()
        {
            bool hadUndo = _undoStack.Count > 0;
            _undoStack.Clear();
            _redoStack.Clear();
            if (hadUndo) NotifyUndoStackChanged();
        }

        public ICommand GetFirstUndo()
        {
            return  _undoStack.Count > 0 ? _undoStack.Peek() : null;
        }
    }
}
