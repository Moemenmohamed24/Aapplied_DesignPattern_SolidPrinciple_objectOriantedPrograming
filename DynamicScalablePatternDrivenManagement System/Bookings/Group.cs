// ========================================== 
//  Concrete Products 
// ==========================================
public class Group : PersonalData, Booking
{

    public string AssigenType()
    {
        Type = "Group";
        Numberofseats = 4;
        return $"Type is : {Type}   Numberofseats : {Numberofseats}";

    }
} 
