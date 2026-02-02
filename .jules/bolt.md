## 2025-05-15 - Build Artifacts Tracked in Git
**Learning:** This repository tracks `bin/` and `obj/` directories. Running `dotnet build` or `dotnet test` modifies these binary files, creating a massive and undesirable diff that clutters PRs.
**Action:** Before submitting, unstage or revert all changes to `bin/` and `obj/` directories. Use `git reset HEAD` and `git checkout HEAD -- [path]` to restore them to their original state while keeping code changes.

## 2025-05-15 - Hybrid Dictionary/List for In-Memory Repositories
**Learning:** When an in-memory repository needs both O(1) lookups by ID and guaranteed insertion order (e.g., for pagination tests), a hybrid approach using both `Dictionary<Guid, T>` and `List<T>` is required.
**Action:** Implement `GetById` using the Dictionary and `GetAll` using the List. Ensure `Add` updates both.
