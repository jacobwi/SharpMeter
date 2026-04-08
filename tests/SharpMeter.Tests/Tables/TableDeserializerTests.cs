using SharpMeter.Core;
using SharpMeter.Core.Protocol;
using SharpMeter.Core.Tables;
using SharpMeter.Core.Tables.Attributes;
using Xunit;

namespace SharpMeter.Tests.Tables;

/// <summary>
///     Tests for table deserialization across all three definition strategies.
/// </summary>
public sealed class TableDeserializerTests
{
	#region Built-in Definition Tests

	[Fact]
	public void Deserialize_ST1_WithBuiltInDefinition_ParsesManufacturer()
	{
		var data = new byte[32];
		"GE\0\0"u8.CopyTo(data.AsSpan(0, 4));
		"I210+\0\0\0"u8.CopyTo(data.AsSpan(4, 8));
		data[12] = 3; // HW version
		data[14] = 5; // FW version
		"SERIAL0000000001"u8.CopyTo(data.AsSpan(16, 16));

		var registry = new TableRegistry();
		Result<ParsedTable> result = registry.Deserialize(1, data);

		Assert.True(result.IsSuccess);
		Assert.Equal("GE", result.Value.GetValue("MANUFACTURER"));
		Assert.Equal("I210+", result.Value.GetValue("ED_MODEL"));
		Assert.Equal("3", result.Value.GetValue("HW_VERSION_NUMBER"));
		Assert.Equal("5", result.Value.GetValue("FW_VERSION_NUMBER"));
		Assert.Equal("SERIAL0000000001", result.Value.GetValue("MFG_SERIAL_NUMBER"));
	}

	[Fact]
	public void Deserialize_ST52_Clock_ParsesDateTime()
	{
		byte[] data = [26, 4, 6, 14, 30, 0, 0b00100001]; // 2026-04-06 14:30:00, Monday, DST

		var registry = new TableRegistry();
		Result<ParsedTable> result = registry.Deserialize(52, data);

		Assert.True(result.IsSuccess);
		Assert.Equal("26", result.Value.GetValue("YEAR"));
		Assert.Equal("4", result.Value.GetValue("MONTH"));
		Assert.Equal("6", result.Value.GetValue("DAY"));
		Assert.Equal("14", result.Value.GetValue("HOUR"));
		Assert.Equal("30", result.Value.GetValue("MINUTE"));

		ParsedTableField? qual = result.Value.GetField("TIME_DATE_QUAL");
		Assert.NotNull(qual);
		Assert.True(qual.BitFields.Length > 0);
	}

