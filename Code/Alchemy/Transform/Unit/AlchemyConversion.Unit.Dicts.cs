// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using SeanOne.Alchemy.Definitions;
using System;
using System.Collections.Generic;
using static SeanOne.Alchemy.UnitConversions.UnitConversion;

namespace SeanOne.Alchemy;

internal static class AlchemyConverterUnitDict
{
    static AlchemyConverterUnitDict()
    {
        ActionsTemperature = InitUnitDict<TemperatureUnit>(TemperatureConverter.Convert);
        ActionsWeight = InitUnitDict<WeightUnit>(WeightConverter.Convert);
        ActionsLength = InitUnitDict<LengthUnit>(LengthConverter.Convert);
    }

    private static Dictionary<string, Func<double, double>> InitUnitDict<T>(Func<double, T, T, double> convertFunc) where T : struct, Enum
    {
        Dictionary<string, Func<double, double>> dict = new(DslConfig.StringKeyComparer);
        var units = Enum.GetValues(typeof(T));

        foreach (T from in units)
        {
            foreach (T to in units)
            {
                if (EqualityComparer<T>.Default.Equals(from, to)) continue; // 不需要自己轉自己

                Func<double, double> convert = value => convertFunc(value, from, to);

                foreach (var sep in DslSymbols.ConversionSeparators)
                    dict[$"{from}{sep}{to}"] = convert;
            }
        }

        return dict;
    }

    /// <summary>
    /// 處理溫度轉換的字典
    /// </summary>
    public static IReadOnlyDictionary<string, Func<double, double>> ActionsTemperature { get; private set; }

    /// <summary>
    /// 處理重量轉換的字典
    /// </summary>
    public static IReadOnlyDictionary<string, Func<double, double>> ActionsWeight { get; private set; }

    /// <summary>
    /// 處理長度轉換的字典
    /// </summary>
    public static IReadOnlyDictionary<string, Func<double, double>> ActionsLength { get; private set; }
}
