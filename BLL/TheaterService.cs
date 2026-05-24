using System;
using System.Collections.Generic;
using System.Linq;
using TheaterBoxOffice.Core;
using TheaterBoxOffice.DAL;

namespace TheaterBoxOffice.BLL
{
    public class TheaterService
    {
        private readonly IUnitOfWork _uow;

        public TheaterService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<PlayDto> GetUpcomingPlays()
        {
            var repo = _uow.Repository<PlayEntity>();
            return repo.Find(p => p.Date > DateTime.Now)
                       .Select(p => new PlayDto 
                       { 
                           Id = p.Id, 
                           Title = p.Title, 
                           Author = p.Author, 
                           Date = p.Date, 
                           AvailableSeats = p.AvailableSeats, 
                           Price = p.BasePrice 
                       }).ToList();
        }

        public TicketDto BuyTicket(int playId)
        {
            var playRepo = _uow.Repository<PlayEntity>();
            var play = playRepo.GetById(playId);

            if (play == null) throw new Exception("Виставу не знайдено.");
            if (play.AvailableSeats <= 0) throw new Exception("Немає вільних місць.");

            play.AvailableSeats--;
            
            var ticket = new TicketEntity
            {
                PlayId = play.Id,
                PurchaseDate = DateTime.Now,
                PricePaid = play.BasePrice,
                IsReturned = false
            };

            _uow.Repository<TicketEntity>().Add(ticket);
            _uow.Save();

            return new TicketDto 
            { 
                Id = ticket.Id, 
                PlayTitle = play.Title, 
                PricePaid = ticket.PricePaid, 
                IsReturned = ticket.IsReturned 
            };
        }

        public decimal ReturnTicket(int ticketId)
        {
            var ticketRepo = _uow.Repository<TicketEntity>();
            var ticket = ticketRepo.GetById(ticketId);

            if (ticket == null || ticket.IsReturned) throw new Exception("Квиток не знайдено або вже повернуто.");

            var play = _uow.Repository<PlayEntity>().GetById(ticket.PlayId);
            
            if ((play.Date - DateTime.Now).TotalDays < 2)
            {
                throw new Exception("Неможливо повернути квиток менше ніж за 2 дні до вистави.");
            }

            decimal refundAmount = ticket.PricePaid * 0.8m;

            ticket.IsReturned = true;
            play.AvailableSeats++; 

            _uow.Save();
            return refundAmount;
        }
        
        // Новий метод для управління виставами (додавання)
        public void AddPlay(string title, string author, string genre, DateTime date, int seats, decimal price)
        {
            var newPlay = new PlayEntity
            {
                Title = title,
                Author = author,
                Genre = genre,
                Date = date,
                TotalSeats = seats,
                AvailableSeats = seats,
                BasePrice = price
            };

            _uow.Repository<PlayEntity>().Add(newPlay);
            _uow.Save();
        }
        
        public void SeedData()
        {
            var repo = _uow.Repository<PlayEntity>();
            if (!repo.GetAll().Any())
            {
                repo.Add(new PlayEntity { Author = "Лесь Подерв'янський", Title = "Гамлет", Genre = "Трагедія", Date = DateTime.Now.AddDays(10), TotalSeats = 50, AvailableSeats = 50, BasePrice = 300 });
                repo.Add(new PlayEntity { Author = "Іван Карпенко-Карий", Title = "Мартин Боруля", Genre = "Комедія", Date = DateTime.Now.AddDays(1), TotalSeats = 100, AvailableSeats = 10, BasePrice = 200 });
                _uow.Save();
            }
        }
    }
}