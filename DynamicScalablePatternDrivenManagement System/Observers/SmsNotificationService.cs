
// observer 
public class SmsNotificationService : INotificationsObserver
{
    public void OnOrderChanged(Eventdata data)
    {
        SendSMS(data);
    }

    public void SendSMS(Eventdata data)
    {
        Console.WriteLine($" CustomerName is : {data.CustomerName} \n " +
                         $"OrderId : {data.OrderId} \n " +
                         $"customerPhone : {data.customerPhone}  \n " +
                         $"AmountPaid : {data.AmountPaid} ");
    }
}

