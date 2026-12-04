# First-Principles .NET & Unity Roadmap (`Unity-testing`)

Lộ trình tự rèn luyện 8 tuần từ gốc theo phương pháp **Why → Under the Hood → Break & Fix → Feynman Check**.

## Stage 1: Core Foundations (Weeks 1–4)

| Week | Core Topics & Break-Fix Labs | Status | Key Metrics / Proof |
| :---: | :--- | :---: | :--- |
| **Week 1** | Debugger (`F9/F10`), Stack vs Heap & Boxing (`ArrayList` vs `List<int>`), DSA Easy (Arrays/Strings) | 🔄 In Progress | `ArrayList`: `36.55 ms / 30.52 MB` vs `List<int>`: `11.66 ms / 3.81 MB` (**8x less RAM**) |
| **Week 2** | GC (Gen 0/1/2, `IDisposable`, `string +=` vs `StringBuilder`), `IEnumerable` vs `IQueryable` (`MyWhere`), DSA (Hash Map / Two Pointers) | [ ] | — |
| **Week 3** | `async/await` & `.Result` Deadlock, DI Lifetimes (`Captive Dependency`), DSA Medium (Sliding Window / Stack) | [ ] | — |
| **Week 4** | Unit Testing (`xUnit` + `Moq`, 10+ tests), Clean Code, DSA Medium (Binary Search / BFS-DFS) | [ ] | — |

## Stage 2: Track Specialization (Weeks 5–8)
- [ ] **Chosen Track:** _TBD (Track A: Backend .NET / Track B: Unity VR NCKU)_

## Projects in This Repo
- `Week01_MemoryLab/` — Stack vs Heap Debugger demo & Boxing benchmark (`ArrayList` vs `List<int>`).

## Progress Log
Xem chi tiết nhật ký học, lỗi đã tự phá/sửa và số liệu đo tại [PROGRESS.md](./PROGRESS.md).
