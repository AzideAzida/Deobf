// Copyright (c) 2026 AzideAzida
// This file is part of Deobf, licensed under the MIT License.
// See the LICENSE file in the project root for full license text.

using System;

namespace Deobf{
    internal static class Program{
        private static void Main(){
            Console.WriteLine("Please input the directory");
            Deobfuscator.DeobfuscateDir(Console.ReadLine()!);
        }
    }
}