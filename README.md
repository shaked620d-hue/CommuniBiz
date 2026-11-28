# CommuniBiz — עסקים בקהילה

פלטפורמת אינדקס עסקים והמלצות קהילתיות, מבוססת **.NET 8** ו-**Entity Framework Core** מול **SQL Server** (`CommunityBizDB`).

## מבנה הפתרון (Solution)

* **`CommuniBiz`** — פרויקט Web API (הגדרות שירותים ב-`Program.cs`, `appsettings.json` ו-`Controllers`).
* **`DAL`** — שכבת הגישה לנתונים הכוללת את `CommunityBizDbContext`, מודלי הישויות בתיקיית `Models` ומיגרציות EF Core בתיקיית `Migrations`.
* **`docs/diagram.png`** — תרשים סכימת בסיס הנתונים (ERD).

## ישויות וקשרי גומלין (`CommunityBizDB`)

* **`User`** — פרטי משתמש (`Id`, `Name`, `Email`, `Password`, `Phone`, `Address`, `BirthDate`, `ImageUrl`) וקשרי עסקים והמלצות.
* **`Category`** — קטגוריות עסקים (`Id`, `Name`).
* **`Business`** — פרטי עסק (`Id`, `BusinessName`, `Description`, `Phone`, `Address`) מקושר ל-`Category` ול-`User` (בעל העסק), וכולל אוסף `Recommendations`.
* **`Recommendation`** — המלצה על עסק (`Id`, `Content`, `ExecutionDate`, `RecommendationDate`, `Rating` מטיפוס `SatisfactionLevel` עם ערכים `4`, `5`, `6`, וציוני `QualityScore`, `AvailabilityScore`, `PriceScore`, `CourtesyScore`, `ReliabilityScore` בטווח `1–10`), מקושרת ל-`Business` ול-`Recommender` (`User`).
* **`RecommendationImage`** — תמונות מצורפות להמלצה (`Id`, `Path`, `RecommendationId`).

## החלטות ארכיטקטוניות עיקריות

* **מניעת Multiple Cascade Paths ב-SQL Server:** ב-`CommunityBizDbContext.OnModelCreating` הוגדר `DeleteBehavior.Restrict` על קשרי הגומלין מול `User` (`Business.User` ו-`Recommendation.Recommender`).
* **מניעת לולאות מעגליות ב-JSON:** נוספו תגיות `[JsonIgnore]` על מאפייני ניווט מתאימים (`Category.Businesses`, `User.Businesses`, `User.Recommendations`, `Recommendation.Business`, `RecommendationImage.Recommendation`) כדי למנוע מעגליות בעת סריאליזציה ל-JSON מבלי לפגוע בשאילתות EF Core.

## תרשים בסיס הנתונים

![CommunityBizDB Diagram](docs/diagram.png)

## הרצה ועדכון מסד נתונים

1. יש לעדכן את מחרוזת החיבור ל-SQL Server (`CommunityBizDB`) בקובץ `CommuniBiz/appsettings.json`.
2. ב-Package Manager Console (כאשר `DAL` נבחר כ-Default Project ו-`CommuniBiz` כ-Startup Project):
   ```powershell
   Update-Database