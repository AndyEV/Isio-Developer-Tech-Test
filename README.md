# Gilded Rose – Isio Developer Tech Test Submission

## Language & Frameworks

- **C# (.NET 8)**
- **xUnit** for unit testing

## Design Decisions

### Refactoring Approach

The original `UpdateQuality` method was a deeply nested chain of `if/else` conditions that was difficult to read and extend. The refactored solution:

- Extracts named constants (`AgedBrie`, `Sulfuras`, `BackstagePasses`, `Conjured`) to avoid magic strings and make intent clear.
- Uses `Contains` matching so item names like `"Sulfuras, Hand of Ragnaros"` and `"Backstage passes to a TAFKAL80ETC concert"` are handled without hardcoding the full name.
- Applies early `continue` guards per item type, keeping each branch flat and independently readable.
- Centralises quality clamping in a single `DefaultToMaxOrMin` helper rather than repeating min/max checks inline.

### New Feature – Conjured Items

Conjured items degrade at twice the normal rate (2 per day before sell-by, 4 per day after). This was straightforward to add as a new guarded branch before the normal-item fallthrough.

### Testing

Unit tests are written with xUnit and cover all item types and edge cases:

- Normal items: standard degradation, double degradation after sell-by, quality floor at 0
- Aged Brie: quality increase, double increase after sell-by, quality ceiling at 40
- Sulfuras: quality and SellIn never change
- Backstage passes: three quality tiers (+1, +3, +4), drop to 0 after concert, quality ceiling at 40
- Conjured items: double degradation, quadruple degradation after sell-by, quality floor at 0

## Build the project

``` cmd
dotnet build GildedRose.sln -c Debug
```

## Run the simulation

For e.g. 10 days:

``` cmd
GildedRose/bin/Debug/net8.0/GildedRose 10
```

## Run all unit tests

``` cmd
dotnet test
```