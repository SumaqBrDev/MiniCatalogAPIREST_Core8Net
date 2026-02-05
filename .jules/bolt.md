## 2025-05-23 - Optimized In-Memory Repository Lookups
**Learning:** In-memory repositories using only `List<T>` suffer from O(n) lookup performance. While .NET Dictionaries often preserve insertion order as an implementation detail, explicitly maintaining both a `List<T>` (for ordered `GetAll`) and a `Dictionary<Guid, T>` (for O(1) `GetById`) is a robust pattern that balances performance and reliability.
**Action:** Always check if in-memory collections require ordering before replacing a `List` with a `Dictionary`. If ordering is needed, use the hybrid approach.
