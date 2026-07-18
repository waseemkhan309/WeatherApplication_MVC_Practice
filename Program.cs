using static System.Net.Mime.MediaTypeNames;

namespace WeatherApplication_MVC_Practice
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.MapControllers();

            app.Run();
        }
    }
}


//Imagine a weather application that shows weather details of the selected city.
//Create an Asp.Net Core Web Application that fulfils this requirement.


