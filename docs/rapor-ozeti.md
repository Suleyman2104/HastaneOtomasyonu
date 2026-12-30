# Rapor Özeti: Veritabanı, Sınıf Yapısı ve OOP

Bu belge, dönem projesi raporunun veritabanı ve mimari bölümlerine kaynak olsun diye hazırlanmıştır. Şemalar koddaki sınıflardan ve migration dosyasından çıkarılmıştır. Word'e yapıştırılabilecek görüntüleri [diyagramlar](diyagramlar) klasöründedir.

## 1. Veritabanı tasarımı

Veritabanı Code First yaklaşımıyla, Entity Framework Core migration'ları üzerinden oluşturulur. Yedi tablo vardır.

### ER şeması

```mermaid
erDiagram
    Departments ||--o{ Doctors : "çalıştırır"
    Users |o--o| Doctors : "hesabıdır"
    Doctors ||--o{ Appointments : "bakar"
    Patients ||--o{ Appointments : "alır"
    Prescriptions }o--|| MedicalRecords : "yazılır"
    MedicalRecords |o--|| Appointments : "sonucudur"

    Departments {
        int Id PK
        nvarchar(100) Name UK
        nvarchar(500) Description "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
    Doctors {
        int Id PK
        int DepartmentId FK
        nvarchar(50) FirstName
        nvarchar(50) LastName
        char(11) IdentityNumber UK
        varchar(11) Phone
        nvarchar(100) Email "boş olabilir"
        int Title "enum"
        nvarchar(10) RoomNumber "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
    Patients {
        int Id PK
        nvarchar(50) FirstName
        nvarchar(50) LastName
        char(11) IdentityNumber UK
        varchar(11) Phone
        nvarchar(100) Email "boş olabilir"
        date BirthDate
        int Gender "enum"
        int BloodType "enum"
        nvarchar(250) Address "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
    Appointments {
        int Id PK
        int PatientId FK
        int DoctorId FK
        datetime2(0) AppointmentDate
        int Status "enum"
        nvarchar(1000) Complaint "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
    MedicalRecords {
        int Id PK
        int AppointmentId FK,UK
        nvarchar(300) Diagnosis
        nvarchar(4000) DoctorNotes
        nvarchar(2000) TreatmentPlan "boş olabilir"
        nvarchar(4000) PatientSummary "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
    Prescriptions {
        int Id PK
        int MedicalRecordId FK
        nvarchar(100) MedicationName
        nvarchar(50) Dosage
        nvarchar(100) Frequency
        int DurationDays
        nvarchar(500) Instructions "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
    Users {
        int Id PK
        int DoctorId FK,UK "boş olabilir"
        varchar(30) Username UK
        nvarchar(100) FullName
        varchar(200) PasswordHash
        int Role "enum"
        bit IsApproved
        datetime2(0) LastLoginAt "boş olabilir"
        datetime2(0) CreatedAt
        bit IsActive
    }
```

### Tablolar

| Tablo | İçerdiği bilgi |
| --- | --- |
| Departments | Poliklinik bölümleri |
| Doctors | Doktorlar; unvan, oda ve bağlı olduğu bölüm |
| Patients | Hastalar; doğum tarihi, cinsiyet, kan grubu ve iletişim bilgileri |
| Appointments | Hasta ile doktoru bir tarih ve saatte buluşturan randevular |
| MedicalRecords | Randevunun muayene sonucu: tanı, doktor notları, tedavi planı, hasta özeti |
| Prescriptions | Muayenede yazılan ilaçlar; her satır bir ilaçtır |
| Users | Giriş hesapları: kullanıcı adı, parola özeti, rol, yönetici onayı ve doktor hesaplarında bağlı olduğu doktor |

### İlişkiler

