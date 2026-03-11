namespace task_2.Models;

/// <summary>
/// Вертолёт - не требует взлётной полосы.
/// </summary>
public class Helicopter : Aircraft
{
    public Helicopter(string name) : base(name)
    {
    }

    public override bool TakeOff()
    {
        if (IsInFlight)
        {
            OnFlightStatusChanged("Вертолёт уже в воздухе.");
            return false;
        }

        OnFlightStatusChanged("Запуск двигателя...");
        OnFlightStatusChanged("Раскрутка несущего винта...");

        Altitude = 10;
        OnFlightStatusChanged($"Отрыв от земли! Высота: {Altitude} м.");

        Altitude = 100;
        OnFlightStatusChanged($"Набор высоты... Высота: {Altitude} м.");

        Altitude = 500;
        OnFlightStatusChanged($"Рабочая высота достигнута: {Altitude} м.");

        return true;
    }

    public override bool Land()
    {
        if (!IsInFlight)
        {
            OnFlightStatusChanged("Вертолёт уже на земле.");
            return false;
        }

        Altitude = 100;
        OnFlightStatusChanged($"Снижение... Высота: {Altitude} м.");

        Altitude = 50;
        OnFlightStatusChanged($"Зависание... Высота: {Altitude} м.");

        Altitude = 10;
        OnFlightStatusChanged($"Плавное снижение... Высота: {Altitude} м.");

        Altitude = 0;
        OnFlightStatusChanged("Касание земли. Остановка винта...");
        OnFlightStatusChanged("Посадка завершена успешно.");

        return true;
    }
}
