using System;
using APIConnectors;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public sealed class GClass24
{
	private MessageType messageType_0 = MessageType.unknown;

	private string string_0;

	private object object_0;

	public GClass24()
	{
	}

	public GClass24(MessageType messageType_1, object object_1)
	{
		method_1(messageType_1);
		method_3(messageType_1.ToString());
		method_5(object_1);
	}

	public MessageType method_0()
	{
		return messageType_0;
	}

	public void method_1(MessageType messageType_1)
	{
		messageType_0 = messageType_1;
		method_3(messageType_1.ToString());
	}

	public string method_2()
	{
		return string_0;
	}

	public void method_3(string string_1)
	{
		string_0 = string_1;
	}

	public object method_4()
	{
		return object_0;
	}

	public void method_5(object object_1)
	{
		object_0 = object_1;
	}

	public string method_6()
	{
		return JsonConvert.SerializeObject(new Class308<string, string>(method_2(), JsonConvert.SerializeObject(method_4())));
	}

	public bool method_7(string string_1)
	{
		try
		{
			JObject jObject = JObject.Parse(string_1);
			method_3(jObject[Class439.smethod_0(-435405616)].Value<string>());
			method_1(MessageType.unknown);
			Enum.TryParse<MessageType>(method_2(), ignoreCase: true, out var result);
			method_1(result);
			switch (method_0())
			{
			case MessageType.order:
				method_5(new GClass82());
				method_5(JsonConvert.DeserializeObject<GClass82>(jObject[Class439.smethod_0(-435405649)].ToString()));
				break;
			case MessageType.quote:
				method_5(new GClass44());
				method_5(JsonConvert.DeserializeObject<GClass44>(jObject[Class439.smethod_0(-435405649)].ToString()));
				break;
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}
