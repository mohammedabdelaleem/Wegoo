# Wegoo — Git Ignore Configuration Report

_23 Dec 2026 · branch `main` (HEAD `cc6a5a0`) · nothing staged, committed or pushed_

## Summary

The root `.gitignore` keeps the standard Visual Studio template unchanged (lines 1–362) and gains an organized **Wegoo project rules** section (lines 364–451).

After the change:
- runtime uploads (Posts, Stories, registration previews and GUID-named profile pictures) are ignored;
- environment and secret files are ignored;
- internal documentation stays local;
- source code, configuration, vendored libraries, static site assets and public documentation stay visible to Git.

`git status --short` went from **58 entries to 17**. The 42 untracked demo images no longer appear, and `.gitignore` is now shown as modified.

No file was staged, deleted, moved or restored. No application code or database was touched. No `.gitkeep` file was created (see §4).

---

## 1. What was inspected

| Item | Finding |
|---|---|
| Root `.gitignore` | Standard Visual Studio template, 362 lines, CRLF line endings, no project-specific rules |
| Nested `.gitignore` files | None |
| Initial `git status --short` | 58 entries: 3 modified (`_Stories.cshtml`, `story.js`, `README.md`), 12 deleted (tracked story images), 42 untracked images (17 Posts + 25 Stories), `docs/` untracked |
| Already ignored before the change | `.vs/`, `*.csproj.user`, all `bin/` and `obj/` folders, and only the `*.log` files inside `docs/testing/scripts/chrome-profile/`. The rest of that browser profile, including its cookie database, was **not** ignored |
| Upload code | `FileService.UploadImageAsync` writes to `wwwroot/Uploads/<folder>/` with a `Guid.CreateVersion7()` file name, and **creates the folder if it is missing** |
| Upload folders used at runtime | `Posts` (PostService), `Stories` (StoryController), `Users` (profile pictures: AuthController, AccountController), `Temp` (registration preview: AuthController) |
| Static asset folders | `Uploads/Website` (404 page art), `Uploads/auth` (login carousel), `Uploads/images`, plus named defaults in `Uploads/Users` (`profile.jpg`, `x.png`, `admin.png`, `1.jpg`–`15.jpg`, …) referenced by views and the `Init` migration |
| Seed data | The `Init` migration seeds posts that reference `Uploads/Posts/1.jpg`–`4.jpg`, so those four files are needed by a fresh clone |
| `dist/` folders | Vendored client libraries live in `wwwroot/lib/**/dist` and `wwwroot/Admin/vendors/summernote/dist` and are served at runtime, so a global `dist/` rule would be wrong |
| `appsettings.json`, `appsettings.Development.json` | Checked without printing values. All secret fields (OAuth client secrets, mail password) are **empty**, and the connection string uses local Windows authentication. They stay tracked |
| Other tracked secret-like files (`*.env`, `*.pfx`, `*.pem`, `*.key`, `secrets.json`, `*.bak`, …) | None |

### Upload folders: tracked vs untracked (before the change)

| Folder | On disk | Tracked | Untracked | Tracked but deleted locally | Decision |
|---|---:|---:|---:|---:|---|
| `Uploads/Posts` | 78 | 61 | 17 | 0 | Ignore (runtime) |
| `Uploads/Stories` | 25 | 12 | 25 | 12 | Ignore (runtime) |
| `Uploads/Temp` | 3 | 3 | 0 | 0 | Ignore (runtime registration previews) |
| `Uploads/Users` | 29 | 29 | 0 | 0 | Ignore **GUID-named uploads only**; named defaults stay visible |
| `Uploads/Website`, `auth`, `images` | 5 / 11 / 20 | all | 0 | 0 | Keep: static site assets |

## 2. Existing rules reviewed and kept

The template already covers most of the requested .NET, IDE and logging rules. None of them were changed or duplicated:

