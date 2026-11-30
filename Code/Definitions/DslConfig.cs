// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using System;

namespace SeanOne.Alchemy.Definitions;

internal static class DslConfig
{
    /// <summary>
    /// DSL 字串鍵值比較器，所有 DSL 字典都使用此比較器進行大小寫不敏感比對。
    /// </summary>
    public static StringComparer StringKeyComparer { get; } = StringComparer.InvariantCultureIgnoreCase;
}
