using RentShop.model;

namespace RentShop.services;

public class ReceiptService
{
    public string Generate(Rental r, List<Equipment> equipments, Customer c)
        {
            var earnedPoints = (int)(r.TotalPrice / 100);
            
            var moscowZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
            
            var moscowTime = TimeZoneInfo.ConvertTimeFromUtc(r.RentalDate, moscowZone);
            
            var dateString = moscowTime.ToString("dd.MM.yyyy HH:mm");
            return $@"
            --- RUT RENT SHOP ---
            Дата: {dateString}
            Чек аренды: {r.Id}
            Клиент: {c.FullName}
            Товары:
            {string.Join("\n", equipments.Select(e => $"- {e.Name} ({e.PricePerDay} руб./сут)"))}
            ---------------------
            ИТОГО: {r.TotalPrice} руб.
            Начислено за аренду: {earnedPoints} баллов
            Текущий баланс бонусов: {c.LoyaltyPoints} баллов
            Спасибо за использование нашего сервиса!
            ---------------------";
        }
}