using PALearn.Models;

namespace PALearn.Infrastructures;

// The request must be loaded WITH its Applications
public static class RequestRules
{
    // null = the request can be edited
    public static string? EditBlocker(TutoringRequest request)
    {
        if (request.Status != RequestStatus.Open)
            return "Only open requests can be edited.";
        if (request.Applications.Any(a => a.Status == ApplicationStatus.Pending))
            return "Decline the pending applicants before editing this request.";
        return null;
    }

    public static bool CanEdit(TutoringRequest request) => EditBlocker(request) == null;

    public static bool CanDelete(TutoringRequest request) => request.Status != RequestStatus.Matched;
}