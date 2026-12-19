// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using System;
using System.Collections.Generic;

namespace SeanOne.Alchemy.Definitions;

/// <summary>
/// 提供 DSL 方法名稱
/// </summary>
internal static class DslMethods
{
    public const string DefaultArrange = "arr";
    public static IReadOnlyCollection<string> ArrangeAliases { get; } = Array.AsReadOnly([DefaultArrange, "arrange"]);
    public const string DefaultConvert = "cnv";
    public static IReadOnlyCollection<string> ConvertAliases { get; } = Array.AsReadOnly([DefaultConvert, "convert"]);
    public const string DefaultForeach = "fe";
    public static IReadOnlyCollection<string> ForeachAliases { get; } = Array.AsReadOnly([DefaultForeach, "foreach"]);
    public const string DefaultBasic = "basic";
}
