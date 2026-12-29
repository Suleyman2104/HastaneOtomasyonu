using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.DataAccess.Seeding;

/// <summary>
/// İlk açılışta eklenen örnek kayıtlar. Kişiler hayalidir: kimlik numaraları sıradan hesaplanır,
/// telefonlar kullanılmayan 0500 000 bloğundan, e-postalar ayrılmış example.com alan adındandır.
/// </summary>
internal static class SampleData
{
    private const string InternalMedicine = "Dahiliye";
    private const string Cardiology = "Kardiyoloji";
    private const string Neurology = "Nöroloji";
    private const string Orthopedics = "Ortopedi ve Travmatoloji";
    private const string Ophthalmology = "Göz Hastalıkları";
    private const string Otolaryngology = "Kulak Burun Boğaz";
    private const string Dermatology = "Dermatoloji";
    private const string Pediatrics = "Çocuk Sağlığı ve Hastalıkları";

    private const int AdultAge = 18;
    private const int PastDays = 30;
    private const int FutureDays = 14;
    private const int MinAppointmentsPerDay = 3;
    private const int MaxAppointmentsPerDay = 8;

    // Sabit başlangıç değeri, her kurulumda aynı dağılımın oluşmasını sağlar.
    private const int RandomSeed = 2026;

    private static readonly Dictionary<string, string> DepartmentDescriptions = new()
    {
        [InternalMedicine] = "Yetişkinlerde iç organ hastalıkları, tansiyon, şeker ve genel sağlık kontrolü",
        [Cardiology] = "Kalp ve damar hastalıkları, göğüs ağrısı, çarpıntı ve ritim bozuklukları",
        [Neurology] = "Beyin ve sinir sistemi hastalıkları, baş ağrısı, baş dönmesi ve uyuşma",
        [Orthopedics] = "Kemik, eklem ve kas sorunları, kırık, burkulma ve spor yaralanmaları",
        [Ophthalmology] = "Görme bozuklukları ve göz hastalıkları",
        [Otolaryngology] = "Kulak, burun, boğaz ve ses hastalıkları",
        [Dermatology] = "Deri, saç ve tırnak hastalıkları",
        [Pediatrics] = "0-18 yaş arası çocukların hastalıkları ve gelişim takibi"
    };

