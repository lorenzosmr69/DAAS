using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace CryptoWebSocketAPI;

public static class DataConverter
{
	private static JsonSerializerSettings jsonSerializerSettings_0 = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver(),
		DateFormatHandling = DateFormatHandling.IsoDateFormat,
		DateTimeZoneHandling = DateTimeZoneHandling.Utc,
		FloatParseHandling = FloatParseHandling.Decimal,
		MissingMemberHandling = MissingMemberHandling.Ignore,
		NullValueHandling = NullValueHandling.Ignore,
		Converters = new List<JsonConverter>
		{
			new StringEnumConverter()
		}
	};

	public static string Decode(string wireData)
	{
		byte[] buffer = Convert.FromBase64String(wireData);
		string text = null;
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			MemoryStream memoryStream2 = new MemoryStream(buffer);
			try
			{
				DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Decompress);
				try
				{
					deflateStream.CopyTo(memoryStream);
					memoryStream.Position = 0L;
					StreamReader streamReader = new StreamReader(memoryStream);
					try
					{
						return streamReader.ReadToEnd();
					}
					finally
					{
						((IDisposable)streamReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)deflateStream).Dispose();
				}
			}
			finally
			{
				((IDisposable)memoryStream2).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}
}
