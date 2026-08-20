
//function in any observer
public interface ISubject
{
    public void Subscribe(INotificationsObserver INotificationsObserver);
    public void Unbscribe(INotificationsObserver INotificationsObserver);
    public void Notify(Eventdata eventdata);
}

