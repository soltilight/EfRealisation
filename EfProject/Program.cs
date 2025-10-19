using EfProject;
using EfProject.Model;
using EfProject.SqlServer;
ApplicationDbContext dbContext = new ApplicationDbContext();
ICountries countries =new SqlServerStorage(dbContext);
using (App1 app =new App1(countries))
{
    app.Run();
}