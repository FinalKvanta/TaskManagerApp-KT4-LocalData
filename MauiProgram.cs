using Microsoft.Extensions.Logging;
using TaskManagerApp.Data;
using TaskManagerApp.Services;
using TaskManagerApp.ViewModels;
using TaskManagerApp.Views;

namespace TaskManagerApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Регистрация репозитория и сервисов
        builder.Services.AddSingleton<ITaskRepository, SQLiteTaskRepository>();
        builder.Services.AddSingleton<CsvExportService>();

        // Регистрация страниц и ViewModel
        builder.Services.AddTransient<TaskListPage>();
        builder.Services.AddTransient<TaskListViewModel>();
        builder.Services.AddTransient<TaskDetailPage>();
        builder.Services.AddTransient<TaskDetailViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
