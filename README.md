# SafeUSA API: how to run it

SafeUSA keeps track of the things people own (cars, car seats, products) and warns them when one is recalled.

This guide takes you from the code in this zip to a running API you can try in Swagger. It takes about 15 minutes.

---

## 1. What you need

- **Visual Studio 2022** (17.8 or newer) with the **ASP.NET and web development** workload. This includes the .NET 8 SDK.
- **SQL Server**: the instance in `appsettings.json` is `MSI\POUYAN`. SQL Server Express or LocalDB also works (see step 4).
- **Optional:** the EF command-line tool, if you prefer the terminal to the Package Manager Console:
  ```
  dotnet tool install --global dotnet-ef --version 8.*
  ```

---

## 2. Put the code in place

1. **Back up first.** Commit your current code to git, or copy the solution folder somewhere safe.
2. **Close Visual Studio.**
3. Unzip `safeusa-complete.zip` and copy everything **into your solution folder** (the folder with `safeusa.sln`). Choose **Replace** when Windows asks.
4. **Delete the 8 old files** listed in `DELETE_THESE_FILES.txt`. The new code replaces them.
5. **Delete every `bin` and `obj` folder** in the solution. Old compiled files can cause strange errors.
6. Open `safeusa.sln` and choose **Build → Rebuild Solution**. You should see **0 errors**.

---

## 3. Secrets (JWT key, admin account, email password)

Secrets never go in `appsettings.json`, because that file is on GitHub. In development they go in **User Secrets**, which are stored on your PC outside the project.

> ⚠️ The old JWT key in `appsettings.json` was public on GitHub. Anyone who has it can create an admin token for your API. It has been removed from `appsettings.json`; create a new one below.

**Make a new random key.** Run this in PowerShell; it prints 64 random characters:
```powershell
$b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)
```

**Add the secrets.** In Visual Studio, right-click the **safeusa.api** project → **Manage User Secrets**, paste this, and fill in your values:
```json
{
  "appSetting": {
    "Token": "PASTE-THE-64-CHARACTER-KEY-HERE"
  },
  "SeedAdmin": {
    "Email": "admin@yourdomain.com",
    "Password": "ChooseAStrongPass1"
  }
}
```

- `appSetting:Token` is **required**. Without it the app stops at startup with a message saying so.
- `SeedAdmin` creates your first admin account the first time the app starts. The password needs 8+ characters, a digit, an uppercase and a lowercase letter.

**Or with the command line**, from the solution folder:
```
dotnet user-secrets init --project presentation/api/safeusa.api
dotnet user-secrets set "appSetting:Token" "PASTE-THE-KEY" --project presentation/api/safeusa.api
dotnet user-secrets set "SeedAdmin:Email" "admin@yourdomain.com" --project presentation/api/safeusa.api
dotnet user-secrets set "SeedAdmin:Password" "ChooseAStrongPass1" --project presentation/api/safeusa.api
```

---

## 4. Database

**Check the connection string** in `presentation/api/safeusa.api/appsettings.json`:
```json
"myconn": "server=MSI\\POUYAN; database=safeusadb;TrustServerCertificate=True;Trusted_Connection=True;MultipleActiveResultSets=true;"
```
If you use LocalDB instead, change `server=MSI\\POUYAN` to `server=(localdb)\\MSSQLLocalDB`.

**Bring the database up to date.** Open **Tools → NuGet Package Manager → Package Manager Console**, then:

1. Set **Default project** (the drop-down at the top of the console) to **safeusa.Persistence**.
2. Make sure **safeusa.api** is the startup project (right-click it → Set as Startup Project).
3. Run:
   ```
   Add-Migration syncModel
   ```
4. **Open the new migration file and read it.** It should only contain changes on `AspNetUserRoles` (removing `UserId1`) and a foreign key from `items` to `AspNetUsers`. If you already ran those changes earlier, the migration is **empty**, which is fine. If it wants to drop or create big tables, stop and check that the code from step 2 is all in place.
5. Run:
   ```
   Update-Database
   ```

EF may say *"An operation was scaffolded that may result in the loss of data"*. That's about removing the unused `UserId1` column, so it's expected.

