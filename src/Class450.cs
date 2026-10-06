using IBApi;

internal sealed class Class450 : GClass63
{
	private Contract contract_0;

	private Order order_0;

	private OrderState orderState_0;

	public Class450(int int_1, Contract contract_1, Order order_1, OrderState orderState_1)
	{
		method_1(int_1);
		method_3(contract_1);
		method_5(order_1);
		method_7(orderState_1);
	}

	public Contract method_2()
	{
		return contract_0;
	}

	public void method_3(Contract contract_1)
	{
		contract_0 = contract_1;
	}

	public Order method_4()
	{
		return order_0;
	}

	public void method_5(Order order_1)
	{
		order_0 = order_1;
	}

	public OrderState method_6()
	{
		return orderState_0;
	}

	public void method_7(OrderState orderState_1)
	{
		orderState_0 = orderState_1;
	}
}
