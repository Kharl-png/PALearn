namespace PALearn.Models.ViewModels;

public class DashboardViewModel
{
    public string Greeting { get; set; } = "Hello";
    public string UserName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Avatar { get; set; } = "";   // S3 key
    public string ClassLine { get; set; } = "";   // e.g. "BSCS 1-2"
    public bool IsTutor { get; set; }

    public int ActiveSessions { get; set; }
    public int Completed { get; set; }
    public int Incomplete { get; set; }
    public int OpenRequests { get; set; }

    public List<DashboardSessionItem> ActiveSessionItems { get; set; } = [];
    public List<DashboardRequestItem> OpenRequestItems { get; set; } = [];
}

public class DashboardSessionItem
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public string OtherName { get; set; } = "";
    public string OtherRole { get; set; } = "";   // "Tutor" or "Student"
    public decimal Fee { get; set; }
    public decimal Paid { get; set; }
}

public class DashboardRequestItem
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public decimal Budget { get; set; }
    public string Age { get; set; } = "";
    public int ApplicantCount { get; set; }
}