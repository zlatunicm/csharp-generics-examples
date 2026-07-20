namespace GenericsLab.Examples;

/// <summary>
/// VARIANCE — 'out' (covariance) and 'in' (contravariance) on generic
/// INTERFACES and DELEGATES (C# 4, 2010). A guaranteed interview topic.
///
/// The question: Employee inherits Person. Is IEnumerable&lt;Employee&gt; assignable
/// to IEnumerable&lt;Person&gt;?
///
///   COVARIANCE  (out T) — T only comes OUT (return positions).
///     IEnumerable&lt;out T&gt;: a source of Employees IS a source of Persons. ✔
///
///   CONTRAVARIANCE (in T) — T only goes IN (parameter positions).
///     Action&lt;in T&gt;: a handler of ANY Person can handle an Employee. ✔
///     (Direction flips: Action&lt;Person&gt; -> Action&lt;Employee&gt;!)
///
///   INVARIANCE — T goes both ways (List&lt;T&gt;): neither direction is safe.
///
/// Memory hook: out = produces = covariant (same direction);
///              in  = consumes = contravariant (opposite direction).
/// </summary>
public static class VarianceDemo
{
    private record Person(string Name);
    private sealed record Employee(string Name, string Company) : Person(Name);

    public static void Run()
    {
        List<Employee> team =
        [
            new("Ana", "Mikson"),
            new("Marko", "Mikson"),
        ];

        // ── Covariance: IEnumerable<out T> ───────────────────────────────────
        Helper.Heading("Covariance — IEnumerable<Employee> -> IEnumerable<Person>");
        IEnumerable<Person> people = team;              // legal thanks to 'out T'
        Helper.Info($"Read as Persons: {Helper.AsText(people.Select(p => p.Name))}");
        Helper.Info("Safe because an IEnumerable only HANDS OUT items — every item");
        Helper.Info("it hands out is an Employee, and an Employee IS a Person.");

        // ── Why List<T> refuses ──────────────────────────────────────────────
        Helper.Heading("Invariance — why List<Employee> is NOT List<Person>");
        Helper.Info("// List<Person> asPeople = team;   <- compile error CS0029");
        Helper.Info("If it compiled: asPeople.Add(new Person(\"uljez\")) would sneak a");
        Helper.Info("plain Person into a List<Employee>. List can take items IN, so");
        Helper.Info("no variance is safe. (Use team.Cast<Person>() to COPY instead.)");

        // ── Contravariance: Action<in T> ─────────────────────────────────────
        Helper.Heading("Contravariance — Action<Person> -> Action<Employee>");
        Action<Person> greetAnyone = p => Helper.Info($"pozdrav, {p.Name}!");
        Action<Employee> greetEmployee = greetAnyone;   // direction FLIPS ('in T')
        greetEmployee(new Employee("Iva", "Mikson"));
        Helper.Info("A greeter of any Person obviously copes with an Employee.");

        // ...and it composes with real APIs:
        Helper.Heading("Contravariance in practice: one comparer for many types");
        IComparer<Person> byName = Comparer<Person>.Create((a, b) =>
            string.Compare(a.Name, b.Name, StringComparison.Ordinal));
        team.Sort(byName);                              // List<Employee>.Sort takes IComparer<Employee>
        Helper.Info($"Sorted employees with an IComparer<Person>: {Helper.AsText(team.Select(e => e.Name))}");

        // ── Func puts both together ──────────────────────────────────────────
        Helper.Heading("Func<in T, out TResult> — both at once");
        Func<Person, string> describePerson = p => $"osoba {p.Name}";
        Func<Employee, object> f = describePerson;      // in: Person->Employee, out: string->object
        Helper.Info($"f(Employee) via Func<Person,string>: {f(team[0])}");

        // ── The historical warning: array covariance ─────────────────────────
        Helper.Heading("Arrays are covariant — and it's BROKEN (C# 1 legacy)");
        Person[] crowd = new Employee[] { new("Luka", "Mikson") };   // compiles!
        try
        {
            crowd[0] = new Person("uljez");             // runtime check says NO
        }
        catch (ArrayTypeMismatchException)
        {
            Helper.Info("crowd[0] = new Person(...) -> ArrayTypeMismatchException at RUNTIME");
        }
        Helper.Info("Every store into a covariant array pays a hidden type check.");
        Helper.Info("Generic variance ('in'/'out') moved that mistake to compile time.");
    }
}
