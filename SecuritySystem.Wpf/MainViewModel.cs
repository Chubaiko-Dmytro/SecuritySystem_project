using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SecuritySystem.Core;

namespace SecuritySystem.Wpf;

public partial class MainViewModel : ObservableObject
{
    private readonly SecurityManager _manager;
    private readonly PerimeterSensor _sensor;
    private readonly ILogger<MainViewModel> _logger;

    // Колекції для UI
    public ObservableCollection<SecurityUnit> Units { get; } = new();
    public ObservableCollection<SimulationViewItem> SimulationResults { get; } = new();

    // Поля форми
    [ObservableProperty] private string selectedUnitType = "Охоронець";
    [ObservableProperty] private string inputId = string.Empty;
    [ObservableProperty] private string inputName = string.Empty;
    [ObservableProperty] private string inputParam = "5";
    [ObservableProperty] private bool inputFlag;

    // Пошук та статус
    [ObservableProperty] private string searchQuery = string.Empty;
    [ObservableProperty] private string statusMessage = "Система готова до роботи.";
    [ObservableProperty] private string statusMessageColor = "#1E88E5";
    [ObservableProperty] private string selectedScenario = "День / Ясно";

    [ObservableProperty] private SecurityUnit? selectedUnit;

    public string[] UnitTypes { get; } = { "Охоронець", "Камера", "Собака" };
    public string[] Scenarios { get; } = { "День / Ясно", "Ніч / Туман / Без живлення" };

    public MainViewModel(SecurityManager manager, PerimeterSensor sensor, ILogger<MainViewModel> logger)
    {
        _manager = manager;
        _sensor = sensor;
        _logger = logger;

        // Підписка на датчик руху
        _sensor.MotionDetected += async (_, ctx) => await HandleMotionDetectedAsync(ctx);

        _ = LoadUnitsAsync();
    }

    partial void OnSelectedUnitChanged(SecurityUnit? value)
    {
        if (value == null) return;
        InputId = value.Id.ToString();
        InputName = value.Name;

        switch (value)
        {
            case Guard g:
                SelectedUnitType = "Охоронець";
                InputParam = g.ExperienceYears.ToString();
                InputFlag = g.IsOnBreak;
                break;
            case Camera c:
                SelectedUnitType = "Камера";
                InputParam = c.MinVisibilityLimit.ToString();
                InputFlag = c.HasNightVision;
                break;
            case Dog d:
                SelectedUnitType = "Собака";
                InputParam = d.FatiguePercent.ToString();
                InputFlag = d.IsTrainedForNight;
                break;
        }
    }

