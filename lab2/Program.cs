using System.Text;
using Lab2;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Лабораторная работа №2: ООП (Вариант 2 — Персональный компьютер) ===\n");

// 1. Создание 6 объектов различных комплектующих
var cpu = new Processor(
    name: "Ryzen 5 7600X",
    manufacturer: "AMD",
    price: 22990m,
    powerWatts: 105,
    cores: 6,
    baseClockGHz: 4.7,
    boostClockGHz: 5.3,
    turboEnabled: true);

var ramSlot1 = new Memory(
    name: "Vengeance 16GB",
    manufacturer: "Corsair",
    price: 6490m,
    powerWatts: 6,
    capacityGb: 16,
    frequencyMhz: 5200,
    memoryType: "DDR5",
    xmpEnabled: false);

var ramSlot2 = new Memory(
    name: "Vengeance 16GB",
    manufacturer: "Corsair",
    price: 6490m,
    powerWatts: 6,
    capacityGb: 16,
    frequencyMhz: 5200,
    memoryType: "DDR5",
    xmpEnabled: false);

var systemSsd = new Storage(
    name: "990 PRO 1TB",
    manufacturer: "Samsung",
    price: 11490m,
    powerWatts: 7,
    capacityGb: 1000,
    readSpeedMbPerSec: 7450,
    writeSpeedMbPerSec: 6900,
    interfaceType: "NVMe PCIe 4.0");

var workSsd = new Storage(
    name: "KC3000 2TB",
    manufacturer: "Kingston",
    price: 16990m,
    powerWatts: 8,
    capacityGb: 2000,
    readSpeedMbPerSec: 7000,
    writeSpeedMbPerSec: 7000,
    interfaceType: "NVMe PCIe 4.0");

var archiveHdd = new Storage(
    name: "Barracuda 4TB",
    manufacturer: "Seagate",
    price: 9290m,
    powerWatts: 5,
    capacityGb: 4000,
    readSpeedMbPerSec: 190,
    writeSpeedMbPerSec: 180,
    interfaceType: "SATA III");

// 2. Полиморфизм: единая коллекция базового типа List<Component>
List<Component> pcBuild =
[
    cpu,
    ramSlot1,
    ramSlot2,
    systemSsd,
    workSsd,
    archiveHdd,
];

Console.WriteLine("1. Состав сборки ПК (полиморфный обход List<Component>):");
foreach (Component component in pcBuild)
{
    Console.WriteLine($"  - {component}");
    Console.WriteLine($"    Цена за единицу производительности: {component.GetPricePerPerformancePoint():N2} ₽");
}

Console.WriteLine("\n2. Суммарные показатели исходной сборки:");
PrintBuildSummary(pcBuild);

// 3. Демонстрация операций изменения состояния и расчётных методов классов
Console.WriteLine("\n3. Демонстрация методов классов:");

cpu.SetTurboEnabled(false);
Console.WriteLine($"  После отключения Turbo Boost: {cpu}");

cpu.SetTurboEnabled(true);
Console.WriteLine($"  После включения Turbo Boost:  {cpu}");

ramSlot1.SetXmpEnabled(true);
ramSlot2.SetXmpEnabled(true);
Console.WriteLine($"  После активации XMP на ОЗУ:   {ramSlot1}");

const double testFileGb = 50.0;
Console.WriteLine(
    $"  Время чтения файла {testFileGb} ГБ на {systemSsd.Name}: {systemSsd.EstimateReadTimeSeconds(testFileGb)} сек.");
Console.WriteLine(
    $"  Время чтения файла {testFileGb} ГБ на {archiveHdd.Name}: {archiveHdd.EstimateReadTimeSeconds(testFileGb)} сек.");

const decimal discountPercent = 10m;
workSsd.ApplyDiscount(discountPercent);
Console.WriteLine($"  После скидки {discountPercent}% на {workSsd.Name}: новая цена {workSsd.Price:N2} ₽");

Console.WriteLine("\n4. Итоговые показатели сборки после изменений:");
PrintBuildSummary(pcBuild);

// 4. Демонстрация защиты инвариантов (обработка некорректных аргументов)
Console.WriteLine("\n5. Проверка валидации некорректных данных:");
DemonstrateValidation("Отрицательная цена компонента", () =>
    _ = new Processor("Test CPU", "Intel", -1000m, 65, 6, 3.5, 4.5));

DemonstrateValidation("Турбо-частота ниже базовой", () =>
    _ = new Processor("Test CPU", "Intel", 15000m, 65, 6, 4.0, 3.2));

DemonstrateValidation("Пустой тип памяти", () =>
    _ = new Memory("Test RAM", "Kingston", 5000m, 5, 16, 4800, "  "));

DemonstrateValidation("Некорректная скидка (120%)", () =>
    cpu.ApplyDiscount(120m));

static void PrintBuildSummary(IEnumerable<Component> components)
{
    Console.WriteLine($"  Суммарная стоимость:             {Component.CalculateTotalPrice(components):N2} ₽");
    Console.WriteLine($"  Базовое энергопотребление:       {Component.CalculateTotalPower(components)} Вт");
    Console.WriteLine($"  Пиковое энергопотребление:       {Component.CalculateTotalPeakPower(components)} Вт");
}

static void DemonstrateValidation(string caseTitle, Action invalidAction)
{
    try
    {
        invalidAction();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"  [OK] {caseTitle} -> {ex.GetType().Name}: {ex.Message}");
    }
}
