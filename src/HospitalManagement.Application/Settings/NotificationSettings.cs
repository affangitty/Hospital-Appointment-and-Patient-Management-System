namespace HospitalManagement.Application.Settings;

public class NotificationSettings
{
    public const string SectionName = "NotificationSettings";

    public int ReminderHoursBefore { get; set; } = 24;
    public int BackgroundServiceIntervalMinutes { get; set; } = 60;
}
