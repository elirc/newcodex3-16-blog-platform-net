# Blog Platform .NET Upskill Lab

This is the .NET + React clone of the TypeScript `16-blog-platform`. Use it to compare the same product architecture across stacks: Express routes become ASP.NET Core minimal APIs, Prisma models become EF Core-style entities, and TypeScript RBAC helpers become middleware plus typed C# services.

## Fast Track

**Inferred commands:** these were not run.

| Goal | Command | Status |
| --- | --- | --- |
| Run API | `dotnet run --project server/BlogPlatform.Api/BlogPlatform.Api.csproj` | Inferred |
| Run client | `npm run dev` from `client` | Inferred |
| Typecheck client | `npm run typecheck` from `client` | Inferred |
| Build API | `dotnet build server/BlogPlatform.Api/BlogPlatform.Api.csproj` | Inferred |

First files to open:

1. [Program.cs](../server/BlogPlatform.Api/Program.cs) - API composition, middleware, services, endpoints.
2. [BlogDbContext.cs](../server/BlogPlatform.Api/Infrastructure/BlogDbContext.cs) - EF-style persistence model.
3. [BlogEnums.cs](../server/BlogPlatform.Api/Domain/BlogEnums.cs) - role/status domain vocabulary.
4. [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs) - demo session boundary.
5. [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs) - editorial state machine.
6. [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs) - draft, transition, public reads, author pages.
7. [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) - moderation workflow.
8. [SeedDataExtensions.cs](../server/BlogPlatform.Api/Features/SeedData/SeedDataExtensions.cs) - realistic seed data.
9. [App.tsx](../client/src/App.tsx) - React editorial console.

## Stack Translation Map

| TypeScript version idea | .NET clone equivalent | Why it matters |
| --- | --- | --- |
| Express route modules | Minimal API endpoint extension methods in [PostEndpoints.cs](../server/BlogPlatform.Api/Features/Posts/PostEndpoints.cs) and [CommentEndpoints.cs](../server/BlogPlatform.Api/Features/Comments/CommentEndpoints.cs) | Keeps transport thin |
| Prisma schema | EF Core entities in [Domain](../server/BlogPlatform.Api/Domain) plus [BlogDbContext.cs](../server/BlogPlatform.Api/Infrastructure/BlogDbContext.cs) | Keeps data model explicit |
| RBAC middleware | [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs) and role checks in services | Auth is not a UI concern |
| Workflow union/state machine | C# enums and transition table in [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs) | Lifecycle invariants are centralized |
| Service layer | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs), [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) | Business rules stay out of endpoints |

## Key Flows

### Flow: Author Creates Draft

| Step | Owner | File | What happens | Risk |
| --- | --- | --- | --- | --- |
| Session | Middleware | [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs) | Creates `CurrentUser` from demo headers | Demo auth is not production auth |
| Endpoint | Minimal API | [PostEndpoints.cs](../server/BlogPlatform.Api/Features/Posts/PostEndpoints.cs) | Accepts `CreateDraftRequest` | Validation is intentionally compact |
| Service | Domain logic | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs) | Checks author/admin role, creates slug, writes workflow history | Slug collision strategy is simple |
| Persistence | EF model | [BlogDbContext.cs](../server/BlogPlatform.Api/Infrastructure/BlogDbContext.cs) | Stores post and indexes slug/status | In-memory DB is scaffold-only |

### Flow: Editor Publishes Post

| Step | Owner | File | What happens | Risk |
| --- | --- | --- | --- | --- |
| Transition request | Endpoint | [PostEndpoints.cs](../server/BlogPlatform.Api/Features/Posts/PostEndpoints.cs) | Maps `/transitions` to service | Public contract should remain stable |
| State machine | Domain | [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs) | Validates from-state and role | Enum drift if statuses are added |
| Audit | Service | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs) | Updates status and appends history | Needs optimistic concurrency in production |

### Flow: Comment Moderation

