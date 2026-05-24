using System;
using TheaterBoxOffice.BLL;
using TheaterBoxOffice.DAL;

namespace TheaterBoxOffice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using var context = new TheaterContext();
            var unitOfWork = new UnitOfWork(context);
            var theaterService = new TheaterService(unitOfWork);

            theaterService.SeedData();

            while (true)
            {
                Console.WriteLine("\n=== ТЕАТРАЛЬНА КАСА ===");
                Console.WriteLine("1. Афіша (доступні вистави)");
                Console.WriteLine("2. Купити квиток");
                Console.WriteLine("3. Повернути квиток");
                Console.WriteLine("4. Управління: Додати нову виставу"); // НОВИЙ ПУНКТ
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");
                
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            var plays = theaterService.GetUpcomingPlays();
                            Console.WriteLine("\n--- АФІША ---");
                            foreach (var p in plays)
                            {
                                Console.WriteLine($"ID: {p.Id} | {p.Title} ({p.Author}) | Дата: {p.Date:dd.MM.yyyy HH:mm} | Вільних місць: {p.AvailableSeats} | Ціна: {p.Price} грн");
                            }
                            break;

                        case "2":
                            Console.Write("Введіть ID вистави для покупки: ");
                            int playId = int.Parse(Console.ReadLine());
                            var ticket = theaterService.BuyTicket(playId);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"Успіх! Квиток №{ticket.Id} на '{ticket.PlayTitle}' придбано за {ticket.PricePaid} грн.");
                            Console.ResetColor();
                            break;

                        case "3":
                            Console.Write("Введіть ID квитка для повернення: ");
                            int ticketId = int.Parse(Console.ReadLine());
                            decimal refund = theaterService.ReturnTicket(ticketId);
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"Квиток №{ticketId} повернуто. Сума до виплати (з вирахуванням 20%): {refund} грн.");
                            Console.ResetColor();
                            break;

                        case "4": // НОВИЙ БЛОК
                            Console.WriteLine("\n--- ДОДАВАННЯ НОВОЇ ВИСТАВИ ---");
                            Console.Write("Назва: "); string title = Console.ReadLine();
                            Console.Write("Автор: "); string author = Console.ReadLine();
                            Console.Write("Жанр: "); string genre = Console.ReadLine();
                            Console.Write("Дата (формат ДД.ММ.РРРР): "); DateTime date = DateTime.Parse(Console.ReadLine());
                            Console.Write("Кількість місць: "); int seats = int.Parse(Console.ReadLine());
                            Console.Write("Ціна квитка (грн): "); decimal price = decimal.Parse(Console.ReadLine());
                            
                            theaterService.AddPlay(title, author, genre, date, seats, price);
                            
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Виставу успішно додано до афіші!");
                            Console.ResetColor();
                            break;

                        case "0":
                            return;
                        default:
                            Console.WriteLine("Невірний вибір.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"ПОМИЛКА: {ex.Message}");
                    Console.ResetColor();
                }
            }
        }
    }
}