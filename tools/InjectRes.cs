using System;
using System.IO;
using System.Text;
using dnlib.DotNet;
using dnlib.DotNet.Writer;

class InjectRes {
    static int Main(string[] args) {
        // args: inputExe outputExe manifestTsv resDir
        var mod = ModuleDefMD.Load(args[0]);
        var lines = File.ReadAllLines(args[2], Encoding.UTF8);
        int added = 0;
        foreach (var line in lines) {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('\t');
            if (parts.Length < 3) continue;
            string fn = parts[0];
            string resname = parts[2];
            byte[] data = File.ReadAllBytes(Path.Combine(args[3], fn));
            for (int i = mod.Resources.Count - 1; i >= 0; i--)
                if (mod.Resources[i].Name == resname) mod.Resources.RemoveAt(i);
            mod.Resources.Add(new EmbeddedResource(resname, data, ManifestResourceAttributes.Public));
            added++;
        }
        var opts = new ModuleWriterOptions(mod);
        opts.MetaDataOptions.Flags |= MetaDataFlags.PreserveAll | MetaDataFlags.KeepOldMaxStack;
        mod.Write(args[1], opts);
        Console.WriteLine("added " + added + " resources -> " + args[1]);
        return 0;
    }
}