| İlişki | Tür | Ana kayıt silinirse |
| --- | --- | --- |
| Departments → Doctors | Bire çok | Engellenir (`Restrict`) |
| Doctors → Appointments | Bire çok | Engellenir (`Restrict`) |
| Patients → Appointments | Bire çok | Engellenir (`Restrict`) |
| Appointments → MedicalRecords | Bire sıfır veya bir | Birlikte silinir (`Cascade`) |
| MedicalRecords → Prescriptions | Bire çok | Birlikte silinir (`Cascade`) |
| Doctors → Users | Bire sıfır veya bir | Engellenir (`Restrict`) |

Hasta ile doktor arasında doğrudan ilişki yoktur; aradaki çoka çok ilişkiyi `Appointments` tablosu kurar.

### Veri bütünlüğü

| Kural | Veritabanındaki karşılığı |
| --- | --- |
| Bölüm adı benzersizdir | `UX_Departments_Name` |
| T.C. kimlik numarası doktorlar ve hastalar içinde ayrı ayrı benzersizdir | `UX_Doctors_IdentityNumber`, `UX_Patients_IdentityNumber` |
| Kimlik numarası 11 rakamdır | `CK_Doctors_IdentityNumber`, `CK_Patients_IdentityNumber` |
| Doktorun aynı saatte tek geçerli randevusu olur; iptal edilen ve gelinmeyen randevular saati boşaltır | `UX_Appointments_DoctorId_AppointmentDate` (yalnızca planlanan ve tamamlanan randevularda geçerli filtreli indeks) |
| Her randevunun en fazla bir muayene kaydı olur | `IX_MedicalRecords_AppointmentId` (benzersiz) |
| İlaç süresi 1 ile 365 gün arasındadır | `CK_Prescriptions_DurationDays` |
| Kullanıcı adı benzersizdir | `UX_Users_Username` |
| Bir doktorun en fazla bir hesabı olur | `UX_Users_DoctorId` |
| Yalnızca doktor rolündeki hesap bir doktora bağlıdır | `CK_Users_DoctorId` |

Aynı kurallar iş katmanında da denetlenir. Kullanıcı anlaşılır bir mesaj görür; veritabanı kısıtları ise aynı anda gelen iki kayıt gibi durumlar için son güvencedir.

## 2. Mimari

```mermaid
flowchart TB
    subgraph UI["HospitalAutomation.UI"]
        direction LR
        M["Modüller<br/>(şerit sekmeleri)"] ~~~ D["Düzenleme<br/>pencereleri"] ~~~ R["Grafikler ve<br/>raporlar"]
    end
    subgraph BL["HospitalAutomation.Business"]
        direction LR
        S["Servisler ve<br/>hastane kuralları"] ~~~ Y["Giriş ve<br/>yetkiler"] ~~~ H["Merkezî hata<br/>yönetimi"] ~~~ G["Gemini<br/>bağlantısı"]
    end
    subgraph DA["HospitalAutomation.DataAccess"]
        direction LR
        P["Repository<br/>sınıfları"] ~~~ C["AppDbContext ve<br/>Fluent API"] ~~~ X["Migration ve<br/>örnek veriler"]
    end
    EN["HospitalAutomation.Entities<br/>Varlıklar, enum'lar, doğrulama<br/>(üç katman da kullanır)"]
    DB[("SQL Server")]
    AI(["Google Gemini API"])

    UI -->|"servis arayüzleri"| BL
    BL -->|"repository arayüzleri"| DA
    DA --> DB
    BL -->|"HTTPS"| AI
    DA --> EN
```

Bir işlemin akışı, örneğin randevu verme:

1. `AppointmentDialog` alanları bir `AppointmentInput` nesnesine koyar ve `ServiceRunner` üzerinden servisi çağırır.
2. `SecuredService`, oturumdaki kullanıcının randevu verme yetkisini denetler. Ardından `AppointmentService` çalışma saatini, hastanın ve doktorun durumunu ve çakışmaları denetler.
3. `Appointment` sınıfının kurucusu alanları doğrular; `AppointmentRepository` kaydı veritabanına yazar.
4. Sonuç her durumda `OperationResult` olarak döner. Kural ihlalinde pencere kapanmaz, hatalı alanın yanında mesaj görünür.

