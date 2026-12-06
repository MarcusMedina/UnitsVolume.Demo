using MarcusMedina.Units.Volume.Metric;
using MarcusMedina.Units.Volume.US;
using MarcusMedina.Units.Volume.British;
using MarcusMedina.Units.Volume.SwedishOld;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("MarcusMedina.Units.Volume: strongly typed volume unit conversion for .NET.");
Console.WriteLine("This demo shows conversion across metric, US customary, British imperial and historical Swedish units.");
Console.WriteLine();
Divider("Units.Volume Demo – Volume conversion, made fluent");

Divider("Metric");
var bottle = 1.5.Liters();
Console.WriteLine($"1.5 liters              : {bottle}");
Console.WriteLine($"1 m³ -> liters          : {1.CubicMeters().ToLiters()}");

Divider("US vs. British — same names, different sizes");
Console.WriteLine($"1 US gallon -> liters   : {1.GallonUS().ToLiters():F3}");
Console.WriteLine($"1 UK gallon -> liters   : {1.GallonUK().ToLiters():F3}");
Console.WriteLine($"1 US pint -> mL         : {1.PintUS().ToMilliliters():F1}");
Console.WriteLine($"1 UK pint -> mL         : {1.PintUK().ToMilliliters():F1}");

Divider("Historical Swedish");
var cask = 1.Ankare();
Console.WriteLine($"1 ankare                : {cask}");
Console.WriteLine($"-> liters               : {cask.ToLiters():F2}");
Console.WriteLine($"-> UK gallons           : {cask.ToGallonUK():F2}");

Divider("Arithmetic & comparisons");
var total = bottle + 1.GallonUK();
Console.WriteLine($"1.5 L + 1 UK gallon     : {total}");
Console.WriteLine($"cask > bottle           : {cask > bottle}");

Divider("DEMO COMPLETE – Volume math has never been this fluent!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}
