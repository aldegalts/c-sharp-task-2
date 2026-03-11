namespace task_2.Models;

public class FlightEventArgs : EventArgs
{
    public string Message { get; }
    public double Altitude { get; }

    public FlightEventArgs(string message, double altitude)
    {
        Message = message;
        Altitude = altitude;
    }
}
