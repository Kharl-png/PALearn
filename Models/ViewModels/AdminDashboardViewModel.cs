namespace PALearn.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int PendingStudentVerifications { get; set; }
    public int PendingTutorApplications { get; set; }
    public int OpenComplaints { get; set; }

    public int Students { get; set; }
    public int Tutors { get; set; }
    public int ActiveSessions { get; set; }
    public int BannedAccounts { get; set; }
}