Deobf is a C# tool that deobfuscates decompiled code for 1.12.2 minecraft mods. It uses mapping files taken from https://github.com/SimplyProgrammer/Minecraft-Deobfuscator3000

Deobf is licensed under the MIT license.

Usage as a net10.0 executable: The console will print "Please input the directory". After which you should input the directory to be deobfuscated.

Usage as a netstandard2.1 library:
    Deobf contains 2 public classes, both of them static. Deobf.Deobfuscator and Deobf.Values.

    Deobf.Deobfuscator:
        Method, DeobfuscateFile         : Replaces all occurrences of obfuscated names with deobfuscated ones.
        Method, DeobfuscateFilePrinted  : Deobfuscates the file and prints when it starts and when it ends.
        Method, DeobfuscateDir          : Deobfuscates all files in a directory and all subdirectories.
        Method, DeobfuscateDirPrinted   : Deobfuscates the directory and prints when every file deobfuscation starts and when it ends.

    Deobf.Values:
        Field, All  : Contains all obfuscated names with the deobfuscated name.
            It is an array that contains (string obf, string name) tuples, where "obf" is de obfuscated name and "name" is the deobfuscated name.

Due to how Deobf works, *any* string that just so happens to be an obfuscated name, in *any* context, in *any* file will be replaced. Be wary of this!
