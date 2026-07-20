using System.Numerics;

namespace GenericsLab.Examples;

/// <summary>
/// GENERIC MATH — 'where T : INumber&lt;T&gt;' (.NET 7 / C# 11).
///
/// For 15+ years you could NOT write one Sum&lt;T&gt; for int, double and decimal:
/// there was no constraint saying "T supports +". C# 11 fixed it with STATIC
/// ABSTRACT INTERFACE MEMBERS — interfaces can now demand static members, like
/// operators. The numeric tower in System.Numerics builds on it:
///
///   INumber&lt;T&gt;         : full numeric package (comparison, parsing, +-*/ ...)
///   IAdditionOperators : just the + operator
///   IParsable&lt;T&gt;       : static Parse/TryParse
///
/// All built-in numeric types implement them — your generic code gets real
/// operators with zero boxing and zero runtime tricks.
/// </summary>
public static class GenericMathDemo
{
    public static void Run()
    {
        // ── One Sum for every numeric type ───────────────────────────────────
        Helper.Heading("Sum<T> works for int, double AND decimal");
        Helper.Info($"Sum(int):     {Sum([1, 2, 3, 4])}");
        Helper.Info($"Sum(double):  {Sum([1.5, 2.5, 3.0])}");
        Helper.Info($"Sum(decimal): {Sum([1.10m, 2.20m, 3.30m])}");
        Helper.Info("Before .NET 7: copy-paste per type, or slow dynamic/object hacks.");

        // ── Average with proper division ─────────────────────────────────────
        Helper.Heading("Average<T> — CreateChecked converts counts safely");
        Helper.Info($"Average(int):    {Average([1, 2, 3, 4]):0.###}");
        Helper.Info($"Average(double): {Average([1.0, 2.0, 4.0]):0.###}");

        // ── The operators come from the constraint ───────────────────────────
        Helper.Heading("What the constraint unlocks");
        Helper.Info("T.Zero, T.One, a + b, a * b, a < b, T.Parse(...) — all statically");
        Helper.Info("dispatched: the JIT specializes per T, no boxing, full speed.");

        // ── A practical use: clamped linear interpolation ────────────────────
        Helper.Heading("Practical: one Lerp for floats and doubles");
        Helper.Info($"Lerp(0f, 10f, 0.25f)   = {Lerp(0f, 10f, 0.25f)}");
        Helper.Info($"Lerp(0.0, 1.0, 0.5)    = {Lerp(0.0, 1.0, 0.5)}");

        // ── Parsing generically ──────────────────────────────────────────────
        Helper.Heading("IParsable<T> — generic parsing");
        Helper.Info($"ParseAll<int>(\"1;2;3\"):       {Helper.AsText(ParseAll<int>("1;2;3"))}");
        Helper.Info($"ParseAll<decimal>(\"1.5;2.5\"): {Helper.AsText(ParseAll<decimal>("1.5;2.5"))}");
    }

    private static T Sum<T>(IEnumerable<T> values) where T : INumber<T>
    {
        T total = T.Zero;                       // static member via the interface!
        foreach (var v in values)
            total += v;                         // operator + via the interface!
        return total;
    }

    private static T Average<T>(IReadOnlyCollection<T> values) where T : INumber<T> =>
        Sum(values) / T.CreateChecked(values.Count);   // int count -> T, overflow-checked

    private static T Lerp<T>(T from, T to, T t) where T : IFloatingPoint<T> =>
        from + (to - from) * t;

    private static List<T> ParseAll<T>(string csv) where T : IParsable<T> =>
        csv.Split(';').Select(s => T.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToList();
}
