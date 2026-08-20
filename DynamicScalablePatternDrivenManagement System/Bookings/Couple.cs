// ========================================== 
//  Concrete Products 
// ==========================================



public class Couple : PersonalData, Booking
{
    public string AssigenType()
    {
        Type = "Couple";
        Numberofseats = 2;
        return $"Type is : {Type}   Numberofseats : {Numberofseats}";
    }
}
