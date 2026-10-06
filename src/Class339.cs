using System;
using System.Text;
using com.omnesys.rapi;

internal sealed class Class339 : AdmCallbacks
{
	public override void Alert(AlertInfo oInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		oInfo.Dump(stringBuilder);
		Console.Out.Write(stringBuilder);
	}
}
