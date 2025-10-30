using KanbanApp.Client.Pages;
using KanbanApp.Components;
using KanbanApp.Data;
using KanbanApp.Shared;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(KanbanApp.Client._Imports).Assembly);


// ==========================================
// 初期データの投入 (DB Seeding)
// ==========================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // データベースが存在するか確認し、なければマイグレーションを適用（または作成）
        // (Update-Database と同じ効果をコードで実行)
        context.Database.Migrate();

        // ボードが1つも存在しない場合のみ、初期データを投入
        if (!context.Boards.Any())
        {
            // 1. メインのボードを作成
            var mainBoard = new Board { Title = "My Kanban Board" };
            context.Boards.Add(mainBoard);
            // ※この時点では mainBoard.Id は 0

            // データベースに一度保存 (これにより mainBoard.Id が自動採番される)
            context.SaveChanges();

            // 2. 3つのレーンを作成
            var todoLane = new Lane
            {
                Title = "ToDo",
                BoardId = mainBoard.Id // 採番されたBoardのIDを設定
            };

            var doingLane = new Lane
            {
                Title = "Doing",
                BoardId = mainBoard.Id
            };

            var doneLane = new Lane
            {
                Title = "Done",
                BoardId = mainBoard.Id
            };

            context.Lanes.AddRange(todoLane, doingLane, doneLane);

            // データベースに再度保存
            context.SaveChanges();

            // ToDoレーンにダミーのタスクカードを追加
            context.TaskCards.Add(new TaskCard
            {
                Title = "ステップ1を完了させる",
                LaneId = todoLane.Id
            });

            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // エラーハンドリング (開発中はコンソールに出力)
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
