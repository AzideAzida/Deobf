// Copyright (c) 2026 AzideAzida
// This file is part of Deobf, licensed under the MIT License.
// See the LICENSE file in the project root for full license text.

using System;
using System.IO;

namespace Deobf{
    public static class Deobfuscator{
        //Replaces all occurrences of obfuscated names with deobfuscated ones.
        public static void DeobfuscateFile(string Path){
            string Forming = File.ReadAllText(Path);
            foreach(var i in Values.All)
                Forming = Forming.Replace(i.obf, i.name);
            File.WriteAllText(Path, Forming);
        }

        //Deobfuscates the file and prints when it starts and when it ends.
        public static void DeobfuscateFilePrinted(string Path){
            Console.WriteLine("Deobfuscating file " + Path);
            DeobfuscateFile(Path);
            Console.WriteLine("File successfully deobfuscated " + Path);
        }

        //Deobfuscates all files in a directory and all subdirectories.
        public static void DeobfuscateDir(string Path){
            //Yes, it's recursive. If that ever causes any trouble, you should probably reconsider what you're doing. Stake me if you must. 
            foreach(var i in Directory.EnumerateDirectories(Path))
                DeobfuscateDir(i);

            foreach(var i in Directory.EnumerateFiles(Path))
                DeobfuscateFile(i);
        }

        //Deobfuscates the directory and prints when every file deobfuscation starts and when it ends.
        public static void DeobfuscateDirPrinted(string Path){
            foreach(var i in Directory.EnumerateDirectories(Path))
                DeobfuscateDirPrinted(i);

            foreach(var i in Directory.EnumerateFiles(Path))
                DeobfuscateFilePrinted(i);
        }
    }
}