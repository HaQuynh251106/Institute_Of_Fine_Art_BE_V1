
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;
using Institute_Of_Fine_Art_BE.Extensions;

namespace Institute_Of_Fine_Art_BE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // 1. CẤU HÌNH DATABASE
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("IOFA_Connect")));

            // 2. ĐĂNG KÝ CÁC MODULE CỦA 4 THÀNH VIÊN (GỌI TỪ FILE EXTENSIONS)
            builder.Services.AddUserModule();
            builder.Services.AddCompetitionModule();
            builder.Services.AddEvaluationModule();
            builder.Services.AddExhibitionModule();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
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
