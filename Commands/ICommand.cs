public interface ICommand
{
    public void Animate();
    
    public void AnimateUndo();

    public void Undo();

    public void Redo();
}