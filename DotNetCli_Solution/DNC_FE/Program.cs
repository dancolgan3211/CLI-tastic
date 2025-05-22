using DNC_FE.Models.Interfaces;
using DNC_FE.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Runtime.CompilerServices;

namespace DNC_FE
{

    static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
           
            ApplicationConfiguration.Initialize();
            var services = new ServiceCollection();
            DotNetCli_Tool_Service DNCS = new DotNetCli_Tool_Service();
            services.AddSingleton(DNCS);
            //var host = CreateHostBuilder().Build();
            var ServiceProvider = services.BuildServiceProvider();

            Application.Run(new MainForm(ServiceProvider));
        }

    }


}