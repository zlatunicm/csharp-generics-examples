namespace GenericsLab.Examples;

/// <summary>
/// CONSTRAINTS — 'where T : ...' tells the compiler (and callers) what T can do.
///
/// Without constraints T is a black box: you can only assign, compare to null-ish
/// default, and call object methods. Each constraint UNLOCKS capabilities:
///
///   where T : struct          value types only  (also: T is never null)
///   where T : class           reference types only
///   where T : notnull         no nullable types
///   where T : new()           must have a public parameterless constructor
///   where T : SomeBase        must inherit SomeBase -> its members are usable
///   where T : ISomething      must implement it    -> interface members usable
///   where T : U               T must derive from the other type parameter U
///
/// Combine freely: where T : class, IComparable&lt;T&gt;, new()
/// </summary>
public static class ConstraintsDemo
{
    private interface IHasName { string Name { get; } }
    private record Employee(string Name, decimal Salary) : IHasName;
    private record City(string Name, int Population) : IHasName;

    public static void Run()
    {
        // ── Interface constraint unlocks members ─────────────────────────────
        Helper.Heading("where T : IHasName — now .Name is callable");
        var people = new List<Employee> { new("Ana", 1800m), new("Marko", 2100m) };
        var cities = new List<City> { new("Zagreb", 767_000), new("Split", 161_000) };

        Helper.Info($"Names of employees: {NamesOf(people)}");
        Helper.Info($"Names of cities:    {NamesOf(cities)}");
        Helper.Info("One method serves BOTH types — the constraint is the contract.");

        // ── IComparable constraint — a generic Max ───────────────────────────
        Helper.Heading("where T : IComparable<T> — a universal Max");
        Helper.Info($"Max(3, 7)          = {Max(3, 7)}");
        Helper.Info($"Max(\"ana\", \"iva\")   = {Max("ana", "iva")}");
        Helper.Info($"Max(2.5m, 1.9m)    = {Max(2.5m, 1.9m)}");

        // ── new() constraint — factories ─────────────────────────────────────
        Helper.Heading("where T : new() — the method can CREATE a T");
        var fresh = CreateFilled<List<int>>(3);
        Helper.Info($"CreateFilled<List<int>>(3) made {fresh.Count} lists: {Helper.AsText(fresh.Select(l => l.Count))}");

        // ── struct vs class constraint ───────────────────────────────────────
        Helper.Heading("struct / class constraints and default(T)");
        Helper.Info($"DefaultOf<int>():    {DefaultOf<int>()}      (struct -> zeroed value)");
        Helper.Info($"DefaultOf<string>(): {DefaultOf<string>() ?? "null"}   (class -> null)");
        Helper.Info("'where T : struct' additionally enables T? = Nullable<T> semantics");
        Helper.Info("and guarantees T is never null — useful for dictionaries and math.");

        // ── Why constraints beat casting ─────────────────────────────────────
        Helper.Heading("Constraints are compile-time contracts");
        Helper.Info("A cast inside a generic method hides requirements and can fail at");
        Helper.Info("runtime. A constraint puts the requirement in the SIGNATURE — the");
        Helper.Info("caller sees it, IntelliSense enforces it, nothing explodes later.");
    }

    private static string NamesOf<T>(IEnumerable<T> items) where T : IHasName =>
        Helper.AsText(items.Select(i => i.Name));

    private static T Max<T>(T a, T b) where T : IComparable<T> =>
        a.CompareTo(b) >= 0 ? a : b;

    private static List<T> CreateFilled<T>(int count) where T : new()
    {
        var list = new List<T>();
        for (int i = 0; i < count; i++)
            list.Add(new T());                 // legal ONLY thanks to new()
        return list;
    }

    private static T? DefaultOf<T>() => default;
}
