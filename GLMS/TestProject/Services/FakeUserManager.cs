using GLMSAPI.Models;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace GLMS.Tests.Services
{
    public class FakeUserManager : UserManager<ApplicationUser>
    {
        public FakeUserManager()
            : base(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null, null, null, null, null, null, null, null)
        { }
    }

}
