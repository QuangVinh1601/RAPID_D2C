using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(RAPID_Angular.Startup))]
namespace RAPID_Angular
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);

            // Enable SignalR
            app.MapSignalR();

        }
    }
}
