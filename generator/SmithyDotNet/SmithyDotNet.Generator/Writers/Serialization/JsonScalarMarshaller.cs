using SmithyDotNet.Generator.Model.Shapes;

namespace SmithyDotNet.Generator.Writers.Serialization;

/// <summary>
/// Emits the <c>Utf8JsonWriter</c> calls that serialize a scalar into a JSON body — either a standalone
/// <see cref="Member"/> (nullable value types) or a non-sparse collection element/value (non-nullable).
/// Shared by the request/structure marshaller writers and the collection marshaller (and reusable by a
/// future awsJson writer). HTTP query/header/label conversions are a separate, request-only concern.
/// </summary>
public static class JsonScalarMarshaller
{
    /// <summary>
    /// Emits the writer call(s) for <paramref name="expression"/> (a scalar value of <paramref name="type"/>).
    /// Dispatch is on <see cref="TypeDescriptor.Target"/> and <see cref="TypeDescriptor.IsNullableValueType"/>:
    /// a nullable value type (a standalone member, guarded by the caller's <c>IsSet</c>) unwraps with
    /// <c>.Value</c> and, for float/double, branches through <c>StringUtils.IsSpecial*Value</c> so
    /// NaN/±Infinity serialize as strings; a non-nullable value type (a non-sparse collection leaf) writes
    /// the bare value with no unwrap and no special guard, matching C2J's collection path. An enum
    /// marshals as a <c>string</c> (implicit ConstantClass to string). A timestamp uses its explicit
    /// <c>@timestampFormat</c>, else <paramref name="timestampDefault"/> (the caller's binding default);
    /// this mirrors <see cref="HttpRequestBindings.StringConversion"/>, keeping protocol/binding
    /// defaults out of this writer. A <see cref="TypeDescriptor.MarshallerOverride"/> replaces all of this with a
    /// call to the <c>dataTypeSwap</c> marshaller.
    /// </summary>
    public static void WriteScalar(CodeWriter writer, TypeDescriptor type, string expression, string timestampDefault)
    {
        if (type.MarshallerOverride is { } marshaller)
        {
            var write = MarshallerCommon.IsEpochMilliseconds(marshaller) ? "WriteNumberValue" : "WriteStringValue";
            writer.WriteLine($"context.Writer.{write}({marshaller}({MarshallerCommon.SwapArgument(type, expression)}));");
            return;
        }

        var value = type.IsNullableValueType ? $"{expression}.Value" : expression;
        switch (type.Target)
        {
            case StringShape or EnumShape:
                writer.WriteLine($"context.Writer.WriteStringValue({expression});");
                break;
            case BooleanShape:
                writer.WriteLine($"context.Writer.WriteBooleanValue({value});");
                break;
            case IntegerShape or IntEnumShape or LongShape or ByteShape or ShortShape:
                writer.WriteLine($"context.Writer.WriteNumberValue({value});");
                break;
            case BigIntegerShape or BigDecimalShape:
                writer.WriteLine(ArbitraryPrecisionWrite(type.Target, value));
                break;
            case FloatShape or DoubleShape when type.IsNullableValueType:
                WriteSpecialNumeric(writer, type.Target, expression);
                break;
            case FloatShape or DoubleShape:
                writer.WriteLine($"context.Writer.WriteNumberValue({value});");
                break;
            case TimestampShape:
                WriteTimestamp(writer, type.TimestampFormat ?? timestampDefault, expression, nullable: type.IsNullableValueType);
                break;
            default:
                throw new GeneratorException($"'{type.DotNetType}' is not a body scalar.");
        }
    }

    /// <summary>
    /// Emits the write for a @sparse collection element/value; the emitted code assumes a non-null
    /// value, so it must sit behind a null check. Unwraps the nullable value type with <c>.Value</c>
    /// and writes bare — no float/double NaN guard (that guard is member-only), matching C2J.
    /// </summary>
    public static void WriteNonNullScalar(CodeWriter writer, TypeDescriptor type, string expression, string timestampDefault)
    {
        if (!type.IsNullableValueType)
        {
            throw new GeneratorException($"'{type.DotNetType}' is not a sparse value-type element.");
        }

        switch (type.Target)
        {
            case BooleanShape:
                writer.WriteLine($"context.Writer.WriteBooleanValue({expression}.Value);");
                break;
            case IntegerShape or IntEnumShape or LongShape or FloatShape or DoubleShape or ByteShape or ShortShape:
                writer.WriteLine($"context.Writer.WriteNumberValue({expression}.Value);");
                break;
            case BigIntegerShape or BigDecimalShape:
                writer.WriteLine(ArbitraryPrecisionWrite(type.Target, $"{expression}.Value"));
                break;
            case TimestampShape:
                WriteTimestamp(writer, type.TimestampFormat ?? timestampDefault, expression, nullable: true);
                break;
            default:
                throw new GeneratorException($"'{type.DotNetType}' is not a sparse value-type element.");
        }
    }

    // Utf8JsonWriter has no BigInteger/BigDecimal overload, and going through double or decimal would lose
    // digits, so the runtime helper writes the full value as a raw JSON number.
    // The request is passed so the client's conversion digit limit applies.
    private static string ArbitraryPrecisionWrite(Shape target, string value) =>
        $"StringUtils.Write{(target is BigIntegerShape ? "BigInteger" : "BigDecimal")}Value(context.Writer, {value}, context.Request);";

    private static void WriteSpecialNumeric(CodeWriter writer, Shape target, string expression)
    {
        var suffix = target is FloatShape ? "Float" : "Double";
        writer.OpenBlock($"if (StringUtils.IsSpecial{suffix}Value({expression}.Value))", () =>
        {
            writer.WriteLine($"context.Writer.WriteStringValue(StringUtils.FromSpecial{suffix}Value({expression}.Value));");
        });
        writer.OpenBlock("else", () =>
        {
            writer.WriteLine($"context.Writer.WriteNumberValue({expression}.Value);");
        });
    }

    // The string forms take a DateTime? (a non-nullable DateTime converts implicitly), so only the epoch
    // form differs by nullability - a nullable member unwraps with .Value, a non-nullable leaf does not.
    // epoch-seconds is a JSON number that may carry a fraction, so it goes through the decimal
    // conversion (millisecond precision) rather than truncating to whole seconds.
    private static void WriteTimestamp(CodeWriter writer, string format, string expression, bool nullable)
    {
        var epochValue = nullable ? $"{expression}.Value" : expression;
        writer.WriteLine(format switch
        {
            "date-time" => $"context.Writer.WriteStringValue(StringUtils.FromDateTimeToISO8601WithOptionalMs({expression}));",
            "http-date" => $"context.Writer.WriteStringValue(StringUtils.FromDateTimeToRFC822({expression}));",
            "epoch-seconds" => $"context.Writer.WriteNumberValue(Amazon.Util.AWSSDKUtils.ConvertToUnixEpochSecondsDecimal({epochValue}));",
            _ => throw new GeneratorException($"Unsupported @timestampFormat '{format}'."),
        });
    }
}
