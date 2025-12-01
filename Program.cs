using System;
using System.IO;
using Lab.Models;
using Lab.Services;
using Lab.Strategies;

namespace Lab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Введіть шлях до XML файлу (або Enter для 'parliament.xml'):");
            string inputPath = Console.ReadLine();
            string xmlPath = string.IsNullOrWhiteSpace(inputPath) ? "parliament.xml" : inputPath;

            if (!File.Exists(xmlPath))
            {
                Console.WriteLine($"Файл '{xmlPath}' не знайдено!");
                return;
            }

            string xslPath = "convert.xsl";
            var service = new ParliamentService(xmlPath);
            SearchFilter currentFilter = new SearchFilter();

            while (true)
            {
                Console.WriteLine("\nСтудентський Парламент");
                Console.WriteLine("Натисни 1 — Пошук");
                Console.WriteLine("Натисни 2 — Конвертація в HTML");
                Console.WriteLine("Натисни 3 — Очистити екран");
                Console.WriteLine("Натисни 4 — Вихід");

                var key = Console.ReadLine();
                switch (key)
                {
                    case "1":
                        ChooseAndProcessSearch(service, currentFilter);
                        break;
                    case "2":
                        service.TransformToHtml(xslPath, "output.html");
                        Console.WriteLine("HTML створено.");
                        break;
                    case "3":
                        Console.Clear();
                        currentFilter = new SearchFilter();
                        break;
                    case "4":
                        Console.Write("Вийти? так / ні: ");
                        if (Console.ReadLine()?.ToLower() == "так")
                            return;
                        break;
                }
            }
        }

        static void ChooseAndProcessSearch(ParliamentService service, SearchFilter filter)
        {
            Console.WriteLine("Оберіть стратегію:");
            Console.WriteLine("Натисни 1 — LINQ");
            Console.WriteLine("Натисни 2 — DOM");
            Console.WriteLine("Натисни 3 — SAX");

            switch (Console.ReadLine())
            {
                case "1": 
                service.Strategy = new LinqSearch(); break;
                case "2": 
                service.Strategy = new DomSearch(); break;
                case "3": 
                service.Strategy = new SaxSearch(); break;
            }

            var options = service.GetFilterOptions();

            Console.WriteLine("\nНаявні факультети: " + string.Join(", ", options.Faculties));
            Console.Write("Введіть факультет або Enter: ");
            string faculty = Console.ReadLine();
            filter.Faculty = string.IsNullOrWhiteSpace(faculty) ? null : faculty;

            Console.WriteLine("Наявні спеціальності: " + string.Join(", ", options.Specialties));
            Console.Write("Введіть спеціальність або Enter: ");
            string speciality = Console.ReadLine();
            filter.Speciality = string.IsNullOrWhiteSpace(speciality) ? null : speciality;

            Console.WriteLine("Наявні імена: " + string.Join(", ", options.Names));
            Console.Write("Введіть ім'я або Enter: ");
            string name = Console.ReadLine();
            filter.FullName = string.IsNullOrWhiteSpace(name) ? null : name;

            Console.WriteLine("Наявний час: " + string.Join(", ", options.Times));
            Console.Write("Введіть час або Enter: ");
            string time = Console.ReadLine();
            filter.EventTime = string.IsNullOrWhiteSpace(time) ? null : time;

            var results = service.Find(filter);
            if (results.Count == 0)
                Console.WriteLine("Нічого не знайдено.");
            else
            {
                Console.WriteLine($"\nЗнайдено {results.Count} студентів:");
                foreach (var r in results)
                    Console.WriteLine(r);
            }
        }
    }
}