    private static readonly Dictionary<string, ClinicalCase[]> CasesByDepartment = new()
    {
        [InternalMedicine] =
        [
            new("Halsizlik ve sık susama", "Tip 2 diyabet",
                "Açlık kan şekeri yüksek. HbA1c istendi. Diyet ve egzersiz anlatıldı.",
                "Diyet düzenlemesi, günlük yürüyüş, 1 ay sonra kontrol.",
                new SampleMedication("Metformin", "500 mg", "Günde 2 kez", 30, "Yemekle birlikte alınız.")),
            new("Mide yanması ve ekşime", "Gastroözofageal reflü",
                "Yemek sonrası artan yanma. Alarm bulgusu yok.",
                "Gece geç yemekten kaçınılması, yatak başının yükseltilmesi.",
                new SampleMedication("Pantoprazol", "40 mg", "Günde 1 kez", 28, "Kahvaltıdan yarım saat önce alınız."))
        ],
        [Cardiology] =
        [
            new("Baş ağrısı ve yüksek tansiyon", "Esansiyel hipertansiyon",
                "TA 160/95. EKG normal sinüs ritmi. Tuz kısıtlaması anlatıldı.",
                "Tuzsuz diyet, evde günlük tansiyon takibi, 2 hafta sonra kontrol.",
                new SampleMedication("Amlodipin", "5 mg", "Günde 1 kez", 30, "Her gün aynı saatte alınız.")),
            new("Ara sıra çarpıntı", "Sinüs taşikardisi",
                "Nabız 104, ritim düzenli. Kafein tüketimi fazla. EKO planlandı.",
                "Kafeinin azaltılması ve EKO sonucu ile kontrol.")
        ],
        [Neurology] =
        [
            new("Tek taraflı zonklayıcı baş ağrısı", "Migren",
                "Işık ve sesten rahatsızlık mevcut. Nörolojik muayene doğal.",
                "Tetikleyicilerin takibi için baş ağrısı günlüğü.",
                new SampleMedication("Naproksen", "550 mg", "Ağrı olduğunda, günde en fazla 2 kez", 10,
                    "Tok karnına alınız.")),
            new("Ayağa kalkınca baş dönmesi", "Periferik vertigo",
                "Pozisyonel testte kısa süreli nistagmus. Denge egzersizleri gösterildi.",
                "Ani hareketlerden kaçınma, 10 gün sonra kontrol.",
                new SampleMedication("Betahistin", "24 mg", "Günde 2 kez", 14))
        ],
        [Orthopedics] =
        [
            new("Spor sonrası ayak bileğinde ağrı ve şişlik", "Ayak bileği burkulması",
                "Grafide kırık yok. Lateral bağda hassasiyet. Elastik bandaj uygulandı.",
                "İstirahat, buz uygulaması, ayağın yüksekte tutulması.",
                new SampleMedication("İbuprofen", "400 mg", "Günde 3 kez", 5, "Tok karnına alınız.")),
            new("Bel ağrısı", "Mekanik bel ağrısı",
                "Güç ve duyu kaybı yok. Uzun süre oturarak çalışıyor.",
                "Bel egzersizleri, oturma düzeninin iyileştirilmesi.",
                new SampleMedication("Parasetamol", "500 mg", "Günde 3 kez", 7))
        ],
        [Ophthalmology] =
        [
            new("Uzağı bulanık görme", "Miyopi",
                "Görme keskinliği sağ 0.6, sol 0.7. Gözlük reçetesi verildi.",
                "Gözlük kullanımı ve yıllık kontrol."),
            new("Gözlerde kaşıntı ve sulanma", "Alerjik konjonktivit",
                "Her iki gözde kızarıklık. Mevsimsel tekrar öyküsü var.",
                "Gözlerin ovuşturulmaması, soğuk kompres.",
                new SampleMedication("Olopatadin göz damlası", "1 mg/ml", "Günde 2 kez birer damla", 14))
        ],
        [Otolaryngology] =
        [
            new("Boğaz ağrısı ve ateş", "Akut tonsillit",
                "Bademcikler şiş ve kızarık. Ateş 38.4.",
                "Bol sıvı, istirahat, şikâyet sürerse kontrol.",
                new SampleMedication("Amoksisilin", "1000 mg", "Günde 2 kez", 10,
                    "İyileşseniz bile kutuyu bitiriniz."),
                new SampleMedication("Parasetamol", "500 mg", "Ateş olduğunda, günde en fazla 3 kez", 5)),
            new("Burun tıkanıklığı ve yüzde baskı hissi", "Akut sinüzit",
                "Sinüs bölgelerinde hassasiyet. Belirtiler 5 gündür var.",
                "Tuzlu su ile burun yıkama, buhar uygulaması.",
                new SampleMedication("Deniz suyu burun spreyi", "30 ml", "Günde 4 kez", 10))
        ],
        [Dermatology] =
        [
            new("Kollarda kaşıntılı kızarıklık", "Kontakt dermatit",
                "Yeni deterjan kullanımı öyküsü. Yaygın lezyon yok.",
                "Tetikleyen üründen uzak durma, nemlendirici kullanımı.",
                new SampleMedication("Hidrokortizon krem", "%1", "Günde 2 kez ince tabaka", 7)),
            new("Yüzde sivilce", "Akne vulgaris",
                "Hafif-orta şiddette komedonal lezyonlar.",
                "Günde iki kez uygun temizleyici, 6 hafta sonra kontrol.",
                new SampleMedication("Benzoil peroksit jel", "%5", "Günde 1 kez, gece", 42))
        ],
        [Pediatrics] =
        [
            new("Öksürük ve burun akıntısı", "Üst solunum yolu enfeksiyonu",
                "Akciğer sesleri doğal. Ateş 37.8. Genel durumu iyi.",
                "Bol sıvı, istirahat, ateş takibi.",
                new SampleMedication("Parasetamol şurup", "120 mg/5 ml", "Ateş olduğunda, günde en fazla 4 kez", 5,
                    "Ölçekle, kiloya göre belirtilen miktarda veriniz.")),
            new("Büyüme ve gelişme kontrolü", "Sağlıklı çocuk muayenesi",
                "Boy ve kilo yaşına uygun. Aşıları tam.",
                "6 ay sonra rutin kontrol.")
        ]
    };