**Or with the command line**, from the solution folder:
```
dotnet ef migrations add syncModel --project infrastructure/safeusa.Persistence --startup-project presentation/api/safeusa.api
dotnet ef database update --project infrastructure/safeusa.Persistence --startup-project presentation/api/safeusa.api
```

> If `Update-Database` fails with a foreign key error on `items`, the table has items whose `UserId` doesn't belong to any user (old test data). Delete those rows and run it again.

---

## 5. Run it

1. In the toolbar, pick the **http** profile, then press **F5**.
2. The browser opens **http://localhost:5175/swagger**.
3. In the **Output** window you should see:
   - `Created admin user admin@yourdomain.com.` (only the first time)
   - `Next recall sync at ... (UTC).`

The app also creates the **Admin** and **Customer** roles by itself.

---

## 6. Try it in Swagger

Click an endpoint → **Try it out** → paste the body → **Execute**.

In requests, enum fields are numbers. The ones used below are `category`: 1 = Vehicle, 2 = Car seat, 3 = Tire, 9 = Food, 10 = Medicine, 11 = Medical device, 12 = Vehicle equipment. `source`: 1 = NHTSA, 2 = CPSC, 3 = FDA, 4 = USDA FSIS. `riskLevel`: 3 = Serious. The resolve `action`: 2 = Fixed, 3 = Not my item.

### a. Register a customer
`POST /api/auth/register`
```json
{ "email": "ali@example.com", "password": "GoodPass1", "name": "Ali", "family": "Rezaei", "country": "US", "phoneNumber": "555-0100" }
```
Copy the `token` from the answer.

### b. Log in to Swagger
Click the **Authorize** 🔒 button at the top, paste the token (just the token, without the word *Bearer*), click **Authorize**, then **Close**. Swagger now sends the token with every request.

### c. Add a car
`POST /api/item`
```json
{ "category": 1, "name": "My Camry", "brand": "Toyota", "model": "Camry", "year": 2021 }
```
Answer: `"Item added. No recalls found."`

### d. Switch to the admin
`POST /api/auth/login` with the `SeedAdmin` email and password from step 3. Click **Authorize** again: first **Logout**, then paste the admin token.

### e. Add a recall that affects the car
`POST /api/recall`
```json
{
  "source": 1,
  "externalId": "24V-TEST-1",
  "category": 1,
  "title": "Air bag may not deploy",
  "description": "The occupant sensor may fail.",
  "hazard": "The air bag may not deploy, increasing the risk of injury.",
  "remedy": "Dealers will replace the sensor for free.",
  "riskLevel": 3,
  "recallDate": "2024-05-16",
  "sourceUrl": "https://www.nhtsa.gov/recalls",
  "products": [ { "brand": "Toyota", "model": "Camry", "yearFrom": 2020, "yearTo": 2022 } ]
}
```
Answer: `"Recall added. 1 item(s) affected."`, meaning matching found Ali's car.

### f. See it as the customer
Click **Authorize** again and use Ali's token. Then:
- `GET /api/recallMatch?status=Open`: Ali's open recall. Copy its `publicId`.
- `GET /api/recallMatch/{publicId}`: the details. This also marks it as seen.
- `POST /api/recallMatch/{publicId}/resolve` with `{ "action": 2, "fixedOn": "2026-12-01", "note": "Dealer did it" }`: marks it as fixed.
- `GET /api/item`: `openRecallCount` is back to 0.

### g. The email
Email isn't configured yet (`Email:Host` is empty), so the alert is **written to the Output window** instead of sent. Look for `EMAIL (not sent ...)`. The notification job checks every 5 minutes, and once right after the app starts. For testing, you can set `"IntervalMinutes": 1` in `appsettings.json`.

### h. Real NHTSA data (cars)
- `GET /api/recall/lookup?make=toyota&model=camry&year=2021` asks NHTSA live. Nothing is saved.
- `POST /api/recall/sync/nhtsa` (admin) imports NHTSA recalls for every car your users own and matches them.

### i. Real CPSC data (products: baby gear, toys, appliances, furniture...)
- `GET /api/recall/lookup/cpsc?upc=012345678905` (or `?model=NP-200`, or `?productName=crib`) asks CPSC live. Nothing is saved.
- `POST /api/recall/sync/cpsc` (admin) imports CPSC recalls published in the last 7 days and matches them. **The first time it goes back a whole year**, so it takes longer.
- CPSC recalls match items by **UPC** (barcode) and **model number**. Brand and model names aren't used, so for products, users should enter the barcode or the model number from the label.

