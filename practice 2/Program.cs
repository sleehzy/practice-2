namespace practice_2
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var shop = new ShopManager();

            const string xmlPath = "Data/antique.xml";
            const string jsonPath = "Data/modern.json";
            const string txtPath = "Data/legends.txt";

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Магический магазин артефактов ===");
                Console.WriteLine("1. Загрузить все данные");
                Console.WriteLine("2. Найти проклятые артефакты с PowerLevel > 50");
                Console.WriteLine("3. Группировка по редкости");
                Console.WriteLine("4. Топ-N артефактов по силе");
                Console.WriteLine("5. Сформировать отчет");
                Console.WriteLine("6. Экспортировать все артефакты в JSON/XML");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        shop.LoadAllData(xmlPath, jsonPath, txtPath);
                        Console.WriteLine($"Загружено артефактов: {shop.Artifacts.Count}");
                        break;

                    case "2":
                        var cursed = shop.FindCursedArtifacts();
                        PrintArtifacts(cursed);
                        shop.ExportArtifacts(
                            cursed.Cast<Artifact>().ToList(),
                            "cursed.json",
                            "cursed.xml");
                        break;

                    case "3":
                        var groups = shop.GroupByRarity();
                        if (groups.Count == 0)
                        {
                            Console.WriteLine("Данные не загружены.");
                            break;
                        }

                        foreach (var pair in groups)
                        {
                            Console.WriteLine($"{pair.Key}: {pair.Value}");
                        }
                        break;

                    case "4":
                        Console.Write("Введите N: ");
                        if (!int.TryParse(Console.ReadLine(), out var count) || count <= 0)
                        {
                            Console.WriteLine("Некорректное число.");
                            break;
                        }

                        var top = shop.TopByPower(count);
                        PrintArtifacts(top);
                        shop.ExportArtifacts(top, "top.json", "top.xml");
                        break;

                    case "5":
                        shop.GenerateReport("report.txt");
                        break;

                    case "6":
                        shop.ExportArtifacts(shop.Artifacts, "all_artifacts.json", "all_artifacts.xml");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
        }

        private static void PrintArtifacts(IEnumerable<Artifact> artifacts)
        {
            var list = artifacts.ToList();

            if (list.Count == 0)
            {
                Console.WriteLine("Артефакты не найдены.");
                return;
            }

            foreach (var artifact in list)
            {
                Console.WriteLine($"[{artifact.GetType().Name}] Id={artifact.Id}, " +
                                  $"Name={artifact.Name}, Power={artifact.PowerLevel}, " +
                                  $"Rarity={artifact.Rarity}");
                Console.WriteLine($"  {artifact.Serialize()}");
            }
        }
    }
}
