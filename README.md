# Light Store — CPIS-358 Assignment 3

Light Store is a gaming hardware shop website built for CPIS-358 (Internet Applications &
Web Programming). Assignment 1 and 2 produced the static HTML/CSS/JavaScript website.
Assignment 3 keeps that website and adds a working **ASP.NET Core 8** layer on top of it:
server-side form processing, full **CRUD** on a **SQLite** database, **cookies** and
**sessions**.

## Run the project

```powershell
dotnet restore
dotnet run
```

Then open <http://localhost:8130>.

The SQLite file (`lightstore.db`) is created and seeded automatically on the first run:
9 products and one demo account.

| Account | Email | Password |
| --- | --- | --- |
| Demo student | `demo@lightstore.sa` | `Light1234` |

## Pages

| Page | URL | Technology |
| --- | --- | --- |
| Home | `/index.html` | Static HTML + shared CSS/JS |
| Shop | `/products.html` | Static HTML + JS filter/search/sort |
| About us + contact form | `/about.html` | Razor Page — INSERT into `Messages` |
| Log in | `/login.html` | Razor Page — session + remember-me cookie |
| Sign up | `/signup.html` | Razor Page — INSERT into `Users` |
| My account | `/account` | Session values, cookies and DB counters |
| Products admin | `/admin/products` | CRUD + search on the `Products` table |
| Log out | `/logout` | Clears the session and the remember-me cookie |
| Session status API | `/api/status` | JSON used by the badge on every page |

## Assignment 3 rubric mapping

* **Receiving and processing data from forms (1.0)** — sign-up, log-in and contact forms are
  posted to Razor Pages, validated again on the server, processed (hash password, check the
  account, store the message) and answered with a success or error message.
* **CRUD (2.0)** — `/admin/products` lists products (retrieve), searches by name/category,
  inserts new rows, updates a selected row and deletes rows. All writes require a signed-in
  session. Data lives in `lightstore.db` through Entity Framework Core.
* **Cookies (1.5)** — `light_user` (30-day "keep me signed in"), `light_theme` (light/dark
  preference set on the account page) and `light_last_visit` (last account visit timestamp);
  the account page lists every cookie the browser sends back.
* **Sessions (1.5)** — the signed-in user, a page-view counter and the id of the current
  session are stored server-side; the admin page is protected by the session, and the
  `/api/status` endpoint feeds the live "session active / guest session" badge in the header.

## Project structure

```
LightStoreAspNet.csproj     ASP.NET Core 8 web project
Program.cs                  services, session, cookie middleware, /api/status
appsettings.json            SQLite connection + port 8130
Data/                       EF Core DbContext and first-run seeder
Models/                     Product, UserAccount, ContactMessage
Security/                   PBKDF2-SHA256 password hasher
Pages/                      Razor Pages (login, signup, about, account, admin, logout)
wwwroot/                    the Assignment 1/2 website: HTML, css/, js/, assets/
```

The report for the assignment is submitted separately as a DOCX file.