## 3. Sınıf diyagramları

### Varlıklar

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime CreatedAt
        +bool IsActive
        +string DisplayName*
        +Activate()
        +Deactivate()
    }
    class Person {
        <<abstract>>
        +string FirstName
        +string LastName
        +string IdentityNumber
        +string Phone
        +string Email
        +string FullName
    }
    class Doctor {
        +DoctorTitle Title
        +int DepartmentId
        +string RoomNumber
        +string DisplayName
    }
    class Patient {
        +DateTime BirthDate
        +Gender Gender
        +BloodType BloodType
        +string Address
        +int Age
    }
    class Department {
        +string Name
        +string Description
    }
    class Appointment {
        +DateTime AppointmentDate
        +AppointmentStatus Status
        +string Complaint
        +Reschedule(newDate, newDoctorId)
        +Cancel()
        +MarkAsNoShow()
        +CompleteExamination(diagnosis, notes, plan)
        +RemoveMedicalRecord()
    }
    class MedicalRecord {
        +string Diagnosis
        +string DoctorNotes
        +string TreatmentPlan
        +string PatientSummary
        +AddPrescription(name, dosage, frequency, days)
        +RemovePrescription(prescription)
    }
    class Prescription {
        +string MedicationName
        +string Dosage
        +string Frequency
        +int DurationDays
        +string Instructions
    }
    class User {
        +string Username
        +string FullName
        +string PasswordHash
        +UserRole Role
        +int DoctorId
        +bool IsApproved
        +AssignRole(role, doctorId)
        +Approve()
        +RecordLogin(time)
    }

    BaseEntity <|-- User
    BaseEntity <|-- Department
    BaseEntity <|-- Person
    BaseEntity <|-- Appointment
    BaseEntity <|-- MedicalRecord
    BaseEntity <|-- Prescription
    Person <|-- Doctor
    Person <|-- Patient
    Department "1" o-- "*" Doctor : çalıştırır
    Doctor "1" --> "*" Appointment : bakar
    Patient "1" --> "*" Appointment : alır
    User "0..1" --> "0..1" Doctor : hesabıdır
    MedicalRecord "0..1" --* "1" Appointment
    Prescription "*" --* "1" MedicalRecord : yazılır
```

`MedicalRecord` ve `Prescription` kurucuları `internal` olduğu için bu nesneler dışarıdan tek başına üretilemez; yalnızca randevu ve muayene üzerinden oluşur.

### Servisler ve repository sınıfları

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    class ServiceBase {
        <<abstract>>
        #ExecuteAsync(operation) OperationResult
    }
    class AuthenticationService
    class SecuredService {
        <<abstract>>
        #IUserSession Session
        #ExecuteAsync(permission, operation)
    }
    class IUserSession {
        <<interface>>
        +SignedInUser Current
        +Can(permission) bool
        +Demand(permission)
    }
    class CrudService["CrudService#lt;TEntity, TInput#gt;"] {
        <<abstract>>
        #string RecordName*
        #Permission ManagePermission*
        +GetAllAsync()
        +CreateAsync(input)
        +UpdateAsync(id, input)
        +DeleteAsync(id)
        +RestoreAsync(id)
        #CreateEntity(input)*
        #ApplyChanges(entity, input)*
        #CheckRulesAsync(entity)*
        #HasHistoryAsync(entity)*
    }
    class PersonService["PersonService#lt;TPerson, TInput#gt;"] {
        <<abstract>>
        #CountOpenAppointmentsAsync(id)*
    }
    class ICrudService["ICrudService#lt;TEntity, TInput#gt;"] {
        <<interface>>
    }
    class PatientService
    class DoctorService
    class DepartmentService
    class UserService {
        +RegisterAsync(input)
        +ApproveAsync(id)
    }
    class AppointmentService
    class ExaminationService
    class StatisticsService
    class AiAssistantService
    class ITextGenerator {
        <<interface>>
        +GenerateAsync(request) string
    }
    class GeminiTextGenerator
    class IRepository["IRepository#lt;TEntity#gt;"] {
        <<interface>>
        +GetByIdAsync(id)
        +GetAllAsync()
        +FindAsync(predicate)
        +Add(entity)
        +Remove(entity)
        +SaveChangesAsync()
    }
    class EfRepository["EfRepository#lt;TEntity#gt;"] {
        #IQueryable ListQuery
    }
    class PatientRepository
    class DoctorRepository
    class AppointmentRepository
    class UserRepository

    ServiceBase <|-- AuthenticationService
    ServiceBase <|-- SecuredService
    IUserSession <-- SecuredService
    SecuredService <|-- CrudService
    SecuredService <|-- AppointmentService
    SecuredService <|-- ExaminationService
    SecuredService <|-- StatisticsService
    SecuredService <|-- AiAssistantService
    ICrudService <|.. CrudService
    CrudService <|-- PersonService
    CrudService <|-- DepartmentService
    CrudService <|-- UserService
    PersonService <|-- PatientService
    PersonService <|-- DoctorService
    AiAssistantService --> ITextGenerator
    ITextGenerator <|.. GeminiTextGenerator
    CrudService --> IRepository
    IRepository <|.. EfRepository
    EfRepository <|-- PatientRepository
    EfRepository <|-- DoctorRepository
    EfRepository <|-- AppointmentRepository
    EfRepository <|-- UserRepository
```

