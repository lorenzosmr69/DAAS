using System.Collections.Generic;
using System.Diagnostics;

internal sealed class Class155<T, U, V, W, X, Y, Z, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T gparam_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly U gparam_1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly V gparam_2;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly W gparam_3;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly X gparam_4;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly Y gparam_5;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly Z gparam_6;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T7 gparam_7;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T8 gparam_8;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T9 gparam_9;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T10 gparam_10;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T11 gparam_11;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T12 gparam_12;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T13 gparam_13;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T14 gparam_14;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T15 gparam_15;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T16 gparam_16;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T17 gparam_17;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T18 gparam_18;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T19 gparam_19;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T20 gparam_20;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T21 gparam_21;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T22 gparam_22;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T23 gparam_23;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T24 gparam_24;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T25 gparam_25;

	public T dealId => gparam_0;

	public U exchange1 => gparam_1;

	public V exchange2 => gparam_2;

	public W symbol1 => gparam_3;

	public X symbol2 => gparam_4;

	public Y side1 => gparam_5;

	public Z side2 => gparam_6;

	public T7 lots1 => gparam_7;

	public T8 lots2 => gparam_8;

	public T9 opentime1 => gparam_9;

	public T10 opentime2 => gparam_10;

	public T11 openPrice1 => gparam_11;

	public T12 openPrice2 => gparam_12;

	public T13 openExecTime1 => gparam_13;

	public T14 openExecTime2 => gparam_14;

	public T15 openSlippage1 => gparam_15;

	public T16 openSlippage2 => gparam_16;

	public T17 closeTime1 => gparam_17;

	public T18 closeTime2 => gparam_18;

	public T19 closePrice1 => gparam_19;

	public T20 closePrice2 => gparam_20;

	public T21 closeExecTime1 => gparam_21;

	public T22 closeExecTime2 => gparam_22;

	public T23 closeSlippage1 => gparam_23;

	public T24 CloseSlippage2 => gparam_24;

	public T25 profit => gparam_25;

	[DebuggerHidden]
	public Class155(T dealId, U exchange1, V exchange2, W symbol1, X symbol2, Y side1, Z side2, T7 lots1, T8 lots2, T9 opentime1, T10 opentime2, T11 openPrice1, T12 openPrice2, T13 openExecTime1, T14 openExecTime2, T15 openSlippage1, T16 openSlippage2, T17 closeTime1, T18 closeTime2, T19 closePrice1, T20 closePrice2, T21 closeExecTime1, T22 closeExecTime2, T23 closeSlippage1, T24 CloseSlippage2, T25 profit)
	{
		gparam_0 = dealId;
		gparam_1 = exchange1;
		gparam_2 = exchange2;
		gparam_3 = symbol1;
		gparam_4 = symbol2;
		gparam_5 = side1;
		gparam_6 = side2;
		gparam_7 = lots1;
		gparam_8 = lots2;
		gparam_9 = opentime1;
		gparam_10 = opentime2;
		gparam_11 = openPrice1;
		gparam_12 = openPrice2;
		gparam_13 = openExecTime1;
		gparam_14 = openExecTime2;
		gparam_15 = openSlippage1;
		gparam_16 = openSlippage2;
		gparam_17 = closeTime1;
		gparam_18 = closeTime2;
		gparam_19 = closePrice1;
		gparam_20 = closePrice2;
		gparam_21 = closeExecTime1;
		gparam_22 = closeExecTime2;
		gparam_23 = closeSlippage1;
		gparam_24 = CloseSlippage2;
		gparam_25 = profit;
	}

	[DebuggerHidden]
	public override bool Equals(object obj)
	{
		Class155<T, U, V, W, X, Y, Z, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25> @class = obj as Class155<T, U, V, W, X, Y, Z, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25>;
		if (this != @class)
		{
			if (@class != null && EqualityComparer<T>.Default.Equals(gparam_0, @class.gparam_0) && EqualityComparer<U>.Default.Equals(gparam_1, @class.gparam_1) && EqualityComparer<V>.Default.Equals(gparam_2, @class.gparam_2) && EqualityComparer<W>.Default.Equals(gparam_3, @class.gparam_3) && EqualityComparer<X>.Default.Equals(gparam_4, @class.gparam_4) && EqualityComparer<Y>.Default.Equals(gparam_5, @class.gparam_5) && EqualityComparer<Z>.Default.Equals(gparam_6, @class.gparam_6) && EqualityComparer<T7>.Default.Equals(gparam_7, @class.gparam_7) && EqualityComparer<T8>.Default.Equals(gparam_8, @class.gparam_8) && EqualityComparer<T9>.Default.Equals(gparam_9, @class.gparam_9) && EqualityComparer<T10>.Default.Equals(gparam_10, @class.gparam_10) && EqualityComparer<T11>.Default.Equals(gparam_11, @class.gparam_11) && EqualityComparer<T12>.Default.Equals(gparam_12, @class.gparam_12) && EqualityComparer<T13>.Default.Equals(gparam_13, @class.gparam_13) && EqualityComparer<T14>.Default.Equals(gparam_14, @class.gparam_14) && EqualityComparer<T15>.Default.Equals(gparam_15, @class.gparam_15) && EqualityComparer<T16>.Default.Equals(gparam_16, @class.gparam_16) && EqualityComparer<T17>.Default.Equals(gparam_17, @class.gparam_17) && EqualityComparer<T18>.Default.Equals(gparam_18, @class.gparam_18) && EqualityComparer<T19>.Default.Equals(gparam_19, @class.gparam_19) && EqualityComparer<T20>.Default.Equals(gparam_20, @class.gparam_20) && EqualityComparer<T21>.Default.Equals(gparam_21, @class.gparam_21) && EqualityComparer<T22>.Default.Equals(gparam_22, @class.gparam_22) && EqualityComparer<T23>.Default.Equals(gparam_23, @class.gparam_23) && EqualityComparer<T24>.Default.Equals(gparam_24, @class.gparam_24))
			{
				return EqualityComparer<T25>.Default.Equals(gparam_25, @class.gparam_25);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((((((((((((((((((((((((-1097697405 + EqualityComparer<T>.Default.GetHashCode(gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(gparam_4)) * -1521134295 + EqualityComparer<Y>.Default.GetHashCode(gparam_5)) * -1521134295 + EqualityComparer<Z>.Default.GetHashCode(gparam_6)) * -1521134295 + EqualityComparer<T7>.Default.GetHashCode(gparam_7)) * -1521134295 + EqualityComparer<T8>.Default.GetHashCode(gparam_8)) * -1521134295 + EqualityComparer<T9>.Default.GetHashCode(gparam_9)) * -1521134295 + EqualityComparer<T10>.Default.GetHashCode(gparam_10)) * -1521134295 + EqualityComparer<T11>.Default.GetHashCode(gparam_11)) * -1521134295 + EqualityComparer<T12>.Default.GetHashCode(gparam_12)) * -1521134295 + EqualityComparer<T13>.Default.GetHashCode(gparam_13)) * -1521134295 + EqualityComparer<T14>.Default.GetHashCode(gparam_14)) * -1521134295 + EqualityComparer<T15>.Default.GetHashCode(gparam_15)) * -1521134295 + EqualityComparer<T16>.Default.GetHashCode(gparam_16)) * -1521134295 + EqualityComparer<T17>.Default.GetHashCode(gparam_17)) * -1521134295 + EqualityComparer<T18>.Default.GetHashCode(gparam_18)) * -1521134295 + EqualityComparer<T19>.Default.GetHashCode(gparam_19)) * -1521134295 + EqualityComparer<T20>.Default.GetHashCode(gparam_20)) * -1521134295 + EqualityComparer<T21>.Default.GetHashCode(gparam_21)) * -1521134295 + EqualityComparer<T22>.Default.GetHashCode(gparam_22)) * -1521134295 + EqualityComparer<T23>.Default.GetHashCode(gparam_23)) * -1521134295 + EqualityComparer<T24>.Default.GetHashCode(gparam_24)) * -1521134295 + EqualityComparer<T25>.Default.GetHashCode(gparam_25);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		string format = Class439.smethod_0(-435408448);
		object[] array = new object[26];
		T val = gparam_0;
		array[0] = ((val != null) ? val.ToString() : null);
		U val2 = gparam_1;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		V val3 = gparam_2;
		array[2] = ((val3 != null) ? val3.ToString() : null);
		W val4 = gparam_3;
		array[3] = ((val4 != null) ? val4.ToString() : null);
		X val5 = gparam_4;
		array[4] = ((val5 != null) ? val5.ToString() : null);
		Y val6 = gparam_5;
		array[5] = ((val6 != null) ? val6.ToString() : null);
		Z val7 = gparam_6;
		array[6] = ((val7 != null) ? val7.ToString() : null);
		T7 val8 = gparam_7;
		array[7] = ((val8 != null) ? val8.ToString() : null);
		T8 val9 = gparam_8;
		array[8] = ((val9 != null) ? val9.ToString() : null);
		T9 val10 = gparam_9;
		array[9] = ((val10 != null) ? val10.ToString() : null);
		T10 val11 = gparam_10;
		array[10] = ((val11 != null) ? val11.ToString() : null);
		T11 val12 = gparam_11;
		array[11] = ((val12 != null) ? val12.ToString() : null);
		T12 val13 = gparam_12;
		array[12] = ((val13 != null) ? val13.ToString() : null);
		T13 val14 = gparam_13;
		array[13] = ((val14 != null) ? val14.ToString() : null);
		T14 val15 = gparam_14;
		array[14] = ((val15 != null) ? val15.ToString() : null);
		T15 val16 = gparam_15;
		array[15] = ((val16 != null) ? val16.ToString() : null);
		T16 val17 = gparam_16;
		array[16] = ((val17 != null) ? val17.ToString() : null);
		T17 val18 = gparam_17;
		array[17] = ((val18 != null) ? val18.ToString() : null);
		T18 val19 = gparam_18;
		array[18] = ((val19 != null) ? val19.ToString() : null);
		T19 val20 = gparam_19;
		array[19] = ((val20 != null) ? val20.ToString() : null);
		T20 val21 = gparam_20;
		array[20] = ((val21 != null) ? val21.ToString() : null);
		T21 val22 = gparam_21;
		array[21] = ((val22 != null) ? val22.ToString() : null);
		T22 val23 = gparam_22;
		array[22] = ((val23 != null) ? val23.ToString() : null);
		T23 val24 = gparam_23;
		array[23] = ((val24 != null) ? val24.ToString() : null);
		T24 val25 = gparam_24;
		array[24] = ((val25 != null) ? val25.ToString() : null);
		T25 val26 = gparam_25;
		array[25] = ((val26 != null) ? val26.ToString() : null);
		return string.Format(null, format, array);
	}
}
