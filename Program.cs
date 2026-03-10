using Institute_Of_Fine_Art_BE.Extensions;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace Institute_Of_Fine_Art_BE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ================= DATABASE =================
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("IOFA_Connect")));

            // ================= MODULE =================
            builder.Services.AddUserModule();
            // ... (các module khác giữ nguyên)
            builder.Services.AddCompetitionModule();
            builder.Services.AddEvaluationModule();
            builder.Services.AddExhibitionModule();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ================= BỔ SUNG: CẤU HÌNH CORS =================
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", policy =>
                {
                    policy.WithOrigins("http://localhost:3000", "http://localhost:5173") // Cổng mặc định của React (CRA) và Vite
                          .AllowAnyHeader()  // Cho phép mọi loại Header (đặc biệt quan trọng để gửi kèm Token: Authorization Header)
                          .AllowAnyMethod(); // Cho phép mọi phương thức (GET, POST, PUT, DELETE)
                                             // .AllowCredentials(); // Bỏ comment dòng này nếu bạn dùng Cookie/Session thay vì LocalStorage
                });
            });

            // ================= JWT AUTH =================
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                // ... (phần code JWT giữ nguyên)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes("THIS_IS_SUPER_SECRET_KEY_FOR_JWT_2026!!"))
                    };
                });

            builder.Services.AddAuthorization();

            // ================= SWAGGER + AUTHORIZE BUTTON =================
            // ... (phần code Swagger giữ nguyên)

            var app = builder.Build();

            // ================= PIPELINE =================
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Phục vụ các file tĩnh (BỔ SUNG: Rất quan trọng để hiển thị ảnh từ thư mục Uploads)
            app.UseStaticFiles();

            app.UseHttpsRedirection();

            // ================= BỔ SUNG: KÍCH HOẠT CORS KHI CHẠY =================
            app.UseCors("AllowReactApp"); // LƯU Ý TỐI QUAN TRỌNG: Phải đặt UseCors TRƯỚC UseAuthentication

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}