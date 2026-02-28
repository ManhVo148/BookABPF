using System.Threading.Tasks;
using BookProject.Web.Controllers;
using Shouldly;
using Xunit;

namespace BookProject.Web.Tests.Controllers
{
    public class HomeController_Tests: BookProjectWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}
