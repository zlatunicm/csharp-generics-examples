# C# Generics — Hands-on Examples

Part **05** of a hands-on C# practice series. Five runnable, heavily commented examples: why generics exist (with a live `ArrayList` crash), constraints as compile-time contracts, **variance (`in`/`out`) — the guaranteed interview topic** — demonstrated with running code including broken array covariance, generic math (`INumber<T>`, .NET 7), and the practical shapes you'll write at work (`Result<T>`, generic repository, the per-type statics gotcha).

## Running

```bash
dotnet run        # all examples
dotnet run 3      # just one (e.g. variance)
```

## What's inside

| # | Topic | Highlights |
|---|-------|------------|
| 01 | Why generics | `ArrayList` runtime crash vs compile-time safety, open vs closed types |
| 02 | Constraints | `where T :` interface/`new()`/`struct`, generic `Max`, `default(T)` |
| 03 | Variance | `out`=covariant, `in`=contravariant, why `List<T>` is invariant, array covariance is broken |
| 04 | Generic math | one `Sum<T>` for `int`/`double`/`decimal`, `T.Zero`, `IParsable<T>` |
| 05 | Practical | `Result<T>` with `Map`, `Repository<T>` (DbSet's idea), per-type statics |

## The memory hooks

- **out = produces = covariant** (same direction); **in = consumes = contravariant** (flipped).
- A constraint puts the requirement **in the signature** — casts hide it until runtime.
- Statics in a generic type exist **once per closed type** (`Counter<int>` ≠ `Counter<string>`).

## Further reading

- [Generics (C# guide)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics)
- [Covariance and contravariance](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/covariance-contravariance/)
- [Generic math](https://learn.microsoft.com/en-us/dotnet/standard/generics/math)

## The series

← Previous: [04 Async/await](https://github.com/zlatunicm/csharp-async-examples) · Next: [06 Types & memory](https://github.com/zlatunicm/csharp-types-memory-examples) →

| Part | Topic |
|---|---|
| 01 | [Collections](https://github.com/zlatunicm/csharp-collections-examples) |
| 02 | [LINQ](https://github.com/zlatunicm/csharp-linq-examples) |
| 03 | [Delegates & events](https://github.com/zlatunicm/csharp-delegates-events-examples) |
| 04 | [Async/await](https://github.com/zlatunicm/csharp-async-examples) |
| 05 | **Generics** (this repo) |
| 06 | [Types & memory](https://github.com/zlatunicm/csharp-types-memory-examples) |
| 07 | [Exceptions](https://github.com/zlatunicm/csharp-exceptions-examples) |
| 08 | [Modern C# 8–12](https://github.com/zlatunicm/csharp-modern-examples) |
| 09 | [Strings & text](https://github.com/zlatunicm/csharp-strings-examples) |
| 10 | [Files & JSON](https://github.com/zlatunicm/csharp-files-json-examples) |
| 11 | [MiniShop microservices (finale)](https://github.com/zlatunicm/minishop-microservices) |

## Author

**Matej Zlatunić**

## License

Released under the [MIT License](LICENSE). Feel free to use it for learning.
