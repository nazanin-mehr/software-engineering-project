# جلسه ۴ — مدل‌سازی سناریوها: Use Case و Sequence Diagram

## مرز سیستم
سامانه نوبت‌دهی درمانگاه شامل مشاهده پزشک، مشاهده زمان آزاد، رزرو و لغو نوبت است. درگاه پیامک و پایگاه داده سرویس‌های بیرونی/زیرساختی محسوب می‌شوند.

## بازیگران
- بیمار
- مسئول پذیرش
- پزشک
- سرویس پیامک (بازیگر بیرونی)

## Use Case Diagram
```mermaid
flowchart LR
    Patient[بیمار]
    Reception[مسئول پذیرش]
    Doctor[پزشک]
    SMS[سرویس پیامک]
    UC1((مشاهده پزشکان))
    UC2((مشاهده زمان‌های آزاد))
    UC3((رزرو نوبت))
    UC4((لغو نوبت))
    UC5((مدیریت برنامه پزشک))
    UC6((مشاهده برنامه نوبت‌ها))
    UC7((ارسال تأییدیه))
    Patient --> UC1
    Patient --> UC2
    Patient --> UC3
    Patient --> UC4
    Reception --> UC5
    Reception --> UC6
    Doctor --> UC6
    UC3 --> UC7
    UC7 --> SMS
```

## سناریوی Use Case: رزرو نوبت
- پیش‌شرط: بیمار وارد سامانه شده و پزشک/زمان را انتخاب کرده است.
- جریان اصلی:
  1. بیمار درخواست رزرو را ارسال می‌کند.
  2. سامانه زمان را از سرویس زمان‌بندی استعلام می‌کند.
  3. سامانه رزرو را ثبت می‌کند.
  4. سامانه کد پیگیری را به بیمار نمایش می‌دهد.
  5. سامانه پیام تأیید را برای سرویس اعلان ارسال می‌کند.
- جریان جایگزین: اگر زمان دیگر آزاد نباشد، سامانه رزرو را رد و زمان‌های جایگزین را نمایش می‌دهد.
- پس‌شرط موفق: یک نوبت فعال برای بیمار ثبت شده است.

## Sequence Diagram: رزرو نوبت
```mermaid
sequenceDiagram
    actor Patient as بیمار
    participant UI as رابط کاربری
    participant Service as AppointmentService
    participant Schedule as ScheduleService
    participant Repo as AppointmentRepository
    participant Notify as NotificationService

    Patient->>UI: انتخاب پزشک و زمان
    UI->>Service: Book(patientId, doctorId, time)
    Service->>Schedule: IsAvailable(doctorId, time)
    Schedule-->>Service: آزاد است
    Service->>Repo: Add(appointment)
    Repo-->>Service: ثبت موفق
    Service->>Notify: SendConfirmation(appointment)
    Notify-->>Service: نتیجه ارسال
    Service-->>UI: کد پیگیری
    UI-->>Patient: نمایش تأیید رزرو
```

## نکته تحلیلی
در پیاده‌سازی واقعی، بررسی آزادبودن و ثبت نوبت باید در پایگاه داده به شکل اتمیک یا با قید یکتایی انجام شود؛ صرفاً چک‌کردن در رابط کاربری مانع رقابت هم‌زمان نمی‌شود.

## معیار تکمیل
- بازیگران و مرز سیستم مشخص باشند.
- Use Case اصلی و جریان جایگزین مستند شده باشد.
- Sequence Diagram ترتیب پیام‌ها و اجزای مشارکت‌کننده را نشان دهد.
