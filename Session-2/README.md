# جلسه ۲ — شی‌گرایی، Enum، Interface و GitHub Branch/Push

## هدف جلسه
مدل‌سازی مفاهیم دامنه با OOP و جداسازی قراردادها از پیاده‌سازی.

## مفاهیم
- Encapsulation: محافظت از وضعیت داخلی شیء و کنترل تغییر آن
- Abstraction: نمایش قابلیت ضروری بدون آشکارکردن جزئیات
- Inheritance: ارث‌بری؛ فقط وقتی رابطه «هست» واقعاً برقرار است
- Polymorphism: استفاده از پیاده‌سازی‌های متفاوت از طریق یک نوع مشترک
- Enum: مجموعه‌ای محدود از مقادیر نام‌دار
- Interface: قرارداد قابلیت‌ها بدون وابستگی به جزئیات اجرا

## کاربرد در پروژه
- `AppointmentStatus` وضعیت نوبت را محدود می‌کند.
- `IAppointmentRepository` قرارداد ذخیره‌سازی نوبت است.
- `Appointment` و `Doctor` مدل‌های دامنه‌اند.

## GitHub workflow
```bash
git switch -c feature/appointment-domain
git status
git add .
git commit -m "جلسه ۲: افزودن مدل دامنه و قرارداد مخزن"
git push -u origin feature/appointment-domain
```
سپس در GitHub یک Pull Request به شاخه اصلی باز کنید و پس از بررسی، آن را ادغام کنید.

## تمرین
1. مقدار `Cancelled` را به Enum وضعیت نوبت اضافه کنید.
2. یک پیاده‌سازی دوم برای رابط مخزن طراحی کنید (مثلاً حافظه‌ای و پایگاه‌داده‌ای).
3. تغییر را در یک Branch جدا ثبت و Push کنید.

## معیار تکمیل
- وضعیت نوبت با Enum تعریف شده باشد.
- سرویس رزرو به Interface وابسته باشد، نه کلاس ذخیره‌سازی مشخص.
- Branch و Push انجام شده و Pull Request قابل مشاهده باشد.
