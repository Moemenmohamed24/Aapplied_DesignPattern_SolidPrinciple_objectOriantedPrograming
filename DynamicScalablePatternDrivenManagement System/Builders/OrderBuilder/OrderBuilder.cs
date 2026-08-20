public class OrderBuilder
{
    Order Orderbuilder = new Order();
    public void booking(string type)
    {

        FullBooking factory = type.ToLower() switch
        {

            "group" => new GroupBooking(),
            "couple" => new CoupleBooking(),
            "family" => new FamilyBooking(),
            "individual" => new IndividualBooking(),

        };

        Orderbuilder.booking = factory.BookingOrder(type);
    }



    public void AddSeating(string type)
    {
        Orderbuilder.Seating = SeatingFactory.GetSeating(type);

    }

    public void AddFood(string typefood)
    {
        FoodFactory foodFactory = new FoodFactory();
        IFood Food = foodFactory.CreateFood(typefood);
        Orderbuilder.foods.Add(Food);
    }

    public void AddDrinks(string category , string typedrinks)
    {
        DrinkFactory drinkFactory = DrinkFactory.GetFactory(category);
        IDrinks Drink = drinkFactory.CreateDrink(typedrinks);
        Orderbuilder.drinks.Add(Drink);
    }

    /// <summary>
    /// TODO
    /// </summary>
    public void tableseats()
    {

    }

    public Order Build()
    {
        return Orderbuilder;
    }

}

