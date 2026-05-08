namespace Doctor_Reservation_System.Models
{
    public class EnumData
    {
    }

    public enum BloodType
    {
        A_Positive,
        A_Negative,
        B_Positive,
        B_Negative,
        AB_Positive,
        AB_Negative,
        O_Positive,
        O_Negative
    }

    public enum Gender
    {
        Male,
        Female
    }

    public enum AppointmentStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled,
        Rejected
    }
}
