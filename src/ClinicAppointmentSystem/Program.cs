using ClinicAppointmentSystem.Application;
using ClinicAppointmentSystem.Infrastructure;

var repository = new InMemoryAppointmentRepository();
var appointmentService = new AppointmentService(repository);

var appointmentTime = DateTime.Now.AddDays(7);
var result = appointmentService.Book("PAT-001", "DOC-001", appointmentTime);

Console.WriteLine(result.Success
    ? $"رزرو موفق بود. شناسه نوبت: {result.Appointment!.Id}"
    : $"رزرو ناموفق بود: {result.Error}");
