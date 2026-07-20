namespace GenericsLab.Examples;

/// <summary>
/// WHY GENERICS — one implementation, every type, full compile-time safety.
/// (C# 2, 2005 — arguably the most important feature after C# 1 itself.)
///
/// Before generics: ArrayList stored 'object' — you cast on the way out (crash
/// at RUNTIME if wrong) and value types got BOXED (hidden heap allocations).
/// Generics fix both: List&lt;int&gt; knows it holds ints — no casts, no boxing.
///
/// A generic type/method is a TEMPLATE; the runtime creates a specialized
/// version per value type (int, double...) and one shared version for all
/// reference types.
/// </summary>
public static class BasicsDemo
{
    public static void Run()
    {
        // ── The problem generics solve ───────────────────────────────────────
        Helper.Heading("Life before generics (don't do this)");
        var untyped = new System.Collections.ArrayList { 1, 2, "tri" };   // compiles!
        Helper.Info($"ArrayList happily mixes types: {untyped[2]}");
        try
        {
            int sum = 0;
            foreach (object item in untyped) sum += (int)item;            // BOOM on "tri"
        }
        catch (InvalidCastException)
        {
            Helper.Info("(int)\"tri\" -> InvalidCastException at RUNTIME — too late!");
        }
        Helper.Info("List<int> would reject \"tri\" at COMPILE time. That's the win.");

        // ── Generic methods + type inference ─────────────────────────────────
        Helper.Heading("Generic methods — the compiler infers T");
        Helper.Info($"Middle(1, 2, 3)          = {Middle(1, 2, 3)}          (T = int)");
        Helper.Info($"Middle(\"a\", \"b\", \"c\")    = {Middle("a", "b", "c")}          (T = string)");
        Helper.Info($"Middle(1.5, 2.5, 3.5)    = {Middle(1.5, 2.5, 3.5)}        (T = double)");
        Helper.Info("One implementation, three types — and each call is fully typed.");

        // ── Swap — the classic ───────────────────────────────────────────────
        Helper.Heading("Swap<T> with ref parameters");
        int x = 1, y = 2;
        Swap(ref x, ref y);
        Helper.Info($"after Swap: x={x}, y={y}");
        string a = "lijevo", b = "desno";
        Swap(ref a, ref b);
        Helper.Info($"after Swap: a={a}, b={b}");

        // ── Generic types ────────────────────────────────────────────────────
        Helper.Heading("A generic type: Box<T>");
        var intBox = new Box<int>(42);
        var strBox = new Box<string>("poklon");
        Helper.Info($"Box<int>: {intBox.Value}, Box<string>: {strBox.Value}");
        Helper.Info($"typeof(Box<int>):    {typeof(Box<int>).Name}  (a CLOSED constructed type)");
        Helper.Info($"typeof(Box<>):       {typeof(Box<>).Name}  (the OPEN generic definition)");

        // ── Boxing avoided ───────────────────────────────────────────────────
        Helper.Heading("No boxing — the performance half of the story");
        Helper.Info("ArrayList.Add(5) boxes the int onto the heap; List<int> stores it");
        Helper.Info("inline in its internal int[] — zero allocations per element.");
        Helper.Info("(Full boxing story in project 06 — Types & Memory.)");
    }

    // T appears in the signature -> callers never cast, the compiler checks all.
    private static T Middle<T>(T first, T second, T third) => second;

    private static void Swap<T>(ref T left, ref T right) => (left, right) = (right, left);

    private sealed class Box<T>(T value)
    {
        public T Value { get; } = value;
    }
}
