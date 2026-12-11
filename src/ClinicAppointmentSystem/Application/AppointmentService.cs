using ClinicAppointmentSystem.Domain;

namespace ClinicAppointmentSystem.Application;

public sealed class AppointmentService(IAppointmentRepository repository)
{
    public BookingResult Book(string patientId, string doctorId, DateTime startsAt)
    {
        if (repository.IsTimeBooked(doctorId, startsAt))
            return new(false, null, "این زمان قبلاً رزرو شده است.");

        try
        {
            var appointment = new Appointment(patientId, doctorId, startsAt);
            repository.Add(appointment);
            return new(true, appointment, null);
        }
        catch (ArgumentException ex)
        {
            return new(false, null, ex.Message);
        }
    }
}
