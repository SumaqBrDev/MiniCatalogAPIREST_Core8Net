## 2025-05-15 - [Hybrid Repository Pattern]
**Learning:** In-memory repositories often need both fast lookups by ID and stable insertion order for pagination. Relying on .NET Dictionary implementation details for order is risky.
**Action:** Use a hybrid pattern combining a `Dictionary<Guid, T>` for O(1) lookups and a `List<T>` for O(1) retrieval of ordered elements.

## 2025-05-15 - [Build Artifacts and Repo Hygiene]
**Learning:** Some repositories may include `bin` and `obj` directories in their initial state. Deleting them during a task can cause massive, noisy diffs that distract from the actual code changes.
**Action:** Avoid `dotnet clean` or manual deletion of `bin`/`obj` folders unless explicitly instructed or necessary. If accidentally deleted, use `dotnet build` to restore them and minimize the diff impact.
