// CSEL Exe 注册 — 为每个命令提供游戏内真实的 exe 文件形式
//
// 核心思路（与游戏原生的 exe 占位符机制完全一致）：
//   1. 在 PortExploits 中注册 CSEL exe（对应 crackExeData / cracks / exeNums）
//   2. 通过 ComputerLoader.filter 补丁，让 #CSEL_XXX# 占位符解析成真实 exe 数据
//   3. 于是任何扩展/模组都可以像写 #SSH_CRACK# 一样使用 #CSEL_CRACKALL#，
//      例如：<file path="bin" name="crackall.exe">#CSEL_CRACKALL#</file>
//   4. 玩家运行 crackall.exe 时，游戏正常解析，随后由 Plugin 的
//      launchExecutable 补丁（P5）转成 CSEL 命令执行
//
// 联动示例（AptMod 的 Corresponding.txt）：
//   crackall #CSEL_CRACKALL# crackall.exe
//   ga       #CSEL_GIVEADMIN# ga.exe

using System;
using System.Collections.Generic;
using Hacknet;

namespace CSEL
{
    internal static class Exes
    {
        /// <summary>单个 CSEL exe 的定义。</summary>
        private struct ExeDef
        {
            public int Port;
            public string Command;    // 对应命令名（crackall / ga ...）
            public string FileName;   // 游戏内 exe 文件名（crackall.exe）
            public string Placeholder; // #CSEL_XXX#
        }

        // 端口段：65500-65539 保留给 CSEL exe（远离游戏所有真实端口）
        private static readonly ExeDef[] Definitions =
        {
            new ExeDef { Port = 65500, Command = "crackall",  FileName = "crackall.exe",   Placeholder = "#CSEL_CRACKALL#" },
            new ExeDef { Port = 65501, Command = "ga",        FileName = "ga.exe",         Placeholder = "#CSEL_GIVEADMIN#" },
            new ExeDef { Port = 65502, Command = "find",      FileName = "find.exe",       Placeholder = "#CSEL_FIND#" },
            new ExeDef { Port = 65503, Command = "sysinfo",   FileName = "sysinfo.exe",    Placeholder = "#CSEL_SYSINFO#" },
            new ExeDef { Port = 65504, Command = "wmi",       FileName = "wmi.exe",        Placeholder = "#CSEL_WMI#" },
            new ExeDef { Port = 65505, Command = "clog",      FileName = "clog.exe",       Placeholder = "#CSEL_CLOG#" },
            new ExeDef { Port = 65506, Command = "kfbs",      FileName = "kfbs.exe",       Placeholder = "#CSEL_KFBS#" },
            new ExeDef { Port = 65507, Command = "xrestore",  FileName = "xrestore.exe",   Placeholder = "#CSEL_XRESTORE#" },
            new ExeDef { Port = 65508, Command = "pscan",     FileName = "pscan.exe",      Placeholder = "#CSEL_PSCAN#" },
            new ExeDef { Port = 65509, Command = "listmods",  FileName = "listmods.exe",   Placeholder = "#CSEL_LISTMODS#" },
            new ExeDef { Port = 65510, Command = "modinfo",   FileName = "modinfo.exe",    Placeholder = "#CSEL_MODINFO#" },
            new ExeDef { Port = 65511, Command = "listdir",   FileName = "listdir.exe",    Placeholder = "#CSEL_LISTDIR#" },
            new ExeDef { Port = 65512, Command = "fullscreen",FileName = "fullscreen.exe", Placeholder = "#CSEL_FULLSCREEN#" },
            new ExeDef { Port = 65513, Command = "credits",   FileName = "credits.exe",    Placeholder = "#CSEL_CREDITS#" },
            new ExeDef { Port = 65514, Command = "ap",        FileName = "ap.exe",         Placeholder = "#CSEL_GETADMINPASS#" },
            new ExeDef { Port = 65515, Command = "scall",     FileName = "scall.exe",      Placeholder = "#CSEL_SCALL#" },
            new ExeDef { Port = 65516, Command = "users",     FileName = "users.exe",      Placeholder = "#CSEL_USERS#" },
            new ExeDef { Port = 65517, Command = "useradd",   FileName = "useradd.exe",    Placeholder = "#CSEL_USERADD#" },
            new ExeDef { Port = 65518, Command = "userdel",   FileName = "userdel.exe",    Placeholder = "#CSEL_USERDEL#" },
            new ExeDef { Port = 65519, Command = "mkdir",     FileName = "mkdir.exe",      Placeholder = "#CSEL_MKDIR#" },
            new ExeDef { Port = 65520, Command = "portopen",  FileName = "portopen.exe",   Placeholder = "#CSEL_PORTOPEN#" },
            new ExeDef { Port = 65521, Command = "portclose", FileName = "portclose.exe",  Placeholder = "#CSEL_PORTCLOSE#" },
            new ExeDef { Port = 65522, Command = "mailsend",  FileName = "mailsend.exe",   Placeholder = "#CSEL_MAILSEND#" },
            new ExeDef { Port = 65523, Command = "apprx",     FileName = "apprx.exe",      Placeholder = "#CSEL_APPRX#" },
            new ExeDef { Port = 65524, Command = "crash",     FileName = "crash.exe",      Placeholder = "#CSEL_CRASH#" },
            new ExeDef { Port = 65525, Command = "seclevel",  FileName = "seclevel.exe",   Placeholder = "#CSEL_SECLEVEL#" },
            new ExeDef { Port = 65526, Command = "notesearch",FileName = "notesearch.exe", Placeholder = "#CSEL_NOTESEARCH#" },
            new ExeDef { Port = 65527, Command = "portprobe", FileName = "portprobe.exe",  Placeholder = "#CSEL_PORTPROBE#" },
            new ExeDef { Port = 65528, Command = "disco",     FileName = "disco.exe",      Placeholder = "#CSEL_DISCO#" },
            new ExeDef { Port = 65529, Command = "trace",     FileName = "trace.exe",      Placeholder = "#CSEL_TRACE#" },
            new ExeDef { Port = 65530, Command = "traceoff",  FileName = "traceoff.exe",   Placeholder = "#CSEL_TRACEOFF#" },
            new ExeDef { Port = 65531, Command = "fwadd",     FileName = "fwadd.exe",      Placeholder = "#CSEL_FWADD#" },
            new ExeDef { Port = 65532, Command = "fwremove",  FileName = "fwremove.exe",   Placeholder = "#CSEL_FWREMOVE#" },
            new ExeDef { Port = 65533, Command = "proxylife", FileName = "proxylife.exe",  Placeholder = "#CSEL_PROXYLIFE#" },
            new ExeDef { Port = 65534, Command = "compscan",  FileName = "compscan.exe",   Placeholder = "#CSEL_COMPCAN#" },
            new ExeDef { Port = 65535, Command = "mirror",    FileName = "mirror.exe",     Placeholder = "#CSEL_MIRROR#" },
            new ExeDef { Port = 65536, Command = "logshow",   FileName = "logshow.exe",    Placeholder = "#CSEL_LOGSHOW#" },
            new ExeDef { Port = 65537, Command = "delnote",   FileName = "delnote.exe",    Placeholder = "#CSEL_DELNOTE#" },
            new ExeDef { Port = 65538, Command = "crepl",     FileName = "crepl.exe",      Placeholder = "#CSEL_REPL#" },
            new ExeDef { Port = 65539, Command = "addmission",FileName = "addmission.exe", Placeholder = "#CSEL_ADDMISSION#" },
            new ExeDef { Port = 65540, Command = "download", FileName = "download.exe",  Placeholder = "#CSEL_DOWNLOAD#" },
            new ExeDef { Port = 65541, Command = "upload",   FileName = "upload.exe",    Placeholder = "#CSEL_UPLOAD#" },
            new ExeDef { Port = 65542, Command = "rmfile",   FileName = "rmfile.exe",    Placeholder = "#CSEL_RMFILE#" },
            new ExeDef { Port = 65543, Command = "rename",   FileName = "rename.exe",    Placeholder = "#CSEL_RENAME#" },
            new ExeDef { Port = 65544, Command = "newfile",  FileName = "newfile.exe",   Placeholder = "#CSEL_NEWFILE#" },
            new ExeDef { Port = 65545, Command = "setsec",   FileName = "setsec.exe",    Placeholder = "#CSEL_SETSEC#" },
            new ExeDef { Port = 65546, Command = "openall",  FileName = "openall.exe",   Placeholder = "#CSEL_OPENALL#" },
            new ExeDef { Port = 65547, Command = "closeall", FileName = "closeall.exe",  Placeholder = "#CSEL_CLOSEALL#" },
            new ExeDef { Port = 65548, Command = "reboot",   FileName = "reboot.exe",    Placeholder = "#CSEL_REBOOT#" },
            new ExeDef { Port = 65549, Command = "addnote",  FileName = "addnote.exe",   Placeholder = "#CSEL_ADDNOTE#" },
        };

