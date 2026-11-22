// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using System;
using System.Collections;

namespace SeanOne.Alchemy.Sorting;

internal partial class Sort
{
    /// <summary>
    /// 排序入口方法，根據傳入的指令對物件進行排序
    /// </summary>
    /// <param name="obj"> 要排序的物件</param>
    /// <param name="ins"> 排序指令字串 </param>
    public static void Entry(object obj, string ins)
    {
        if (string.IsNullOrEmpty(ins))
            return;

        if (obj is IList list)
            ListSorter.Sort(list, ins);
        else
            throw new ArgumentException($"The object of type '{obj?.GetType().FullName ?? "unknown"}' does not support sorting right now.",
                nameof(obj));
    }
}
