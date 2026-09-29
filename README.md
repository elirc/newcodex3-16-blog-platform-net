# 16. Multi-User Blog Platform - .NET + React Clone

This is the C#/.NET + React clone of `apps/16-blog-platform`.

It mirrors the same learning goals:

- Registration/session boundary represented through request headers for scaffold simplicity.
- Author/editor/admin role checks.
- Draft -> review -> approval -> published editorial workflow.
- Comment moderation queue.
- Per-author public pages.
- Realistic seed data.

Nothing here needs to be installed or run. The project is meant to be read as a production-style learning scaffold.

## Shape

- `server/BlogPlatform.Api` - ASP.NET Core minimal API with EF Core-style domain modeling.
- `client` - React + TypeScript editorial console.
- `docs/upskill.md` - code-anchored guide for learning and interview prep.
