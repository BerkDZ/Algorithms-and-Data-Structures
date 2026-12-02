# Week 3 Lab - Linked Lists

This folder contains the two console applications requested by the Week 3 worksheet.

## Exercise 1-3: Integer linked list

Project: `Week3LinkedList/Week3LinkedList.csproj`

Run from this folder:

```bash
dotnet run --project Week3LinkedList/Week3LinkedList.csproj
```

Includes `Node`, `LinkList`, `AddToHead`, `DisplayItems`, `NumberOfItems`, `IsPresent`, and the final integer partition challenge (`PartitionAround`).

## Exercise 4-5: Generic linked list

Project: `LinkedListGen/LinkedListGen.csproj`

Run from this folder:

```bash
dotnet run --project LinkedListGen/LinkedListGen.csproj
```

Includes `NodeGen<T>`, `LinkListGen<T>`, adding at the head, displaying, counting, searching, appending, removing matching values, and inserting in ascending order. The program tests both `int` and `string` lists.

Both projects target .NET 8.0. The worksheet contains minor naming/typing inconsistencies: `DisplayList` versus `DisplayItems`, and a typo in `CompreTo`. Both display method names are supported in the generic list, and comparison uses `CompareTo`.
