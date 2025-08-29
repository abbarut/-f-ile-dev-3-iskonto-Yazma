namespace İf_ile_Ödev_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //KUllancıdan alışveriş tutarını alınız.Eğer alışveriş tutarı 100 tl den fazla ise %10 indirim yapınız ve indirimli fiyatı ekrana yazdırınız.
            //Eğer alışveriş tutarı 200 tl ve üzeri ise bu sefer %20 indirim yapınız ve indirimli fiyatı ekrana yazdırınız.
            
            Console.Write("Alışveriş Tutarını Giriniz: ");
            double alisverisTutari = Convert.ToDouble(Console.ReadLine());

            if (alisverisTutari > 0 && alisverisTutari < 100)
            {
                Console.WriteLine($"Alışveriş Tutarınız: {alisverisTutari} TL'dir. İndirim uygulanmamıştır.");
            }

            else if (alisverisTutari >= 100 && alisverisTutari < 200)
            {
                Console.WriteLine($"Alışveriş Tutarınız {alisverisTutari} TL dir.");
                double indirimliFiyat = alisverisTutari - (alisverisTutari * 0.10);
                double indirimMiktari = alisverisTutari * 0.10;
                Console.WriteLine($"Uygulanan İndirim Miktarı: {indirimMiktari} TL'dir."); 
                Console.WriteLine($"İndirimli Fiyat: {indirimliFiyat} TL'dir.");


            }
            else if (alisverisTutari >= 200)
            {
                Console.WriteLine($"Alışveriş Tutarınız {alisverisTutari} TL dir.");
                double indirimliFiyat = alisverisTutari - (alisverisTutari * 0.20);
                double indirimMiktari = alisverisTutari * 0.20;
                Console.WriteLine($"Uygulanan İndirim Miktarı: {indirimMiktari} TL'dir.");
                Console.WriteLine($"İndirimli Fiyat: {indirimliFiyat} TL'dir.");
            }
            else
            {
                Console.WriteLine("Geçersiz Tutar Girdiniz. Lütfen Pozitif Bir Değer Giriniz.");
            }
        }
    }
}
