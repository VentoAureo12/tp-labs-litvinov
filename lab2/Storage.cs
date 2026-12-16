namespace Lab2;

/// <summary>
/// Постоянный накопитель данных (SSD / HDD).
/// </summary>
public class Storage : Component
{
    private readonly int _capacityGb;
    private readonly int _readSpeedMbPerSec;
    private readonly int _writeSpeedMbPerSec;
    private readonly string _interfaceType;

    public Storage(
        string name,
        string manufacturer,
        decimal price,
        int powerWatts,
        int capacityGb,
        int readSpeedMbPerSec,
        int writeSpeedMbPerSec,
        string interfaceType)
        : base(name, manufacturer, price, powerWatts)
    {
        if (capacityGb <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacityGb), "Объём накопителя должен быть положительным.");

        if (readSpeedMbPerSec <= 0)
            throw new ArgumentOutOfRangeException(nameof(readSpeedMbPerSec), "Скорость чтения должна быть положительной.");

        if (writeSpeedMbPerSec <= 0)
            throw new ArgumentOutOfRangeException(nameof(writeSpeedMbPerSec), "Скорость записи должна быть положительной.");

        if (string.IsNullOrWhiteSpace(interfaceType))
            throw new ArgumentException("Интерфейс подключения не может быть пустым.", nameof(interfaceType));

        _capacityGb = capacityGb;
        _readSpeedMbPerSec = readSpeedMbPerSec;
        _writeSpeedMbPerSec = writeSpeedMbPerSec;
        _interfaceType = interfaceType.Trim();
    }

    public int CapacityGb => _capacityGb;
    public int ReadSpeedMbPerSec => _readSpeedMbPerSec;
    public int WriteSpeedMbPerSec => _writeSpeedMbPerSec;
    public string InterfaceType => _interfaceType;

    public override string Category => "Накопитель";

    /// <summary>
    /// Оценивает время последовательного чтения файла заданного объёма (в ГБ), сек.
    /// </summary>
    public double EstimateReadTimeSeconds(double fileSizeGb)
    {
        if (fileSizeGb <= 0 || !double.IsFinite(fileSizeGb))
            throw new ArgumentOutOfRangeException(nameof(fileSizeGb), "Размер файла должен быть положительным конечным числом.");

        return Math.Round(fileSizeGb * 1024.0 / _readSpeedMbPerSec, 2);
    }

    public override double CalculatePerformanceScore()
        => Math.Round((_readSpeedMbPerSec + _writeSpeedMbPerSec) * 0.1 + _capacityGb * 0.2, 2);

    public override int GetPeakPowerWatts()
        => (int)Math.Ceiling(PowerWatts * 1.15);

    public override string GetSpecs()
        => $"{_capacityGb} ГБ, {_interfaceType} (чтение {_readSpeedMbPerSec} МБ/с, запись {_writeSpeedMbPerSec} МБ/с)";

    public override string ToString()
        => $"{base.ToString()} | Индекс: {CalculatePerformanceScore():F0}";
}
