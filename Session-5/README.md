# جلسه ۵ — معماری نرم‌افزار و Clean Architecture در .NET

## هدف
جداکردن مسئولیت‌ها و جهت‌دهی وابستگی‌ها به سمت هسته دامنه.

## ساختار پیشنهادی
```text
src/
  ClinicAppointmentSystem/
    Domain/
      Appointment.cs
      AppointmentStatus.cs
      IAppointmentRepository.cs
    Application/
      AppointmentService.cs
    Infrastructure/
      InMemoryAppointmentRepository.cs
    Program.cs
```

## لایه‌ها
- Domain: موجودیت‌ها، Enumها و قراردادهای اصلی دامنه؛ مستقل از فریم‌ورک و پایگاه داده.
- Application: اجرای سناریوهای کاربردی مانند رزرو نوبت و اعمال قواعد.
- Infrastructure: پیاده‌سازی ذخیره‌سازی و سرویس‌های بیرونی.
- Presentation: نقطه ورود/رابط کاربری و دریافت ورودی.

## قانون وابستگی
لایه‌های بیرونی می‌توانند به لایه‌های درونی وابسته شوند؛ Domain نباید به Infrastructure یا رابط کاربری وابسته باشد. Application از قراردادهای Domain استفاده می‌کند و Infrastructure قراردادها را پیاده‌سازی می‌کند.

## نمونه جریان
`Program → AppointmentService → IAppointmentRepository ← InMemoryAppointmentRepository`

## ملاحظات طراحی
- از تزریق وابستگی برای اتصال پیاده‌سازی‌ها استفاده شود.
- منطق جلوگیری از رزرو تکراری در مرز ذخیره‌سازی نیز تضمین شود.
- در نسخه واقعی، مخزن حافظه‌ای با پایگاه داده و تراکنش جایگزین شود.
- برای قابلیت اطمینان، تست واحد برای قواعد دامنه و سرویس رزرو اضافه شود.

## معیار تکمیل
- ساختار پوشه‌ها مطابق مسئولیت لایه‌ها باشد.
- سرویس کاربردی به Interface وابسته باشد.
- Domain به زیرساخت وابستگی نداشته باشد.
