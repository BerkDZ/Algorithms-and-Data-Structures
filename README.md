# Week 2 Lab — C# Classes, Stacks and Queues

This folder contains two .NET 8 console applications based on the Week 2 worksheet.

## Project 1: `objects_Library`

Run from the `Week2Lab` folder:

```bash
dotnet run --project objects_Library/objects_Library.csproj
```

The menu demonstrates:
- **A1:** `Person`, including its `Age` property and `IComparable` implementation.
- **A2:** `Book`, its `Title` and `Author` properties, both constructors, title comparison and `GetSummary`.
- **A3–A4:** `Horror` inheritance and polymorphism using a `Book[]` containing both `Book` and `Horror` objects.
- **A5:** A formatted book summary.
- **B1–B3:** `IntStack` and `BookStack`, with push, pop, peek, empty/full checks and count.
- **C5:** A palindrome checker that uses `IntStack` (ignores spaces, punctuation and letter case).
- **C6–C8:** An RPN calculator with `+`, `-`, `*`, `/` and `<>` to exchange the top two stack values.

## Project 2: `QueueExtension`

The worksheet asks for the queue in a new console application. Run it from the `Week2Lab` folder:

```bash
dotnet run --project QueueExtension/QueueExtension.csproj
```

It demonstrates:
- **C1:** `IntQueue` with `Enqueue`, `Dequeue`, `Peek`, `IsEmpty` and `IsFull`.
- **C2:** `Count`.
- **C3:** `GetContents`, which returns the queue contents in front-to-back order.
- **C4:** Circular queue indexing, allowing the queue to reuse array positions after dequeue operations.

Both projects target .NET 8. The code uses arrays, classes, constructors, properties, inheritance, `IComparable`, loops, conditionals and stacks/queues in the style of the worksheet.