Diyagramda yer kazanmak için her servisin kendi arayüzü (`IPatientService`, `IAppointmentService` vb.) ve özel repository arayüzleri (`IPatientRepository` vb.) gösterilmemiştir. Arayüz katmanı servisleri yalnızca bu arayüzler üzerinden tanır. `AuthenticationService` girişten önce de çalıştığı için `SecuredService` sınıfından türemez. `UserService` içinde de yalnızca üyelik başvurusu ve başvuruda gösterilen doktor listesi giriş yapmadan çalışır.

### Ekranlar ve raporlar

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    class ModuleControl {
        <<abstract>>
        +string Title*
        +ModuleTheme Theme*
        +Permission RequiredPermission
        +ActionGroups
        +RefreshAsync()*
    }
    class ListModule["ListModule#lt;TRow#gt;"] {
        <<abstract>>
        #LoadRowsAsync()*
    }
    class CrudModule["CrudModule#lt;TService, TEntity, TInput#gt;"] {
        <<abstract>>
        #CreateDialog(entity)*
    }
    class HospitalReport {
        <<abstract>>
        #AddInfo(items)
        #AddTable(title, rows, columns)
        +ShowPreview(owner)
    }

    ModuleControl <|-- DashboardModule
    ModuleControl <|-- AiAssistantModule
    ModuleControl <|-- ListModule
    ListModule <|-- AppointmentModule
    ListModule <|-- CrudModule
    CrudModule <|-- PatientModule
    CrudModule <|-- DoctorModule
    CrudModule <|-- DepartmentModule
    CrudModule <|-- UserModule
    HospitalReport <|-- PrescriptionReport
    HospitalReport <|-- PatientHistoryReport
    HospitalReport <|-- StatisticsReport
```

### Düzenleme pencereleri

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    class EditDialog {
        <<abstract>>
        #SaveAsync()*
        #LoadDataAsync()
    }
    class CrudDialog["CrudDialog#lt;TService, TEntity, TInput#gt;"] {
        <<abstract>>
        #ReadInput()*
    }
    class PersonDialog["PersonDialog#lt;TService, TEntity, TInput#gt;"] {
        <<abstract>>
        #ReadDetails()*
    }
    class AccountDialog {
        <<abstract>>
        #AddField(caption, editor)
    }

    EditDialog <|-- AccountDialog
    AccountDialog <|-- LoginDialog
    AccountDialog <|-- RegisterDialog
    AccountDialog <|-- FirstAdministratorDialog
    EditDialog <|-- ChangePasswordDialog
    EditDialog <|-- AppointmentDialog
    EditDialog <|-- ExaminationDialog
    EditDialog <|-- CrudDialog
    CrudDialog <|-- DepartmentDialog
    CrudDialog <|-- UserDialog
    CrudDialog <|-- PersonDialog
    PersonDialog <|-- PatientDialog
    PersonDialog <|-- DoctorDialog
```

