using System;
using System.Diagnostics;

public static class GClass62
{
	public static string smethod_0(this Exception exception_0)
	{
		StackFrame frame = new StackTrace(exception_0, fNeedFileInfo: true).GetFrame(0);
		return string.Format(Class439.smethod_0(-435285972), frame.GetFileLineNumber(), frame.GetFileColumnNumber(), frame.GetMethod(), Environment.NewLine, frame.GetFileName(), exception_0.Message);
	}
}
