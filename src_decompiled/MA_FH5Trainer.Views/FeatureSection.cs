using System.Collections.Generic;

namespace MA_FH5Trainer.Views;

public sealed record FeatureSection(string Name, IReadOnlyList<FeatureSpec> Items);
