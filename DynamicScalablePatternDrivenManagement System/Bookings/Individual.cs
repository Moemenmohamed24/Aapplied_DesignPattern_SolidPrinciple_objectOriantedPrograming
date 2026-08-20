
// ========================================== 
//  Concrete Products 
// ==========================================

public class Individual : PersonalData,  Booking
{

    public string AssigenType()
    {
        Type = "individual";
        Numberofseats = 1;
         
         return $"Type is : {Type}   Numberofseats : {Numberofseats}" ;
    }     
}
