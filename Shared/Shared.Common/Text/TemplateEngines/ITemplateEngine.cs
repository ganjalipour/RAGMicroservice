namespace VatanAI.Core.Common.Text.TemplateEngines;

public interface ITemplateEngine
{
    string Render(string template, object model, string? templateKey = null);
}
