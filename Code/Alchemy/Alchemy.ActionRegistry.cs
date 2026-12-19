// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using SeanOne.Alchemy.Definitions;
using System;
using System.Collections.Generic;

namespace SeanOne.Alchemy;

partial class Alchemy
{
    /// <summary>
    /// 取得 Transform 相關的同步執行函數字典
    /// </summary>
    private static readonly Dictionary<string, Func<object, string, AlchemyResult>> s_TransformActionsSync =
        BuildActions<Func<object, string, AlchemyResult>>(
            (DslMethods.ConvertAliases, _ => Cnv),
            (DslMethods.ArrangeAliases, _ => Arr),
            ([.. DslMethods.ForeachAliases, DslMethods.DefaultBasic], _ => FormatAction)
        );

    /// <summary>
    /// 取得 Format 相關的同步執行函數字典
    /// </summary>
    private static readonly Dictionary<string, Func<object, string, string>> s_FormatActionsSync =
        BuildActions<Func<object, string, string>>(
            (DslMethods.ForeachAliases, name => (obj, dslInstruction) => FE(obj, dslInstruction, name)),
            ([DslMethods.DefaultBasic], _ => Basic)
        );

    private static AlchemyResult FormatAction(object copyObj, string dslInstruction)
        => AlchemyResult.Parse(Format(copyObj, dslInstruction));

    private static Dictionary<string, T> BuildActions<T>(
        params IEnumerable<(IEnumerable<string> Names, Func<string, T> ActionFactory)> entries)
    {
        Dictionary<string, T> dict = new();

        foreach (var (names, factory) in entries)
            foreach (var name in names)
                dict.Add(name, factory(name));

        return dict;
    }
}
