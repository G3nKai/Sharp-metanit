using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

using (ApplicationContext db = new ApplicationContext())
{
    User tom = new User { Name = "Tom", Age = 33 };
    User bob = new User { Name = "Bob", Age = 26 };
    User alice = new User { Name = "Alice", Age = 31 };

    Company microsoft = new Company { Name = "Microsoft" };
    bob.Company = microsoft;

    db.Users.Add(tom);
    db.Users.Add(bob);
    db.Users.Add(alice);
    db.SaveChanges();

    var users = db.Users.ToList();
    Console.WriteLine("All users:");
    foreach (User u in users)
    {
        Console.WriteLine($"{u.Id}.{u.Name} - {u.Age}");
    }
}

app.Run();