    public static List<Department> CreateDepartments() =>
        DepartmentDescriptions.Select(pair => new Department(pair.Key, pair.Value)).ToList();

    public static List<Doctor> CreateDoctors(IEnumerable<Department> departments)
    {
        Dictionary<string, int> departmentIds = departments.ToDictionary(
            department => department.Name, department => department.Id);

        return
        [
            Create(201, "Ayşe", "Yılmaz", "ayse.yilmaz", DoctorTitle.Specialist, InternalMedicine, "A-101"),
            Create(202, "Mehmet", "Demir", "mehmet.demir", DoctorTitle.Professor, InternalMedicine, "A-102"),
            Create(203, "Zeynep", "Kaya", "zeynep.kaya", DoctorTitle.AssociateProfessor, Cardiology, "A-201"),
            Create(204, "Mustafa", "Çelik", "mustafa.celik", DoctorTitle.Specialist, Cardiology, "A-202"),
            Create(205, "Elif", "Şahin", "elif.sahin", DoctorTitle.Specialist, Neurology, "A-301"),
            Create(206, "Emre", "Yıldız", "emre.yildiz", DoctorTitle.Surgeon, Orthopedics, "B-101"),
            Create(207, "Can", "Öztürk", "can.ozturk", DoctorTitle.Surgeon, Orthopedics, "B-102"),
            Create(208, "Selin", "Aydın", "selin.aydin", DoctorTitle.Surgeon, Ophthalmology, "B-201"),
            Create(209, "Burak", "Arslan", "burak.arslan", DoctorTitle.AssistantProfessor, Otolaryngology, "B-202"),
            Create(210, "Derya", "Doğan", "derya.dogan", DoctorTitle.Specialist, Dermatology, "B-301"),
            Create(211, "Hakan", "Kılıç", "hakan.kilic", DoctorTitle.Specialist, Pediatrics, "C-101"),
            Create(212, "Gizem", "Koç", "gizem.koc", DoctorTitle.Practitioner, Pediatrics, "C-102")
        ];

        Doctor Create(
            int sequence, string firstName, string lastName, string emailName,
            DoctorTitle title, string departmentName, string roomNumber) =>
            new(firstName, lastName, CreateIdentityNumber(sequence), CreatePhone(sequence),
                title, departmentIds[departmentName])
            {
                Email = $"{emailName}@example.com",
                RoomNumber = roomNumber
            };
    }

    public static List<Patient> CreatePatients(DateTime today)
    {
        return
        [
            Create(101, "Ahmet", "Korkmaz", 58, Gender.Male, BloodType.APositive, "Kadıköy, İstanbul"),
            Create(102, "Fatma", "Güneş", 46, Gender.Female, BloodType.ZeroPositive, "Çankaya, Ankara"),
            Create(103, "Ali", "Aksoy", 34, Gender.Male, BloodType.BPositive, "Bornova, İzmir"),
            Create(104, "Hatice", "Polat", 67, Gender.Female, BloodType.ANegative, "Osmangazi, Bursa"),
            Create(105, "İbrahim", "Erdoğan", 72, Gender.Male, BloodType.AbPositive, "Seyhan, Adana"),
            Create(106, "Merve", "Şimşek", 27, Gender.Female, BloodType.ZeroNegative, "Muratpaşa, Antalya"),
            Create(107, "Oğuz", "Taş", 21, Gender.Male, BloodType.APositive, "Tepebaşı, Eskişehir"),
            Create(108, "Esra", "Bulut", 39, Gender.Female, BloodType.BNegative, "Selçuklu, Konya"),
            Create(109, "Kemal", "Ünal", 51, Gender.Male, BloodType.Unknown, "Ortahisar, Trabzon"),
            Create(110, "Sevgi", "Işık", 63, Gender.Female, BloodType.ZeroPositive, "Şahinbey, Gaziantep"),
            Create(111, "Deniz", "Kurt", 30, Gender.Unspecified, BloodType.APositive, "Beşiktaş, İstanbul"),
            Create(112, "Yasemin", "Çetin", 44, Gender.Female, BloodType.AbNegative, "İlkadım, Samsun"),
            Create(113, "Arda", "Yalçın", 9, Gender.Male, BloodType.ZeroPositive, "Üsküdar, İstanbul"),
            Create(114, "Defne", "Özkan", 5, Gender.Female, BloodType.APositive, "Karşıyaka, İzmir"),
            Create(115, "Mert", "Avcı", 14, Gender.Male, BloodType.BPositive, "Yenimahalle, Ankara")
        ];

        Patient Create(
            int sequence, string firstName, string lastName, int age,
            Gender gender, BloodType bloodType, string address) =>
            new(firstName, lastName, CreateIdentityNumber(sequence), CreatePhone(sequence),
                today.AddYears(-age).AddDays(-sequence), gender)
            {
                BloodType = bloodType,
                Email = $"hasta{sequence}@example.com",
                Address = address
            };
    }