- **Build output:** `[Bb]in/`, `[Oo]bj/`, `[Dd]ebug/`, `[Rr]elease/`, `publish/`, `artifacts/`
- **Tests and benchmarks:** `[Tt]est[Rr]esult*/`, `BenchmarkDotNet.Artifacts/`
- **Visual Studio:** `.vs/`, `*.user`, `*.suo`, `*.userosscache`, `*.sln.docstates`, `*.[Cc]ache`
- **ReSharper:** `_ReSharper*/`, `*.DotSettings.user`
- **Node, logs and temporary files:** `node_modules/`, `*.log`, `[Ll]og/`, `[Ll]ogs/`, `*.tmp`
- **Publishing and keys:** `*.pfx`, `*.publishsettings`, `*.pubxml`
- **Database files:** `*.mdf`, `*.ldf`

The template contains **no** rule matching `*.sql`, so migration and database scripts stay visible.

## 3. New rules added (`.gitignore` lines 364–451)

| Section | Rules |
|---|---|
| IDE / editor | `.idea/`, `*.sln.iml`, `.vscode/`, `.claude/settings.local.json` |
| OS files | `Thumbs.db`, `ehthumbs.db`, `[Dd]esktop.ini`, `$RECYCLE.BIN/`, `.DS_Store` |
| Node / frontend | `/dist/` (repository root only, see §1), `coverage/`, `.npm/`, `.eslintcache`, `npm-debug.log*`, `yarn-debug.log*`, `yarn-error.log*`, `pnpm-debug.log*` |
| Runtime uploads | `Circle.Web/wwwroot/Uploads/Posts/**`, `…/Stories/**`, `…/Temp/**`, each with a `!…/.gitkeep` exception; `Circle.Web/wwwroot/Uploads/Users/????????-????-????-????-????????????.*` (GUID-named profile pictures only) |
| Environment and secrets | `.env`, `.env.*`, `*.env`, `!.env.example`, `appsettings.Local.json`, `appsettings.*.Local.json`, `appsettings.Development.local.json`, `secrets.json`, `*.pem`, `*.key`, `*.p12` |
| Logs and diagnostics | `*.bak`, `*.old`, `*.orig`, `*.swp`, `*.dmp`, `*.nettrace`, `*.gcdump`, `*.diagsession` |
| Internal documentation | see §6 |

## 4. `.gitkeep` decision

None were created, because none are needed. `FileService` calls `Directory.CreateDirectory` before saving, so a fresh clone works without the upload folders. The `!…/.gitkeep` exceptions are in place, so a `.gitkeep` can be added later without changing the rules.

## 5. Important files intentionally preserved

- **All application source:** `*.cs`, `*.cshtml`, `wwwroot/js`, `wwwroot/css`, migrations, `Program.cs`.
- **Configuration:** `appsettings.json`, `appsettings.Development.json`, `.env.example` (if one is added).
- **Vendored client libraries:** `wwwroot/lib/**` (including `dist/`) and `wwwroot/Admin/vendors/**`.
- **Static images:**
  - `Uploads/Website`, `Uploads/auth`, `Uploads/images`;
  - the named defaults in `Uploads/Users`;
  - the seeded `Uploads/Posts/1.jpg`–`4.jpg`, which are already tracked.
- **Public documentation:**
  - `README.md`;
  - `docs/architecture/SYSTEM_ARCHITECTURE.md`, `DATABASE_DESIGN.md` and `NOTIFICATION_FLOW.md`;
  - all 18 images in `docs/screenshots/` (every image the README links to);
  - `docs/testing/Wegoo_Demo_Guide.md`, `Wegoo_Data_Seeding_Report.md`, `Stories_Ordering_Fix_Report.md` and `Wegoo_Interactive_Demo_Report.md`;
  - this report.

## 6. Documentation kept local (ignored)

