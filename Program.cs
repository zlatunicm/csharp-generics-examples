using GenericsLab;
using GenericsLab.Examples;

// ─────────────────────────────────────────────────────────────────────────────
//  GENERICS  —  part 05 of the C# practice series
// ─────────────────────────────────────────────────────────────────────────────

var demos = new (string Title, Action Method)[]
{
    ("01 — Why generics + generic methods",       BasicsDemo.Run),
    ("02 — Constraints (where T : ...)",          ConstraintsDemo.Run),
    ("03 — Variance: in / out (the interview)",   VarianceDemo.Run),
    ("04 — Generic math (INumber<T>, .NET 7)",    GenericMathDemo.Run),
    ("05 — Practical: caches & repositories",     PracticalDemo.Run),
};

if (args.Length > 0 && int.TryParse(args[0], out var number) && number >= 1 && number <= demos.Length)
{
    RunDemo(demos[number - 1]);
}
else
{
    Console.WriteLine("Running ALL examples. (Tip: `dotnet run 3` runs only example #3.)");
    foreach (var demo in demos)
        RunDemo(demo);
}

static void RunDemo((string Title, Action Method) demo)
{
    Console.WriteLine();
    Console.WriteLine(new string('═', 62));
    Console.WriteLine($"  {demo.Title}");
    Console.WriteLine(new string('═', 62));
    demo.Method();
}
