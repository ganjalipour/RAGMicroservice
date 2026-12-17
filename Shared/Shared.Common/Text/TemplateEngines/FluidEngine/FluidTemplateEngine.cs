using Fluid;
namespace VatanAI.Core.Common.Text.TemplateEngines.FluidEngine;

[AutoRegister(Lifetime = ServiceLifetime.Singleton, ServiceInterface = typeof(ITemplateEngine))]
internal class FluidTemplateEngine : ITemplateEngine
{
    private FluidParser parser = new();
    Dictionary<string, IFluidTemplate> templates = new();
    TemplateOptions templateOptions;

    public FluidTemplateEngine()
    {
        templateOptions = new TemplateOptions()
        {
            MemberAccessStrategy = new UnsafeMemberAccessStrategy(),
        };
    }

    public string Render(string template, object model, string? templateKey = null)
    {
        IFluidTemplate fluidTemplate;

        if (templateKey == null)
        {
            fluidTemplate = parser.Parse(template);
        }
        else
        {
            templates.TryGetValue(templateKey, out fluidTemplate);
            if (fluidTemplate == null)
            {
                fluidTemplate = parser.Parse(template);
                templates.Add(templateKey, fluidTemplate);
            }
        }

        return fluidTemplate.Render(new TemplateContext(model, templateOptions));
    }
}
