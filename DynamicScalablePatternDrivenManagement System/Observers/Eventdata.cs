public class Eventdata
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }

    public int AmountPaid { get; set; }

    public bool IsPaymentSuccessful { get; set; }
     
    public string  customerPhone { get; set;}
    public DateTime EventDate { get; set; }

    public Order OrderCompleted { get; set; }

}

