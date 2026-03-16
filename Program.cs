using Institute_Of_Fine_Art_BE.Extensions;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.Extensions.FileProviders;

namespace Institute_Of_Fine_Art_BE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ================= 1. DATABASE =================
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("IOFA_Connect")));

            // ================= 2. MODULES =================
            builder.Services.AddUserModule();
            // Đảm bảo bạn đã có các hàm mở rộng này trong thư mục Extensions
            builder.Services.AddCompetitionModule();
            builder.Services.AddEvaluationModule();
            builder.Services.AddExhibitionModule();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // ================= 3. SWAGGER + AUTHORIZE BUTTON =================
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Institute of Fine Arts API", Version = "v1" });

                // Thêm nút Authorize góc trên bên phải của Swagger UI
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme. 
                      Enter 'Bearer' [space] and then your token in the text input below.
                      Example: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                // Yêu cầu Swagger gắn Token vào mọi request
                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });
            });

            // ================= 4. CORS CONFIGURATION =================
            // ================= 4. CORS CONFIGURATION (CẬP NHẬT) =================
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", policy =>
                {
                    policy.WithOrigins(
                            "http://localhost:3000",
                            "http://localhost:5173",
                            "https://calm-cliff-00a968d00.4.azurestaticapps.net" // Thêm link Frontend Azure của bạn vào đây
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials(); // Thêm dòng này nếu bạn dùng Cookie/Auth phức tạp
                });
            });

            // ================= 5. JWT AUTHENTICATION =================
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        // Lưu ý: Nên chuyển chuỗi Secret Key này vào file appsettings.json trong môi trường thực tế
                        IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                    };
                });

            builder.Services.AddAuthorization();

            // ======================= THIẾT LẬP PIPELINE =======================
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // MẸO NHỎ NHƯNG CÓ VÕ: Tự động tạo thư mục Uploads nếu chưa tồn tại
            // Để lỡ mày có clone code sang máy khác thì nó không bị sập Server
            var uploadsFolder = Path.Combine(builder.Environment.ContentRootPath, "Uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 1. Mở cửa cho phép gọi link ảnh từ thư mục Uploads (Mày làm đúng đoạn này rồi)
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadsFolder),
                RequestPath = "/Uploads"
            });

            // 2. Phục vụ các file tĩnh mặc định của hệ thống (trong thư mục wwwroot nếu có)
            app.UseStaticFiles();

            app.UseHttpsRedirection();

            // Kích hoạt CORS (Phải đặt trước UseAuthentication)
            app.UseCors("AllowReactApp");

            // Kích hoạt Xác thực (Kiểm tra xem ai đang gọi API)
            app.UseAuthentication();

            // Kích hoạt Phân quyền (Kiểm tra xem người đó có được phép gọi API này không)
            app.UseAuthorization();

            app.MapControllers();

            // Đã xóa cái app.UseStaticFiles() dư thừa ở dưới cùng này đi

            app.Run();
        }
    }
}