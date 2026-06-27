using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Seeds
{
    public static class DefaultUser
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager, IGenericRepository<User, string> repository, IUnitOfWork unitOfWork)
        {
            await CreateUserAsync(userManager, repository, unitOfWork, "johndoe", "johndoe@gmail.com", "John", "Doe", "809-123-4567", "https://picsum.photos/200?random=1");
            await CreateUserAsync(userManager, repository, unitOfWork, "janedoe", "janedoe@gmail.com", "Jane", "Doe", "829-123-4567", "https://picsum.photos/200?random=2");
            await CreateUserAsync(userManager, repository, unitOfWork, "gabriel", "gabriel@gmail.com", "Gabriel", "Alcequiez", "849-987-6543", "https://picsum.photos/200?random=3");
            await CreateUserAsync(userManager, repository, unitOfWork, "antonio", "antonio@gmail.com", "Antonio", "Perez", "809-555-5555", "https://picsum.photos/200?random=4");
        }

        private static async Task CreateUserAsync(
            UserManager<AppUser> userManager,
            IGenericRepository<User, string> repository,
            IUnitOfWork unitOfWork,
            string username,
            string email,
            string name,
            string lastName,
            string phone,
            string photoUrl)
        {
            var appUser = await userManager.FindByEmailAsync(email);
            if (appUser is null)
            {
                appUser = new AppUser
                {
                    UserName = username,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(appUser, "123Pa$$word!");
                if (result.Succeeded)
                {
                    User user = new()
                    {
                        Id = appUser.Id,
                        Name = name,
                        LastName = lastName,
                        Phone = phone,
                        ProfilePhoto = photoUrl
                    };
                    await repository.AddAsync(user);
                    await unitOfWork.CompleteAsync();
                }
            }
        }
    }
}