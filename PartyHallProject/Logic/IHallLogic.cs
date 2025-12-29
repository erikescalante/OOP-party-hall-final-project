namespace PartyHallProject.Logic;

internal interface IHallLogic
{
    public bool Exist<T>(string identify) where T : class;
    public T? Get<T>(string identify) where T : class;
    public void Add<T>(T entity) where T : class;
    public void Quit<T>(string identify) where T : class;
}