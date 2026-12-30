using MassVis.Business.DTOs;
using MassVis.Business.Services;
using MassVis.Calculations;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;

internal static class CalculationChecks
{
    public static int Run()
    {
        var count = 0;

        Check(Measurement.kilogramsToTonnes(1500m) == 1.5m, "kg to tonnes");
        Check(Measurement.tonnesToKilograms(1.5m) == 1500m, "tonnes to kg");
        Check(Measurement.litresToCubicMetres(2500m) == 2.5m, "litres to cubic metres");
        Check(Measurement.cubicMetresToLitres(2.5m) == 2500m, "cubic metres to litres");
        Check(Measurement.netWeight(26m, 11m) == 15m, "gross minus tare");
        Check(Measurement.netWeight(11m, 11m) == 0m, "empty vehicle net weight");
        Check(Measurement.volumeFromFill(12m, 75m) == 9m, "75 percent fill");
        Check(Measurement.volumeFromFill(12m, 0m) == 0m, "empty bed");
        Check(Measurement.volumeFromFill(12m, 100m) == 12m, "full bed");
        Check(Measurement.estimateMass(9m, 1.6m) == 14.4m, "volume times supplied bulk density");
        Check(Measurement.estimateVolume(14.4m, 1.6m) == 9m, "mass divided by supplied bulk density");

        var area = ZoneCapacity.estimateArea(5m, 8, 2);
        Check(area == 225m, "area of eight full and two half cells");
        Check(ZoneCapacity.estimateArea(5m, 0, 0) == 0m, "empty zone grid");
        Check(ZoneCapacity.estimateVolume(area, 2m) == 450m, "area times effective height");
        Check(ZoneCapacity.remainingVolume(450m, 320m) == 130m, "remaining physical capacity");
        Check(ZoneCapacity.remainingVolume(450m, 460m) == -10m, "overfilled zone is not clamped");

        var a = Range(10m, 8m, 12m);
        var b = Range(5m, 4m, 6m);
        EqualsRange(Uncertainty.add(a, b), 15m, 12m, 18m, "interval addition");
        EqualsRange(Uncertainty.subtract(a, b), 5m, 2m, 8m, "interval subtraction reverses bounds");
        EqualsRange(Uncertainty.combine(ListModule.OfSeq(new[] { a, b })), 15m, 12m, 18m, "combine interval list");
        EqualsRange(Uncertainty.combine(ListModule.OfSeq(Array.Empty<QuantityRange>())), 0m, 0m, 0m, "empty total exact zero");
        EqualsRange(Uncertainty.add(a, Range(5m, null, 6m)), 15m, null, 18m, "unknown lower bound remains unknown");
        EqualsRange(Uncertainty.subtract(a, Range(5m, 4m, null)), 5m, null, 8m, "unknown upper bound affects subtraction");
        EqualsRange(Uncertainty.exact(3m), 3m, 3m, 3m, "explicit exact range");
        EqualsRange(Measurement.estimateMassRange(Range(9m, 8m, 10m), Range(1.6m, 1.4m, 1.8m)),
            14.4m, 11.2m, 18m, "volume and density intervals");

        EqualsRange(Inventory.balance(ListModule.OfSeq(new[] { new InventoryEvent(a, true), new InventoryEvent(b, false) })),
            5m, 2m, 8m, "incoming minus outgoing bounds");
        EqualsRange(Inventory.balance(ListModule.OfSeq(new[] { new InventoryEvent(b, false) })),
            -5m, -6m, -4m, "negative inventory discrepancy retained");
        EqualsRange(Inventory.balance(ListModule.OfSeq(Array.Empty<InventoryEvent>())), 0m, 0m, 0m, "empty inventory ledger");
        EqualsRange(MaterialBalance.reconcile(a, Range(9m, 8m, 10m)),
            -1m, -4m, 2m, "survey minus recorded stock is candidate adjustment");

        Check(WasteLimits.remaining(4000m, 3750m) == 250m, "remaining annual receipt allowance");
        Check(WasteLimits.remaining(4000m, 4010m) == -10m, "exceeded annual allowance");
        Check(Financial.estimateValue(14.4m, 200m) == 2880m, "estimated SEK value");
        Check(Financial.estimateNetSavings(1000m, 1200m) == -200m, "negative net savings retained");
        Check(MaterialMatching.matches(100m, 100m) && !MaterialMatching.matches(99m, 100m), "quantity sufficiency only");
        Check(StorageTime.remainingDays(new DateOnly(2028, 3, 1), new DateOnly(2028, 2, 28)) == 2, "calendar days through leap day");
        Check(StorageTime.remainingDays(new DateOnly(2027, 1, 7), new DateOnly(2027, 1, 7)) == 0, "deadline due today");
        Check(StorageTime.remainingDays(new DateOnly(2027, 1, 7), new DateOnly(2027, 1, 8)) == -1, "overdue date");

        Reject(() => Measurement.kilogramsToTonnes(-1m), "negative quantity");
        Reject(() => Measurement.netWeight(10m, 11m), "tare exceeds gross");
        Reject(() => Measurement.volumeFromFill(12m, 101m), "fill exceeds 100 percent");
        Reject(() => Measurement.volumeFromFill(12m, -1m), "negative fill");
        Reject(() => Measurement.volumeFromFill(0m, 25m), "zero truck capacity");
        Reject(() => Measurement.estimateMass(9m, 0m), "zero density");
        Reject(() => Measurement.estimateVolume(9m, -1m), "negative density");
        Reject(() => ZoneCapacity.estimateArea(0m, 2, 0), "zero grid side");
        Reject(() => ZoneCapacity.estimateArea(5m, -1, 0), "negative cell count");
        Reject(() => ZoneCapacity.estimateVolume(25m, -1m), "negative effective height");
        Reject(() => Uncertainty.add(Range(10m, 11m, 12m), b), "invalid lower bound");
        Reject(() => Uncertainty.add(Range(10m, 8m, 9m), b), "invalid upper bound");
        Reject(() => Inventory.balance(ListModule.OfSeq(new[] { new InventoryEvent(Range(-1m, -1m, -1m), true) })),
            "negative movement quantity");
        Reject(() => Measurement.estimateMassRange(Range(5m, -1m, 6m), Range(1.6m, 1m, 2m)),
            "negative volume bound");
        Reject(() => Financial.estimateValue(5m, -1m), "negative price");
        Reject(() => WasteLimits.remaining(4000m, -1m), "negative receipts");

        var result = CalculationPreviewService.Calculate(new CalculationPreviewInput(5m, 8, 2, 2m, 12m, 75m, 1.6m, 200m));
        Check(result == new CalculationPreviewResult(225m, 450m, 9m, 14.4m, 2880m), "business preview calls the F# engine");

        return count;

        void Check(bool condition, string name)
        {
            if (!condition) throw new Exception("FAIL: " + name);
            Console.WriteLine("PASS: " + name);
            count++;
        }

        void EqualsRange(QuantityRange actual, decimal expected, decimal? low, decimal? high, string name)
        {
            decimal? actualLow = actual.LowerBound is null ? null : actual.LowerBound.Value;
            decimal? actualHigh = actual.UpperBound is null ? null : actual.UpperBound.Value;
            Check(actual.Value == expected && actualLow == low && actualHigh == high, name);
        }

        void Reject(Action action, string name)
        {
            try { action(); }
            catch (ArgumentException) { Check(true, name); return; }
            throw new Exception("FAIL: " + name);
        }
    }

    private static QuantityRange Range(decimal value, decimal? lower, decimal? upper) =>
        new(value, lower.HasValue ? FSharpOption<decimal>.Some(lower.Value) : FSharpOption<decimal>.None,
            upper.HasValue ? FSharpOption<decimal>.Some(upper.Value) : FSharpOption<decimal>.None);
}
