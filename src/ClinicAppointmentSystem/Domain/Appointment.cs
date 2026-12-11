namespace ClinicAppointmentSystem.Domain;

public sealed class Appointment
{
    public Guid Id { get; } = Guid.NewGuid();
    public string PatientId { get; }
    public string DoctorId { get; }
    public DateTime StartsAt { get; }
    public AppointmentStatus Status { get; private set; }

    public Appointment(string patientId, string doctorId, DateTime startsAt)
    {
        if (string.IsNullOrWhiteSpace(patientId))
            throw new ArgumentException("شناسه بیمار الزامی است.", nameof(patientId));
        if (string.IsNullOrWhiteSpace(doctorId))
            throw new ArgumentException("شناسه پزشک الزامی است.", nameof(doctorId));
        if (startsAt <= DateTime.Now)
            throw new ArgumentException("زمان نوبت باید در آینده باشد.", nameof(startsAt));

        PatientId = patientId;
        DoctorId = doctorId;
        StartsAt = startsAt;
        Status = AppointmentStatus.Reserved;
    }

    public void Cancel()
    {
        if (Status != AppointmentStatus.Reserved)
            throw new InvalidOperationException("فقط نوبت رزروشده قابل لغو است.");
        Status = AppointmentStatus.Cancelled;
    }
}
