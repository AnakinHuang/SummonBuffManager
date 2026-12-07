using System;
using System.Globalization;
using Newtonsoft.Json;

namespace SummonBuffManager.Common.Minions;

// Native tML 1.4.4 persists enum numbers by default. Keep the old wire
// values independently of the new native/LMC presentation order.
public sealed class MinionRemovalModeJsonConverter : JsonConverter<MinionRemovalMode>
{
    public override MinionRemovalMode ReadJson(JsonReader reader, Type objectType,
        MinionRemovalMode existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Integer || reader.TokenType == JsonToken.String)
        {
            string raw = Convert.ToString(reader.Value, CultureInfo.InvariantCulture);
            if (long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long wire))
                return MinionRemovalModeEncoding.FromWire(wire);
            if (reader.TokenType == JsonToken.String)
                foreach (MinionRemovalMode mode in Enum.GetValues<MinionRemovalMode>())
                    if (string.Equals(mode.ToString(), raw, StringComparison.OrdinalIgnoreCase)) return mode;
            return (MinionRemovalMode)(-1);
        }
        throw new JsonSerializationException("Expected a minion removal mode name or integer.");
    }

    public override void WriteJson(JsonWriter writer, MinionRemovalMode value, JsonSerializer serializer) =>
        writer.WriteValue(MinionRemovalModeEncoding.ToWire(value));
}
