using Newtonsoft.Json;
using practice_2.MagicShop;
using System.Text;
using System.Xml.Serialization;

namespace practice_2
{
    class Program
    {
        private static ShopManager shop = new ShopManager();
        private static List<Artifact> lastResult = null; // последний результат поиска

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Если файлов с данными нет — создаём их, чтобы программа сразу работала
            EnsureSampleData();

            bool running = true;
            while (running)
            {
                PrintMenu();
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            shop.LoadAllData();
                            break;
                        case "2":
                            ShowAll();
                            break;
                        case "3":
                            ShowCursed();
                            break;
                        case "4":
                            ShowGroupByRarity();
                            break;
                        case "5":
                            ShowTopByPower();
                            break;
                        case "6":
                            shop.GenerateReport();
                            break;
                        case "7":
                            ExportLastResult();
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Неверный выбор. Попробуйте снова.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Что-то пошло не так: " + ex.Message);
                }

                Console.WriteLine();
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("=== МАГИЧЕСКИЙ МАГАЗИН АРТЕФАКТОВ ===");
            Console.WriteLine("1. Загрузить все данные (XML + JSON + TXT)");
            Console.WriteLine("2. Показать все артефакты");
            Console.WriteLine("3. Найти проклятые артефакты (Power > 50)");
            Console.WriteLine("4. Группировка по редкости");
            Console.WriteLine("5. Топ-N артефактов по силе");
            Console.WriteLine("6. Сгенерировать отчёт (report.txt)");
            Console.WriteLine("7. Экспортировать последний результат в JSON/XML");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
        }

        static void ShowAll()
        {
            lastResult = new List<Artifact>(shop.Artifacts);
            DisplayArtifacts(lastResult);
        }

        static void ShowCursed()
        {
            lastResult = shop.FindCursedArtifacts();
            Console.WriteLine("Проклятые артефакты с силой > 50:");
            DisplayArtifacts(lastResult);
        }

        static void ShowGroupByRarity()
        {
            var groups = shop.GroupByRarity();
            if (groups.Count == 0)
            {
                Console.WriteLine("Данные не загружены.");
                return;
            }

            Console.WriteLine("Группировка по редкости:");
            foreach (var kv in groups)
            {
                Console.WriteLine($"  {kv.Key,-10}: {kv.Value}");
            }
        }

        static void ShowTopByPower()
        {
            Console.Write("Сколько артефактов показать? Введите N: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Некорректное число.");
                return;
            }

            lastResult = shop.TopByPower(n);
            Console.WriteLine($"Топ-{n} по силе:");
            DisplayArtifacts(lastResult);
        }

        static void ExportLastResult()
        {
            if (lastResult == null || lastResult.Count == 0)
            {
                Console.WriteLine("Нет результатов для экспорта. Сначала выполните запрос (пункты 2, 3 или 5).");
                return;
            }

            shop.ExportArtifacts(lastResult, "search_result");
        }

        static void DisplayArtifacts(List<Artifact> list)
        {
            if (list == null || list.Count == 0)
            {
                Console.WriteLine("Ничего не найдено.");
                return;
            }

            foreach (var a in list)
            {
                Console.WriteLine("  " + a.Serialize());
            }
        }

        // Создаём файлы с примерами, если их ещё нет
        static void EnsureSampleData()
        {
            if (!File.Exists("antique.xml"))
            {
                var items = new List<AntiqueArtifact>
                {
                    new AntiqueArtifact
                    {
                        Id = 1, Name = "Amulet of Yendor", PowerLevel = 95,
                        Rarity = Rarity.Legendary, Age = 1200, OriginRealm = "Arcadia"
                    },
                    new AntiqueArtifact
                    {
                        Id = 2, Name = "Old Compass", PowerLevel = 20,
                        Rarity = Rarity.Common, Age = 350, OriginRealm = "Earth"
                    },
                    new AntiqueArtifact
                    {
                        Id = 3, Name = "Ring of Fire", PowerLevel = 65,
                        Rarity = Rarity.Rare, Age = 800, OriginRealm = "Elemental Plane"
                    }
                };

                var serializer = new XmlSerializer(typeof(List<AntiqueArtifact>));
                using (var writer = new StreamWriter("antique.xml"))
                {
                    serializer.Serialize(writer, items);
                }
            }

            if (!File.Exists("modern.json"))
            {
                var items = new List<ModernArtifact>
                {
                    new ModernArtifact
                    {
                        Id = 101, Name = "Hyper Phase Blaster", PowerLevel = 88,
                        Rarity = Rarity.Epic, TechLevel = 9.5, Manufacturer = "TechMage Inc."
                    },
                    new ModernArtifact
                    {
                        Id = 102, Name = "Nano Healer", PowerLevel = 45,
                        Rarity = Rarity.Rare, TechLevel = 7.2, Manufacturer = "MedCorp"
                    },
                    new ModernArtifact
                    {
                        Id = 103, Name = "Quantum Shield", PowerLevel = 60,
                        Rarity = Rarity.Epic, TechLevel = 8.8, Manufacturer = "ShieldWorks"
                    }
                };
                File.WriteAllText("modern.json",
                    JsonConvert.SerializeObject(items, Formatting.Indented));
            }

            if (!File.Exists("legends.txt"))
            {
                File.WriteAllText("legends.txt",
                    "Sword of Destiny|100|Legendary|Drains life from the wielder|true\n" +
                    "Cursed Skull|77|Epic|Brings bad luck to the owner|true\n" +
                    "Blessed Chalice|55|Rare|Actually blesses the owner|false\n");
            }
        }
    }
}