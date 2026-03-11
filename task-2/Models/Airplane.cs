namespace task_2.Models;

/// <summary>
/// Самолёт - требует взлётную полосу для взлёта и посадки.
/// </summary>
public class Airplane : Aircraft
{
    /// <summary>
    /// Минимальная длина взлётной полосы (м).
    /// </summary>
    public double RequiredRunwayLength { get; }

    /// <summary>
    /// Доступная длина взлётной полосы (м).
    /// </summary>
    public double AvailableRunwayLength { get; set; }

    public Airplane(string name, double requiredRunwayLength) : base(name)
    {
        RequiredRunwayLength = requiredRunwayLength;
    }

    public override bool TakeOff()
    {
        if (IsInFlight)
        {
            OnFlightStatusChanged("Самолёт уже в воздухе.");
            return false;
        }

        OnFlightStatusChanged("Проверка взлётной полосы...");

        if (AvailableRunwayLength < RequiredRunwayLength)
        {
            OnFlightStatusChanged(
                $"Взлёт невозможен: длина полосы {AvailableRunwayLength} м, " +
                $"требуется {RequiredRunwayLength} м.");
            return false;
        }

        OnFlightStatusChanged("Запуск двигателей...");
        OnFlightStatusChanged("Разгон по взлётной полосе...");

        Altitude = 100;
        OnFlightStatusChanged($"Отрыв от земли! Высота: {Altitude} м.");

        Altitude = 5000;
        OnFlightStatusChanged($"Набор высоты... Высота: {Altitude} м.");

        Altitude = 10000;
        OnFlightStatusChanged($"Крейсерская высота достигнута: {Altitude} м.");

        return true;
    }

    public override bool Land()
    {
        if (!IsInFlight)
        {
            OnFlightStatusChanged("Самолёт уже на земле.");
            return false;
        }

        OnFlightStatusChanged("Проверка взлётной полосы для посадки...");

        if (AvailableRunwayLength < RequiredRunwayLength)
        {
            OnFlightStatusChanged(
                $"Посадка невозможна: длина полосы {AvailableRunwayLength} м, " +
                $"требуется {RequiredRunwayLength} м.");
            return false;
        }

        Altitude = 5000;
        OnFlightStatusChanged($"Снижение... Высота: {Altitude} м.");

        Altitude = 1000;
        OnFlightStatusChanged($"Заход на посадку... Высота: {Altitude} м.");

        Altitude = 100;
        OnFlightStatusChanged($"Выпуск шасси... Высота: {Altitude} м.");

        Altitude = 0;
        OnFlightStatusChanged("Касание полосы. Торможение...");
        OnFlightStatusChanged("Посадка завершена успешно.");

        return true;
    }
}
