using Application_Layer.DependencyInjection;
using Data_Access.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Presentacion.WindowsForms
{
    internal static class Program
    {
        public static IServiceProvider AppServices { get; private set; } = default!;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            AppServices = serviceCollection.BuildServiceProvider();

            var mainForm = AppServices.GetRequiredService<frmPrincipal>();
            Application.Run(mainForm);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("CooperativaDb")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");

            services.AddApplicationServices();
            services.AddDataLayer(connectionString);

            services.AddTransient<frmPrincipal>();
            services.AddTransient<frmPersonas>();
            //services.AddTransient<frmPersonaEdit>();
            //services.AddTransient<frmPersonaDelete>();
        }
    }
}