namespace ArakCLI
{
    public class Program
    {
        public static List<Arak> arak = new List<Arak>();
        static void Main(string[] args)
        {
            Beolvasas();
            Feladat2();
            Feladat3();
            Feladat5();
            Feladat6();
        }

        static void Feladat6()
        {
            StreamWriter sw = new StreamWriter("Olcsobbak.txt");
            foreach (var item in arak)
            {
                if (item.Valtozas() < 0)
                {
                    int valtozas = item.Valtozas() * -1;
                    sw.WriteLine(item.Kod + ";" + item.Megnevezes + ";" + valtozas);
                }
            }
            sw.Close();
        }

        static void Feladat5()
        {
            Console.WriteLine("5. feladat:");
            var legnagyobb = arak.MaxBy(x => x.Valtozas());
            Console.WriteLine($"A legnagyobb mértékben a {legnagyobb.Megnevezes} emelkedett, {legnagyobb.Valtozas()} Ft-tal.");
        }

        static void Feladat3()
        {
            Console.WriteLine("3. feladat:");
            Console.Write("Kérem adja meg a termék kódját! ");
            string kod = Console.ReadLine();
            var termek = arak.FirstOrDefault(x => x.Kod == kod);
            if(termek != null)
            {
                var atlag = (termek.December + termek.Januar) / 2;
                Console.WriteLine($"Termék neve: {termek.Megnevezes}, átlagára 2024-ben: {atlag:F01} Ft");
            }
            else
            {
                Console.WriteLine("Nincs ilyen termék a listában.");
            }

        }

        static void Feladat2()
        {
            Console.WriteLine("2. feladat:");
            Console.WriteLine($"Az állományban {arak.Count} db termék található.");
        }

        public static void Beolvasas()
        {
            StreamReader sr = new StreamReader("Arak2024.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                Arak ar = new Arak(sr.ReadLine());
                arak.Add(ar);
            }
            sr.Close();
        }
    }
}
