using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(swift.Startup))]
namespace swift
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