    [RelayCommand]
    private async Task LoadUnitsAsync()
    {
        try
        {
            var items = await _manager.FilterByNameAsync(SearchQuery);
            Units.Clear();
            foreach (var item in items)
                Units.Add(item);

            // Якщо сховище порожнє (перший запуск) — додаємо початкові тестові дані
            if (!Units.Any() && string.IsNullOrWhiteSpace(SearchQuery))
            {
                await _manager.AddAsync(new Guard(1, "Олексій", 5, false));
                await _manager.AddAsync(new Camera(2, "Cam-Gate", 5.0, false));
                await _manager.AddAsync(new Dog(3, "Рекс", 30, true));
                var seeded = await _manager.GetAllAsync();
                foreach (var item in seeded) Units.Add(item);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Критична помилка завантаження юнітів.");
            SetError($"Помилка завантаження: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SearchAsync() => await LoadUnitsAsync();

    [RelayCommand]
    private async Task AddUnitAsync()
    {
        if (!ValidateInputs(out int id, out string name, out double param)) return;

        if (Units.Any(u => u.Id == id))
        {
            SetError($"Юніт з ID {id} вже існує!");
            return;
        }

        SecurityUnit unit = SelectedUnitType switch
        {
            "Охоронець" => new Guard(id, name, (int)param, InputFlag),
            "Камера"    => new Camera(id, name, param, InputFlag),
            _           => new Dog(id, name, (int)param, InputFlag)
        };

        try
        {
            await _manager.AddAsync(unit);
            await LoadUnitsAsync();
            ClearForm();
            SetSuccess($"Юніт '{name}' успішно додано.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при додаванні юніта.");
            SetError($"Помилка додавання: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task UpdateUnitAsync()
    {
        if (!ValidateInputs(out int id, out string name, out double param)) return;

        SecurityUnit unit = SelectedUnitType switch
        {
            "Охоронець" => new Guard(id, name, (int)param, InputFlag),
            "Камера"    => new Camera(id, name, param, InputFlag),
            _           => new Dog(id, name, (int)param, InputFlag)
        };

        try
        {
            bool ok = await _manager.UpdateAsync(unit);
            if (ok)
            {
                await LoadUnitsAsync();
                SetSuccess($"Юніт ID {id} успішно оновлено.");
            }
            else
            {
                SetError($"Юніта з ID {id} не знайдено для оновлення.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні юніта.");
            SetError($"Помилка оновлення: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeleteUnitAsync()
    {
        if (!int.TryParse(InputId, out int id))
        {
            SetError("Оберіть юніта або введіть коректний числовий ID для видалення.");
            return;
        }

        try
        {
            bool ok = await _manager.RemoveAsync(id);
            if (ok)
            {
                await LoadUnitsAsync();
                ClearForm();
                SetSuccess($"Юніт ID {id} видалено.");
            }
            else
            {
                SetError($"Юніта з ID {id} не знайдено в системі.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні юніта.");
            SetError($"Помилка видалення: {ex.Message}");
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        InputId = string.Empty;
        InputName = string.Empty;
        InputParam = "0";
        InputFlag = false;
        SelectedUnit = null;
        StatusMessage = "Форму очищено.";
        StatusMessageColor = "#1E88E5";
    }

    [RelayCommand]
    private void TriggerSensor()
    {
        ThreatContext context = SelectedScenario switch
        {
            "Ніч / Туман / Без живлення" => new ThreatContext(ThreatLevel.High, TimeOfDay.Night, 3.0, false),
            _ => new ThreatContext(ThreatLevel.Low, TimeOfDay.Day, 100.0, true)
        };

        _sensor.TriggerMotion(context);
    }

    private async Task HandleMotionDetectedAsync(ThreatContext context)
    {
        try
        {
            var evaluations = await _manager.EvaluateThreatAsync(context);

            SimulationResults.Clear();
            foreach (var (unit, res) in evaluations)
            {
                SimulationResults.Add(new SimulationViewItem
                {
                    UnitName = $"[{unit.UnitType}] {unit.Name}",
                    Status = res.IsAlertTriggered ? "ТРИВОГА" : "СПОКІЙ",
                    Score = res.SeverityScore,
                    Reason = res.Reason,
                    StatusColor = res.IsAlertTriggered ? "#D32F2F" : "#2E7D32"
                });
            }

            SetSuccess($"Датчик зреагував на загрозу: {context.Level}, {context.Time}. Оброблено {SimulationResults.Count} юнітів.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка під час симуляції датчика.");
            SetError($"Помилка симуляції: {ex.Message}");
        }
    }

    private bool ValidateInputs(out int id, out string name, out double param)
    {
        id = 0;
        name = InputName.Trim();
        param = 0;

        if (!int.TryParse(InputId, out id) || id <= 0)
        {
            SetError("Помилка валідації: ID має бути додатним цілим числом (> 0)!");
            return false;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            SetError("Помилка валідації: Ім'я юніта не може бути порожнім!");
            return false;
        }

        if (!double.TryParse(InputParam, out param) || param < 0)
        {
            SetError("Помилка валідації: Специфічний параметр має бути невід'ємним числом!");
            return false;
        }

        if (SelectedUnitType == "Собака" && param > 100)
        {
            SetError("Помилка валідації: Рівень втоми собаки не може перевищувати 100%!");
            return false;
        }

        return true;
    }

    private void SetError(string message)
    {
        StatusMessage = message;
        StatusMessageColor = "#D32F2F";
        _logger.LogWarning("Валідація/попередження: {Msg}", message);
    }

    private void SetSuccess(string message)
{
    StatusMessage = message;
    StatusMessageColor = "#2E7D32";
    _logger.LogInformation("Успішна дія: {Msg}", message);
}
}
