using IBApi;

internal sealed class Class456
{
	private Contract contract_0;

	private Order order_0;

	private OrderState orderState_0;

	public Class456(Contract contract_1, Order order_1, OrderState orderState_1)
	{
		method_1(contract_1);
		method_3(order_1);
		method_5(orderState_1);
	}

	public Contract method_0()
	{
		return contract_0;
	}

	public void method_1(Contract contract_1)
	{
		contract_0 = contract_1;
	}

	public Order method_2()
	{
		return order_0;
	}

	public void method_3(Order order_1)
	{
		order_0 = order_1;
	}

	public OrderState method_4()
	{
		return orderState_0;
	}

	public void method_5(OrderState orderState_1)
	{
		orderState_0 = orderState_1;
	}
}
