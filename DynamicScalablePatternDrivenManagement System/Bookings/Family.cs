// ========================================== 
//  Concrete Products 
// ==========================================



public class Family : PersonalData, Booking
{
    public string AssigenType()
    {
        Type = "Family";
        return $"Type is : {Type}   Numberofseats : {Numberofseats}";

    }

}
