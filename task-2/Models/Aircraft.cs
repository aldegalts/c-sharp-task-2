namespace task_2.Models;

/// <summary>
/// Базовый абстрактный класс - летательное средство.
/// </summary>
public abstract class Aircraft
{
    private double _altitude;

    /// <summary>
    /// Высота над землёй (м).
    /// </summary>
    public double Altitude
    {
        get => _altitude;
        protected set => _altitude = Math.Max(0, value);
    }

    /// <summary>
    /// Находится ли средство в полёте.
    /// </summary>
    public bool IsInFlight => Altitude > 0;

    /// <summary>
    /// Название летательного средства.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Событие изменения статуса полёта.
    /// </summary>
    public event EventHandler<FlightEventArgs>? FlightStatusChanged;

    protected Aircraft(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Взлёт. Возвращает true, если взлёт был успешным.
    /// </summary>
    public abstract bool TakeOff();

    /// <summary>
    /// Посадка. Возвращает true, если посадка была успешной.
    /// </summary>
    public abstract bool Land();

    protected void OnFlightStatusChanged(string message)
    {
        FlightStatusChanged?.Invoke(this, new FlightEventArgs(message, Altitude));
    }
}
