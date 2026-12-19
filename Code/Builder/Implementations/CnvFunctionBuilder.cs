// Copyright © TW-YTFeathered (https://github.com/TW-YTFeathered)
// SeanOne™ - A Professional Project and Brand.

using SeanOne.Alchemy.Definitions;
using System;

namespace SeanOne.Alchemy.Builder;

public sealed class CnvFunctionBuilder : AlchemyFunctionBuilder<CnvFunctionBuilder, CnvParam>
{
    internal CnvFunctionBuilder(AlchemyBuilder pb) : base(pb, DslMethods.DefaultConvert) { }

    protected override string GetParamString(CnvParam param) => param.ToCnvParamString();

    public CnvFunctionBuilder WithTemp(TempUnit from, TempUnit to) => 
        WithConversion(CnvParam.Temp, from, to);

    public CnvFunctionBuilder WithLength(LengthUnit from, LengthUnit to) =>
        WithConversion(CnvParam.Length, from, to);

    public CnvFunctionBuilder WithWeight(WeightUnit from, WeightUnit to) => 
        WithConversion(CnvParam.Weight, from, to);

    private CnvFunctionBuilder WithConversion<TUnit>(CnvParam param, TUnit from, TUnit to)
        where TUnit : struct, Enum =>
        With(param, $"{from}{DslSymbols.DefaultConversionSeparator}{to}");
}
