using System;
using System.Runtime.CompilerServices;
using FXCommonObjects;
using RegistryUtilities;

namespace DAAS.Strategies.MultiHedge;

public class SessionCombination : RegistrySaver
{
	private bool bool_0 = true;

	private string string_0 = string.Empty;

	private string string_1 = string.Empty;

	public FXSession leftSession;

	public FXSession rightSession;

	private OpenMethod openMethod_0;

	private CloseMethod closeMethod_0;

	public bool enabled
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public string leftSessionName
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string rightSessionName
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public OpenMethod openMethod
	{
		[CompilerGenerated]
		get
		{
			return openMethod_0;
		}
		[CompilerGenerated]
		set
		{
			openMethod_0 = value;
		}
	}

	public CloseMethod closeMethod
	{
		[CompilerGenerated]
		get
		{
			return closeMethod_0;
		}
		[CompilerGenerated]
		set
		{
			closeMethod_0 = value;
		}
	}

	public SessionCombination()
	{
	}

	public SessionCombination(bool _enabled, string _leftSessionName, string _rightSessionName, string _openMethod, string _closeMethod)
	{
		enabled = _enabled;
		leftSessionName = _leftSessionName;
		rightSessionName = _rightSessionName;
		openMethod = (OpenMethod)Enum.Parse(typeof(OpenMethod), _openMethod);
		closeMethod = (CloseMethod)Enum.Parse(typeof(CloseMethod), _closeMethod);
	}
}
