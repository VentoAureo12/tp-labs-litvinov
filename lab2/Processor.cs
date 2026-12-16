namespace Lab2;

/// <summary>
/// Центральный процессор (CPU).
/// </summary>
public class Processor : Component
{
    private readonly int _cores;
    private readonly double _baseClockGHz;
    private readonly double _boostClockGHz;
    private bool _turboEnabled;

    public Processor(
        string name,
        string manufacturer,
        decimal price,
        int powerWatts,
        int cores,
        double baseClockGHz,
        double boostClockGHz,
        bool turboEnabled = true)
        : base(name, manufacturer, price, powerWatts)
    {
        if (cores <= 0)
            throw new ArgumentOutOfRangeException(nameof(cores), "Количество ядер должно быть положительным.");

        if (baseClockGHz <= 0 || !double.IsFinite(baseClockGHz))
            throw new ArgumentOutOfRangeException(nameof(baseClockGHz), "Базовая частота должна быть положительным конечным числом.");

        if (boostClockGHz < baseClockGHz || !double.IsFinite(boostClockGHz))
            throw new ArgumentOutOfRangeException(nameof(boostClockGHz), "Турбо-частота не может быть меньше базовой.");

        _cores = cores;
        _baseClockGHz = baseClockGHz;
        _boostClockGHz = boostClockGHz;
        _turboEnabled = turboEnabled;
    }

    public int Cores => _cores;
    public double BaseClockGHz => _baseClockGHz;
    public double BoostClockGHz => _boostClockGHz;
    public bool TurboEnabled => _turboEnabled;

    public override string Category => "Процессор";

    /// <summary>
    /// Включает или отключает режим Turbo Boost.
    /// </summary>
    public void SetTurboEnabled(bool enabled) => _turboEnabled = enabled;

    public override double CalculatePerformanceScore()
    {
        double activeClock = _turboEnabled ? _boostClockGHz : _baseClockGHz;
        return Math.Round(_cores * activeClock * 100.0, 2);
    }

    public override int GetPeakPowerWatts()
        => _turboEnabled ? (int)Math.Ceiling(PowerWatts * 1.35) : base.GetPeakPowerWatts();

    public override string GetSpecs()
        => $"{_cores} ядер, {_baseClockGHz:F1}–{_boostClockGHz:F1} ГГц (Turbo: {(_turboEnabled ? "вкл" : "выкл")})";

    public override string ToString()
        => $"{base.ToString()} | Индекс: {CalculatePerformanceScore():F0}";
}
