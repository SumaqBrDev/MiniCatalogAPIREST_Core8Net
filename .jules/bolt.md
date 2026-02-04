## 2025-05-14 - Optimized In-Memory Repository
**Learning:** In-memory repositories using `List.FirstOrDefault` for lookups have O(n) performance. While .NET 8+ Dictionaries often preserve insertion order, relying on this internal behavior for pagination is risky.
**Action:** Implement a hybrid pattern using both a `Dictionary<Guid, T>` for O(1) lookups by ID and a `List<T>` for O(1) retrieval that guarantees insertion order.
