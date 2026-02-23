using Microsoft.Data.SqlClient;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async () => {
    Server=tcp:quiz-server-xyz.database.windows.net,1433;Initial Catalog=QuizDB;Persist Security Info=False;User ID=adminuser;Password=Him1234@;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
    var connectionString = Environment.GetEnvironmentVariable("SQLAZURECONNSTR_DefaultConnection");
    
    var html = new StringBuilder();
    html.Append("<html><head><meta charset='UTF-8'><title>Quiz App</title>");
    html.Append("<style>body{font-family:sans-serif;text-align:center;padding:50px;background:#f4f4f4;} .card{background:white;padding:20px;border-radius:10px;box-shadow:0 0 10px rgba(0,0,0,0.1);display:inline-block;}</style>");
    html.Append("</head><body><div class='card'>");
    html.Append("<h1>🚀 تطبيق المسابقات الذكي</h1>");

    try 
    {
        using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();
        
        var sql = "SELECT Question FROM Polls";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = await cmd.ExecuteReaderAsync();

        if (reader.HasRows) {
            html.Append("<h3>الأسئلة المتوفرة حالياً:</h3><ul style='list-style:none;padding:0;'>");
            while (await reader.ReadAsync()) {
                html.Append($"<li style='background:#e1f5fe;margin:10px;padding:10px;border-radius:5px;'>✅ {reader.GetString(0)}</li>");
            }
            html.Append("</ul>");
        } else {
            html.Append("<p>مازال ما كاين حتى سؤال في القاعدة.</p>");
        }
    }
    catch (Exception ex) {
        html.Append($"<p style='color:red;'>خطأ في الاتصال: {ex.Message}</p>");
    }

    html.Append("</div><p>Azure Web App Scaling is Active ✅</p></body></html>");
    
    return Results.Content(html.ToString(), "text/html", Encoding.UTF8);
});

app.Run();
