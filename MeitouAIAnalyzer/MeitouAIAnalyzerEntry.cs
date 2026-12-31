using Meitou.Modding;

namespace MeitouAIAnalyzer;

public sealed class MeitouAIAnalyzerEntry : IMod
{
    public const string Id = "dylan.meitou-ai-analyzer";
    private const string PanelId = "ai-analyzer";

    public void Initialize(ModContext context)
    {
        context.MeitouUi.AddPanel(
            PanelId,
            new MeitouPanelOptions(
                Title: "Meitou AI Analyzer",
                Width: 620f,
                Height: 420f),
            DrawPanel);

        context.AddDebugCommand(
            "Open Meitou AI Analyzer",
            _ =>
            {
                context.Interface.OpenWindow(PanelId);
                return "Meitou AI Analyzer opened.";
            });

        context.Log("Meitou AI Analyzer loaded; F10 entry registered.");
    }

    private static void DrawPanel(MeitouHudContext context, IMeitouCanvas ui, UiRect rect)
    {
        ui.Plate(rect);

        float pad = 20f * ui.Scale;
        float x = rect.X + pad;
        float y = rect.Y + 34f * ui.Scale;

        ui.Text("AI RUNTIME INSPECTOR", x, y, 18f);
        y += 34f * ui.Scale;
        ui.Rule(x, y, rect.Width - 2f * pad, soft: true);
        y += 24f * ui.Scale;

        ui.Text("Analyzer shell", x, y, 14f);
        y += 28f * ui.Scale;
        ui.Text("The interface is connected. Runtime capture is not implemented yet.", x, y, 12f);
        y += 26f * ui.Scale;
        ui.Text("Next: select a character and publish a safe AI snapshot.", x, y, 12f);
    }
}
