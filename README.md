# Resident Evil Wiki

A wiki-style website for the Resident Evil franchise: an archive of **entries** (games, characters, locations, viruses, organizations), each with its own page (description, banner image, video, related entries), a story timeline, a photo gallery, a roulette, user accounts and an admin area.

Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core + SQLite**, **ASP.NET Core Identity** and Bootstrap with a dark red theme.

> This file is also a briefing for future AI chats. See [Notes for future chats](#notes-for-future-chats) first.
> It describes the project after the Day 3 changes (pagination, live search, related entries) are applied.

---

## Quick start

```bash
cd ResidentEvil            # the folder with ResidentEvil.csproj
dotnet restore
dotnet build
dotnet run                 # or F5 in Visual Studio (https://localhost:7052)
```

At startup `Program.cs`:
1. applies migrations (`Database.Migrate()`),
2. runs `ContentSeeder.Seed(db)` (entries) and `RelationSeeder.Seed(db)` (related-entry links),
3. creates the roles `Admin` and `User`,
4. creates the admin account from configuration (see below).

### Admin account (User Secrets, never committed)

Right-click the project in Visual Studio, **Manage User Secrets**, and add:

```json
{
  "AdminSeed": {
    "UserName": "your-admin-username",
    "Password": "at-least-6-characters"
  }
}
```

If the user already exists, it is only given the `Admin` role. In production use the environment variables `AdminSeed__UserName` and `AdminSeed__Password`.

### Migrations

```bash
dotnet ef migrations add <Name>      # check the generated file before running the site
```

Applied so far (after the initial ones): `AddEntryDescriptionAndImage`, `RemoveUnusedGamesTable`, `AddEntryIsFeatured`, `AddEntryVideoUrl`, `AddEntryRelations`.

---

## Features

### Public
- **Home**: featured entries as clickable cards (from the database).
- **Entries** (`/Home/Entries`): table of all entries with a **category dropdown** (options and counts come from `EntryCategories.All`), a **live name search**, and **pagination** (15 rows per page). Everything is done in the browser (`wwwroot/js/entries.js`). `?category=Character` deep links preselect the dropdown.
- **Entry page** (`/Home/Details/{id}`): the wiki template. Title, video (YouTube link or local file), description card, banner image, info card (type, platform, date) and a **Related entries** card grouped by category. Every entry uses this single page.
- **Related entries**: a link between two entries is stored once and shown on both pages (a character lists their games, a game lists its characters, places, viruses and organizations).
- **Sidebar search**: type in the box and suggestions appear (from `/Games/Search?term=`, script `wwwroot/js/live-search.js`); the GO button uses `/Home/SearchRedirect` and opens the first match.
- **Story** (`/Home/Story`): timeline of the main games with characters, summaries and "connects to" lines. Titles link to the entry whose **name matches exactly**.
- **Gallery** (`/Games/Gallery`): photos linked to entries.
- **Roulette** (`/Games/Roulette`): random pick among entries of category `Game`, links to its page.
- **Accounts**: register, login (return URL, lockout), logout, access denied page.
- **Profiles**: logged-in users create and edit their own profile (bio, favorite game, avatar URL).

### Admin (`Admin` role)
- Create, edit, delete entries (delete uses a Bootstrap modal and a POST). The Edit form also has a checklist to choose the **related entries**.
- Add, edit, delete gallery photos.
- Users page (`/Users`): list Identity users, toggle the Admin role, delete users. Blocked for the current account.

### Roles
| Role | Can do |
|---|---|
| Visitor | Browse everything public |
| User (assigned at registration) | Plus create/edit own profile |
| Admin | Plus all create/edit/delete and user management |

---

## Data model

**Entry** (`Models/Entry.cs`)

| Field | Notes |
|---|---|
| `Id`, `Name`, `Platform` | Platform doubles as "affiliation" for characters, and as the first-appearance game for locations, viruses and organizations |
| `ReleaseYear` (`DateTime`) | Shown as `dd MMM yyyy`; the name is historical |
| `Category` | One of `EntryCategories.All`: Game, Character, Location, Virus, Organization |
| `PageName` | Legacy. Always `Details` now (the controller fills it in). Still visible in the Edit form |
| `Description`, `ImageUrl`, `VideoUrl` | Nullable. `ImageUrl` is also the home card image and the video poster |
| `IsFeatured` | Shows the entry on the home page |

**EntryRelation** (`Models/EntryRelation.cs`): `EntryId`, `RelatedEntryId` (composite key, both foreign keys to `Entry`, cascade delete). One row per pair, with the smaller Id in `EntryId`; it is read in both directions.
**GalleryItem**: `Id`, `ImageUrl`, `Caption`, `EntryId` (+ `Entry` navigation).
**Profiles**: `Id`, `Bio`, `FavoriteGame`, `AvatarUrl`, `UsersId` (Identity user id).
Identity tables come from `IdentityDbContext<IdentityUser>`.

---

## Project structure

```
D:\ResidentEvil\                      <- Git repo root (.git, .gitignore, README.md, ResidentEvil.slnx)
└── ResidentEvil\                     <- the web project
    ├── Program.cs
    ├── Controllers\   Home, Games, Account, Profiles, Users
    ├── Models\        Entry, EntryRelation, EntryCategories, GalleryItem, Profiles, UserListItem, ErrorViewModel
    ├── Data\          ApplicationDbContext, ContentSeeder, RelationSeeder
    ├── Repositories\  RepositoryBase<T>, RepositoryWrapper (Entry, Profiles, GalleryItem)
    ├── Services\      EntryService, RelationService, AuthService (+ interfaces)
    ├── Views\         Home, Games, Account, Profiles, Users, Shared (_Layout)
    ├── Migrations\
    └── wwwroot\       css\style.css, js (entries.js, live-search.js, site.js), photos, videos, lib
```

Layers: Controller -> Service -> `IRepositoryWrapper` -> `ApplicationDbContext`. Exception: `RelationService` uses `ApplicationDbContext` directly. `ProfilesController` and `UsersController` use the wrapper / `UserManager` directly.
Dependency injection is set up in `Program.cs`: `IRepositoryWrapper`, `IEntryRepository`, `IEntryService`, `IRelationService`, `IAuthService`.

### Controllers and routes
| Area | Route | Access |
|---|---|---|
| Home | `/`, `/Home/Entries`, `/Home/Details/{id}`, `/Home/Story` | Everyone |
| Search | `/Home/SearchRedirect`, `/Games/Search?term=` (JSON: id, name, category) | Everyone |
| Gallery | `/Games/Gallery` | Everyone |
| Gallery admin | `/Games/AddPhoto`, `EditPhoto`, `DeletePhoto` | Admin |
| Roulette | `/Games/Roulette` | Everyone |
| Entry admin | `/Games/Create`, `Edit`, `Delete` (POST) | Admin |
| Account | `/Account/Register`, `Login`, `Logout`, `AccessDenied` | Everyone |
| Profile | `/Profiles/MyProfile`, `Create`, `Edit` | Logged in |
| Users | `/Users`, `ToggleAdmin`, `Delete` | Admin |

`/Games` redirects to `/Home/Entries`. `HomeController` also still has two legacy actions: `Gallery()` (empty view, the real gallery is under Games) and `CreateEntry` (POST, admin).

---

## Seed data

- `Data/ContentSeeder.cs`: about 34 entries (characters, locations, viruses, organizations). An entry is added only if no entry with the same `Name` exists. Nothing is featured and no images are set.
- `Data/RelationSeeder.cs`: starting links between games and everything else, matched by `Name`. Names it cannot find are printed to the console and skipped. It only adds missing pairs.
- Both run at every startup. If you delete an entry or a link on purpose it comes back, so remove the calls from `Program.cs` once the data is as you want it.

---

## Security measures
- `[Authorize(Roles = "Admin")]` on every create/edit/delete action and the Users controller.
- Global anti-forgery validation filter (`AutoValidateAntiforgeryToken`); all destructive actions are POST.
- Profile edits check ownership on the server and copy only Bio, FavoriteGame and AvatarUrl.
- Login: lockout after 5 failed attempts (5 minutes), password minimum 6 characters, return URL only for local URLs.
- Roulette and search data are serialized as JSON, not written raw into scripts. The sidebar suggestions are built with `textContent`, not HTML strings.
- Admin credentials live in User Secrets; `.db`, `bin`, `obj`, `.vs` are git-ignored.

---

## Notes for future chats

**Working style**
- The developer works alone, in Visual Studio, and commits with **GitHub Desktop**. Work is given as exact file edits (or full file replacements) plus a commit title and description after each step.
- The code has some Romanian comments; replies are in English.

**Decisions and gotchas**
- **Do not mix package versions.** The project targets `net10.0`: every `Microsoft.EntityFrameworkCore.*` and `Microsoft.AspNetCore.Identity.*` package must be `10.0.x`. Version 11 is incompatible. `Microsoft.VisualStudio.Web.CodeGeneration.Design` was removed on purpose.
- `System.Security.Cryptography.Pkcs` is pinned to `10.0.13`. The SQLitePCLRaw advisory `GHSA-2m69-gcr7-jv3q` is suppressed with `NuGetAuditSuppress` until EF Core ships a patched engine.
- **SQLite uses WAL.** The real data can be in `ResidentEvil.db-wal`. When backing up, stop the site and copy `.db`, `.db-wal` and `.db-shm` together.
- **Namespaces:** services stay in `ResidentEvil.Services` even if the file sits in a subfolder (an extra `Services.Interfaces` namespace broke the build once).
- **Edit forms save the whole entry.** Every field of `Entry` must be present in the Edit form (including `VideoUrl`, `Description`, `ImageUrl`, `IsFeatured`) or saving erases it. Related entries are saved separately and do not have this problem.
- **Categories live in one place:** `Models/EntryCategories.cs`. The Create and Edit dropdowns and the Entries filter read from it. A category missing from the dropdown makes the form show (and save) `Game`.
- Related-entry links are stored once per pair (smaller Id first) and shown on both entries. The Edit form saves them through `IRelationService.SetRelatedAsync`.
- The Entries page renders all rows and filters/pages them in the browser. Fine for a few hundred entries; move to server paging if the archive grows much larger.
- `GamesController` handles entries and gallery (the name is historical). Renaming it to `EntriesController` is a possible cleanup.
- Hand-written game pages were replaced by the generic Details template.
- Story links work only when an entry's **Name** equals the story item's key (for example `Resident Evil 4`, `Resident Evil: Code Veronica`).
- `ReleaseYear` is a `DateTime`; show it with `ToString("dd MMM yyyy")`.
- Razor views: use `asp-controller="Home" asp-action="Entries"` for "back to list" links, since `/Games` has no view of its own.
- Inline scripts in views cause false TypeScript errors in Visual Studio; keep scripts in `wwwroot/js` with `// @ts-nocheck`.

---

## Plan for the week

| Day | Focus | Status |
|---|---|---|
| 1 | Category dropdown, Entries filters and search, forms, favicon and logo | Done |
| 2 | Content: characters, locations, viruses, organizations (seeder) | Done |
| 3 | Pagination, live search, related entries, this README | Done |
| 4 | Links between pages inside descriptions, image upload for entries and gallery, better gallery | Next |
| 5 | Design polish, mobile layout, custom 404 and error pages | |
| 6 | Full test checklist, security review, updated functionality PDF, hosting if needed | |
| 7 | Buffer, final content, demo rehearsal | |

Open question: the deadline, and whether the site must be reachable online (this decides when to plan hosting: SQLite file, image storage, secrets).

---

## Backlog ideas
- Rename `GamesController` to `EntriesController`.
- Remove the legacy `PageName` column and its field in the Edit form.
- Move `RelationService` data access into the repository layer.
- Markdown content for descriptions.
- Separate cover image and banner image per entry.
- Keyboard navigation (arrow keys) in the sidebar suggestions.
- Hosting with a real domain (no `localhost:7052`).
