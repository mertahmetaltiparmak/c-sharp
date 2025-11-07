using System;
using System.Threading;

// Parent Class (Ana sınıf) 
public class Karakter
{
    // Properties kullanımı
    public string Adi { get; set; }
    public int AtakDegeri { get; set; }
    public int SavunmaDegeri { get; set; }

    public int CanDegeri { get; protected set; }
    public int ManaDegeri { get; protected set; }
    public int MaxManaDegeri { get; protected set; }

    public bool YasiyorMu => CanDegeri > 0;

    // Constructor
    public Karakter(string adi, int atakDegeri, int savunmaDegeri, int canDegeri, int maxManaDegeri)
    {
        Adi = adi;
        AtakDegeri = atakDegeri;
        SavunmaDegeri = savunmaDegeri;
        CanDegeri = canDegeri;
        MaxManaDegeri = maxManaDegeri;
        ManaDegeri = maxManaDegeri;
    }

    public void BilgileriGoster()
    {
        Console.WriteLine($"--- {Adi} --- (Can: {CanDegeri}, Mana: {ManaDegeri}/{MaxManaDegeri}, Atak: {AtakDegeri}, Savunma: {SavunmaDegeri})");
    }

    // Saldırı metodu
    public void Saldir(Karakter hedef)
    {
        Console.WriteLine($"\n{this.Adi}, {hedef.Adi}'a saldırmak için hazırlanıyor...");

        Thread.Sleep(1000); // 1 saniye bekle

        int hasar = this.AtakDegeri - hedef.SavunmaDegeri;
        if (hasar <= 0)
        {
            hasar = 1;
        }
        Console.WriteLine($"!!! {this.Adi}, {hedef.Adi}'a {hasar} HASAR VERDİ !!!");
        hedef.HasarAl(hasar);
        Thread.Sleep(750); 
    }
    public void HasarAl(int hasar)
    {
        CanDegeri -= hasar;
        if (CanDegeri < 0)
        {
            CanDegeri = 0;
        }
        Console.WriteLine($"> {Adi}'ın kalan canı: {CanDegeri}");
    }

    public void Iyiles(int miktar)
    {
        CanDegeri += miktar;
        Console.WriteLine($"+++ {Adi}, {miktar} can iyileşti. Yeni can: {CanDegeri} +++");
    }

    public void ManaYenile(int miktar)
    {
        ManaDegeri += miktar;
        if (ManaDegeri > MaxManaDegeri)
        {
            ManaDegeri = MaxManaDegeri;
        }
    }
}

// Child class (Alt sınıf)
public class Hero : Karakter
{
    public int OzelGucManaMaliyeti { get; private set; } = 40;
    public int OzelGucIyilesmeMiktari { get; private set; } = 60;

    public Hero(string adi, int atakDegeri, int savunmaDegeri, int canDegeri, int maxManaDegeri)
        : base(adi, atakDegeri, savunmaDegeri, canDegeri, maxManaDegeri)
    {
    }

    // Sadece Hero'ya özgü bir metot 
    public void OzelGucKullan()
    {
        if (ManaDegeri >= OzelGucManaMaliyeti)
        {
            ManaDegeri -= OzelGucManaMaliyeti;
            Console.WriteLine($"{Adi}, {OzelGucManaMaliyeti} mana harcayarak özel gücünü kullandı!");
            Thread.Sleep(1000);
            Iyiles(OzelGucIyilesmeMiktari);
        }
        else
        {
            Console.WriteLine($"{Adi} özel güç kullanmak istedi ama yeterli manası ({ManaDegeri}) yok! (Gereken: {OzelGucManaMaliyeti})");
        }
    }
}

// Child class (Alt sınıf)
public class Monster : Karakter
{
    private int maxCanDegeri;

    public Monster(string adi, int atakDegeri, int savunmaDegeri, int canDegeri)
        : base(adi, atakDegeri, savunmaDegeri, canDegeri, 0) // Canavarların manası 0
    {
        this.maxCanDegeri = canDegeri;
    }

