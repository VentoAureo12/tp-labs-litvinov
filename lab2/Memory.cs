namespace Lab2;

/// <summary>
/// Модуль или комплект оперативной памяти (RAM).
/// </summary>
public class Memory : Component
{
    private readonly int _capacityGb;
    private readonly int _frequencyMhz;
    private readonly string _memoryType;
    private bool _xmpEnabled;

    public Memory(
        string name,
        string manufacturer,
        decimal price,
        int powerWatts,
        int capacityGb,
        int frequencyMhz,
        string memoryType,
        bool xmpEnabled = false)
        : base(name, manufacturer, price, powerWatts)
    {
        if (capacityGb <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacityGb), "Объём памяти должен быть положительным.");

        if (frequencyMhz <= 0)
            throw new ArgumentOutOfRangeException(nameof(frequencyMhz), "Частота памяти должна быть положительной.");

        if (string.IsNullOrWhiteSpace(memoryType))
            throw new ArgumentException("Тип памяти не может быть пустым.", nameof(memoryType));

        _capacityGb = capacityGb;
        _frequencyMhz = frequencyMhz;
        _memoryType = memoryType.Trim();
        _xmpEnabled = xmpEnabled;
    }

    public int CapacityGb => _capacityGb;
    public int FrequencyMhz => _frequencyMhz;
    public string MemoryType => _memoryType;
    public bool XmpEnabled => _xmpEnabled;

    public int EffectiveFrequencyMhz
        => _xmpEnabled ? (int)Math.Round(_frequencyMhz * 1.15) : _frequencyMhz;

    public override string Category => "Оперативная память";

    /// <summary>
    /// Включает или отключает XMP-профиль разгона памяти.
    /// </summary>
    public void SetXmpEnabled(bool enabled) => _xmpEnabled = enabled;

    public override double CalculatePerformanceScore()
        => Math.Round(_capacityGb * (EffectiveFrequencyMhz / 100.0), 2);

    public override int GetPeakPowerWatts()
        => _xmpEnabled ? (int)Math.Ceiling(PowerWatts * 1.2) : base.GetPeakPowerWatts();

    public override string GetSpecs()
        => $"{_capacityGb} ГБ {_memoryType}, {EffectiveFrequencyMhz} МГц (XMP: {(_xmpEnabled ? "вкл" : "выкл")})";

    public override string ToString()
        => $"{base.ToString()} | Индекс: {CalculatePerformanceScore():F0}";
}
