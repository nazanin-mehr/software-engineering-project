using ClinicAppointmentSystem.Domain;

namespace ClinicAppointmentSystem.Application;

public sealed record BookingResult(bool Success, Appointment? Appointment, string? Error);
