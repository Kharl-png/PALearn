namespace PALearn.Models.ViewModels;

public record SubjectPickerModel(
    IEnumerable<Subject> Subjects,
    ICollection<string> Selected,
    string FieldName);