Her `CrudModule`, `CreateDialog` metoduyla kendi `CrudDialog` penceresini açar; listeyi yenileme, silme ve geri getirme ortak sınıftadır.

Renkli başlıklar (`ModuleBanner`) ve özet kutuları (`KpiCard`) da ortak bir üst sınıftan, `PaintedControl` sınıfından türer. Her ekranın rengi, simgesi ve çizimi tek bir `ModuleTheme` nesnesinden gelir.

## 4. OOP kavramları kodda nerede?

| Kavram | Nerede | Ne sağlıyor |
| --- | --- | --- |
| Kapsülleme | [Appointment.cs](../HospitalAutomation.Entities/Appointment.cs), [MedicalRecord.cs](../HospitalAutomation.Entities/MedicalRecord.cs) | `Status` dışarıdan değiştirilemez; durum yalnızca `Cancel()`, `CompleteExamination()` gibi metotlarla değişir. Kullanıcının rolü ile doktor bağlantısı da birlikte, `AssignRole()` ile değişir. Reçete listesi dışarıya salt okunur verilir. |
| Doğrulamalı property | [Person.cs](../HospitalAutomation.Entities/Common/Person.cs), [Guard.cs](../HospitalAutomation.Entities/Validation/Guard.cs) | Geçersiz ad, kimlik numarası veya telefonla nesne oluşturulamaz. |
| Kalıtım | `BaseEntity → Person → Doctor / Patient`, `ServiceBase → SecuredService → CrudService` | Ortak alanlar ve yetki denetimi bir kez yazılır. |
| Soyut sınıf | [BaseEntity.cs](../HospitalAutomation.Entities/Common/BaseEntity.cs), [CrudService.cs](../HospitalAutomation.Business/Services/CrudService.cs), [EditDialog.cs](../HospitalAutomation.UI/Dialogs/EditDialog.cs) | Ortak akış üst sınıfta durur, eksik adımları alt sınıf doldurur (Template Method). |
| Çok biçimlilik | `DisplayName`, `CheckRulesAsync`, `ActionGroups` | [MainForm.cs](../HospitalAutomation.UI/MainForm.cs) yedi ekranı da `ModuleControl` olarak tanır; her biri kendi komutlarını, rengini ve gereken yetkiyi verir. `DisplayName` doktorda unvanla, reçetede dozla birlikte döner. |
| Interface | [ICrudService.cs](../HospitalAutomation.Business/Abstract/ICrudService.cs), [IRepository.cs](../HospitalAutomation.DataAccess/Repositories/Abstract/IRepository.cs), [ITextGenerator.cs](../HospitalAutomation.Business/Ai/ITextGenerator.cs) | Katmanlar birbirinin sınıfını değil arayüzünü tanır. Gemini yerine başka bir model kullanmak için tek sınıf yazmak yeter. |
| Generic yapı | [EfRepository.cs](../HospitalAutomation.DataAccess/Repositories/EfRepository.cs), [CrudModule.cs](../HospitalAutomation.UI/Modules/CrudModule.cs), [OperationResult.cs](../HospitalAutomation.Business/Common/OperationResult.cs) | Aynı kod hasta, doktor, bölüm ve kullanıcı için tür güvenli çalışır. |
| Koleksiyonlar | `List`, `Dictionary`, `HashSet`, `SortedDictionary`, `BindingList` | Dolu saatleri ayıklama, reçete eşitleme, grafik verileri. Örnek: [ExaminationService.cs](../HospitalAutomation.Business/Services/ExaminationService.cs) |
| Hata yönetimi | [ServiceBase.cs](../HospitalAutomation.Business/Services/ServiceBase.cs), [SaveErrorTranslator.cs](../HospitalAutomation.DataAccess/Exceptions/SaveErrorTranslator.cs) | `try/catch` tek yerdedir. Kural hataları kullanıcıya aynen, teknik hatalar sade bir mesajla gösterilir. |
| Özel istisnalar | `DomainException → EntityValidationException, InvalidEntityStateException, BusinessRuleException` | Hatanın türü ve ait olduğu alan bilinir; mesaj doğru kutunun yanında çıkar. |
| Bağımlılık enjeksiyonu | [BusinessRegistration.cs](../HospitalAutomation.Business/BusinessRegistration.cs), [Program.cs](../HospitalAutomation.UI/Program.cs) | Nesneler `new` ile değil, arayüzleri üzerinden kurucu metotla verilir. |

