# ניהול רישום לקורסים

מערכת לניהול קורסים ורישום אליהם: Angular (צד לקוח), ASP.NET Core Web API (צד שרת),
SQL Server (מסד נתונים) ושרת MCP (C#).

## מבנה הפרויקט

```
database/     סקריפטים ל-SQL Server (schema.sql, seed.sql)
server/       ASP.NET Core Web API (C#) - CourseRegistration.Api
mcp-server/   שרת MCP (C#) - CourseRegistration.Mcp
client/       Angular 19 - CourseRegistration
```

## הפעלה

### 1. מסד הנתונים (SQL Server)

הפרויקט מוגדר לעבוד מול LocalDB (`(localdb)\MSSQLLocalDB`).
אם יש לך SQL Server מלא — החלף את ה-Connection String ב-`server/CourseRegistration.Api/appsettings.json`.

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i database/schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d CourseRegistrationDb -f 65001 -i database/seed.sql
```

> שים לב: `-f 65001` נדרש כדי שעברית תיקרא נכון מקובץ UTF-8.

### 2. שרת ה-API

```bash
cd server/CourseRegistration.Api
dotnet run
```

השרת מאזין ב-`http://localhost:5000`.

### 3. צד הלקוח (Angular)

```bash
cd client
npm install
npm start
```

האפליקציה זמינה ב-`http://localhost:4200` (עם proxy ל-API).

### 4. שרת ה-MCP

```bash
cd mcp-server/CourseRegistration.Mcp
dotnet run
```

השרת עובד ב-stdio transport. להגדרה ב-Claude Desktop / VS Code:

```json
{
  "mcpServers": {
    "course-registration": {
      "command": "dotnet",
      "args": ["run", "--project", "mcp-server/CourseRegistration.Mcp"]
    }
  }
}
```

אפשר לעקוף את מחרוזת החיבור עם משתנה הסביבה `COURSE_DB_CONNECTION`.

## כלים בשרת ה-MCP

| כלי | תיאור |
|------|--------|
| `list_courses` | כל הקורסים, עם סינון אופציונלי לפי שם |
| `get_course` | קורס בודד + רשימת נרשמות |
| `create_course` | יצירת קורס |
| `update_course` | עדכון קורס |
| `delete_course` | מחיקת קורס וכל נרשמותיו |
| `list_registrations` | כל הנרשמות, עם סינון אופציונלי לפי קורס |
| `get_registration` | נרשמת בודדת לפי מזהה |
| `add_registration` | הוספת נרשמת (נכשל אם הקורס מלא) |
| `update_registration` | עדכון פרטי נרשמת |
| `delete_registration` | מחיקת נרשמת |

## נקודות קצה ב-API

| Method | Route | תיאור |
|--------|-------|--------|
| GET | `/api/courses?search=` | רשימת קורסים + סינון |
| GET | `/api/courses/{id}` | פרטי קורס + נרשמות |
| POST | `/api/courses` | יצירת קורס |
| PUT | `/api/courses/{id}` | עדכון קורס |
| DELETE | `/api/courses/{id}` | מחיקת קורס |
| POST | `/api/courses/{id}/registrations` | הוספת נרשמת (409 אם מלא) |
| DELETE | `/api/courses/registrations/{id}` | מחיקת נרשמת |

## מסכי המערכת

1. **רשימת קורסים** — חיפוש לפי שם, כל הקורסים מוצגים כולל מלאים (מסומנים באדום).
2. **פרטי קורס** — טופס רישום (מושבת כשהקורס מלא), רשימת נרשמות עם מחיקה, מחיקת קורס.
3. **טופס קורס** — יצירה ועריכה.

## הערות

- נתוני הדוגמה בקבצי ה-SQL הם placeholders — יש להחליף בתוכן אמיתי.
- ההגבלה על מספר הנרשמות נאכפת בשרת (409 Conflict) ולא רק ב-UI.
