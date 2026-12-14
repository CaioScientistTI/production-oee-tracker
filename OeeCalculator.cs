namespace ProductionQuality;

/// <summary>Dados de um turno de produção.</summary>
public sealed record ShiftData(
    string LineId,
    double PlannedMinutes,     // tempo planejado de produção
    double DowntimeMinutes,    // paradas não planejadas
    double IdealCycleSeconds,  // tempo ideal por peça
    int TotalPieces,
    int GoodPieces);

/// <summary>Resultado do OEE e de seus três fatores (0..1).</summary>
public sealed record OeeResult(double Availability, double Performance,
                               double Quality, double Oee)
{
    public string Classification => Oee switch
    {
        >= 0.85 => "Classe mundial",
        >= 0.60 => "Bom, com perdas a atacar",
        _ => "Crítico: investigar perdas",
    };
}

public static class OeeCalculator
{
    /// <summary>OEE = Disponibilidade x Performance x Qualidade.</summary>
    public static OeeResult Calculate(ShiftData shift)
    {
        ArgumentNullException.ThrowIfNull(shift);
        if (shift.PlannedMinutes <= 0)
            throw new ArgumentException("Tempo planejado deve ser positivo.", nameof(shift));
        if (shift.DowntimeMinutes < 0 || shift.DowntimeMinutes > shift.PlannedMinutes)
            throw new ArgumentException("Paradas fora do intervalo válido.", nameof(shift));
        if (shift.IdealCycleSeconds <= 0)
            throw new ArgumentException("Ciclo ideal deve ser positivo.", nameof(shift));
        if (shift.TotalPieces < 0 || shift.GoodPieces < 0 || shift.GoodPieces > shift.TotalPieces)
            throw new ArgumentException("Contagem de peças inválida.", nameof(shift));

        double runMinutes = shift.PlannedMinutes - shift.DowntimeMinutes;
        double availability = runMinutes / shift.PlannedMinutes;

        // Performance limitada a 100%: produzir acima do ideal indica
        // ciclo ideal desatualizado, não eficiência acima do teórico.
        double idealPieces = runMinutes * 60.0 / shift.IdealCycleSeconds;
        double performance = idealPieces > 0
            ? Math.Min(1.0, shift.TotalPieces / idealPieces) : 0.0;

        double quality = shift.TotalPieces > 0
            ? (double)shift.GoodPieces / shift.TotalPieces : 0.0;

        return new OeeResult(availability, performance, quality,
                             availability * performance * quality);
    }
}
