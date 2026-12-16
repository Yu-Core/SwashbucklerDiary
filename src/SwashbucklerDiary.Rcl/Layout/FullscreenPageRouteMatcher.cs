using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Essentials;
using System.Reflection;

namespace SwashbucklerDiary.Rcl.Layout
{
    public class FullscreenPageRouteMatcher : RouteMatcher
    {
        public FullscreenPageRouteMatcher(IEnumerable<Assembly> assemblies) : base(assemblies)
        {
        }

        protected override List<string> GetRouteTemplates(IEnumerable<Assembly> assemblies)
        {
            var routes = new List<string>();
            foreach (var assembly in assemblies)
            {
                foreach (var type in assembly.GetTypes())
                {
                    var fullscreenPageAttribute = type.GetCustomAttribute<FullscreenPageAttribute>();
                    if (fullscreenPageAttribute is null) continue;

                    var routeAttribute = type.GetCustomAttribute<RouteAttribute>();
                    if (routeAttribute is null) continue;

                    routes.Add(routeAttribute.Template);
                }
            }
            return routes;
        }
    }
}
