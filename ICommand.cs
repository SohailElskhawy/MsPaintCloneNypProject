namespace MsPaintCloneNypProject
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}