### j. Real FDA data (food)
- `GET /api/recall/lookup/fda?text=peanut butter` asks FDA live (a brand, a product name, a company or a UPC, at least 3 letters). Nothing is saved.
- `POST /api/recall/sync/fda` (admin) imports FDA food recalls from the last 14 days and matches them. FDA publishes once a week, so 14 days is safe. **The first time it goes back a whole year.**
- To test it: add an item with `"category": 9` (Food) and the **barcode** from the package in `upc`, then run the sync.
- Food recalls match **only by UPC**. FDA writes the product as free text, and the app finds barcodes in it ("UPC 0 12345 67890 5"). Many FDA recalls have no barcode, only lot codes and dates. Those recalls are saved and shown in the recall list, but they can't be matched to items automatically.
- The app saves a 12-digit UPC and its 13-digit form (with a leading 0), so `012345678905` and `0012345678905` both match.
- Risk: FDA Class I = Serious, Class II = Moderate, Class III = Low.
- **API key (optional, free):** without a key FDA allows 1,000 requests per day, which is enough for the nightly food, drug and device syncs. For more, get a key at open.fda.gov → APIs → Authentication, and run `dotnet user-secrets set "OpenFda:ApiKey" "your-key"`.

### k. Real FDA data (medicines)
- `GET /api/recall/lookup/fda/drug?text=ibuprofen` asks FDA live (a medicine name, brand, company or NDC, at least 3 letters). Nothing is saved.
- `POST /api/recall/sync/fda/drug` (admin) imports FDA drug recalls from the last 14 days and matches them. **The first time it goes back a whole year** (food and drugs each have their own first time).
- To test it: add an item with `"category": 10` (Medicine) and **either**:
  - the **NDC** from the box in `modelNumber`, only the numbers and dashes, for example `50580-449-01` (not "NDC 50580-449-01"). 10 or 11 digits, with or without dashes, all work.
  - or the **barcode** in `upc`. A US medicine barcode is made from the NDC, so the app can match it even when FDA lists only the NDC.
- Medicines without an NDC or barcode can't be matched automatically, like food without a barcode.
- In the email, the recall advice says to talk to a doctor or pharmacist before stopping a prescription medicine.

### l. Real FDA data (medical devices)
- `GET /api/recall/lookup/fda/device?text=insulin pump` asks FDA live (a device name, company, model or catalog number, at least 3 letters). Nothing is saved.
- `POST /api/recall/sync/fda/device` (admin) imports FDA medical device recalls from the last 14 days and matches them. **The first time it goes back a whole year.**
- To test it: add an item with `"category": 11` (Medical device) and **either**:
  - the **model or catalog number** in `modelNumber`. On the label it is often after "REF", "Model" or "Cat. No.", for example `AB-100`.
  - or the **UDI barcode** in `upc` (12, 13 or 14 digits, often after "(01)" on the label).
- The app only reads numbers that come after words like "Model", "Catalog" or "REF". Lot and serial numbers are never used as model numbers, so they can't cause false alerts.
- Model numbers shorter than 4 characters are skipped, because they would match too many things.
- The recall advice says: talk to your doctor or the device company, and don't stop using a life-supporting device (like a pump) before that.

### m. Real USDA FSIS data (meat, poultry, eggs)
- `GET /api/recall/lookup/fsis?text=chicken sausage` searches USDA FSIS recalls (a brand, product, company or UPC, at least 3 letters). Nothing is saved.
- `POST /api/recall/sync/fsis` (admin) imports FSIS recalls and public health alerts published or changed in the last 14 days, and matches them. **The first time it goes back a whole year.**
- The FSIS API has no search and no date filter: it sends **every recall in one big download**. The app filters it. Lookups reuse the last download for 30 minutes.
- Only English recalls are saved (FSIS also publishes Spanish copies of the same recalls).
- To test it: add an item with `"category": 9` (Food) and the **barcode** in `upc`. Meat and poultry match **only by UPC**, like FDA food. Many FSIS recalls have no UPC; those are saved and shown, but not matched.
- The **establishment number** (for example `EST. P-1234`, inside the USDA mark of inspection on the package) is shown in the recall so users can check their package. It is not used for matching, because one plant makes many different products.
- Public health alerts (not official recalls) are saved too, with risk Moderate.
- **Note:** I couldn't reach the FSIS website from my test machine, so the field names (`field_recall_number`, `field_product_items`, ...) come from FSIS's published format and were not checked against a live answer. If the first real sync says `0 new`, open https://www.fsis.usda.gov/fsis/api/recall/v/1 in a browser and compare the names. FSIS may also block some automated requests; then the log shows `FSIS recall sync failed` with **403**.

