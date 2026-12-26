// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace SeanOne.Alchemy.Utility;

/// <summary>
/// 深複製一般資料物件及陣列，保留同一張物件圖內的共用與循環參考。
/// 不呼叫實例建構子。不可變物件共用原參考。原生資源、委派、依物件身分
/// 建立索引的集合等需要專用複製邏輯，不宜直接使用此工具。
/// </summary>
internal class ReflectionCloner
{
    private const BindingFlags InstanceFields = BindingFlags.Instance |
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static readonly HashSet<Type> _immutableTypes = [
        typeof(Guid), typeof(TimeSpan), typeof(DateTimeOffset), typeof(IntPtr), typeof(UIntPtr), 
        typeof(Version), typeof(Uri), typeof(BigInteger)
    ];

    private static readonly Func<object, object> _shallowCopy =
        (Func<object, object>)typeof(object)
            .GetMethod(nameof(MemberwiseClone), BindingFlags.NonPublic | BindingFlags.Instance)
            .CreateDelegate(typeof(Func<object, object>));

    private static readonly ConditionalWeakTable<Type, Plan> _plans = new();
    private static readonly ConditionalWeakTable<Type, Plan>.CreateValueCallback _buildPlan =
        static type => new(type);

#if NET6_0_OR_GREATER
    private static readonly IEqualityComparer<object> _identity =
        System.Collections.Generic.ReferenceEqualityComparer.Instance;
#else
    private static readonly IEqualityComparer<object> _identity = new IdentityComparer();

    private sealed class IdentityComparer : IEqualityComparer<object>
    {
        public new bool Equals(object x, object y) => ReferenceEquals(x, y);
        public int GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);
    }
#endif

    private static bool IsImmutableType(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));
        return Type.GetTypeCode(type) != TypeCode.Object ||
            _immutableTypes.Contains(type) || typeof(Type).IsAssignableFrom(type);
    }

    public static object DeepClone(object obj) => Clone(obj, null);

    private static Plan GetPlan(Type type) => _plans.GetValue(type, _buildPlan);

    private static object Clone(object source, Dictionary<object, object> visited)
    {
        if (source is null or string) return source;
        var type = source.GetType();
        if (type.IsPrimitive) return source;

        var plan = GetPlan(type);
        if (plan.Share) return source;
        if (visited is not null && visited.TryGetValue(source, out var existing))
            return existing;

        // 先建立同型別副本。Array.Clone 保留 rank、每一維的長度與下界。
        var copy = source is Array array ? array.Clone() : _shallowCopy(source);
        bool hasChildren = copy is Array a
            ? plan.VisitElements && a.LongLength != 0
            : plan.Fields.Length != 0;

        // 無子節點的根物件不需要字典。巢狀葉節點仍須登記以維持共用關係。
        if (visited is null && !hasChildren) return copy;
        visited ??= [with(_identity)];
        visited.Add(source, copy); // 先登記，再深入欄位或陣列，讓自我參考指向副本。

        if (!hasChildren) return copy;
        if (copy is Array target)
            CloneElements(target, visited);
        else
            CloneFields(copy, plan, visited);
        return copy;
    }

    private static void CloneFields(object copy, Plan plan, Dictionary<object, object> visited)
    {
        foreach (var (field, inline) in plan.Fields)
        {
            if (field.GetValue(copy) is not { } value) continue;
            var cloned = CloneSlot(value, inline, visited);
            if (inline || !ReferenceEquals(value, cloned)) field.SetValue(copy, cloned);
        }
    }

    // 對內嵌值而言，GetValue 已建立暫存 box，處理後必須寫回。
    // object 欄位或 object 陣列中原本就有的 box 則必須複製並追蹤身分。
    private static object CloneSlot(object value, bool inline, Dictionary<object, object> visited)
    {
        if (!inline) return Clone(value, visited);
        CloneFields(value, GetPlan(value.GetType()), visited);
        return value;
    }

    private static void CloneElements(Array copy, Dictionary<object, object> visited)
    {
        // 一維與二維參考陣列直接索引。交錯陣列中的每個子陣列也會進入 Clone。
        if (copy is object[] vector)
        {
            for (int i = 0; i < vector.Length; i++)
            {
                var value = vector[i];
                var cloned = Clone(value, visited);
                if (!ReferenceEquals(value, cloned)) vector[i] = cloned;
            }
            return;
        }

        if (copy is object[,] matrix)
        {
            int row0 = matrix.GetLowerBound(0), col0 = matrix.GetLowerBound(1);
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                var value = matrix[row0 + r, col0 + c];
                var cloned = Clone(value, visited);
                if (!ReferenceEquals(value, cloned)) matrix[row0 + r, col0 + c] = cloned;
            }
            return;
        }

        // 任意維度、非零下界及含可變參考的 struct 陣列。整個陣列共用一個索引向量。
        bool inline = copy.GetType().GetElementType().IsValueType;
        int rank = copy.Rank;
        int[] indices = new int[rank];
        for (int d = 0; d < rank; d++) indices[d] = copy.GetLowerBound(d);

        cells: while (true)
        {
            if (copy.GetValue(indices) is { } value)
            {
                var cloned = CloneSlot(value, inline, visited);
                if (inline || !ReferenceEquals(value, cloned)) copy.SetValue(cloned, indices);
            }

            // 最後一維先遞增，抵達上界時往前進位。所有維度都進位即結束。
            for (int d = rank - 1; d >= 0; d--)
            {
                if (indices[d] < copy.GetUpperBound(d))
                {
                    indices[d]++;
                    continue cells;
                }
                indices[d] = copy.GetLowerBound(d);
            }
            return;
        }
    }

    // 判斷欄位或元素是否需要遞迴。只深入內嵌值型別，遇到 class 即停止分析。
    private static bool NeedsVisit(Type type)
    {
        if (type.IsPointer) return false;
#if NET8_0_OR_GREATER
        if (type.IsFunctionPointer) return false;
#endif
        if (!type.IsValueType) return !type.IsSealed || !IsImmutableType(type);
        return !IsImmutableType(type) && GetPlan(type).Fields.Length != 0;
    }

    private sealed class Plan
    {
        internal readonly bool Share;
        internal readonly bool VisitElements;
        internal readonly (FieldInfo Field, bool Inline)[] Fields = [];

        internal Plan(Type type)
        {
            Share = IsImmutableType(type);
            if (Share) return;

            if (type.IsArray)
            {
                VisitElements = NeedsVisit(type.GetElementType());
                return;
            }

            List<(FieldInfo, bool)> fields = [];
            // DeclaredOnly 搭配逐層走訪，包含基底類別的 private 欄位。
            for (var t = type; t is not null && t != typeof(object); t = t.BaseType)
            {
                foreach (var field in t.GetFields(InstanceFields))
                {
                    if (NeedsVisit(field.FieldType))
                        fields.Add((field, field.FieldType.IsValueType));
                }
            }
            Fields = [.. fields];
        }
    }
}