| Path | Reason |
|---|---|
| `docs/architecture/SECURITY_REVIEW.md` | Internal security review |
| `docs/session-reports/` | Internal handover notes; they summarize security review findings |
| `docs/testing/Wegoo_Environment_Analysis.md` | Contains internal defect notes, some of them security-related |
| `docs/testing/Wegoo_Feature_Verification_Report.md` | Contains internal defect notes, some of them security-related |
| `docs/testing/demo-data-manifest.json` | Raw test manifest with internal probe results |
| `docs/testing/screenshots/` | Unsanitized originals. The public, sanitized copies are in `docs/screenshots/` |
| `docs/testing/scripts/` | Local test tooling: machine-specific paths and run logs, plus a headless-browser profile (`chrome-profile/`, about 117 MB) whose cookie store holds local sign-in cookies |

Only file names and line counts were inspected. No secret value was printed or copied into this report.

## 7. Already-tracked uploads (still need a separate decision)

A `.gitignore` rule does not affect files that are already tracked. These stay tracked until they are removed from the index:

| Folder | Tracked files | Recommendation |
|---|---:|---|
| `Uploads/Posts` | 61 = 56 GUID-named uploads + `1.jpg`–`4.jpg` + `x.png` | Stop tracking the **56 GUID-named** files. **Keep** `1.jpg`–`4.jpg`, which the `Init` seed data needs. `x.png` is not referenced by code: your call |
| `Uploads/Stories` | 12, all **already deleted locally** | Stop tracking (records the deletion; nothing on disk changes) |
| `Uploads/Temp` | 3 | Stop tracking (registration previews) |
| `Uploads/Users` | 5 GUID-named uploads (of 29) | Optional. They are uploaded avatars, not defaults |

### Commands this would take (not run; for your review)

```bash
# Remove from the index only (--cached); the files stay on disk.
git rm --cached -- $(git ls-files Circle.Web/wwwroot/Uploads/Posts | grep -E '/[0-9a-f]{8}-[0-9a-f]{4}-')
git rm --cached -- $(git ls-files Circle.Web/wwwroot/Uploads/Stories)
git rm --cached -- $(git ls-files Circle.Web/wwwroot/Uploads/Temp)
# optional:
git rm --cached -- $(git ls-files Circle.Web/wwwroot/Uploads/Users | grep -E '/[0-9a-f]{8}-[0-9a-f]{4}-')
git status --short     # check the staged deletions before committing
```

Before you run these, note:
- `--cached` keeps your local files. However, anyone who **pulls** that commit later will have those files deleted from their working copy, because Git treats them as removed.
- The images stay in the existing Git history. Removing them from history would need a history rewrite, which is not recommended or requested here.

## 8. Verification (actual results)

`git check-ignore -v --no-index <path>`, with the matching rule shown:

| Path | Result |
|---|---|
| `Uploads/Posts/01a29f0b-a312-…jpg`, `…/01a29f0b-b752-…png` (untracked demo images) | Ignored, `.gitignore:401` `Uploads/Posts/**` |
| `Uploads/Stories/01a29f0c-8ef4-…jpg`, `…/01a29f1c-1efa-…jpg` (untracked) | Ignored, `.gitignore:403` |
| `Uploads/Temp/new-preview.jpg` | Ignored, `:406` |
| `Uploads/Users/01a2aaaa-0000-7000-8000-000000000000.jpg` (GUID name) | Ignored, `:410` |
| `docs/architecture/SECURITY_REVIEW.md` | Ignored, `:440` |
| `docs/session-reports/…`, `…Environment_Analysis.md`, `…Feature_Verification_Report.md`, `demo-data-manifest.json` | Ignored, `:441` / `:443` / `:444` / `:446` |
| `docs/testing/screenshots/…`, `docs/testing/scripts/lib.mjs`, `…/chrome-profile/Default/Network/Cookies` | Ignored, `:448` / `:451` |
| `.env`, `.env.production`, `local.env`, `appsettings.Local.json`, `appsettings.Development.local.json`, `secrets.json`, `*.pem`, `*.key` | Ignored, lines 415–423 |
| `backup.bak`, `notes.old`, `crash.dmp`, `logs/…`, `.idea/…`, `Thumbs.db`, `dist/x.js` (root) | Ignored |

