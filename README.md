# Page & Palette

A personal aesthetic dashboard and relational database built with **Blazor Web App (.NET 10)**, **Tailwind CSS**, and **Supabase (PostgreSQL)**. **Page & Palette** lets users track the e-books they read (by chapters), the stories they write (by word count), their custom-decorated book covers, and the soundtracks behind every creative session.

---

## Core Features

### 1. Account-Based Studio
- User registration and sign-in powered by **ASP.NET Core Identity**.
- Each account has its own private library, reading/writing sessions, uploaded covers, custom stickers, analytics, and receipts.
- Shared premade hand-drawn SVG stamps and starter mood tags are automatically seeded on startup.

### 2. Library & Stories + Cover & Border Studio
- Manage both **E-Books** (tracked by chapters) and **Story Drafts** (tracked by word goal).
- **Interactive Cover & Border Studio (HTML5 Canvas):**
  - Upload an e-book cover image or start from a blank canvas with a white border frame.
  - Paint custom border designs or doodle directly over the cover using brush, color picker, size slider, eraser, and undo tools.
  - Place, drag, and resize premade SVG stamps or upload your own custom stickers.
  - Composite cover art and custom stickers are stored directly in PostgreSQL (`MediaFiles`) and served via `/media/{id}`.
- **Quick Progress Updater:** Update your current chapter or word count directly from any project card.

### 3. Manual Vibe & Soundtrack Session Logger
- Log individual reading or writing sessions with duration, chapters read / words written (with optional auto-sync to the project's progress bar), and journal notes.
- Rate each session on **1–5 scales** for **Pacing**, **Atmosphere** (*Cozy → Dark*), and **Emotional Weight**.
- Attach custom or starter **Mood Tags** (e.g., `#cozy`, `#rainy-day`, `#late-night`).
- **Soundtrack Link Auto-Fill:** Paste a **Spotify**, **YouTube / YouTube Music**, or **Apple Music** link to automatically detect the platform and fetch the title, artist/creator, and suggested genre.

### 4. Vibe & Soundtrack Insights
- Executes **raw PostgreSQL aggregation queries** via EF Core (`Database.SqlQuery<T>`) to correlate reading/writing output with music genres and playlists.
- Displays **Chapters/Hour** and **Words/Hour** rankings, top soundtrack leaderboards, genre vibe averages, and **interactive Chart.js visualizations** for creative habits over time.

### 5. Printable & Shareable Reading Receipts
- Generates a **Receiptify-style** summary card stamped with the project title, author, status, star rating, progress, average pace, ASCII vibe bars, top soundtracks, mood tags, custom cover artwork, and barcode.
- Switch between **Thermal White**, **Misty Sage**, and **Midnight Pine** paper styles.
- Export as a high-resolution **PNG** (`html-to-image`) or print directly (`window.print()`).

---

## Tech Stack

- **Framework:** .NET 10 — Blazor Web App (Interactive Server + Static SSR for Auth)
- **Styling:** Tailwind CSS v4 (`@tailwindcss/cli`)
- **Database & ORM:** Supabase PostgreSQL + Entity Framework Core 10 (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- **Authentication:** ASP.NET Core Identity (`IdentityDbContext<ApplicationUser>`)
- **Client-Side Tools:** HTML5 Canvas (`coverStudio.js`), Chart.js (`insightsCharts.js`), `html-to-image` (`receiptGenerator.js`)

---

## Project Structure

```text
PageAndPalette/
├── Components/
│   ├── Layout/         # MainLayout, AuthLayout, NavMenu
│   ├── Pages/          # Home, Library, Sessions, Insights, Receipts, Login, Register
│   └── Shared/         # AppIcon (SVG icons), RedirectToLogin
├── Data/               # AppDbContext, AppDbContextFactory, DbSeeder
├── Migrations/         # EF Core PostgreSQL migrations
├── Models/             # CreativeProject, CreativeSession, Soundtrack, MoodTag, VisualAsset, MediaFile, ApplicationUser
├── Services/           # SoundtrackMetadataService (Spotify/YouTube/Apple Music link auto-fill)
├── Styles/             # Tailwind CSS source (app.css)
└── wwwroot/
    ├── css/            # Compiled Tailwind output
    ├── images/         # Starter SVG stamps and frames
    └── js/             # coverStudio.js, insightsCharts.js, receiptGenerator.js
```

---

## Getting Started (Local Setup)

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js](https://nodejs.org/) (includes `npm`)
- EF Core CLI tool:
  ```bash
  dotnet tool install --global dotnet-ef --version 10.0.15
  ```
- A **Supabase** PostgreSQL database (use the **Session pooler** connection string on port `5432` for IPv4 compatibility).

### 1. Clone the Repository
```bash
git clone <your-repo-url>
cd PageAndPalette
```

### 2. Configure the Database Connection
In `appsettings.json`, ensure your `ConnectionStrings:DefaultConnection` points to your Supabase PostgreSQL instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_POOLER_HOST;Port=5432;Database=postgres;Username=postgres.YOUR_PROJECT_REF;Password=YOUR_DB_PASSWORD;SSL Mode=Require;"
  }
}
```

### 3. Install Frontend Packages
```bash
npm install
```

### 4. Apply Database Migrations
Push the schema and Identity tables to PostgreSQL:
```bash
dotnet ef database update
```
*(Starter stamps and mood tags will automatically seed on first app launch.)*

### 5. Run the Application
Start both **Tailwind CSS watch** and **`dotnet watch`** together with one command:
```bash
npm run dev
```

*(Alternatively, build CSS once with `npm run css:build` and run the app with `dotnet run`.)*

Open the local URL printed in the terminal (e.g., `https://localhost:xxxx`), click **Create an account** on the login screen, and start exploring!