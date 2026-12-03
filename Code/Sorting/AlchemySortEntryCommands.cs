// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using SeanOne.Alchemy.Definitions;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SeanOne.Alchemy.Sorting;

/// <summary>
/// 提供排序命令的靜態映射，將命令字串與具體的排序實作連結
/// </summary>
internal static class SortCommands
{
    static SortCommands()
    {
        InitListSorterDict();
    }

    private static void InitListSorterDict()
    {
        Dictionary<string, Action<IList>> dict = new(DslConfig.StringKeyComparer);

        Add(dict, ListSorter.InsertionSortList,
            asc: ["is", "insertion", "insertionsort"],
            desc: ["isd", "insertiondesc", "insertionsortdescending"]);

        Add(dict, ListSorter.ArraySortList,
            asc: ["as", "array", "arraysort"],
            desc: ["asd", "arraydesc", "arraysortdescending"]);

        Add(dict, ListSorter.LinqSortList,
            asc: ["ls", "linq", "linqsort"],
            desc: ["lsd", "linqdesc", "linqsortdescending"]);

        ListSorterActions = dict;
    }

    private static void Add(
        Dictionary<string, Action<IList>> dict,
        Action<IList, bool> sorter,
        string[] asc,
        string[] desc)
    {
        Action<IList> up = x => sorter(x, false);
        Action<IList> down = x => sorter(x, true);

        foreach (var key in asc)
            dict.Add(key, up);
        foreach (var key in desc)
            dict.Add(key, down);
    }

    /// <summary>
    /// 存放所有 IList 可以成功排序的參數
    /// 鍵 (Key) 為命令字串 (如 "is", "insertion")
    /// 值 (Value) 為對應的排序動作委託，接受 IList 參數並直接修改該清單
    /// </summary>
    /// <remarks>
    /// 所有命令字串均不區分大小寫，建議使用小寫以保持一致
    /// </remarks>
    public static IReadOnlyDictionary<string, Action<IList>> ListSorterActions { get; private set; }
}