Paths confirmed **not** ignored (`git check-ignore -q` exits 1):
- **Source and configuration:** `README.md`, `Program.cs`, `_Stories.cshtml`, `story.js`, `FileService.cs`, the `Init` migration, `appsettings.json`, `appsettings.Development.json`, `.env.example`, and a sample `db/scripts/seed.sql`.
- **Vendored libraries:** `wwwroot/lib/jquery/dist/jquery.min.js`, `Admin/vendors/summernote/dist/summernote.js`.
- **Static images:** `Uploads/Users/profile.jpg`, `x.png`, `1.jpg`, `admin.png`, `Uploads/Website/logo.png`, `Uploads/auth/1.jpg`, `Uploads/images/notfound.jpg`.
- **`.gitkeep` paths:** `Uploads/Posts/.gitkeep`, `Stories/.gitkeep`, `Temp/.gitkeep`.
- **Public documentation:** the three public architecture docs, `docs/screenshots/*`, the four public testing reports, and this report.
- **README links:** every `docs/…` file the README links to exists and is not ignored.

Note: `check-ignore -v` also prints a path whose last matching rule is a `!` negation (for example `!.env.example`). The exit-code check above confirms those paths are not ignored.

Other checks:
- `.gitignore` has 451 lines, all CRLF, and the original 362-line template is byte-identical.
- `git diff --cached` is empty and HEAD is unchanged (`cc6a5a0`).

## 9. Final Git status

```text
 M .gitignore
 M Circle.Web/Views/Shared/_Stories.cshtml
 D Circle.Web/wwwroot/Uploads/Stories/<12 tracked story images, deleted before this task>
 M Circle.Web/wwwroot/js/story.js
 M README.md
?? docs/
```

| | Before | After |
|---|---:|---|
| Entries | 58 | 17 |
| Removed from the list | — | 17 untracked Posts images and 25 untracked Stories images (still on disk, now ignored) |
| Added to the list | — | ` M .gitignore` |
| Unchanged | — | the 3 modified files, the 12 deleted story images, `docs/` |

Inside `docs/`, Git now offers only the public files:
- 3 architecture docs;
- 18 public screenshots;
- 4 testing reports;
- this report.

## 10. Remaining risks

1. **Browser profile with cookies on disk.** `docs/testing/scripts/chrome-profile/` is now ignored but still exists in the working tree. Deleting that folder locally is recommended; it is only a test artifact. It was not deleted here, because this task excludes deletions.
2. **Tracked uploads** (§7) stay in the repository until you remove them from the index.
3. **Broken references on GitHub.** Some public reports mention files that are now kept local:
   - `Wegoo_Demo_Guide.md` and `Wegoo_Data_Seeding_Report.md` mention the manifest and/or `scripts/`;
   - `Stories_Ordering_Fix_Report.md` mentions `docs/testing/screenshots`;
   - `Wegoo_Interactive_Demo_Report.md` mentions `scripts/`, `session-reports` and `testing/screenshots`.

   The Interactive Demo Report also has one line that refers to the internal security review (§8 of that report, "Trash icon on every comment"). Consider rewording it before publishing.
4. **The ignore list itself is public.** `.gitignore` names the internal documents, which shows that they exist. If you prefer, the documentation lines (438–451) can move to `.git/info/exclude`, which is never committed, at the cost of protecting only this clone.
5. **`git add -f` overrides ignore rules.** Review `git status` before each commit.
6. **Local paths in public docs.** The Demo Guide and the Data Seeding Report mention a local path to the demo credentials file and a local download folder. They contain no secrets, but they do show the machine's user name.
7. **Broad patterns.** `*.key` and `*.env` would also hide a legitimate file with those extensions. None exists today.
