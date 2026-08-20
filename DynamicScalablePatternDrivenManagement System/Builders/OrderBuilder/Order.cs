
// this is Product of builder that store the greation order by builder
public class Order
{
    public Booking booking { get; set; }
    public ISeatingPlace Seating { get; set; }
    public List<IFood> foods { get; set; } = new List<IFood>();
    public List<IDrinks> drinks { get; set; } = new List<IDrinks>();
    public Tableseats tableseats { get; set; }


    public void Display()
    {
        Console.WriteLine(booking.AssigenType());
        Seating.GetDescription();

        foreach (IFood food in foods)
        {
            food.Make();
        }
        foreach (IDrinks drinks in drinks)
        {
            drinks.Prepare();
        }
    }
}