## 5. Karşılaşılan zorluklar ve çözümler

| Zorluk | Çözüm |
| --- | --- |
| Aynı doktora aynı saatte iki randevu verilebilmesi | Çakışma önce serviste denetlenir. İki kullanıcının aynı anda kaydetmesi ihtimaline karşı veritabanında filtreli benzersiz indeks bulunur. |
| Randevusu olan hastayı veya doktoru silmenin geçmişi bozması | Geçmişi olan kayıt silinmez, pasife alınır. Pasif kayıtlar listeden geri getirilebilir. |
| Yapay zekânın hastanede olmayan bir bölüm önermesi | İstekle birlikte bir JSON şeması gönderilir; model yalnızca kayıtlı bölümlerden seçebilir. Gelen yanıt ayrıca kodda denetlenir. |
| Sağlık verisinin dış servise gitmesi | Hasta adı gönderilmez; metindeki kimlik numarası, telefon ve e-posta maskelenir. |
| Ekranda gizlenen bir işlemin başka yoldan çalıştırılabilmesi | Yetki yalnızca düğmeyi gizleyerek değil, her servis çağrısından önce `SecuredService` içinde de denetlenir. Rollerin yetkileri tek tabloda (`RolePermissions`) durur. |
| Kodda herkesin bildiği hazır bir yönetici parolası bulunması | Hazır hesap yoktur; ilk açılışta yönetici hesabını kullanıcı oluşturur. Parolanın yalnızca PBKDF2 özeti saklanır. |
| Giriş ekranından üye olan birinin hasta kayıtlarına hemen ulaşabilmesi | Yeni hesap onaysız başlar (`User.IsApproved`) ve yönetici onaylayana kadar giriş yapamaz. Üye olurken yönetici rolü seçilemez; bu kural ekranda ve serviste ayrı ayrı uygulanır. |
| Her ekranda ve serviste aynı kodun yinelenmesi | Ortak akış generic soyut sınıflara taşındı (`CrudService`, `CrudModule`, `CrudDialog`). |
| Veritabanı veya yapay zekâ beklenirken ekranın donması | Tüm çağrılar `async/await` ile arka planda yapılır; yapay zekâ isteği düğmeden durdurulabilir. |
| Önceki hastaya ait acil durum uyarısının ekranda kalması | Yeni istekte ve temizlemede sonuç alanlarının tümü sıfırlanır. |

## 6. Yapay zekâ kullanımı

Föy, yapay zekâ araçlarından yararlanıldıysa bunun raporda belirtilmesini ister. Rapora eklenebilecek metin:

> Bu projede yapay zekâ iki şekilde kullanılmıştır. Uygulamanın içinde, bölüm önerisi ve hasta özeti için Google Gemini API'sinden yararlanılmıştır. Geliştirme sürecinde ise kodun, testlerin ve belgelerin hazırlanmasında Claude Code yapay zekâ aracı kullanılmıştır.
