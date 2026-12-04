using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericReositories;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using BookSTore.APIO.Utilities.DbInitializer;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookSTore.APIO.Extension
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterConfig(
            this IServiceCollection services,
            IConfiguration configuration)
        {
           
            services.AddScoped(
                typeof(IGenericRepositories<>),
                typeof(GenericRepositories<>));

            
            services.AddScoped<IBookRepositories, BookRepositories>();
            services.AddScoped<IAuthorRepositories, AuthorRepositories>();
            services.AddScoped<ICategoryRepository, CategoryRepositories>();

            services.AddScoped<IReviewRepositories, ReviewRepositories>();
            services.AddScoped<ICartRepositories, CartRepositories>();
            services.AddScoped<ICartItemRepository, CartItemRepositories>();
            services.AddScoped<IOrderRepositories, OrderRepositories>();
            services.AddScoped<IOrderItemRepositories, OrderItemRepositories>();
            services.AddScoped<IPaymentRepositories, PaymentRepositories>();
            services.AddScoped<IPromoCodeRepositories, PromoCodeRepositories>();
            services.AddScoped<IDbInitializer, DbInitiaizer>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

          
            

            services.AddAuthorization();

            

            return services;
        }
    }
}