	[Fact]
	public void Deserialize_UnregisteredTable_ReturnsError()
	{
		var registry = new TableRegistry();
		Result<ParsedTable> result = registry.Deserialize(9999, new byte[10]);

		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.FramingError, result.Error.Code);
	}

	#endregion

	#region Fluent Builder Tests

	[Fact]
	public void FluentBuilder_DefinesAndParses_CustomTable()
	{
		TableDefinition definition = TableDefinitionBuilder.Manufacturing(64, "Config Constants")
			.WithSize(10)
			.UInt8("BYTE_FIELD", "A byte field")
			.UInt16("WORD_FIELD", "A word field")
			.Ascii("TEXT_FIELD", 4, "A text field")
			.Enum("MODE", "Operating mode", (0, "Off"), (1, "On"), (2, "Standby"))
			.Build();

		Assert.Equal((ushort)(2048 + 64), definition.TableId);
		Assert.Equal("MT64", definition.DisplayName);
		Assert.False(definition.IsStandard);

		byte[] data = [0x42, 0x01, 0x00, 0x54, 0x45, 0x53, 0x54, 0x01, 0x00, 0x00];
		Result<ParsedTable> result = TableDeserializer.Deserialize(definition, data);

		Assert.True(result.IsSuccess);
		Assert.Equal("66", result.Value.GetValue("BYTE_FIELD")); // 0x42 = 66
		Assert.Equal("256", result.Value.GetValue("WORD_FIELD")); // 0x0100 = 256
		Assert.Equal("TEST", result.Value.GetValue("TEXT_FIELD"));
		Assert.Equal("On (1)", result.Value.GetValue("MODE"));
	}

	[Fact]
	public void FluentBuilder_BitField_ExtractsBitsCorrectly()
	{
		TableDefinition definition = TableDefinitionBuilder.Standard(99, "Bit Test")
			.WithSize(1)
			.BitField("FLAGS", 1, "Test flags", bits =>
			{
				bits.Flag("BIT0", 0);
				bits.Flag("BIT1", 1);
				bits.Bits("NIBBLE", 4, 4, (0, "Zero"), (15, "Max"));
			})
			.Build();

		byte[] data = [0xF3]; // bits: 1111_0011 → BIT0=1, BIT1=1, NIBBLE=15
		Result<ParsedTable> result = TableDeserializer.Deserialize(definition, data);

		Assert.True(result.IsSuccess);
		ParsedTableField? field = result.Value.GetField("FLAGS");
		Assert.NotNull(field);

		ParsedBitField bit0 = field.BitFields.First(b => b.Name == "BIT0");
		Assert.Equal(1, bit0.Value);
		Assert.Equal("True", bit0.DisplayValue);

		ParsedBitField nibble = field.BitFields.First(b => b.Name == "NIBBLE");
		Assert.Equal(15, nibble.Value);
		Assert.Equal("Max (15)", nibble.DisplayValue);
	}

	#endregion

	#region Attribute-Based Tests

	[PsemTable(1, "Manufacturer ID", ExpectedSize = 32)]
	public sealed class TestManufacturerTable
	{
		[TableField(0, 4, FieldType.Ascii, Description = "Manufacturer code")]
		public string Manufacturer { get; init; } = string.Empty;

		[TableField(4, 8, FieldType.Ascii)] public string Model { get; init; } = string.Empty;

		[TableField(12, 1, FieldType.UInt8)] public byte HwVersion { get; init; }

		[TableField(14, 1, FieldType.UInt8)] public byte FwVersion { get; init; }

		[TableField(16, 16, FieldType.Ascii)] public string SerialNumber { get; init; } = string.Empty;
	}

	[Fact]
	public void AttributeMapper_Deserializes_StronglyTyped()
	{
		var data = new byte[32];
		"MOKA"u8.CopyTo(data.AsSpan(0, 4));
		"EMULATOR"u8.CopyTo(data.AsSpan(4, 8));
		data[12] = 2;
		data[14] = 7;
		"SN00000000000001"u8.CopyTo(data.AsSpan(16, 16));

		Result<TestManufacturerTable> result = TableMapper.Deserialize<TestManufacturerTable>(data);

		Assert.True(result.IsSuccess);
		Assert.Equal("MOKA", result.Value.Manufacturer);
		Assert.Equal("EMULATOR", result.Value.Model);
		Assert.Equal(2, result.Value.HwVersion);
		Assert.Equal(7, result.Value.FwVersion);
		Assert.Equal("SN00000000000001", result.Value.SerialNumber);
	}

	[Fact]
	public void AttributeMapper_BuildDefinition_CreatesTableDefinition()
	{
		Result<TableDefinition> result = TableMapper.BuildDefinition<TestManufacturerTable>();

		Assert.True(result.IsSuccess);
		Assert.Equal((ushort)1, result.Value.TableId);
		Assert.Equal("Manufacturer ID", result.Value.Name);
		Assert.Equal(32, result.Value.ExpectedSize);
		Assert.Equal(5, result.Value.Fields.Length);
		Assert.Equal("Manufacturer", result.Value.Fields[0].Name);
	}

	[Fact]
	public void Registry_RegisterFromAttributes_Works()
	{
		var registry = new TableRegistry();
		registry.RegisterFromAttributes<TestManufacturerTable>();

		// The attribute-based definition overrides the built-in ST1
		TableDefinition? def = registry.GetDefinition(1);
		Assert.NotNull(def);
		Assert.Equal("Manufacturer ID", def.Name);
	}

	#endregion

	#region JSON Loader Tests

	[Fact]
	public void JsonLoader_ParsesSingleDefinition()
	{
		const string json = """
		                    {
		                    	"tableId": 100,
		                    	"name": "Custom Table",
		                    	"description": "A test table",
		                    	"expectedSize": 5,
		                    	"fields": [
		                    		{ "name": "BYTE_VAL", "offset": 0, "size": 1, "type": "uint8", "description": "A byte" },
		                    		{ "name": "TEXT_VAL", "offset": 1, "size": 4, "type": "ascii", "description": "A string" }
		                    	]
		                    }
		                    """;

		Result<TableDefinition> result = TableDefinitionLoader.FromJson(json);

		Assert.True(result.IsSuccess);
		Assert.Equal((ushort)100, result.Value.TableId);
		Assert.Equal("Custom Table", result.Value.Name);
		Assert.Equal(5, result.Value.ExpectedSize);
		Assert.Equal(2, result.Value.Fields.Length);
		Assert.Equal(FieldType.UInt8, result.Value.Fields[0].Type);
		Assert.Equal(FieldType.Ascii, result.Value.Fields[1].Type);
	}

	[Fact]
	public void JsonLoader_ParsesArray()
	{
		const string json = """
		                    [
		                    	{ "tableId": 200, "name": "T200", "fields": [{ "name": "A", "offset": 0, "size": 1, "type": "uint8" }] },
		                    	{ "tableId": 201, "name": "T201", "fields": [{ "name": "B", "offset": 0, "size": 2, "type": "ascii" }] }
		                    ]
		                    """;

		Result<IReadOnlyList<TableDefinition>> result = TableDefinitionLoader.FromJsonArray(json);

		Assert.True(result.IsSuccess);
		Assert.Equal(2, result.Value.Count);
		Assert.Equal((ushort)200, result.Value[0].TableId);
		Assert.Equal((ushort)201, result.Value[1].TableId);
	}

	[Fact]
	public void JsonLoader_WithEnumField_ParsesCorrectly()
	{
		const string json = """
		                    {
		                    	"tableId": 300,
		                    	"name": "Enum Test",
		                    	"fields": [{
		                    		"name": "STATUS",
		                    		"offset": 0,
		                    		"size": 1,
		                    		"type": "enum",
		                    		"enumValues": { "0": "Off", "1": "On", "2": "Standby" }
		                    	}]
		                    }
		                    """;

		Result<TableDefinition> result = TableDefinitionLoader.FromJson(json);
		Assert.True(result.IsSuccess);

		Result<ParsedTable> parsed = TableDeserializer.Deserialize(result.Value, new byte[] { 0x01 });
		Assert.True(parsed.IsSuccess);
		Assert.Equal("On (1)", parsed.Value.GetValue("STATUS"));
	}

	[Fact]
	public void JsonLoader_InvalidJson_ReturnsError()
	{
		Result<TableDefinition> result = TableDefinitionLoader.FromJson("not valid json");
		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.FramingError, result.Error.Code);
	}

	[Fact]
	public void Registry_LoadFromJson_RegistersDefinition()
	{
		const string json = """
		                    { "tableId": 500, "name": "JSON Table", "fields": [{ "name": "X", "offset": 0, "size": 1, "type": "uint8" }] }
		                    """;

		var registry = new TableRegistry();
		registry.LoadFromJson(json);

		Assert.True(registry.HasDefinition(500));
		Assert.Equal("JSON Table", registry.GetDefinition(500)!.Name);
	}

	#endregion
}
