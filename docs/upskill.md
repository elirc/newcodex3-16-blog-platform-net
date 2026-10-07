# Blog Platform .NET Upskill Lab

This is the ASP.NET Core + React twin of [elirc/newcodex3-16-blog-platform](https://github.com/elirc/newcodex3-16-blog-platform) (Express + Prisma). Use it to compare the same product across stacks: Express routers become minimal API endpoint groups, Prisma models become EF Core entities, and JWT + `requireRoles` middleware becomes header-based demo auth plus role checks inside services.

## Before You Start

- The API is a single project: [BlogPlatform.Api.csproj](../server/BlogPlatform.Api/BlogPlatform.Api.csproj) targets `net8.0`, sets `TreatWarningsAsErrors`, and references EF Core 8.0.7, EF Core InMemory, OpenAPI, and Swashbuckle. It does not depend on anything outside this repo, so `dotnet run` should work after a NuGet restore. That was **not** verified here.
- Persistence is EF Core **InMemory** ([Program.cs](../server/BlogPlatform.Api/Program.cs#L10)). Data resets on every restart; there are no migrations.
- The client's [tsconfig.json](../client/tsconfig.json) extends `../../../tsconfig.base.json`, which exists only in the parent monorepo [elirc/newcodex3](https://github.com/elirc/newcodex3). The client is a local-state mock and never calls the API.
- There are no tests.

**Inferred commands (not run):**

| Goal | Command |
| --- | --- |
| Run API (seeds demo data on start, Swagger UI enabled) | `dotnet run --project server/BlogPlatform.Api/BlogPlatform.Api.csproj` |
| Build API | `dotnet build server/BlogPlatform.Api/BlogPlatform.Api.csproj` |
| Run client | `npm run dev` from `client` (after `npm install`) |

Every exercise below is checkable by reading or `grep`, with nothing installed.

First files to open:

1. [Program.cs](../server/BlogPlatform.Api/Program.cs) - DI, CORS, middleware order, endpoint mapping, exception-to-status mapping, seeding.
2. [BlogEnums.cs](../server/BlogPlatform.Api/Domain/BlogEnums.cs) - `BlogRole`, `PostStatus`, `CommentStatus`.
3. [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs) - demo session from `x-user-*` headers, plus `SeedIds`.
4. [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs) - editorial state machine.
5. [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs) - draft, transition, public reads, author page, editorial queue.
6. [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) - submission and moderation.
7. [BlogDbContext.cs](../server/BlogPlatform.Api/Infrastructure/BlogDbContext.cs) - indexes and the roles conversion.
8. [SeedDataExtensions.cs](../server/BlogPlatform.Api/Features/SeedData/SeedDataExtensions.cs) - 4 users, 2 posts, 2 comments, 6 history rows.
9. [App.tsx](../client/src/App.tsx) - React editorial console mock.

## Stack Translation Map

| TypeScript twin | This repo | Difference worth noticing |
| --- | --- | --- |
| Express routers | [PostEndpoints.cs](../server/BlogPlatform.Api/Features/Posts/PostEndpoints.cs), [CommentEndpoints.cs](../server/BlogPlatform.Api/Features/Comments/CommentEndpoints.cs) via `MapGroup` | No role checks at the endpoint layer; services do them all |
| zod schemas | Positional records in [PostContracts.cs](../server/BlogPlatform.Api/Features/Posts/PostContracts.cs) and [CommentContracts.cs](../server/BlogPlatform.Api/Features/Comments/CommentContracts.cs) | No length rules; only blank checks in services |
| JWT `attachUser` | [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs#L7-L21) reads headers | Missing headers default to the seeded **editor** |
| `ConflictError` (409) for workflow failures | `InvalidOperationException` (400) and `UnauthorizedAccessException` (403), mapped at [Program.cs](../server/BlogPlatform.Api/Program.cs#L40-L46) | The .NET twin returns a real 403 for wrong role |
| Prisma `$transaction` + nested create | Change tracking + one `SaveChangesAsync` at [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs#L57-L73) | Same atomicity idea, different mechanism |
| Slug suffix `Date.now().toString(36)` (ms) | `ToUnixTimeSeconds():x` (hex seconds) at [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs#L28) | Coarser: same title within one second collides on the unique index |

## Key Flows

### Flow: Author Creates Draft

| Step | File | What happens | Risk |
| --- | --- | --- | --- |
| Session | [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs#L9-L19) | Builds `CurrentUser` from `x-user-id`, `x-user-email`, `x-user-roles`; unknown role names become `Reader` | Anyone can claim any role |
| Endpoint | [PostEndpoints.cs](../server/BlogPlatform.Api/Features/Posts/PostEndpoints.cs#L20-L21) | Binds `CreateDraftRequest`, returns 201 | |
| Service | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs#L11-L45) | Author/admin check, blank check, slug, first `Draft` history row | |

### Flow: Editor Transitions A Post

| Step | File | What happens | Risk |
| --- | --- | --- | --- |
| Load | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs#L49-L55) | Loads post with history; `Submit` requires owner or admin | Ownership checked for `Submit` only |
| State machine | [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs#L30-L45) | Wrong from-state throws `InvalidOperationException`; wrong role throws `UnauthorizedAccessException` | |
| Save | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs#L57-L74) | Sets status, notes, timestamps, appends history, one save | No concurrency token |

### Flow: Comment Moderation

| Step | File | What happens | Risk |
| --- | --- | --- | --- |
| Submit | [CommentEndpoints.cs](../server/BlogPlatform.Api/Features/Comments/CommentEndpoints.cs#L11-L16), [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs#L10-L35) | Requires a `Published` post, stores `Pending`, returns 202 | The middleware always attaches a user, so the guest branch at line 28 is unreachable: every comment is attributed to the default editor unless headers say otherwise |
| Queue | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs#L37-L57) | Editor/admin only, oldest first, projected to an anonymous type | No pagination |
| Decide | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs#L59-L78) | `"APPROVED"` (any case) approves; **any other string rejects** | A typo silently rejects; no from-state guard |

## Findings From Reading The Code

These are confirmed by reading only. Items marked *verify* need a running API to prove.

1. **Anonymous means editor.** [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs#L10-L13) defaults the email to `editor@example.com`, roles to `Editor`, and id to `SeedIds.EditorId`. A request with no headers can approve and publish.
2. **Enums travel as numbers.** No `JsonStringEnumConverter` is registered, and System.Text.Json serializes enums as integers by default. `TransitionPostRequest.Action` therefore expects `{"action": 2}` rather than `"Approve"`, and responses return `status` as a number. The client mock uses names like `"InReview"`. *Verify* by posting both shapes.
3. **Likely serialization cycle.** `CreateDraftAsync` and `TransitionAsync` return the tracked `Post` entity. After saving, EF fixup points each `WorkflowHistory.Post` back at the post, and System.Text.Json throws on cycles by default. Returning DTOs (like `PublicPostResponse`) avoids it. *Verify*.
4. **Exception mapping order.** [Program.cs](../server/BlogPlatform.Api/Program.cs#L35-L51) registers `UseExceptionHandler` after the `Map*` calls. With `WebApplication`, endpoints still run at the end of the pipeline, so the handler should still catch service exceptions. Good interview question: what would it **not** catch? (Answer: anything thrown in `CurrentUserMiddleware`, which runs before it.)
5. **Roles column conversion.** [BlogDbContext.cs](../server/BlogPlatform.Api/Infrastructure/BlogDbContext.cs#L18) applies `HasConversion<string>()` to a `List<BlogRole>`. Whether EF Core 8 accepts that for a list is worth checking on first build. *Verify*.

## Exercises

1. **Map the state machine.** Goal: draw every transition as `FROM --action (roles)--> TO`.
   **Check:** `grep -c "\[WorkflowAction\." server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs` prints `6`. `Archived` is reachable only from `Published`; `RestoreDraft` is admin-only.

2. **Status code table.** Goal: for each exception type thrown in `server/`, write the HTTP status the client sees.
   **Check:** `grep -rn "throw new" server` shows 4 types (6 `UnauthorizedAccessException`, 4 `KeyNotFoundException`, 2 `ArgumentException`, 2 `InvalidOperationException`). Map them with [Program.cs](../server/BlogPlatform.Api/Program.cs#L40-L46): 403, 404, 400, 400. Then compare with the TS twin, where both workflow failures are 409.

3. **Spot the default identity.** Goal: explain what an unauthenticated `POST /api/posts/{id}/transitions` with `action = Publish` does.
   **Check:** `grep -n '?? "Editor"' server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs` finds line 11. Since `Editor` is allowed to `Publish` in the table, an `Approved` post would be published.

4. **Find the unreachable branch.** Goal: show why `GuestName` is never set by the API.
   **Check:** [CommentEndpoints.cs](../server/BlogPlatform.Api/Features/Comments/CommentEndpoints.cs#L13) only gets `null` if `context.Items` lacks a user, but [Program.cs](../server/BlogPlatform.Api/Program.cs#L27) runs `CurrentUserMiddleware` on every request and it always sets one.

5. **Enum wire format.** Goal: decide what JSON the transitions endpoint expects.
   **Check:** `grep -rn "JsonStringEnumConverter" server` prints nothing. Write the one line you would add to `Program.cs` to accept `"Approve"` (`builder.Services.ConfigureHttpJsonOptions(...)`), but do not edit source in this lab.

6. **UI vs server parity.** Goal: list server actions the mock cannot trigger.
   **Check:** `grep -c "<button" client/src/App.tsx` prints `6` (Approve, Publish, Request changes, Resubmit, and comment Approve/Reject). Missing: `Submit` from `Draft`, `Archive`, `RestoreDraft`. Unlike the TS twin, this mock does include moderation.

7. **Seed inventory.** Goal: describe the demo data.
   **Check:** run against [SeedDataExtensions.cs](../server/BlogPlatform.Api/Features/SeedData/SeedDataExtensions.cs): `grep -c "new WorkflowHistory"` prints `6` and `grep -c "new Comment "` prints `2`. Users have fixed GUIDs from `SeedIds` so you can send `x-user-id` headers for Maya, Leo, Erin, or the admin.

## C#/.NET Concepts To Practice

- **Primary constructors:** `PostService(BlogDbContext db)` and `CurrentUserMiddleware(RequestDelegate next)` (C# 12).
- **Collection expressions:** `[PostStatus.Draft, PostStatus.ChangesRequested]` initializing `IReadOnlySet<PostStatus>` in [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs#L22-L27).
- **`required` members:** `Slug`, `Title`, `Excerpt`, `Body` in [Post.cs](../server/BlogPlatform.Api/Domain/Post.cs) must be set at construction.
- **Nullable navigations:** `Post.Author` is `User?`; queries use `post.Author!` inside projections because EF translates them to joins.
- **Scoped services:** `PostService` and `CommentService` are `AddScoped` ([Program.cs](../server/BlogPlatform.Api/Program.cs#L11-L12)), matching the DbContext lifetime.

## Code Reading Gym

1. Annotate [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs#L30-L45): inputs, output, failure modes.
2. Annotate [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs#L47-L75): ownership check, transition, history append, single save.
3. Annotate [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs): why this is demo auth only. Note `RequireRole` (lines 32-37) is defined but never called.
4. Annotate [App.tsx](../client/src/App.tsx#L78-L104): what the UI allows and what the server must still enforce.

Fake-code contrast:

```csharp
// Illustrative fake code: not from this repo.
post.Status = PostStatus.Published;
await db.SaveChangesAsync();
```

Better shape: go through `PostService.TransitionAsync`, which calls `PostWorkflow.Next` and appends history.

## Contribution Practice

Good first tickets:

1. Add unit tests for `PostWorkflow.Next` (pure static method, no DB).
2. Make `ModerateAsync` reject unknown decisions with 400 instead of treating them as `Rejected`.
3. Register `JsonStringEnumConverter` so the client's status names work on the wire.
4. Return DTOs from draft and transition endpoints instead of entities.

Mid-level projects:

1. Replace header auth with JWT bearer auth, and make missing credentials anonymous rather than editor.
2. Move from InMemory to PostgreSQL with migrations.
3. Add `RowVersion` optimistic concurrency to `Post`.

## Interview Prep

- How do minimal APIs differ from MVC controllers? Where does model binding happen here?
- Why is mapping exception types to status codes in one place useful, and what are its limits?
- What does `UnauthorizedAccessException` mean in .NET, and is it a good choice for "wrong role"?
- Why should an API return DTOs instead of EF entities?

## Risk Register

| Risk | Evidence | Impact | Suggested fix |
| --- | --- | --- | --- |
| Header auth defaults to editor | [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs#L10-L13) | Anyone can edit and publish | Real auth; anonymous by default |
| Numeric enum wire format | No converter in [Program.cs](../server/BlogPlatform.Api/Program.cs) | Client/server contract mismatch | `JsonStringEnumConverter` |
| Entity serialization cycle | Entities returned from [PostEndpoints.cs](../server/BlogPlatform.Api/Features/Posts/PostEndpoints.cs#L20-L24) | 500 after a successful save | Return DTOs |
| Loose moderation decision | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs#L69-L71) | Typos reject comments | Enum or validated string |
| In-memory database | [Program.cs](../server/BlogPlatform.Api/Program.cs#L10) | Data lost on restart | PostgreSQL provider |

## Verification Notes

Re-verified on 2026-10-06 by reading every file in this repo. Grep checks above were executed. No `dotnet` or `npm` commands were run; items marked *verify* are reasoned from framework defaults, not observed.
