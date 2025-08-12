using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(BookingDotCom.Startup))]
namespace BookingDotCom
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
