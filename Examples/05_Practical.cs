namespace GenericsLab.Examples;

/// <summary>
/// PRACTICAL GENERICS — the shapes you'll actually write at work.
///
/// 1. Result&lt;T&gt; — a return type that carries success OR error (no exceptions
///    for expected failures, no null checks).
/// 2. A generic in-memory repository — one CRUD implementation for any entity.
/// 3. The per-type static GOTCHA: every closed generic type gets its OWN statics.
/// </summary>
public static class PracticalDemo
{
    // ── 1. Result<T> ─────────────────────────────────────────────────────────
    public readonly record struct Result<T>(bool Ok, T? Value, string? Error)
    {
        public static Result<T> Success(T value) => new(true, value, null);
        public static Result<T> Fail(string error) => new(false, default, error);

        // Callers pattern-match or Map — no try/catch for EXPECTED failures:
        public Result<TOut> Map<TOut>(Func<T, TOut> transform) =>
            Ok ? Result<TOut>.Success(transform(Value!)) : Result<TOut>.Fail(Error!);
    }

    // ── 2. Generic repository ────────────────────────────────────────────────
    private interface IEntity { int Id { get; } }
    private record Product(int Id, string Name, decimal Price) : IEntity;
    private record Customer(int Id, string Name) : IEntity;

    /// <summary>One implementation of storage for EVERY entity type.</summary>
    private sealed class Repository<T> where T : IEntity
    {
        private readonly Dictionary<int, T> _store = [];

        public void Add(T entity) => _store[entity.Id] = entity;
        public T? Find(int id) => _store.GetValueOrDefault(id);
        public IEnumerable<T> All => _store.Values;
        public int Count => _store.Count;
    }

    // ── 3. The per-type statics gotcha ───────────────────────────────────────
    private static class TypeCounter<T>
    {
        public static int Instances;           // ONE per closed type, not one total!
    }

    public static void Run()
    {
        // ── Result<T> in action ──────────────────────────────────────────────
        Helper.Heading("Result<T> — expected failures without exceptions");
        var good = ParsePrice("3,50");
        var bad  = ParsePrice("tri i pol");

        Helper.Info(good.Ok ? $"'3,50'       -> {good.Value:0.00} EUR" : $"error: {good.Error}");
        Helper.Info(bad.Ok  ? $"-> {bad.Value}" : $"'tri i pol'  -> error: {bad.Error}");

        var withTax = good.Map(p => p * 1.25m);        // composes without ifs
        Helper.Info($"Map(+25% PDV) -> {withTax.Value:0.00} EUR");

        // ── Repository<T> ────────────────────────────────────────────────────
        Helper.Heading("Repository<T> — one CRUD for every entity");
        var products = new Repository<Product>();
        var customers = new Repository<Customer>();

        products.Add(new Product(1, "kava", 1.70m));
        products.Add(new Product(2, "kolac", 3.50m));
        customers.Add(new Customer(1, "Ana"));

        Helper.Info($"products.Find(2): {products.Find(2)?.Name}");
        Helper.Info($"customers.Count:  {customers.Count}");
        Helper.Info("Same class, two completely independent, fully-typed stores.");
        Helper.Info("(EF Core's DbSet<TEntity> is exactly this idea, industrial size.)");

        // ── Per-type statics ─────────────────────────────────────────────────
        Helper.Heading("Gotcha: statics live PER CLOSED TYPE");
        TypeCounter<int>.Instances += 5;
        TypeCounter<string>.Instances += 2;
        Helper.Info($"TypeCounter<int>.Instances:    {TypeCounter<int>.Instances}");
        Helper.Info($"TypeCounter<string>.Instances: {TypeCounter<string>.Instances}  (separate field!)");
        Helper.Info("Bug when you expected ONE shared counter; feature when you want a");
        Helper.Info("per-type cache (that's how Array.Empty<T>() caches one array per T).");
    }

    private static Result<decimal> ParsePrice(string input) =>
        decimal.TryParse(input.Replace(',', '.'),
                         System.Globalization.NumberStyles.Number,
                         System.Globalization.CultureInfo.InvariantCulture,
                         out var price)
            ? Result<decimal>.Success(price)
            : Result<decimal>.Fail($"'{input}' nije cijena");
}
