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
            AppUser appUser = new()
            {
                UserName = "johndoe",
                Email = "johndoe@gmail.com",
                EmailConfirmed = true,
   
            };
            var entityUser = await userManager.FindByEmailAsync(appUser.Email);
            if (entityUser is null)
            {
                var result = await userManager.CreateAsync(appUser, "123Pa$$word!");

                if (result.Succeeded)
                {
                    User user = new()
                    {
                        Id = appUser.Id,
                        Name = "John",
                        LastName = "Doe",
                        Phone = "809-123-4567",
                        ProfilePhoto = ""
                    };
                    await repository.AddAsync(user);
                    await unitOfWork.CompleteAsync();
                }

            }


        }
    }
}