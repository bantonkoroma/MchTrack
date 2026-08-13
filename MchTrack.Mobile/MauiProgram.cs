using Microsoft.Extensions.Logging;

namespace MchTrack.Mobile
{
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

#if ANDROID
            builder.ConfigureMauiHandlers(handlers =>
            {
                Microsoft.Maui.Handlers.PageHandler.Mapper.AppendToMapping("TranslucentModal", (handler, view) =>
                {
                    if ((view is StatusDialogPage || view is PickerSheetPage) && handler.PlatformView is Android.Views.View androidView)
                    {
                        androidView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                    }
                });
            });
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<Services.ApiClient>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<RegisterMotherPage>();
            builder.Services.AddTransient<SearchPage>();
            builder.Services.AddTransient<MotherProfilePage>();
            builder.Services.AddTransient<DefaultersPage>();
            builder.Services.AddTransient<RecordAncVisitPage>();
            builder.Services.AddTransient<NotificationsPage>();
            builder.Services.AddTransient<RegisterChildPage>();
            builder.Services.AddTransient<ChildImmunizationPage>();
            builder.Services.AddTransient<GrowthMonitoringPage>();
            builder.Services.AddTransient<ReportsPage>();
            builder.Services.AddTransient<AuditLogPage>();
            builder.Services.AddTransient<ImmunizationsDuePage>();
            builder.Services.AddTransient<ChangePasswordPage>();
            builder.Services.AddTransient<ManageUsersPage>();
            builder.Services.AddTransient<AddUserPage>();
            builder.Services.AddTransient<EditUserPage>();
            builder.Services.AddTransient<AppointmentsPage>();
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddTransient<SendMessagePage>();
            builder.Services.AddTransient<StatusDialogPage>();
            builder.Services.AddTransient<EditMotherPage>();
            builder.Services.AddTransient<ForgotPasswordPage>();
            builder.Services.AddTransient<AddVillagePage>();
            builder.Services.AddTransient<PickerSheetPage>();
            builder.Services.AddTransient<AppLoadingPage>();

            return builder.Build();
        }
    }
}