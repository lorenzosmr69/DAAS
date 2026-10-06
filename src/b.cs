using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using DAAS.Strategies;

[XmlRoot("TrailingTemplate")]
public sealed class b
{
	private OrderManagmentOptions orderManagmentOptions_0 = new OrderManagmentOptions();

	private OrderManagmentOptions orderManagmentOptions_1 = new OrderManagmentOptions();

	private OrderManagmentOptions orderManagmentOptions_2 = new OrderManagmentOptions();

	[XmlAttribute]
	public OrderManagmentOptions trailingOptions1
	{
		[CompilerGenerated]
		get
		{
			return orderManagmentOptions_0;
		}
		[CompilerGenerated]
		set
		{
			orderManagmentOptions_0 = value;
		}
	}

	[XmlAttribute]
	public OrderManagmentOptions trailingOptions2
	{
		[CompilerGenerated]
		get
		{
			return orderManagmentOptions_1;
		}
		[CompilerGenerated]
		set
		{
			orderManagmentOptions_1 = value;
		}
	}

	[XmlAttribute]
	public OrderManagmentOptions trailingOptions3
	{
		[CompilerGenerated]
		get
		{
			return orderManagmentOptions_2;
		}
		[CompilerGenerated]
		set
		{
			orderManagmentOptions_2 = value;
		}
	}
}