| Step | Owner | File | What happens | Risk |
| --- | --- | --- | --- | --- |
| Submit | Service | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) | Requires published post and queues comment as pending | Public spam/rate limiting absent |
| Queue | Service | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) | Editor/admin lists pending comments | Queue can grow unbounded |
| Decision | Service | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) | Sets approved/rejected and moderator metadata | Repeated moderation is allowed |

## C#/.NET Concepts To Practice

- **Minimal APIs:** Endpoint extension methods keep [Program.cs](../server/BlogPlatform.Api/Program.cs) short and feature-focused.
- **Dependency injection:** `PostService`, `CommentService`, and `BlogDbContext` are registered in [Program.cs](../server/BlogPlatform.Api/Program.cs).
- **Nullable reference types:** Domain navigation properties like `Post.Author` are nullable because EF populates them depending on query shape.
- **Enums as domain vocabulary:** [BlogEnums.cs](../server/BlogPlatform.Api/Domain/BlogEnums.cs) mirrors the TS union/Prisma enum idea.
- **EF Core relationship modeling:** [BlogDbContext.cs](../server/BlogPlatform.Api/Infrastructure/BlogDbContext.cs) documents indexes and conversions.

## Code Reading Gym

Annotation drills:

1. Annotate [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs): inputs, output, allowed roles, failure modes.
2. Annotate [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs): ownership check, status transition, audit append.
3. Annotate [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs): why this is demo auth only.
4. Annotate [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs): public submission vs moderator-only decisions.
5. Annotate [App.tsx](../client/src/App.tsx): what UI enforces and what server still must enforce.

Fake-code contrast:

```csharp
// Illustrative fake code: not from this repo.
post.Status = PostStatus.Published;
await db.SaveChangesAsync();
```

Better shape: route through [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs), which calls [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs) and writes workflow history.

## Interview Prep From This Clone

Framework questions:

- How do ASP.NET Core minimal APIs differ from MVC controllers?
- Why put workflow logic in [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs) instead of directly in endpoints?
- What are nullable reference types protecting in the EF entities?

System design questions:

- Design a multi-role editorial workflow. Junior answer: posts have statuses. Mid-level answer: role checks, state machine, moderation queue. Senior answer: auditability, concurrency, policy migrations, review SLAs, and abuse controls.

Code review questions:

- What would you block if a PR updated `Post.Status` directly?
- What would you ask if a PR used `CurrentUserMiddleware` as production authentication?

## Contribution Practice

Good first tickets:

1. Add unit tests for [PostWorkflow.cs](../server/BlogPlatform.Api/Features/Posts/PostWorkflow.cs).
2. Add excerpt length validation to [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs).
3. Add archive button to [App.tsx](../client/src/App.tsx).
4. Add rate limit hook to comment submission.
5. Add `RowVersion` optimistic concurrency to `Post`.

Mid-level projects:

1. Replace demo header auth with JWT bearer auth.
2. Move from in-memory EF provider to PostgreSQL.
3. Add scheduled publishing.
4. Add full moderation audit history.

## Risk Register

| Risk | Evidence | Impact | Suggested fix |
| --- | --- | --- | --- |
| Demo auth trusts headers | [CurrentUserMiddleware.cs](../server/BlogPlatform.Api/Features/Auth/CurrentUserMiddleware.cs) | Spoofed users | Replace with real auth provider |
| In-memory database | [Program.cs](../server/BlogPlatform.Api/Program.cs) | Not production persistence | Add PostgreSQL provider and migrations |
| No optimistic concurrency | [PostService.cs](../server/BlogPlatform.Api/Features/Posts/PostService.cs) | Editor race conditions | Add row version |
| Public comments lack rate limit | [CommentService.cs](../server/BlogPlatform.Api/Features/Comments/CommentService.cs) | Spam queue flood | Add rate limiter/moderation signals |

## Verification Notes

Created on 2026-07-04. I created only `apps/16-blog-platform-net` for this first one-at-a-time pass. No installs, builds, .NET commands, npm commands, or tests were run.
