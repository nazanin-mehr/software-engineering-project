using ClinicAppointmentSystem.Domain;

namespace ClinicAppointmentSystem.Infrastructure;

// پیاده‌سازی آموزشی؛ برای محیط واقعی باید از ذخیره‌سازی پایدار و قید یکتایی استفاده شود.
public sealed class InMemoryAppointmentRepository : IAppointmentRepository
{
    private readonly List<Appointment> _appointments = [];

    public bool IsTimeBooked(string doctorId, DateTime startsAt) =>
        _appointments.Any(a =>
            a.DoctorId == doctorId &&
            a.StartsAt == startsAt &&
            a.Status == AppointmentStatus.Reserved);

    public void Add(Appointment appointment) => _appointments.Add(appointment);

    public IReadOnlyCollection<Appointment> GetAll() => _appointments.AsReadOnly();
}