        // 占位符 → 解析后的 exe 数据（filter 补丁用）
        private static readonly Dictionary<string, string> PlaceholderToData =
            new Dictionary<string, string>();

        internal static bool Initialized = false;

        /// <summary>
        /// 注册 CSEL exe 到 PortExploits。
        /// 必须由 PortExploits.populate() 的 postfix 调用，
        /// 确保字典已初始化且不会被后续覆盖。
        /// </summary>
        internal static void RegisterIntoPortExploits()
        {
            try
            {
                foreach (var def in Definitions)
                {
                    if (PortExploits.exeNums.Contains(def.Port))
                        continue;

                    // 生成一份真实 exe 数据（与游戏内其他 exe 相同的二进制串）
                    string data = Computer.generateBinaryString(500);

                    PortExploits.crackExeData[def.Port] = data;
                    PortExploits.crackExeDataLocalRNG[def.Port] = data;
                    PortExploits.cracks[def.Port] = def.FileName;
                    PortExploits.needsPort[def.Port] = false; // 无需端口参数
                    PortExploits.exeNums.Add(def.Port);

                    PlaceholderToData[def.Placeholder] = data;
                }
                Initialized = true;
                Console.WriteLine("[CSEL] Registered " + Definitions.Length + " exe forms");
            }
            catch (Exception e)
            {
                Console.WriteLine("[CSEL] Exe register failed: " + e.Message);
            }
        }

        /// <summary>
        /// 解析 #CSEL_XXX# 占位符（ComputerLoader.filter 的 postfix）。
        /// </summary>
        internal static void ResolvePlaceholders(ref string __result)
        {
            if (string.IsNullOrEmpty(__result))
                return;
            if (!__result.Contains("#CSEL_"))
                return;

            foreach (var kv in PlaceholderToData)
            {
                if (__result.Contains(kv.Key))
                    __result = __result.Replace(kv.Key, kv.Value);
            }
        }
    }
}
