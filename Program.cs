using System;
using TrainManagement.DAL;
using TrainManagement.BLL.Services;
using TrainManagement.BLL.Interfaces;
using TrainManagement.BLL.Models;
using TrainManagement.BLL.Exceptions;

class Program
{
    static void Main()
    {
        string dbFile = "trains.json";
        ITrainRepository repo = new FileTrainRepository(dbFile);
        var service = new TrainService(repo);

        while (true)
        {
            Console.WriteLine("\n=== Меню Управління Потягами ===");
            Console.WriteLine("1. Додати потяг");
            Console.WriteLine("2. Видалити потяг");
            Console.WriteLine("3. Показати всі потяги");
            Console.WriteLine("4. Показати деталі потягу");
            Console.WriteLine("5. Додати вагон до потягу");
            Console.WriteLine("6. Видалити вагон з потягу");
            Console.WriteLine("7. Показати місця вагону");
            Console.WriteLine("8. Додати бронювання");
            Console.WriteLine("9. Відмінити бронювання");
            Console.WriteLine("10. Пошук потягів по ключовому слову");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");
            var key = Console.ReadLine()?.Trim();
            try
            {
                switch (key)
                {
                    case "1":
                        Console.Write("Назва потяга: ");
                        var name = Console.ReadLine() ?? "";
                        var added = service.AddTrain(name);
                        Console.WriteLine($"Потяг додано. Id={added.Id}, Назва={added.Name}");
                        break;
                    case "2":
                        PrintTrains(service.GetAllTrains());
                        Console.Write("Id потяга для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out var idDel))
                        {
                            service.RemoveTrain(idDel);
                            Console.WriteLine("Потяг видалено.");
                        }
                        else Console.WriteLine("Некоректний Id.");
                        break;
                    case "3":
                        PrintTrains(service.GetAllTrains());
                        break;
                    case "4":
                        Console.Write("Id потяга: ");
                        if (int.TryParse(Console.ReadLine(), out var idDet))
                        {
                            var t = service.GetTrainDetails(idDet);
                            PrintTrainDetails(t);
                        }
                        else Console.WriteLine("Некоректний Id.");
                        break;
                    case "5":
                        Console.Write("Id потяга: ");
                        if (!int.TryParse(Console.ReadLine(), out var tId)) { Console.WriteLine("Некоректний Id."); break; }
                        Console.Write("Номер вагону: ");
                        var num = Console.ReadLine() ?? "";
                        Console.Write("Кількість місць: ");
                        if (!int.TryParse(Console.ReadLine(), out var seats)) { Console.WriteLine("Некоректна кількість."); break; }
                        service.AddCarriage(tId, num, seats);
                        Console.WriteLine("Вагон додано.");
                        break;
                    case "6":
                        Console.Write("Id потяга: ");
                        if (!int.TryParse(Console.ReadLine(), out var tid)) { Console.WriteLine("Некоректний Id."); break; }
                        var tr = service.GetTrainDetails(tid);
                        PrintTrainDetails(tr);
                        Console.Write("Id вагону для видалення: ");
                        if (!int.TryParse(Console.ReadLine(), out var cid)) { Console.WriteLine("Некоректний Id."); break; }
                        service.RemoveCarriage(tid, cid);
                        Console.WriteLine("Вагон видалено.");
                        break;
                    case "7":
                        Console.Write("Id потяга: ");
                        if (!int.TryParse(Console.ReadLine(), out var tId2)) { Console.WriteLine("Некоректний Id."); break; }
                        var tr2 = service.GetTrainDetails(tId2);
                        PrintTrainDetails(tr2);
                        Console.Write("Id вагону: ");
                        if (!int.TryParse(Console.ReadLine(), out var cId2)) { Console.WriteLine("Некоректний Id."); break; }
                        var (booked, free) = service.GetCarriageSeatStatus(tId2, cId2);
                        Console.WriteLine($"Зайняті: {(booked.Count == 0 ? "<нема>" : string.Join(',', booked))}");
                        Console.WriteLine($"Вільні: {(free.Count == 0 ? "<нема>" : string.Join(',', free))}");
                        break;
                    case "8":
                        Console.Write("Id потяга: ");
                        if (!int.TryParse(Console.ReadLine(), out var tId3)) { Console.WriteLine("Некоректний Id."); break; }
                        var tr3 = service.GetTrainDetails(tId3);
                        PrintTrainDetails(tr3);
                        Console.Write("Id вагону: ");
                        if (!int.TryParse(Console.ReadLine(), out var cId3)) { Console.WriteLine("Некоректний Id."); break; }
                        Console.Write("Номер місця: ");
                        if (!int.TryParse(Console.ReadLine(), out var sNum)) { Console.WriteLine("Некоректний номер місця."); break; }
                        Console.Write("Ім'я пасажира: ");
                        var pname = Console.ReadLine() ?? "";
                        var res = service.AddReservation(tId3, cId3, sNum, pname);
                        Console.WriteLine($"Бронювання додано. Id={res.Id}");
                        break;
                    case "9":
                        Console.Write("Id броні (GUID): ");
                        if (!Guid.TryParse(Console.ReadLine(), out var rId)) { Console.WriteLine("Некоректний Id."); break; }
                        service.CancelReservation(rId);
                        Console.WriteLine("Бронювання скасовано.");
                        break;
                    case "10":
                        Console.Write("Ключове слово: ");
                        var kw = Console.ReadLine() ?? "";
                        var found = service.SearchTrains(kw);
                        PrintTrains(found);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
            catch (BusinessException be)
            {
                Console.WriteLine($"Помилка: {be.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Несподівана помилка: {ex.Message}");
            }
        }
    }

    static void PrintTrains(System.Collections.Generic.List<Train> trains)
    {
        Console.WriteLine("--- Потяги ---");
        foreach (var t in trains)
            Console.WriteLine($"{t.Id} | {t.Name} | Вагони: {t.Carriages.Count}");
    }

    static void PrintTrainDetails(Train t)
    {
        Console.WriteLine($"\nПотяг: {t.Id} | {t.Name}");
        foreach (var c in t.Carriages)
        {
            Console.WriteLine($"  Вагон: {c.Id} | №{c.Number} | Місць: {c.SeatsCount} | Заповнені: {c.Reservations.Count} ({c.OccupancyPercent:F1}%)");
        }
    }
}