### n. Real NHTSA data (tires, car seats and vehicle equipment)
- The NHTSA API only looks up vehicles. So for tires and car seats, the app downloads NHTSA's official **recall file** (`FLAT_RCL.zip` from static.nhtsa.gov). It has every NHTSA recall since 1966; the app keeps the tire, car seat and **vehicle equipment** recalls (lights, trailer hitches, jacks, motorcycle helmets, brake parts, ...). Vehicles come from the vehicle sync above.
- `POST /api/recall/sync/nhtsa/equipment` (admin) imports tire, car seat and equipment recalls from the last 14 days. **The first time it goes back 10 years**, because these products are used for many years. Each type has its own first time, and the answer shows the start date for each type.
- The file is big (tens of MB). It is saved to a temporary file during the import and deleted after. The import can take a minute or two.
- `GET /api/recall/lookup/nhtsa/campaign?number=24C001000` asks NHTSA live for one recall by its campaign number (it's on recall letters; works for cars too). Nothing is saved.
- To see saved ones: `GET /api/recall?category=CarSeat`, `?category=Tire` or `?category=Equipment`.
- For equipment, add the item with `"category": 12` (Vehicle equipment).
- **How matching works:**
  - Car seat or equipment with the **model / part number** from its label in `modelNumber` → **confirmed** match (if NHTSA lists the part number).
  - Car seat, tire or equipment with **brand + model name** (for example `"brand": "Graco", "model": "SnugRide 35"`) → **possibly affected**. The user should check the label.
  - Add the **date of manufacture** (`manufactureDate`, from the car seat label, or from the tire DOT code) so items made outside the recalled production dates are **not** matched. Without a date, the app warns anyway: better a warning than a missed recall.
- **Note:** I couldn't reach static.nhtsa.gov from my test machine, so I tested with a fake file in NHTSA's published column layout (RCL.txt). If NHTSA moves the file, set the new address in `NhtsaEquipment:FileUrl`.

All seven syncs run by themselves every night at 03:00 New York time: NHTSA vehicles, NHTSA tires / car seats / equipment, CPSC, FDA food, FDA drugs, FDA devices, USDA FSIS. If one government site is down, the others still run.

---

## 7. All endpoints

| Endpoint | Who |
|---|---|
| `POST api/auth/register`, `POST api/auth/login` | anyone |
| `GET/PUT api/auth/me`, `POST api/auth/change-password` | logged in |
| `POST api/auth/assign-role` `{ "userId": 5, "roleName": "Admin" }` | admin |
| `GET/POST api/item`, `GET/PUT/DELETE api/item/{publicId}` | logged in (own items only) |
| `GET api/recall`, `GET api/recall/{publicId}`, `GET api/recall/lookup`, `GET api/recall/lookup/nhtsa/campaign?number=…` | logged in |
| `GET api/recall/lookup/cpsc?upc=…` / `?model=…` / `?productName=…` | logged in |
| `GET api/recall/lookup/fda?text=…` (food), `GET api/recall/lookup/fda/drug?text=…` (medicines), `GET api/recall/lookup/fda/device?text=…` (devices), `GET api/recall/lookup/fsis?text=…` (meat, poultry) | logged in |
| `POST api/recall`, `POST api/recall/{publicId}/match`, `POST api/recall/sync/nhtsa`, `POST api/recall/sync/nhtsa/equipment`, `POST api/recall/sync/cpsc`, `POST api/recall/sync/fda`, `POST api/recall/sync/fda/drug`, `POST api/recall/sync/fda/device`, `POST api/recall/sync/fsis` | admin |
| `GET api/recallMatch`, `GET api/recallMatch/{publicId}` | logged in (own matches only) |
| `POST api/recallMatch/{publicId}/resolve`, `/reopen`, `/remind` | logged in |

---

## 8. Settings (`appsettings.json`)

| Setting | Default | What it does |
|---|---|---|
| `appSetting:Token` | (User Secrets) | JWT signing key, at least 32 characters (64 recommended) |
| `appSetting:TokenDays` | 7 | how long a login lasts |
| `RateLimit:AuthPerMinute` | 10 | login/register tries per minute per IP address |
| `RecallSync:Enabled` / `RunAt` / `TimeZoneId` | true / 03:00 / America/New_York | the nightly NHTSA (vehicles, tires, car seats, equipment) + CPSC + FDA (food, drugs, devices) + USDA FSIS import |
| `RecallSync:RunOnStartup` | false | also import once when the app starts (for testing) |
| `Notifications:Enabled` / `IntervalMinutes` | true / 5 | the alert and reminder emails |
| `Notifications:AppBaseUrl` | http://localhost:5175 | address used for the "See details" link in emails |
| `Email:Host`, `Port`, `UserName`, `FromAddress` | empty | your SMTP server. Empty = only write emails to the log |
| `Email:Password` | (User Secrets) | SMTP password |
| `SeedAdmin:Email` / `Password` | (User Secrets) | first admin account |
| `NhtsaEquipment:FileUrl` | empty = `https://static.nhtsa.gov/odi/ffdd/rcl/FLAT_RCL.zip` | where to download NHTSA's tire, car seat and equipment recall file |
| `OpenFda:ApiKey` | empty (User Secrets) | optional FDA key, for more than 1,000 requests a day |

**To send real email with Gmail:** set `Host` to `smtp.gmail.com`, `Port` to `587`, `UserName` and `FromAddress` to your Gmail address, and put a Gmail **App Password** (Google Account → Security → App passwords) in User Secrets as `Email:Password`.

---

## 9. Problems and fixes

| You see | Do this |
|---|---|
| `appSetting:Token is missing or shorter than 32 characters` | Step 3: set the key in User Secrets. |
| `A network-related or instance-specific error ... SQL Server` | SQL Server isn't running or the server name is wrong. Check the connection string (step 4). |
| `Your target project ... doesn't match your migrations assembly` | In the Package Manager Console, set **Default project** to **safeusa.Persistence**. |
| `The entity type 'MatchResolution' requires a primary key` | An old `safeusaDB.cs` is still in use. Copy the one from the zip and rebuild. |
| **401** on every request | Click **Authorize** and paste a token. Tokens expire after 7 days, so log in again. |
| **403** | You need the Admin role. After a role change, log in again to get a new token. |
| **429** | Too many login tries in one minute. Wait a minute. |
| `Too many failed attempts` | 5 wrong passwords lock the account for 5 minutes. |
| `Email or password is incorrect` for the admin | Check the `SeedAdmin` secrets. The admin is only created if that email doesn't exist yet. |
| `FDA recall sync failed` with **429** in the log | FDA's daily limit is used up. Add a free `OpenFda:ApiKey`, or wait until tomorrow. |
| `FSIS recall sync failed` with **403** | The FSIS site blocked the request. Try again later, or from another server. |
| No `EMAIL` lines in the log | Wait for the next run (5 minutes), and check that the user is active and has an email address. |

---

## 10. Before putting it on a real server

- **Secrets:** set `appSetting__Token`, `Email__Password` and `SeedAdmin__*` as **environment variables** on the server (User Secrets only work in development). Note the double underscore `__`.
- **HTTPS:** only serve the API over HTTPS, because tokens and passwords travel in every request.
- **IIS:** set the app pool to **AlwaysRunning** with **Idle Timeout = 0**, or the nightly job and the email job stop while the site sleeps.
- **Email:** for real users, use SendGrid, Mailgun or Amazon SES instead of Gmail (Gmail limits how many emails you can send per day).
- **`.gitignore`:** add one (`dotnet new gitignore`) and remove `bin/`, `obj/` and `.vs/` from git.
