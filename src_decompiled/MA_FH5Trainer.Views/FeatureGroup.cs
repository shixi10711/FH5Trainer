using System.Collections.Generic;

namespace MA_FH5Trainer.Views;

public sealed record FeatureGroup(string Id, string Name, string English, string Description, IReadOnlyList<FeatureSection> Sections);
