using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ProductDB.Mvc.Startup))]

namespace ProductDB.Mvc
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
