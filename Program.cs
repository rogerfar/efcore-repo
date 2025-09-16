using ConsoleApp1;
using Microsoft.EntityFrameworkCore;

[STAThread]
static void Main()
{
}

var db = new DataContext();
db.Database.Migrate();
var a = db.Entities.FirstOrDefault(m => m.Id == Guid.NewGuid());
