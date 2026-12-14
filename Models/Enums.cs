namespace PALearn.Models;

public enum DurationUnit { Hours, Days, Weeks }
public enum Modality { Online, Physical }
public enum LocationType { WithinPUP, OutsidePUP }
public enum RequestStatus { Open, Matched, Cancelled }
public enum ApplicationStatus { Pending, Accepted, Denied }
public enum TransactionStatus { Ongoing, Incomplete, Completed }
public enum VerificationType { BasicCredential, TutorCredential }
public enum VerificationStatus { Pending, Approved, Rejected }
public enum TicketStatus { Open, InProgress, Resolved, Closed }
public enum PaymentType { Upfront, Balance }
public enum CloseOutcome { Completed, Incomplete }