## 2025-02-03 - Hybrid Collection Pattern for In-Memory Repositories
**Learning:** In-memory repositories often need to balance fast lookups (O(1)) with preserving insertion order for pagination. Relying on `Dictionary`'s internal ordering (available in some .NET versions) is risky for architectural robustness. Using a `Dictionary<Guid, T>` for lookups and a `List<T>` for ordered retrieval provides the best of both worlds.
**Action:** Use the hybrid List + Dictionary pattern when optimizing in-memory repositories that require both O(1) ID lookups and ordered iteration (e.g., for pagination).
