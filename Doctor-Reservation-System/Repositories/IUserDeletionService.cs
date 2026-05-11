namespace Doctor_Reservation_System.Repositories
{
    public interface IUserDeletionService
    {
        Task<bool> DeleteUserAsync(string userId);
        Task<bool> DeleteDoctorAsync(int doctorId);
        Task<bool> DeletePatientAsync(int patientId);
    }
}
