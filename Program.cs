namespace CloudPortal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

     
            builder.Services.AddRazorPages();

            var app = builder.Build();

         
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
              
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}

//azure-sdk (2024). Azure Tables client library for .NET - Azure for .NET Developers. [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/dotnet/api/overview/azure/data.tables-readme?view=azure-dotnet [Accessed 7 Oct. 2025].//
//azure-sdk (2025). Azure Storage Queues client library for .NET - Azure for .NET Developers. [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/dotnet/api/overview/azure/storage.queues-readme?view=azure-dotnet [Accessed 7 Oct. 2025].//
//Microsoft (2024). Introduction to Azure Storage - Cloud storage on Azure. [online] learn.microsoft.com. Available at: https://learn.microsoft.com/en-us/azure/storage/common/storage-introduction [Accessed 7 Oct. 2025].//
//seanmcc-msft (n.d.). Azure Storage Blobs client library for .NET - Azure for .NET Developers. [online] learn.microsoft.com. Available at: https://learn.microsoft.com/en-us/dotnet/api/overview/azure/storage.blobs-readme?view=azure-dotnet [Accessed 7 Oct. 2025].//
//tdykstra (2024). Introduction to Razor Pages in ASP.NET Core. [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-9.0&tabs=visual-studio [Accessed 7 Oct. 2025].//
//W3SCHOOLS (2019). CSS Tutorial. [online] W3schools.com. Available at: https://www.w3schools.com/css/ [Accessed 7 Oct. 2025].//
//W3schools.com. (2024). W3Schools.com. [online] Available at: https://www.w3schools.com/asp/webpages_razor.asp [Accessed 7 Oct. 2025].//
//www.w3schools.com. (n.d.). Get Started with C#. [online] Available at: https://www.w3schools.com/cs/cs_getstarted.php [Accessed 7 Oct. 2025].//