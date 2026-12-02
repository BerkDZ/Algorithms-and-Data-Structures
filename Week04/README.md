# Week 4 Lab — Simple Recursion

This folder contains a .NET 8 console application for the Week 4 recursion worksheet.

## Run the exercises

From the `Week04` folder:

```bash
dotnet run --project Week4Recursion/Week4Recursion.csproj
```

The normal run demonstrates:

- Exercises 2–3: `CountDown` and the return path through the recursive call stack
- Exercise 4: `Range`
- Exercise 5: `GetNumberString`
- Exercise 6: `Multiply` using addition
- Exercise 7: `Power`
- Exercise 8: recursive permutations
- Exercise 9: staircase ways using 1, 2 or 3 steps

## Exercise 1 — unsafe recursion

`CountUnsafe` is included exactly to demonstrate recursion without a base case. It is not called during the normal run because it does not stop by itself and can eventually cause a stack overflow.

To run the short debugger demonstration from the `Week04` folder:

```bash
dotnet run --project Week4Recursion/Week4Recursion.csproj -- --unsafe-count
```

Observe the repeated decreasing values and stop the program immediately with **Control + C**. Do not leave it running.

## Debugging Exercise 3 in VS Code

1. Set a breakpoint inside `CountDown`, on the `if (n == 0)` line.
2. Open **Run and Debug** and start debugging (F5).
3. Use **Step Into** (F11) to follow each recursive call.
4. Inspect the **Call Stack** panel to see the active `CountDown` calls.
5. Continue stepping to see the `Returning` messages appear as the calls finish.

## Worksheet assumptions

- `Range` assumes `start <= stop`, as stated in the worksheet.
- `Multiply` follows the worksheet's `y == 1` base case and accepts positive `y` values.
- `Power` accepts a non-negative exponent.
- The permutation example uses distinct numbers. If input values contain duplicates, duplicate arrangements may be displayed.
- The staircase method uses direct recursion as requested; very large step counts can take a long time to calculate.
