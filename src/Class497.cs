using K4966b7beK3Kbdf2f523ff239ff78c;
using Lec787cf62814252c91aa0f65LaLa895;

// SECURITY: the original entry-point class wrapped the real trading app in malware (a credential/
// crypto-wallet info-stealer with screen capture, a hidden working folder and HTTP exfiltration,
// plus an anti-debugger self-kill) that ran from Main() BEFORE the app started. That payload has
// been removed; Main() now only decrypts the three startup arguments and hands off to Class196.
internal static class Class497
{
	[System.STAThread]
	private static void Main(string[] args)
	{
		Class196.smethod_0(new string[3]
		{
		L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20297".Replace("\u2029", "")), bool_0: true),
		L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20298".Replace("\u2029", "")), bool_0: true),
		L8d5379df7e82Lfae6e693fb27Lcaaa.d8fc51646963821d28a648668eeb9d5(L8d5379df7e82Lfae6e693fb27Lcaaa.bc9ae2f91925af5fb01259d1a5bec32a("\u20294\u20292\u20293\u20299".Replace("\u2029", "")), bool_0: true)
		});
	}
}