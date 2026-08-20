
// Publisher
public class SystemChanging : ISubject
{
    public List<INotificationsObserver> _observers = new List<INotificationsObserver>();


    public void Subscribe(INotificationsObserver INotificationsObserver)
    {
        _observers.Add(INotificationsObserver);
    }

    public void Unbscribe(INotificationsObserver INotificationsObserver)
    {
        _observers.Remove(INotificationsObserver);
    }


    public void Notify(Eventdata eventdata)
    {
        foreach(var Observer in _observers)
        {
            Observer.OnOrderChanged(eventdata);
        }

    }

    public void MakeOrder(string customerName , string customerPhone, Order Order)
    {
        Eventdata eventdata = new Eventdata
        {
            OrderId = 1543,
            CustomerName = customerName,
            customerPhone = customerPhone,
            AmountPaid = 0,
            EventDate = DateTime.Now,
            IsPaymentSuccessful = true,
            OrderCompleted = Order,

        };

        Console.WriteLine("[ new order ....]");
        Notify(eventdata);

    }
  
}

