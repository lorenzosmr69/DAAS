using System;

// Reconstructed stub. The original assembly contained a 'WinId' helper (a machine/hardware
// unique-id provider used for licensing) that did not survive de4dot + ILSpy decompilation.
// Its only reference is Class409.smethod_1() (WinId.GetUniqueIdentifier().ToString()), and
// Class409 itself is otherwise unreferenced (dead code), so this stub only needs to satisfy
// the compiler. It returns a stable per-machine string.
internal static class WinId
{
	public static string GetUniqueIdentifier()
	{
		return Environment.MachineName;
	}
}