    /// <summary>
    /// Son 30 günün sonuçlanmış ve önümüzdeki 14 günün planlanmış randevularını oluşturur.
    /// Çocuk hastalar yalnızca çocuk polikliniğine, yetişkinler diğer bölümlere yönlendirilir.
    /// </summary>
    public static List<Appointment> CreateAppointments(
        IReadOnlyList<Doctor> doctors, IReadOnlyList<Patient> patients, DateTime today)
    {
        var random = new Random(RandomSeed);
        List<Patient> children = patients.Where(patient => patient.Age < AdultAge).ToList();
        List<Patient> adults = patients.Where(patient => patient.Age >= AdultAge).ToList();
        var appointments = new List<Appointment>();

        for (int offset = -PastDays; offset <= FutureDays; offset++)
        {
            DateTime day = today.AddDays(offset);
            if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                continue;
            }

            int appointmentCount = random.Next(MinAppointmentsPerDay, MaxAppointmentsPerDay + 1);
            for (int slot = 0; slot < appointmentCount; slot++)
            {
                // Randevular günün farklı saatlerine düştüğü için doktor veya hasta çakışması oluşmaz.
                DateTime start = day.AddHours(9 + slot);
                Doctor doctor = Pick(doctors, random);
                string departmentName = doctor.Department!.Name;
                Patient patient = Pick(departmentName == Pediatrics ? children : adults, random);
                ClinicalCase clinicalCase = Pick(CasesByDepartment[departmentName], random);

                var appointment = new Appointment(patient.Id, doctor.Id, start, clinicalCase.Complaint);
                if (offset < 0)
                {
                    Conclude(appointment, clinicalCase, random);
                }

                appointments.Add(appointment);
            }
        }

        return appointments;
    }

    private static void Conclude(Appointment appointment, ClinicalCase clinicalCase, Random random)
    {
        switch (random.Next(100))
        {
            case < 10:
                appointment.Cancel();
                break;
            case < 20:
                appointment.MarkAsNoShow();
                break;
            default:
                MedicalRecord record = appointment.CompleteExamination(
                    clinicalCase.Diagnosis, clinicalCase.DoctorNotes, clinicalCase.TreatmentPlan);

                foreach (SampleMedication medication in clinicalCase.Medications)
                {
                    record.AddPrescription(
                        medication.Name, medication.Dosage, medication.Frequency,
                        medication.DurationDays, medication.Instructions);
                }

                break;
        }
    }

    private static T Pick<T>(IReadOnlyList<T> items, Random random) => items[random.Next(items.Count)];

    private static string CreatePhone(int sequence) => $"0500000{sequence:D4}";

    /// <summary>Sıra numarasından, kontrol basamakları doğru bir deneme kimlik numarası üretir.</summary>
    private static string CreateIdentityNumber(int sequence)
    {
        string firstNine = (100_000_000 + sequence).ToString();
        int[] digits = firstNine.Select(c => c - '0').ToArray();

        int oddSum = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        int evenSum = digits[1] + digits[3] + digits[5] + digits[7];
        int tenthDigit = ((oddSum * 7 - evenSum) % 10 + 10) % 10;
        int eleventhDigit = (oddSum + evenSum + tenthDigit) % 10;

        return $"{firstNine}{tenthDigit}{eleventhDigit}";
    }
}
