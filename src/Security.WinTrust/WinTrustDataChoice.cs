namespace Security.WinTrust;

internal enum WinTrustDataChoice : uint
{
	File = 1u,
	Catalog,
	Blob,
	Signer,
	Certificate
}
