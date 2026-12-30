using MassVis.Business.DTOs;
using MassVis.Data.Enums;

namespace MassVis.Business.Services;

public static class FeatureCatalog
{
    public static IReadOnlyList<FeatureDefinition> All { get; } = Array.AsReadOnly(new FeatureDefinition[]
    {
        new(FeatureCode.DriverWorkspace, "Transport", "Hämtning, leverans och avvikelser"),
        new(FeatureCode.Orders, "Transportorder", "Planering och tilldelning av transporter"),
        new(FeatureCode.Facilities, "Anläggningar", "Anläggningsregister och översikter"),
        new(FeatureCode.Zones, "Zoner", "Rutnät, gränser och lagringskapacitet"),
        new(FeatureCode.PickupSites, "Ursprungsplatser", "Ursprungsplatser och hämtningszoner"),
        new(FeatureCode.Inventory, "Lager", "Högar, inleverans, uttag och flytt"),
        new(FeatureCode.Traceability, "Spårbarhet", "Materialets ursprung och rörelser"),
        new(FeatureCode.Measurements, "Mätningar", "Mätmetoder, osäkerhet och kontrollmätning"),
        new(FeatureCode.Sampling, "Provtagning", "Provplatser, prov och analysresultat"),
        new(FeatureCode.Approvals, "Attestering", "Kontroll och beslut"),
        new(FeatureCode.Treatment, "Behandling", "Bearbetning och återvinning"),
        new(FeatureCode.Needs, "Behov", "Projektbehov och återanvändning"),
        new(FeatureCode.WasteLimits, "Avfall och gränsvärden", "Avfallskoder och mängdgränser"),
        new(FeatureCode.Prices, "Materialvärden", "Prisregister och uppskattade materialvärden"),
        new(FeatureCode.Statistics, "Statistik", "Materialflöden, värde och beräknade besparingar"),
        new(FeatureCode.Reports, "Rapporter", "Underlag, utskrift och PDF-export"),
        new(FeatureCode.Configuration, "Inställningar", "Aktivera funktioner och hantera register", true),
        new(FeatureCode.Users, "Behörigheter", "Roller och framtida identitetskoppling", true),
        new(FeatureCode.Audit, "Aktivitetslogg", "Sökbar revisionshistorik", true),
    });

    public static FeatureDefinition Get(FeatureCode code) => All.Single(x => x.Code == code);
}
