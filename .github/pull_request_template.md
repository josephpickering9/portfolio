## What and why

## Checklist

- [ ] `yarn format:check`, `yarn lint:full` and `yarn typecheck` pass (web); `dotnet format --verify-no-changes` passes (api)
- [ ] New logic has a test (happy path, not-found/empty, upstream failure, 401/403 where relevant)
- [ ] No `any`, `!`, secrets, `.env` files, TODOs or commented-out code
- [ ] Files under ~500 lines and parameter lists within 5-6
- [ ] API surface changed: `yarn codegen` re-run and committed; error codes updated on both sides
- [ ] Entity → DTO mapping goes through a mapping method, not inline
