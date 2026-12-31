using Meitou.Modding;

namespace MeitouAIAnalyzer;

public sealed class MeitouAIAnalyzerEntry : IMod
{
    public const string Id = "dylan.meitou-ai-analyzer";

    public void Initialize(ModContext context)
    {
        context.Log("Meitou AI Analyzer loaded.");
    }
}
