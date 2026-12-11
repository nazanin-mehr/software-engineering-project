namespace ClinicAppointmentSystem.Domain;

public interface IAppointmentRepository
{
    bool IsTimeBooked(string doctorId, DateTime startsAt);
    void Add(Appointment appointment);
    IReadOnlyCollection<Appointment> GetAll();
}
