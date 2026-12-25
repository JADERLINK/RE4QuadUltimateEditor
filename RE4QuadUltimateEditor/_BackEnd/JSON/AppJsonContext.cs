using System.Text.Json.Serialization;

namespace JSON;

[JsonSerializable(typeof(ushort[]))]
[JsonSerializable(typeof(float[]))]
[JsonSerializable(typeof(string[]))]
internal partial class AppJsonContext : JsonSerializerContext
{
}