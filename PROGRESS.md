# Weekly Progress Log

- Week 1 Status: In Progress (Day 1 — Stack/Heap Debugger & Boxing Benchmark completed)

---

## Week 1 — Day 1 (2026-12-04)

### 1. Debugger Practice (Stack vs Heap & `ref`)
- **Tool:** Visual Studio 2026 Breakpoint (`F9`), Debug (`F5`), Step Over (`F10`), Locals window.
- **Observation:**
  - `struct` (`PointStruct`): `p2 = p1; p2.X = 999;` → `p1.X` stays `10` (copied by value).
  - `class` (`PointClass`): `c2 = c1; c2.X = 999;` → `c1.X` changes to `999` (shared Heap reference).
  - `DoubleByValue(number)` leaves `number = 5`; `DoubleByRef(ref number)` updates `number = 10`.

### 2. Boxing Benchmark (`ArrayList` vs `List<int>`, 1,000,000 `int`s, Release)
| Collection | Elapsed Time | RAM Allocated | Checksum |
| :--- | ---: | ---: | ---: |
| `ArrayList` (Boxing) | `36.55 ms` | `30.52 MB` | `499999500000` |
| `List<int>` (Generic) | `11.66 ms` | `3.81 MB` | `499999500000` |

- **Key Takeaway:** `ArrayList` allocates **8x more RAM** (`7.63 MB` for `object[]` pointers + `22.89 MB` for 1M boxed 24-byte `int` objects on the Heap) and runs >3x slower than `List<int>` (`1M × 4 bytes = 3.81 MB`).
- **Bugs caught & fixed while coding:**
  - Fixed `1_000_0000` (10M typo) → `1_000_000`.
  - Fixed `arr.Add(i)` inside `List<int>` loop → `list.Add(i)` (prevented `ArgumentOutOfRangeException`).
  - Fixed `sw1.Stop()` → `sw2.Stop()`.

### 3. Next Up
- [ ] DSA Easy #1 (`Best Time to Buy and Sell Stock` — LC 121)
- [ ] Unity First Lab (`FirstCollisionLab` — Movement, Physics vs Trigger, Score HUD)
