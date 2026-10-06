namespace Security.WinTrust;

internal enum WinTrustDataStateAction : uint
{
	Ignore,
	Verify,
	Close,
	AutoCache,
	AutoCacheFlush
}
