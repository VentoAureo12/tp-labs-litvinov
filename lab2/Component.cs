namespace Lab2;

/// <summary>
/// Базовый абстрактный класс комплектующего персонального компьютера.
/// </summary>
public abstract class Component
{
    private readonly string _name;
    private readonly string _manufacturer;
    private decimal _price;
    private readonly int _powerWatts;

    protected Component(string name, string manufacturer, decimal price, int powerWatts)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название компонента не может быть пустым.", nameof(name));

        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Производитель не может быть пустым.", nameof(manufacturer));

        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена должна быть больше нуля.");

        if (powerWatts <= 0)
            throw new ArgumentOutOfRangeException(nameof(powerWatts), "Энергопотребление должно быть больше 0 Вт.");

        _name = name.Trim();
        _manufacturer = manufacturer.Trim();
        _price = price;
        _powerWatts = powerWatts;
    }

    public string Name => _name;
    public string Manufacturer => _manufacturer;
    public decimal Price => _price;
    public int PowerWatts => _powerWatts;

    /// <summary>
    /// Категория комплектующего (процессор, память, накопитель и т. д.).
    /// </summary>
    public abstract string Category { get; }

    /// <summary>
    /// Расчёт условного индекса производительности компонента.
    /// </summary>
    public abstract double CalculatePerformanceScore();

    /// <summary>
    /// Возвращает краткую строку с техническими характеристиками компонента.
    /// </summary>
    public abstract string GetSpecs();

    /// <summary>
    /// Пиковое энергопотребление компонента под нагрузкой (Вт).
    /// По умолчанию совпадает с базовым энергопотреблением.
    /// </summary>
    public virtual int GetPeakPowerWatts() => _powerWatts;

    /// <summary>
    /// Применяет скидку в процентах (от 1 до 99 исключительно) к цене компонента.
    /// </summary>
    public void ApplyDiscount(decimal discountPercent)
    {
        if (discountPercent <= 0 || discountPercent >= 100)
            throw new ArgumentOutOfRangeException(
                nameof(discountPercent),
                "Скидка должна быть строго больше 0% и меньше 100%.");

        _price = Math.Round(_price * (1m - discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Вычисляет стоимость одной условной единицы производительности.
    /// </summary>
    public decimal GetPricePerPerformancePoint()
    {
        double score = CalculatePerformanceScore();
        if (score <= 0)
            throw new InvalidOperationException("Индекс производительности должен быть положительным.");

        return Math.Round(_price / (decimal)score, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Подсчитывает суммарную стоимость набора комплектующих.
    /// </summary>
    public static decimal CalculateTotalPrice(IEnumerable<Component> components)
        => SumComponents(components, 0m, static (acc, c) => acc + c.Price);

    /// <summary>
    /// Подсчитывает суммарное базовое энергопотребление сборки (Вт).
    /// </summary>
    public static int CalculateTotalPower(IEnumerable<Component> components)
        => SumComponents(components, 0, static (acc, c) => acc + c.PowerWatts);

    /// <summary>
    /// Подсчитывает суммарное пиковое энергопотребление сборки под нагрузкой (Вт).
    /// </summary>
    public static int CalculateTotalPeakPower(IEnumerable<Component> components)
        => SumComponents(components, 0, static (acc, c) => acc + c.GetPeakPowerWatts());

    private static T SumComponents<T>(
        IEnumerable<Component> components,
        T seed,
        Func<T, Component, T> accumulator)
    {
        ArgumentNullException.ThrowIfNull(components);

        T total = seed;
        foreach (Component component in components)
        {
            if (component is null)
                throw new ArgumentException("Коллекция содержит пустую ссылку (null).", nameof(components));

            total = accumulator(total, component);
        }

        return total;
    }

    public override string ToString()
        => $"[{Category}] {Manufacturer} {Name} | {GetSpecs()} | Цена: {Price:N2} ₽ | Питание: {PowerWatts} Вт (пик: {GetPeakPowerWatts()} Вт)";
}
