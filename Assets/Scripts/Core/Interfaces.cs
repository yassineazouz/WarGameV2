namespace Wargame.Core
{
    public interface IGameEntity
    {
        string Id { get; }
        string Name { get; }
    }

    public interface IUpdatable
    {
        void Update(float deltaTime);
    }

    public interface ISelectable
    {
        bool IsSelected { get; set; }
        void OnSelected();
        void OnDeselected();
    }
}
