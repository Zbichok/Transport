using Transport.Sõidukid;

namespace Transport
{
    internal class Program
    {
            static void Main(string[] args)
            {
                List<ISõiduk> sõidukid = new List<ISõiduk>();
                bool töötab = true;

                while (töötab)
                {
                    Console.WriteLine("=== MENÜÜ ===");
                    Console.WriteLine("1 - Lisa auto");
                    Console.WriteLine("2 - Lisa jalgratas");
                    Console.WriteLine("3 - Lisa buss");
                    Console.WriteLine("4 - Lisa elektritõukeratas");
                    Console.WriteLine("5 - Näita kõik sõidukid");
                    Console.WriteLine("6 - Näita kogu kulu");
                    Console.WriteLine("0 - Välju");

                    Console.Write("Valik: ");
                    string valik = Console.ReadLine();

                    switch (valik)
                    {
                        case "1":
                            LisaAuto(sõidukid);
                            break;

                        case "2":
                            LisaJalgratas(sõidukid);
                            break;

                        case "3":
                            LisaBuss(sõidukid);
                            break;

                        case "4":
                            LisaTõukeratas(sõidukid);
                            break;

                        case "5":
                            NäitaKõik(sõidukid);
                            break;

                        case "6":
                            NäitaKoguKulu(sõidukid);
                            break;

                        case "0":
                            töötab = false;
                            break;

                        default:
                            Console.WriteLine("Vale valik!");
                            break;
                    }
                }
            }
        static double LoeDouble(string text)
        {
            double value;

            while (true)
            {
                Console.Write(text);

                if (double.TryParse(Console.ReadLine(), out value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine(" Sisesta korrektne positiivne number!");
            }
        }

        static int LoeInt(string text)
        {
            int value;

            while (true)
            {
                Console.Write(text);

                if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine(" Sisesta korrektne täisarv (>0)!");
            }
        }

        static void LisaAuto(List<ISõiduk> list)
        {
            double kulu = LoeDouble("Kütusekulu (L/100km): ");
            double km = LoeDouble("Vahemaa (km): ");

            list.Add(new Auto(kulu, km));
        }

        static void LisaJalgratas(List<ISõiduk> list)
        {
            double km = LoeDouble("Vahemaa (km): ");

            list.Add(new Jalgratas(km));
        }

        static void LisaBuss(List<ISõiduk> list)
        {
            double kulu = LoeDouble("Kütusekulu (L/100km): ");
            double km = LoeDouble("Vahemaa (km): ");
            int reisijad = LoeInt("Reisijate arv: ");

            list.Add(new Buss(kulu, km, reisijad));
        }
        static void LisaTõukeratas(List<ISõiduk> list)
        {
            double km = LoeDouble("Vahemaa (km): ");
            double kulu = LoeDouble("Kulu km kohta: ");

            list.Add(new Elektritõukeratas(km, kulu));
        }

        static void NäitaKõik(List<ISõiduk> list)
            {
                Console.WriteLine("=== SÕIDUKID ===");

                foreach (var s in list)
                {
                    Console.WriteLine(s.ToString());
                }
            }

            static void NäitaKoguKulu(List<ISõiduk> list)
            {
                double kogu = 0;

                foreach (var s in list)
                {
                    kogu += s.ArvutaKulu();
                }

                Console.WriteLine($"\nKOGU KULU: {kogu:0.00}");
            }
        }
    }