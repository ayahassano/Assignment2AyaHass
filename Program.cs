using Microsoft.EntityFrameworkCore;
using Assignment.Data; // ضع مسار ISPContext الصحيح هنا
using Assignment.Models;   // جميع الكلاسات: ServicePlan, Customer, Subscription

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<ISPContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ====== Execute Seed Data ======
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ISPContext>();
    context.Database.Migrate(); // يطبق أي migrations موجودة
    await SeedDataAsync(context); // تنفيذ Seed Data
}

app.Run();

// ================= Seed Method =================
static async Task SeedDataAsync(ISPContext context)
{
    if (!context.ServicePlans.Any())
    {
        var plan1 = new ServicePlan { Name = "Internet Basic", MonthlyPrice = 20 };
        var plan2 = new ServicePlan { Name = "Internet Premium", MonthlyPrice = 40 };
        var plan3 = new ServicePlan { Name = "Phone Plan", MonthlyPrice = 15 };
        await context.ServicePlans.AddRangeAsync(plan1, plan2, plan3);
        await context.SaveChangesAsync();

        var customer = new Customer { FullName = "John Doe", Email = "john@example.com" };
        await context.Customers.AddAsync(customer);
        await context.SaveChangesAsync();

        var subscription = new Subscription
        {
            CustomerId = customer.Id,
            ServicePlanId = plan1.Id,
            Status = "Active"
        };
        await context.Subscriptions.AddAsync(subscription);
        await context.SaveChangesAsync();
    }
}
