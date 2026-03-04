// File: Extensions/ServiceExtensions.cs
using Institute_Of_Fine_Art_BE.Repositories;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Institute_Of_Fine_Art_BE.Services;
using Institute_Of_Fine_Art_BE.Services.AuthService;
using Institute_Of_Fine_Art_BE.Services.FileService;


// Nhớ using các thư mục chứa Repository và Service của dự án vào đây

namespace Institute_Of_Fine_Art_BE.Extensions
{
    // Bắt buộc phải là public static class
    public static class ServiceExtensions
    {
        // ==========================================
        // KHU VỰC CỦA THÀNH VIÊN 1 (USER MODULE)
        // ==========================================
        public static void AddUserModule(this IServiceCollection services)
        {
            // Thành viên 1 tự thêm các Interface và Repository của mình vào đây
            // Ví dụ:
            // services.AddScoped<IUserRepository, UserRepository>();
            // services.AddScoped<ITokenService, TokenService>();

        
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();

        }

        // ==========================================
        // KHU VỰC CỦA THÀNH VIÊN 2 (COMPETITION MODULE)
        // ==========================================
        public static void AddCompetitionModule(this IServiceCollection services)
        {
            // Thành viên 2 đăng ký DI vào đây sau khi code xong
            // Ví dụ:
            // services.AddScoped<ICompetitionRepository, CompetitionRepository>();
            // services.AddScoped<ISubmissionRepository, SubmissionRepository>();
            // services.AddScoped<IFileService, FileService>();

            services.AddScoped<ICompetitionRepository, CompetitionRepository>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<ISubmissionRepository, SubmissionRepository>();

        }

        // ==========================================
        // KHU VỰC CỦA THÀNH VIÊN 3 (EVALUATION MODULE)
        // ==========================================
        public static void AddEvaluationModule(this IServiceCollection services)
        {
            // Thành viên 3 đăng ký các interface liên quan đến chấm điểm, giải thưởng
            // Ví dụ:
            // services.AddScoped<IEvaluationRepository, EvaluationRepository>();
            // services.AddScoped<IAwardRepository, AwardRepository>();
            services.AddScoped<IEvaluationRepository, EvaluationRepository>();
            services.AddScoped<IEvaluationService, EvaluationService>();
        }

        // ==========================================
        // KHU VỰC CỦA THÀNH VIÊN 4 (EXHIBITION MODULE)
        // ==========================================
        public static void AddExhibitionModule(this IServiceCollection services)
        {
            // Thành viên 4 đăng ký liên quan đến triển lãm, khách hàng, email
            // Ví dụ:
            // services.AddScoped<IExhibitionRepository, ExhibitionRepository>();
            // services.AddScoped<ISalesRepository, SalesRepository>();
            // services.AddScoped<IEmailService, EmailService>();
        }
    }
}