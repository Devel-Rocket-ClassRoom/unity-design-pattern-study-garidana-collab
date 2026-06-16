using System.Collections.Generic;

public class CommandInvoker
{
    // undo redo를 할때마다 stack에 담아줘야 다시 뽑아 read 할 수 있음.
    private Stack<ICommand> undoStack = new Stack<ICommand>();
    private Stack<ICommand> redoStack = new Stack<ICommand>();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        undoStack.Push(command);
        redoStack.Clear();
    }

    public void Undo()
    {
        if (undoStack.Count > 0)
        {
            ICommand activeCommand = undoStack.Pop();
            redoStack.Push(activeCommand);   // 되돌린 커맨드는 redo 스택으로
            activeCommand.Undo();
        }
    }

    public void Redo()
    {
        if (redoStack.Count > 0)
        {
             ICommand activeCommand = redoStack.Pop();
            undoStack.Push(activeCommand);   // 다시 실행한 커맨드는 undo 스택으로
            activeCommand.Execute();
        }
    }

    public bool CanUndo() => undoStack.Count > 0;
    public bool CanRedo() => redoStack.Count > 0;
}