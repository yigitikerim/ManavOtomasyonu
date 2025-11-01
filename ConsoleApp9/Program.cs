using System;

namespace ManavOtomasyonu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "***** MANAV OTOMASYONU *****";

            // 1️⃣ Toptancı listeleri (dolu)
            string[] toptanciMeyve = { "Elma", "Armut", "Muz", "Nar", "Kavun", "Karpuz", "Şeftali" };
            int[] toptanciMeyveKg = { 100, 80, 60, 80, 75, 100, 55, };

            string[] toptanciSebze = { "Domates", "Patates", "Biber", "Patlıcan", "Soğan" };
            int[] toptanciSebzeKg = { 90, 70, 50, 80, 40 };

            // 2️⃣ Manav listeleri (boş)
            string[] manavMeyve = new string[0];
            int[] manavMeyveKg = new int[0];
            string[] manavSebze = new string[0];
            int[] manavSebzeKg = new int[0];

            // 3️⃣ Müşteri listesi (boş)
            string[] musteriUrun = new string[0];
            int[] musteriKg = new int[0];

            bool devam = true;

            Console.WriteLine("*** HALE HOŞGElDİN EMMİOĞLU ***");

            while (devam)
            {
                Console.WriteLine("\nMeyve almak için M, Sebze almak için S yazınız:");
                string secim = Console.ReadLine().ToUpper();

                if (secim == "M")
                {
                    Console.WriteLine("\n=== TOPTANCI MEYVE LİSTESİ ===");
                    for (int i = 0; i < toptanciMeyve.Length; i++)
                        Console.WriteLine($"{i + 1}. {toptanciMeyve[i]} - {toptanciMeyveKg[i]} kg var");

                    Console.Write("\nHangi meyveyi almak istiyorsun dayı: ");
                    string meyve = Console.ReadLine();

                    bool bulundu = false;
                    for (int i = 0; i < toptanciMeyve.Length; i++)
                    {
                        if (meyve.ToLower() == toptanciMeyve[i].ToLower())
                        {
                            Console.Write("Kaç kilo lazım emmi: ");
                            int kilo = Convert.ToInt32(Console.ReadLine());

                            if (kilo <= toptanciMeyveKg[i])
                            {
                                toptanciMeyveKg[i] -= kilo;

                                Array.Resize(ref manavMeyve, manavMeyve.Length + 1);
                                Array.Resize(ref manavMeyveKg, manavMeyveKg.Length + 1);
                                manavMeyve[^1] = meyve;
                                manavMeyveKg[^1] = kilo;

                                Console.WriteLine($"{meyve} manava eklendi ({kilo} kg)");
                            }
                            else
                                Console.WriteLine("Elimde o kadar yok güzel dayım");

                            bulundu = true;
                            break;
                        }
                    }

                    if (!bulundu)
                        Console.WriteLine("Bu meyve bende yok dayı");
                }

                else if (secim == "S")
                {
                    Console.WriteLine("\n=== TOPTANCI SEBZE LİSTESİ ===");
                    for (int i = 0; i < toptanciSebze.Length; i++)
                        Console.WriteLine($"{i + 1}. {toptanciSebze[i]} - {toptanciSebzeKg[i]} kg var");

                    Console.Write("\nHangi sebzeyi almak istiyorsun dayı: ");
                    string sebze = Console.ReadLine();

                    bool bulundu = false;
                    for (int i = 0; i < toptanciSebze.Length; i++)
                    {
                        if (sebze.ToLower() == toptanciSebze[i].ToLower())
                        {
                            Console.Write("Kaç kilo lazım emmi: ");
                            int kilo = Convert.ToInt32(Console.ReadLine());

                            if (kilo <= toptanciSebzeKg[i])
                            {
                                toptanciSebzeKg[i] -= kilo;

                                Array.Resize(ref manavSebze, manavSebze.Length + 1);
                                Array.Resize(ref manavSebzeKg, manavSebzeKg.Length + 1);
                                manavSebze[^1] = sebze;
                                manavSebzeKg[^1] = kilo;

                                Console.WriteLine($"{sebze} manava eklendi ({kilo} kg)");
                            }
                            else
                                Console.WriteLine("Elimde o kadar yok güzel dayım");

                            bulundu = true;
                            break;
                        }
                    }

                    if (!bulundu)
                        Console.WriteLine("Bu sebze bende yok dayı");
                }

                Console.Write("\nBaşka bir isteğin varmı var mı emmi? (E/H): ");
                string tekrar = Console.ReadLine().ToUpper();

                if (tekrar == "H")
                {
                    Console.WriteLine("\n*** MANAVA HOŞGELDİN ABLA ***");
                    Console.Write("Meyve için M, Sebze için S yazınız: ");
                    string musteriSecim = Console.ReadLine().ToUpper();

                    if (musteriSecim == "M")
                    {
                        Console.WriteLine("\n=== MANAV MEYVE LİSTESİ ===");
                        for (int i = 0; i < manavMeyve.Length; i++)
                            Console.WriteLine($"{i + 1}. {manavMeyve[i]} - {manavMeyveKg[i]} kg var");

                        Console.Write("\nAbla hangi meyveyi istersin: ");
                        string musteriMeyve = Console.ReadLine();

                        for (int i = 0; i < manavMeyve.Length; i++)
                        {
                            if (musteriMeyve.ToLower() == manavMeyve[i].ToLower())
                            {
                                Console.Write("Kaç kilo lazım abla: ");
                                int kilo = Convert.ToInt32(Console.ReadLine());

                                if (kilo <= manavMeyveKg[i])
                                {
                                    manavMeyveKg[i] -= kilo;

                                    Array.Resize(ref musteriUrun, musteriUrun.Length + 1);
                                    Array.Resize(ref musteriKg, musteriKg.Length + 1);
                                    musteriUrun[^1] = musteriMeyve;
                                    musteriKg[^1] = kilo;

                                    Console.WriteLine($"Abla {kilo} kg {musteriMeyve} aldı.");
                                }
                                else
                                    Console.WriteLine("Elimde o kadar yok abla");
                            }
                        }
                    }

                    else if (musteriSecim == "S")
                    {
                        Console.WriteLine("\n=== MANAV SEBZE LİSTESİ ===");
                        for (int i = 0; i < manavSebze.Length; i++)
                            Console.WriteLine($"{i + 1}. {manavSebze[i]} - {manavSebzeKg[i]} kg var");

                        Console.Write("\nAbla hangi meyveyi istersin? ");
                        string musteriSebze = Console.ReadLine();

                        for (int i = 0; i < manavSebze.Length; i++)
                        {
                            if (musteriSebze.ToLower() == manavSebze[i].ToLower())
                            {
                                Console.Write("Kaç kilo lazım abla: ");
                                int kilo = Convert.ToInt32(Console.ReadLine());

                                if (kilo <= manavSebzeKg[i])
                                {
                                    manavSebzeKg[i] -= kilo;

                                    Array.Resize(ref musteriUrun, musteriUrun.Length + 1);
                                    Array.Resize(ref musteriKg, musteriKg.Length + 1);
                                    musteriUrun[^1] = musteriSebze;
                                    musteriKg[^1] = kilo;

                                    Console.WriteLine($"Abla {kilo} kg {musteriSebze} aldı.");
                                }
                                else
                                    Console.WriteLine("Elimde kadar yok abla");
                            }
                        }
                    }

                    Console.WriteLine("\n*** ABLANIN ALIŞVERİŞ LİSTESİ ***");
                    for (int i = 0; i < musteriUrun.Length; i++)
                        Console.WriteLine($"{musteriUrun[i]} - {musteriKg[i]} kg");

                    devam = false;
                }
            }

            Console.WriteLine("\nİyi günler abla.");
        }
    }
}