    public void Kukre()
    {
        Console.WriteLine($"{Adi} kükredi ve saldırı değeri 5 arttı!");
        AtakDegeri += 5;
    }

    public double SkorGetir()
    {
        return this.maxCanDegeri * 0.4;
    }
}

// Oyun Döngüsü
public class Program
{
    private static Random random = new Random();

    private static Monster YeniCanavarUret(int seviye)
    {
        string[] adlar = { "Goblin", "Ork", "Trol", "Gargoyl", "Dev Yaratık" };

        string ad = adlar[random.Next(adlar.Length)]; // rastgele isim seçmesi için listenin uzunluğuyla 0 arasında rastgele bir sayı atıyor

        int can = 80 + (seviye * 15);
        int atak = 20 + (seviye * 5);
        int savunma = 10 + (seviye * 3);

        Console.WriteLine($"\n--- YENİ CANAVAR GÖRÜNDÜ: {ad} (Seviye {seviye}) ---");
        Monster canavar = new Monster(ad, atak, savunma, can);
        canavar.BilgileriGoster();
        Thread.Sleep(1500);

        return canavar;
    }

    public static void Main(string[] args)
    {
        double toplamSkor = 0;
        int canavarSeviyesi = 1;
        int turBasinaManaYenileme = 10;

        Hero kahraman = new Hero("Savaşçı", 40, 20, 300, 50);

        Console.WriteLine("Oyun Başladı! Kahramanın:");
        kahraman.BilgileriGoster();

        // ANA OYUN DÖNGÜSÜ
        while (kahraman.YasiyorMu)
        {
            Monster canavar = YeniCanavarUret(canavarSeviyesi);

            // SAVAŞ DÖNGÜSÜ
            while (kahraman.YasiyorMu && canavar.YasiyorMu)
            {
                // Heronun Sırası
                Console.WriteLine("\n--- Sıra Sende ---");
                kahraman.BilgileriGoster();
                Console.WriteLine("Ne yapacaksın?");
                Console.WriteLine("1: Saldır");
                Console.WriteLine($"2: Özel Güç (İyileş - {kahraman.OzelGucIyilesmeMiktari} Can - {kahraman.OzelGucManaMaliyeti} Mana)");
                Console.Write("Seçimini Yap: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        kahraman.Saldir(canavar);
                        break;
                    case "2":
                        kahraman.OzelGucKullan();
                        break;
                    default:
                        Console.WriteLine("Geçerli bir seçim yapmadın, sıranı kaybettin!");
                        break;
                }

                kahraman.ManaYenile(turBasinaManaYenileme);
                Console.WriteLine($"> {kahraman.Adi}, {turBasinaManaYenileme} mana yeniledi.");
                Thread.Sleep(1000);

                if (!canavar.YasiyorMu)
                {
                    Console.WriteLine($"\n*** TEBRİKLER! {canavar.Adi} yenildi. ***");
                    double kazanilanSkor = canavar.SkorGetir();
                    toplamSkor += kazanilanSkor;
                    Console.WriteLine($"Kazanılan Skor: {kazanilanSkor}");
                    Console.WriteLine($"TOPLAM SKOR: {toplamSkor}");

                    canavarSeviyesi++;
                    Thread.Sleep(2000);
                    break;
                }

                // Monsterın sırası
                Console.WriteLine("\n--- Sıra Canavarda ---");
                Thread.Sleep(1000); 

                if (random.Next(0, 4) == 0) // %25 ihtimalle kükrer
                {
                    canavar.Kukre();
                    Thread.Sleep(750); 
                }

                canavar.Saldir(kahraman);

                Thread.Sleep(1000);
            }
        }

        Console.WriteLine("\n--------------------");
        Console.WriteLine("OYUN BİTTİ! Kahraman yenildi.");
        Console.WriteLine($"Ulaştığınız Toplam Skor: {toplamSkor}");
        Console.WriteLine("--------------------");
    }
}