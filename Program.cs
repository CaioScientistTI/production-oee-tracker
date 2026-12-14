using ProductionQuality;

// Uso: dotnet run            -> relatório de exemplo
//      dotnet run -- --self-test -> autoteste (sem framework externo)
if (args.Contains("--self-test"))
    return SelfTest.Run();

var shifts = new[]
{
    new ShiftData("LINHA-A", PlannedMinutes: 480, DowntimeMinutes: 45,
                  IdealCycleSeconds: 30, TotalPieces: 820, GoodPieces: 795),
    new ShiftData("LINHA-B", PlannedMinutes: 480, DowntimeMinutes: 110,
                  IdealCycleSeconds: 45, TotalPieces: 430, GoodPieces: 388),
};

foreach (var shift in shifts)
{
    var r = OeeCalculator.Calculate(shift);
    Console.WriteLine($"{shift.LineId}: OEE {r.Oee:P1} ({r.Classification})");
    Console.WriteLine($"  Disponibilidade {r.Availability:P1} | " +
                      $"Performance {r.Performance:P1} | Qualidade {r.Quality:P1}");
}
return 0;

internal static class SelfTest
{
    public static int Run()
    {
        // Turno perfeito: OEE = 100%.
        var perfect = OeeCalculator.Calculate(
            new ShiftData("T", 480, 0, 60, TotalPieces: 480, GoodPieces: 480));
        Check(Math.Abs(perfect.Oee - 1.0) < 1e-9, "OEE perfeito = 1");

        // Metade do tempo parado, resto perfeito: OEE = 50%.
        var half = OeeCalculator.Calculate(
            new ShiftData("T", 480, 240, 60, TotalPieces: 240, GoodPieces: 240));
        Check(Math.Abs(half.Oee - 0.5) < 1e-9, "OEE com 50% de parada = 0,5");

        // Performance não passa de 100% mesmo produzindo acima do ideal.
        var fast = OeeCalculator.Calculate(
            new ShiftData("T", 480, 0, 60, TotalPieces: 960, GoodPieces: 960));
        Check(fast.Performance == 1.0, "Performance limitada a 1");

        // Entradas inválidas são rejeitadas.
        Check(Throws(() => OeeCalculator.Calculate(
            new ShiftData("T", 480, 0, 60, TotalPieces: 10, GoodPieces: 11))),
            "Peças boas > total rejeitado");
        Check(Throws(() => OeeCalculator.Calculate(
            new ShiftData("T", 0, 0, 60, 0, 0))), "Tempo planejado zero rejeitado");

        Console.WriteLine("Autoteste: todos os casos passaram.");
        return 0;
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException($"FALHOU: {name}");
        Console.WriteLine($"  OK: {name}");
    }

    private static bool Throws(Action action)
    {
        try { action(); return false; }
        catch (ArgumentException) { return true; }
    }
}
