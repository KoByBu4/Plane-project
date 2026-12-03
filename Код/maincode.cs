using System;
public class Ticket
{
    // Свойства (хранимые данные)
    public int Id;
    public string PassengerName;
    public double Price;
    public int FlightId;
    public bool IsSold;

    // Конструктор для инициализации билета
    public Ticket(int id, string passengerName, double price, int flightId, bool isSold = false)
    {
        Id = id;
        PassengerName = passengerName;
        Price = price;
        FlightId = flightId;
        IsSold = isSold;
    }
    public bool Sell()
    {
        if (IsSold)
        {
            return false;
        }

        IsSold = true;
        return true;
    }

    public bool ReturnTicket()
    {
        if (!IsSold)
        {
            return false;
        }

        IsSold = false;
        return true;
    }

    public void AssignToFlight(int newFlightId)
    {
        FlightId = newFlightId;
    }
    public string GetInfo()
    {
        string status = IsSold ? "Продан" : "Доступен";
        return $"Билет №{Id} | Пассажир: {PassengerName} | Рейс №{FlightId} | Цена: {Price} | Статус: {status}";
    }
}
public class Route
{
    // Свойства (хранимые данные)
    public int Id;
    public string Origin;
    public string Destination;
    public double Distance;
    public bool IsOpen;

    public Route(int id, string origin, string destination, double distance, bool isOpen = true)
    {
        Id = id;
        Origin = origin;
        Destination = destination;
        Distance = distance;
        IsOpen = isOpen;
    }
    public void OpenRoute()
    {
        IsOpen = true;
    }

    public void CloseRoute()
    {
        IsOpen = false;
    }

    // Проверяет, доступен ли маршрут
    public bool CheckAvailability()
    {
        return IsOpen;
    }
    public decimal CalculateBasePrice(decimal ratePerKm = 5.0)
    {
        if (Distance <= 0)
        {
            return 0;
        }

        return (decimal)Distance * ratePerKm;
    }
}

