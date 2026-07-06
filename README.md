# מחולל הקומבינציות

## תיאור קצר

מערכת Full-Stack ליצירת פרמוטציות של המספרים `1..n` בסדר לקסיקוגרפי, בטווח `n = 1..20`. השרת מחשב כל קומבינציה לפי דרישה; הלקוח מספק ממשק לניווט, תצוגה ודפדוף.

## טכנולוגיות

- .NET 8 Web API
- Angular 20
- BigInteger

## מבנה הפרויקט

```
server/
  CombinationGenerator.Api/        # Backend
  CombinationGenerator.Api.Tests/  # בדיקות יחידה

client/
  combination-generator-web/       # Angular
```

## הרצת הפרויקט

### Build

```bash
dotnet build
```

### Backend

```bash
dotnet run --project server/CombinationGenerator.Api
```

ברירת מחדל: `http://localhost:5071`

### Frontend

```bash
cd client/combination-generator-web
npm install
npm start
```

ברירת מחדל: `http://localhost:4200`

## הרצת הבדיקות

```bash
dotnet test
```

## הערות

- כל החישובים מתבצעים בצד השרת.
- המערכת אינה מחשבת או שומרת מראש את כל הקומבינציות.
- נעשה שימוש ב־BigInteger עבור ערכים גדולים.
- מצב המשתמש מנוהל באמצעות SessionId.
