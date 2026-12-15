using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

using (ApplicationContext db = new ApplicationContext())
{

    // Add a new user
    User user = new User { Name = "Tom", Age = 36 };
    db.Users.Add(user);
    db.SaveChanges();

    // Retrieve and display all users
    var users = db.Users.ToList();
    foreach (var u in users)
    {
        Console.WriteLine($"{u.Id}.{u.Name} - {u.Age}");
    }
}

app.Run();