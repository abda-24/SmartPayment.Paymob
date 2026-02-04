using SmartPayment.Paymob.Infrastructure.Services;
using SmartPayment.Paymob.Models; // ???? ?? ??? Namespace ?? ?? ??? ???? ???? PaymobSettings
using SmartPayment.Paymob.Models.Interfaces;
using SmartPayment.Paymob.Models.Paymob;

namespace SmartPayment.Paymob
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. ????? ??? Controllers ??? Services (??? ????)
            builder.Services.AddControllers();

            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ??????? Paymob
            builder.Services.Configure<PaymobSettings>(builder.Configuration.GetSection("PaymobSettings"));
            builder.Services.AddHttpClient<IPaymobService, PaymobService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

         
            app.MapControllers();

            app.Run();
        }
    }
}