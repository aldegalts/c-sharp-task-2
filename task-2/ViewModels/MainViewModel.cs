using System.Collections.ObjectModel;
using System.Windows.Input;
using task_2.Models;

namespace task_2.ViewModels;

public class MainViewModel : BaseViewModel
{
    private Aircraft? _currentAircraft;
    private string _aircraftName = "";
    private double _requiredRunwayLength = 2500;
    private double _availableRunwayLength = 3000;
    private int _selectedTypeIndex;
    private double _currentAltitude;
    private string _statusText = "Создайте летательное средство";

    /// <summary>
    /// Типы летательных средств для ComboBox.
    /// </summary>
    public ObservableCollection<string> AircraftTypes { get; } = new() { "Самолёт", "Вертолёт" };

    /// <summary>
    /// Индекс выбранного типа.
    /// </summary>
    public int SelectedTypeIndex
    {
        get => _selectedTypeIndex;
        set
        {
            if (SetField(ref _selectedTypeIndex, value))
                OnPropertyChanged(nameof(IsAirplaneSelected));
        }
    }

    /// <summary>
    /// Показывать ли поля для взлётной полосы.
    /// </summary>
    public bool IsAirplaneSelected => SelectedTypeIndex == 0;

    public string AircraftName
    {
        get => _aircraftName;
        set => SetField(ref _aircraftName, value);
    }

    public double RequiredRunwayLength
    {
        get => _requiredRunwayLength;
        set => SetField(ref _requiredRunwayLength, value);
    }

    public double AvailableRunwayLength
    {
        get => _availableRunwayLength;
        set => SetField(ref _availableRunwayLength, value);
    }

    public double CurrentAltitude
    {
        get => _currentAltitude;
        set => SetField(ref _currentAltitude, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetField(ref _statusText, value);
    }

    /// <summary>
    /// Журнал событий полёта.
    /// </summary>
    public ObservableCollection<string> FlightLog { get; } = new();

    public ICommand CreateAircraftCommand { get; }
    public ICommand TakeOffCommand { get; }
    public ICommand LandCommand { get; }
    public ICommand ClearLogCommand { get; }

    public MainViewModel()
    {
        CreateAircraftCommand = new RelayCommand(CreateAircraft, () => !string.IsNullOrWhiteSpace(AircraftName));
        TakeOffCommand = new RelayCommand(TakeOff, () => _currentAircraft != null && !_currentAircraft.IsInFlight);
        LandCommand = new RelayCommand(Land, () => _currentAircraft != null && _currentAircraft.IsInFlight);
        ClearLogCommand = new RelayCommand(() => FlightLog.Clear());
    }

    private void CreateAircraft()
    {
        // Отписка от событий предыдущего средства
        if (_currentAircraft != null)
            _currentAircraft.FlightStatusChanged -= OnFlightStatusChanged;

        if (SelectedTypeIndex == 0)
        {
            var airplane = new Airplane(AircraftName, RequiredRunwayLength)
            {
                AvailableRunwayLength = AvailableRunwayLength
            };
            _currentAircraft = airplane;
        }
        else
        {
            _currentAircraft = new Helicopter(AircraftName);
        }

        // Подписка на события
        _currentAircraft.FlightStatusChanged += OnFlightStatusChanged;

        CurrentAltitude = 0;
        FlightLog.Clear();

        var typeName = SelectedTypeIndex == 0 ? "Самолёт" : "Вертолёт";
        StatusText = $"{typeName} \"{_currentAircraft.Name}\" создан";
        AddLog($"Создано: {typeName} \"{_currentAircraft.Name}\"");
    }

    private void TakeOff()
    {
        if (_currentAircraft is Airplane airplane)
            airplane.AvailableRunwayLength = AvailableRunwayLength;

        bool success = _currentAircraft!.TakeOff();

        StatusText = success
            ? $"\"{_currentAircraft.Name}\" в воздухе"
            : $"Взлёт \"{_currentAircraft.Name}\" не удался";
    }

    private void Land()
    {
        if (_currentAircraft is Airplane airplane)
            airplane.AvailableRunwayLength = AvailableRunwayLength;

        bool success = _currentAircraft!.Land();

        StatusText = success
            ? $"\"{_currentAircraft.Name}\" на земле"
            : $"Посадка \"{_currentAircraft.Name}\" не удалась";
    }

    /// <summary>
    /// Обработчик события FlightStatusChanged - подписка на события модели.
    /// </summary>
    private void OnFlightStatusChanged(object? sender, FlightEventArgs e)
    {
        CurrentAltitude = e.Altitude;
        AddLog(e.Message);
    }

    private void AddLog(string message)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        FlightLog.Add($"[{timestamp}] {message}");
    }
}
