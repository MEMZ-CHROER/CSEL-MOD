// CSEL Terminal Commands

using System;
using System.Collections.Generic;
using System.Reflection;
using Hacknet;
using Hacknet.Extensions;
using Hacknet.Gui;

namespace CSEL
{
    internal static class Commands
    {
        /// <summary>
        /// Handles a command from the OS threadExecute prefix.
        /// Returns true if the command was handled (skip original), false to pass through.
        /// </summary>
        internal static bool Handle(string[] args, OS os)
        {
            if (args == null || args.Length == 0)
                return false;

            // 归一化：去掉 .exe 后缀、转小写。
            // 这样终端命令 (cxxx) 与对应 exe (xxx / Xxx.exe) 都能命中同一个处理逻辑。
            string cmd = args[0].ToLower().Replace(".exe", "");
            os.validCommand = true;

            bool handled = true;

            switch (cmd)
            {
                case "clistmods":
                case "listmods":
                    CmdListMods(os);
                    break;
                case "cmodinfo":
                case "modinfo":
                    CmdModInfo(os, args);
                    break;
                case "cfullscreen":
                case "fullscreen":
                    CmdFullscreen(os);
                    break;
                case "clistdir":
                case "listdir":
                    CmdListDir(os, args);
                    break;
                case "ccredits":
                case "credits":
                    CmdCredits(os);
                    break;
                case "csysinfo":
                case "sysinfo":
                    CmdSysInfo(os);
                    break;
                case "cwmi":
                case "wmi":
                    CmdWhereAmI(os);
                    break;
                case "cfind":
                case "find":
                    CmdFind(os, args);
                    break;
                case "ccrackall":
                case "crackall":
                    CmdCrackAll(os);
                    break;
                case "cclog":
                case "clog":
                    CmdClog(os);
                    break;
                case "ckfbs":
                case "kfbs":
                    CmdKillForkBombs(os);
                    break;
                case "cxrestore":
                case "xrestore":
                    CmdXRestore(os);
                    break;
                case "cpscan":
                case "pscan":
                    CmdPscan(os);
                    break;
                case "cscall":
                case "scall":
                    CmdSCall(os);
                    break;
                case "cusers":
                case "users":
                    CmdUsers(os);
                    break;
                case "cuseradd":
                case "useradd":
                    CmdUserAdd(os, args);
                    break;
                case "cuserdel":
                case "userdel":
                    CmdUserDel(os, args);
                    break;
                case "cmkdir":
                case "mkdir":
                    CmdMkdir(os, args);
                    break;
                case "cportopen":
                case "portopen":
                    CmdPortOpen(os, args);
                    break;
                case "cportclose":
                case "portclose":
                    CmdPortClose(os, args);
                    break;
                case "cmailsend":
                case "mailsend":
                    CmdMailSend(os, args);
                    break;
                case "cterminal":
                case "terminal":
                    CmdTerminal(os, args);
                    break;
                case "capprx":
                case "apprx":
                    CmdApprX(os);
                    break;
                case "cga":
                case "ga":
                    CmdGetAdmin(os);
                    break;
                case "cap":
                case "ap":
                    CmdGetAdminPass(os);
                    break;
                case "ccrash":
                case "crash":
                    CmdCrash(os, args);
                    break;
                case "cseclevel":
                case "seclevel":
                    CmdSecLevel(os);
                    break;
                case "cnotesearch":
                case "notesearch":
                    CmdNoteSearch(os, args);
                    break;
                case "cportprobe":
                case "portprobe":
                    CmdPortProbe(os);
                    break;
                case "cdisconnect":
                case "cdisco":
                case "disco":
                    CmdDisco(os);
                    break;
                case "ctrace":
                case "trace":
                    CmdTrace(os);
                    break;
                case "ctraceoff":
                case "traceoff":
                    CmdTraceOff(os);
                    break;
                case "cfwadd":
                case "fwadd":
                    CmdFwAdd(os, args);
                    break;
                case "cfwremove":
                case "fwremove":
                    CmdFwRemove(os);
                    break;
                case "cproxylife":
                case "proxylife":
                    CmdProxyLife(os);
                    break;
                case "ccompscan":
                case "compscan":
                    CmdCompScan(os);
                    break;
                case "cmirror":
                case "mirror":
                    CmdMirror(os);
                    break;
                case "clogshow":
                case "logshow":
                    CmdLogShow(os);
                    break;
                case "cdelnote":
                case "delnote":
                    CmdDelNote(os, args);
                    break;
                case "crepl":
                    CmdRepl(os, args);
                    break;
                case "cdownload":
                case "download":
                    CmdDownload(os, args);
                    break;
                case "cupload":
                case "upload":
                    CmdUpload(os, args);
                    break;
                case "crmfile":
                case "rmfile":
                    CmdRmFile(os, args);
                    break;
                case "crename":
                case "rename":
                    CmdRename(os, args);
                    break;
                case "cnewfile":
                case "newfile":
                    CmdNewFile(os, args);
                    break;
                case "csetsec":
                case "setsec":
                    CmdSetSec(os, args);
                    break;
                case "copenall":
                case "openall":
                    CmdOpenAll(os);
                    break;
                case "ccloseall":
                case "closeall":
                    CmdCloseAll(os);
                    break;
                case "creboot":
                case "reboot":
                    CmdReboot(os, args);
                    break;
                case "caddnote":
                case "addnote":
                    CmdAddNote(os, args);
                    break;
                case "caddmission":
                case "addmission":
                    CmdAddMission(os, args);
                    break;
                default:
                    handled = false;
                    break;
            }

            if (handled)
            {
                os.validCommand = true;
                return true; // skip original handler
            }
            return false;
        }

        /// <summary>
        /// 判断某个命令名是否为 CSEL 命令（终端形式 cxxx 或 exe 形式 xxx）。
        /// 供 Plugin 的 exe 拦截补丁复用。
        /// </summary>
        internal static bool IsCSELCommand(string cmd)
        {
            if (string.IsNullOrEmpty(cmd)) return false;
            cmd = cmd.ToLower().Replace(".exe", "");
            switch (cmd)
            {
                case "clistmods": case "listmods":
                case "cmodinfo":  case "modinfo":
                case "cfullscreen": case "fullscreen":
                case "clistdir":  case "listdir":
                case "ccredits":  case "credits":
                case "csysinfo":  case "sysinfo":
                case "cwmi":      case "wmi":
                case "cfind":     case "find":
                case "ccrackall": case "crackall":
                case "cclog":     case "clog":
                case "ckfbs":     case "kfbs":
                case "cxrestore": case "xrestore":
                case "cpscan":    case "pscan":
                case "cscall":    case "scall":
                case "cusers":    case "users":
                case "cuseradd":  case "useradd":
                case "cuserdel":  case "userdel":
                case "cmkdir":    case "mkdir":
                case "cportopen": case "portopen":
                case "cportclose":case "portclose":
                case "cmailsend": case "mailsend":
                case "cterminal": case "terminal":
                case "capprx":    case "apprx":
                case "cga":       case "ga":
                case "cap":       case "ap":
                case "ccrash":    case "crash":
                case "cseclevel": case "seclevel":
                case "cnotesearch":case "notesearch":
                case "cportprobe":case "portprobe":
                case "cdisconnect":case "cdisco": case "disco":
                case "ctrace":    case "trace":
                case "ctraceoff": case "traceoff":
                case "cfwadd":    case "fwadd":
                case "cfwremove": case "fwremove":
                case "cproxylife":case "proxylife":
                case "ccompscan": case "compscan":
                case "cmirror":   case "mirror":
                case "clogshow":  case "logshow":
                case "cdelnote":  case "delnote":
                case "crepl":
                case "caddmission":case "addmission":
                case "cdownload": case "download":
                case "cupload":   case "upload":
                case "crmfile":   case "rmfile":
                case "crename":   case "rename":
                case "cnewfile":  case "newfile":
                case "csetsec":   case "setsec":
                case "copenall":  case "openall":
                case "ccloseall": case "closeall":
                case "creboot":   case "reboot":
                case "caddnote":  case "addnote":
                    return true;
                default:
                    return false;
            }
        }

        private static void CmdListMods(OS os)
        {
            os.write(">> CSEL Extension <<");

            // Original HN: list all installed plugins (global + extension)
            var pluginNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
                var ext = ExtensionLoader.ActiveExtensionInfo;

                // Determine the extension plugin folder if an extension is active
                string extPluginDir = null;
                if (ext != null)
                {
                    extPluginDir = ext.GetFullFolderPath().Replace('\\', '/') + "/Plugins";
                }

                os.write("  [Global plugins]");

                foreach (var asm in assemblies)
                {
                    try
                    {
                        string name = asm.GetName().Name;
                        string loc = (asm.Location ?? "").ToLower().Replace('\\', '/');

                        // Skip system / framework / core assemblies
                        if (name == "Hacknet" || name == "FNA" || name == "CSEL"
                            || name.StartsWith("System") || name == "mscorlib"
                            || name.StartsWith("Microsoft") || name.StartsWith("0Harmony")
                            || name.StartsWith("Mono") || name.StartsWith("BepInEx")
                            || name.StartsWith("Semantic") || name.StartsWith("Newtonsoft")
                            || name.StartsWith("ICSharpCode"))
                            continue;

                        // Only care about assemblies loaded from plugin/extension dirs
                        if (!loc.Contains("/plugins/") && !loc.Contains("/extensions")
                            && !loc.Contains("/extensions2/") && !loc.Contains("pathfinder"))
                            continue;

                        // Try to read BepInPlugin display name, fallback to DLL name
                        string display = name;
                        foreach (var t in asm.GetExportedTypes())
                        {
                            foreach (var a in t.GetCustomAttributes(false))
                            {
                                if (a.GetType().Name == "BepInPlugin")
                                {
                                    var pName = a.GetType().GetProperty("Name");
                                    display = pName?.GetValue(a) as string ?? t.Name;
                                    goto nextAsm;
                                }
                            }
                        }
                        nextAsm:;

                        if (pluginNames.Add(display))
                            os.write("  " + display);
                    }
                    catch { }
                }

                // If an extension is active, also show its plugins (with a header)
                if (extPluginDir != null)
                {
                    os.write("  [" + ext.Name + " extension]");
                    string lowerExtDir = extPluginDir.ToLower();
                    bool foundExt = false;

                    foreach (var asm in assemblies)
                    {
                        try
                        {
                            string loc = (asm.Location ?? "").ToLower().Replace('\\', '/');
                            if (!loc.StartsWith(lowerExtDir))
                                continue;

                            string name = asm.GetName().Name;

                            string display = name;
                            foreach (var t in asm.GetExportedTypes())
                            {
                                foreach (var a in t.GetCustomAttributes(false))
                                {
                                    if (a.GetType().Name == "BepInPlugin")
                                    {
                                        var pName = a.GetType().GetProperty("Name");
                                        display = pName?.GetValue(a) as string ?? t.Name;
                                        goto nextExt;
                                    }
                                }
                            }
                            nextExt:;

                            if (pluginNames.Add(display))
                            {
                                os.write("  " + display);
                                foundExt = true;
                            }
                        }
                        catch { }
                    }

                    if (!foundExt)
                        os.write("  (no extension-specific plugins)");

                }

                if (pluginNames.Count == 0)
                    os.write("  (no plugins detected)");
            }
            catch { }
        }

        private static void CmdModInfo(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: modinfo <modname>");
                return;
            }
            string s = args[1].ToLower();

            os.write("Mod info not available in Original HN mode.");
            os.write("Use 'listmods' to see all mods.");
        }

        private static void CmdFullscreen(OS os)
        {
            try
            {
                var g = Game1.getSingleton();
                g?.graphics?.ToggleFullScreen();
                os.write("Fullscreen toggled");
            }
            catch { }
        }

        private static void CmdListDir(OS os, string[] args)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            if (tgt != null && tgt.currentUser.type != 0)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            Folder f = args.Length > 1
                ? Programs.getFolderAtPath(args[1], os, null, false)
                : Programs.getCurrentFolder(os);
            if (f == null)
            {
                os.write("Path not found");
                return;
            }
            os.write("Directory tree:");
            TreeDir(os, f, "");
        }

        private static void CmdCredits(OS os)
        {
            os.write("== CSEL Extension Credits ==");
            os.write("  CSEL-LIU");
            os.write("  CSEL-Hejuxiao");
            os.write("  CSEL-DreamDB");
            os.write("  Spacial Thanks : ");
            os.write("  Tester: ");
            os.write("  Dumplings(2747906201) ");
            os.write("  Thanks For Using My Project ! ");
        }

        private static void CmdSysInfo(OS os)
        {
            os.write("== System Info ==");
            os.write("  OS: Hacknet " + MainMenu.OSVersion);
            os.write("  RAM: " + os.totalRam + "GB");
            os.write("  Player: " + os.defaultUser.name);
            os.write("  Home IP: " + os.thisComputer.ip);
            os.write("  Connected: " + (os.connectedComp != null
                ? os.connectedComp.ip + " (" + os.connectedComp.name + ")"
                : "none"));
        }

        private static void CmdWhereAmI(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            string path = Programs.getCurrentFolder(os)?.name ?? "/";
            int open = 0;
            for (int i = 0; i < tgt.portsOpen.Count; i++)
                if (tgt.portsOpen[i] == 1) open++;

            os.write("== Where Am I ==");
            os.write("  Host: " + tgt.name + " (" + tgt.ip + ")");
            os.write("  Path: " + path);
            os.write("  User: " + (tgt.currentUser.name ?? "?") + " ["
                + (tgt.currentUser.type == 0 ? "ADMIN" : "USER") + "]");
            os.write("  Proxy: " + (tgt.hasProxy
                ? (tgt.proxyActive ? "ACTIVE" : "INACTIVE")
                : "NONE"));
            os.write("  Firewall: " + (tgt.firewall != null
                ? (tgt.firewall.solved ? "SOLVED" : "ACTIVE")
                : "NONE"));
            os.write("  Ports: " + open + "/" + tgt.ports.Count + " open");
        }

        private static void CmdFind(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: find <keyword>");
                return;
            }
            string keyword = string.Join(" ", args, 1, args.Length - 1).ToLower();
            if (keyword.Length == 0)
            {
                os.write("Usage: find <keyword>");
                return;
            }
            os.validCommand = true;
            os.write(">> Searching for \"" + keyword + "\" across network...");
            int matches = 0;

            if (os.netMap == null || os.netMap.nodes == null)
            {
                os.write("  Network map not available");
                return;
            }

            for (int n = 0; n < os.netMap.nodes.Count; n++)
            {
                Computer comp = null;
                try { comp = os.netMap.nodes[n]; } catch { continue; }
                if (comp == null) continue;

                try
                {
                    // Match by name, IP, or idName
                    bool matched = false;
                    string reason = "";
                    if (comp.name != null && comp.name.ToLower().Contains(keyword))
                    { matched = true; reason = "name match"; }
                    else if (comp.ip != null && comp.ip.ToLower().Contains(keyword))
                    { matched = true; reason = "IP match"; }
                    else if (comp.idName != null && comp.idName.ToLower().Contains(keyword))
                    { matched = true; reason = "id match"; }

                    if (matched)
                    {
                        os.write("  " + comp.name + " @" + comp.ip + " (" + reason + ")");
                        matches++;
                        continue;
                    }

                    // If we have access, search files too
                    bool isAdmin = (comp.currentUser.name != null && comp.currentUser.type == 0)
                        || (comp.adminIP != null && comp.adminIP == os.thisComputer.ip);
                    if (isAdmin && comp.files != null && comp.files.root != null)
                    {
                        string filePath = null;
                        SearchFiles(comp.files.root, keyword, ref filePath);
                        if (filePath != null)
                        {
                            os.write("  " + comp.name + " @" + comp.ip + " (file: " + filePath + ")");
                            matches++;
                        }
                    }
                }
                catch { /* skip this node on error */ }
            }

            if (matches == 0)
                os.write("  No matches found");
            else
                os.write(">> " + matches + " result(s) found");
        }

        private static void SearchFiles(Folder f, string keyword, ref string outPath, string path = "")
        {
            if (f == null) return;
            string curPath = path + "/" + (f.name ?? "?");
            if (f.files != null)
            {
                for (int i = 0; i < f.files.Count; i++)
                {
                    var file = f.files[i];
                    if (file != null && file.name != null
                        && file.name.ToLower().Contains(keyword))
                    {
                        outPath = curPath + "/" + file.name;
                        return;
                    }
                }
            }
            if (f.folders != null)
            {
                for (int i = 0; i < f.folders.Count; i++)
                {
                    var sub = f.folders[i];
                    if (sub != null)
                    {
                        SearchFiles(sub, keyword, ref outPath, curPath);
                        if (outPath != null) return;
                    }
                }
            }
        }

        private static void CmdCrackAll(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            os.write(">> CrackAll on " + tgt.ip + " <<");
            if (tgt.hasProxy && tgt.proxyActive)
            {
                tgt.proxyActive = false;
                os.write("  Proxy bypassed");
            }
            else os.write("  No active proxy");
            if (tgt.firewall != null && !tgt.firewall.solved)
            {
                tgt.firewall.solved = true;
                os.write("  Firewall solved");
            }
            else os.write("  No active firewall");
            int cracked = 0;

            // Populate ports from PortExploits if empty (original HN quirk)
            if (tgt.ports.Count == 0)
            {
                var portNumsType = Type.GetType("Hacknet.PortExploits, Hacknet");
                if (portNumsType != null)
                {
                    var portNumsField = portNumsType.GetField("portNums",
                        BindingFlags.Public | BindingFlags.Static);
                    if (portNumsField?.GetValue(null) is System.Collections.IList portNums)
                    {
                        for (int i = 0; i < portNums.Count; i++)
                        {
                            tgt.ports.Add((int)portNums[i]);
                            tgt.portsOpen.Add(0);
                        }
                    }
                }
                if (tgt.ports.Count == 0)
                {
                    int[] fallback = { 22, 21, 80, 443, 1433, 25, 554, 104, 192, 6881 };
                    foreach (int p in fallback)
                    {
                        tgt.ports.Add(p);
                        tgt.portsOpen.Add(0);
                    }
                }
            }

            // Open all ports via the game's normal path
            for (int i = 0; i < tgt.ports.Count; i++)
            {
                try { tgt.openPort(tgt.ports[i], os.thisComputer.ip); cracked++; }
                catch { }
            }
            // Backup: direct-set any remaining closed ports
            for (int i = 0; i < tgt.portsOpen.Count; i++)
            {
                if (tgt.portsOpen[i] == 0)
                {
                    try { tgt.portsOpen[i] = 1; cracked++; } catch { }
                }
            }
            os.write("  Ports cracked: " + cracked);
            os.write(">> CrackAll done <<");
        }

        private static void CmdClog(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            var log = tgt.files.root.searchForFolder("log");
            if (log == null)
            {
                os.write("No /log folder on " + tgt.ip);
                return;
            }
            int n = log.files.Count + log.folders.Count;
            log.files.Clear();
            log.folders.Clear();
            os.write("Cleared " + n + " entries from " + tgt.ip + "/log");
        }

        private static void CmdKillForkBombs(OS os)
        {
            int n = 0;
            for (int i = os.exes.Count - 1; i >= 0; i--)
            {
                if (os.exes[i] is ForkBombExe)
                {
                    os.exes.RemoveAt(i);
                    n++;
                }
            }
            os.write("Killed " + n + " ForkBomb(s)");
        }

        private static void CmdXRestore(OS os)
        {
            var sys = os.thisComputer.files.root.searchForFolder("sys");
            if (sys == null)
            {
                os.write("Error: /sys not found");
                return;
            }
            var existing = sys.searchForFile("x-server.sys");
            if (existing != null)
            {
                os.write("x-server.sys already present");
                return;
            }
            string themeData = ThemeManager.getThemeDataString(OSTheme.HacknetBlue);
            sys.files.Add(new FileEntry(themeData, "x-server.sys"));
            os.write("x-server.sys restored (HacknetBlue)");
            try { ThemeManager.switchTheme(os, OSTheme.HacknetBlue); } catch { }
        }

        /// <summary>
        /// pscan / pscan.exe — 递归网络拓扑扫描。
        /// 从当前节点出发 BFS 遍历所有上下层（任意深度），带缩进显示；
        /// 并标记带有特殊属性（代理/防火墙/追踪/高安全/CSEL 剧情节点）的节点。
        /// </summary>
        private static void CmdPscan(OS os)
        {
            var cur = os.connectedComp ?? os.thisComputer;
            if (cur == null)
            {
                os.write("Not connected");
                return;
            }
            if (os.netMap == null || os.netMap.nodes == null)
            {
                os.write("Network map not available");
                return;
            }

            int startIdx = os.netMap.nodes.IndexOf(cur);
            if (startIdx < 0)
            {
                os.write("Current node not in netmap");
                return;
            }

            os.write(">> pscan from " + cur.name + " @" + cur.ip + " <<");

            var visited = new HashSet<int>();
            var queue = new Queue<int>();
            var depthMap = new Dictionary<int, int>();
            var marked = new List<Computer>();

            visited.Add(startIdx);
            depthMap[startIdx] = 0;
            queue.Enqueue(startIdx);
            int nodes = 0;

            while (queue.Count > 0)
            {
                int idx = queue.Dequeue();
                var node = os.netMap.nodes[idx];
                if (node == null) continue;
                int d = depthMap[idx];
                string marker = PscanMarker(node);
                bool isMarked = marker.Length > 0;
                if (isMarked) marked.Add(node);
                os.write(new string(' ', d * 2) + node.name + " @" + node.ip + (isMarked ? "  " + marker : ""));
                nodes++;

                if (node.links != null)
                {
                    foreach (int li in node.links)
                    {
                        if (li < 0 || li >= os.netMap.nodes.Count) continue;
                        if (visited.Add(li))
                        {
                            depthMap[li] = d + 1;
                            queue.Enqueue(li);
                        }
                    }
                }
            }

            os.write(">> " + nodes + " node(s) scanned, " + marked.Count + " marked");
            os.write("   [P]=proxy  [F]=firewall  [T]=trace  [X]=high-sec  [*]=story/boss");

            if (marked.Count > 0)
            {
                os.write(">> Marked nodes:");
                foreach (var m in marked)
                    os.write("  " + PscanMarker(m) + "  " + m.name + " @" + m.ip);
            }
        }

        /// <summary>
        /// scall / cscall — 对已连接节点依次执行取证工具（仅当 /bin 存在该 exe 时运行）：
        ///   wireshark --capture (若有) -> MemDumpGenerator (若有) -> eosDeviceScan (若有)
        ///   -> Mimikatz -s * (若有) -> pscan
        /// </summary>
        private static void CmdSCall(OS os)
        {
            var cur = os.connectedComp ?? os.thisComputer;
            os.write(">> scall on " + cur.name + " @" + cur.ip + " <<");

            double t = 0.2;
            if (PlayerHasExe(os, "Wireshark.exe"))
            {
                os.write("  [1/5] wireshark --capture ...");
                os.delayer.Post(ActionDelayer.Wait(t), () => os.runCommand("wireshark --capture"));
            }
            else os.write("  [1/5] wireshark (not available, skip)");
            t += 0.3;

            if (PlayerHasExe(os, "MemDumpGenerator.exe"))
            {
                os.write("  [2/5] MemDumpGenerator ...");
                os.delayer.Post(ActionDelayer.Wait(t), () => os.runCommand("MemDumpGenerator"));
            }
            else os.write("  [2/5] MemDumpGenerator (not available, skip)");
            t += 0.3;

            if (PlayerHasExe(os, "eosDeviceScan.exe"))
            {
                os.write("  [3/5] eosDeviceScan ...");
                os.delayer.Post(ActionDelayer.Wait(t), () => os.runCommand("eosDeviceScan"));
            }
            else os.write("  [3/5] eosDeviceScan (not available, skip)");
            t += 0.3;

            if (PlayerHasExe(os, "Mimikatz.exe"))
            {
                os.write("  [4/5] Mimikatz -s * ...");
                os.delayer.Post(ActionDelayer.Wait(t), () => os.runCommand("Mimikatz -s *"));
            }
            else os.write("  [4/5] Mimikatz (not available, skip)");
            t += 0.3;

            os.write("  [5/5] pscan ...");
            os.delayer.Post(ActionDelayer.Wait(t), () => CmdPscan(os));

            os.write(">> scall sequence dispatched");
        }

        /// <summary>玩家 /bin 中是否存在指定 exe 文件（游戏从 /bin 解析 exe 数据）。</summary>
        private static bool PlayerHasExe(OS os, string exeName)
        {
            try
            {
                var bin = os.thisComputer.files.root.searchForFolder("bin");
                if (bin == null) return false;
                string lower = exeName.ToLower();
                foreach (var f in bin.files)
                    if (f.name != null && f.name.ToLower() == lower) return true;
                return false;
            }
            catch { return false; }
        }

        /// <summary>计算节点的 pscan 特殊标记串。</summary>
        private static string PscanMarker(Computer c)
        {
            var sb = new System.Text.StringBuilder();
            if (c.firewall != null) sb.Append("[F]");
            if (c.hasProxy) sb.Append("[P]");
            if (c.traceTime > 0f) sb.Append("[T]");
            if (c.securityLevel >= 4) sb.Append("[X]");
            string id = c.idName ?? "";
            if (id.StartsWith("NS_") || id.StartsWith("NSCS_") || id.StartsWith("NX_")
                || id.StartsWith("CSEL_") || id.Contains("Watchdog") || id.Contains("Gatekeeper")
                || id.Contains("Oracle") || id == "UploadServer")
                sb.Append("[*]");
            return sb.ToString();
        }

        private static void CmdGetAdmin(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            string ip = os.thisComputer.ip;

            if (tgt.hasProxy && tgt.proxyActive)
            {
                tgt.proxyActive = false;
                os.write("  Proxy bypassed");
            }
            if (tgt.firewall != null && !tgt.firewall.solved)
            {
                tgt.firewall.solved = true;
                os.write("  Firewall solved");
            }
            int cracked = 0;
            if (tgt.ports.Count == 0 && PortExploits.portNums != null)
            {
                for (int i = 0; i < PortExploits.portNums.Count; i++)
                {
                    tgt.ports.Add((int)PortExploits.portNums[i]);
                    tgt.portsOpen.Add(0);
                }
            }
            for (int i = 0; i < tgt.ports.Count; i++)
            {
                if (tgt.portsOpen[i] == 0)
                {
                    try { tgt.openPort(tgt.ports[i], ip); cracked++; } catch { }
                }
            }
            os.write("  Ports cracked: " + cracked);
            tgt.adminIP = ip;
            tgt.adminPass = "";
            tgt.admin = null;
            if (tgt.users.Count == 0)
                tgt.users.Add(new UserDetail("root", "", 0));
            tgt.currentUser = tgt.users[0];
            tgt.currentUser.type = 0;
            os.write(">> Admin granted on " + tgt.name + " @" + tgt.ip);
        }

        /// <summary>
        /// cap / ap — 获取对方服务器的超管登录密码。
        /// 超管密码就是 Computer.adminPass（admin 用户登录时校验的正是它）。
        /// 个别服务器 adminPass 为空，则从 admin 用户记录找回。
        /// </summary>
        private static void CmdGetAdminPass(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }

            os.write(">> Admin password on " + tgt.name + " @" + tgt.ip + " <<");

            string pass = tgt.adminPass ?? "";

            if (pass.Length == 0 && tgt.users != null)
            {
                for (int i = 0; i < tgt.users.Count; i++)
                {
                    var u = tgt.users[i];
                    if (u.name.Equals("admin", StringComparison.OrdinalIgnoreCase)
                        && !string.IsNullOrEmpty(u.pass))
                    {
                        pass = u.pass;
                        break;
                    }
                }
            }

            if (pass.Length == 0)
                os.write("  No admin password set (admin may be granted by IP)");
            else
                os.write("  Admin password: " + pass);
        }

        private static void CmdUsers(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            if (tgt.users == null || tgt.users.Count == 0)
            {
                os.write("No users on " + tgt.name);
                return;
            }
            os.write(">> Users on " + tgt.name + " @" + tgt.ip + " <<");
            os.write("  Name          Type     IP              Password");
            os.write("  ----          ----     --              --------");
            foreach (var u in tgt.users)
            {
                string typeStr = u.type == 0 ? "ADMIN" : "USER ";
                string ipStr = u.known ? os.thisComputer.ip : "unknown";
                string passMask = string.IsNullOrEmpty(u.pass) ? "" : new string('*', u.pass.Length);
                os.write($"  {u.name,-12}{typeStr} {ipStr,-14} {passMask}");
            }
        }

        private static void CmdUserAdd(OS os, string[] args)
        {
            if (args.Length < 3)
            {
                os.write("Usage: useradd <name> <password>");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            if (tgt.currentUser.type != 0)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            string name = args[1];
            string pass = args[2];
            foreach (var u in tgt.users)
            {
                if (u.name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    os.write("User '" + name + "' already exists");
                    return;
                }
            }
            tgt.addNewUser(os.thisComputer.ip, name, pass, 1);
            os.write("User '" + name + "' added to " + tgt.name);
        }

        private static void CmdUserDel(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: userdel <name>");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            if (tgt.currentUser.type != 0)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            string name = args[1];
            for (int i = tgt.users.Count - 1; i >= 0; i--)
            {
                if (tgt.users[i].name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    if (tgt.users[i].type == 0)
                    {
                        os.write("Cannot delete last admin");
                        return;
                    }
                    tgt.users.RemoveAt(i);
                    os.write("Deleted user '" + name + "' from " + tgt.name);
                    return;
                }
            }
            os.write("User '" + name + "' not found");
        }

        private static void CmdMkdir(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: mkdir <foldername>");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            if (tgt.currentUser.type != 0)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            string path = Programs.getCurrentFolder(os)?.name ?? "/";
            if (tgt.makeFolder(os.thisComputer.ip, args[1], os.navigationPath))
                os.write("Created folder '" + args[1] + "'");
            else
                os.write("Failed to create folder (may already exist)");
        }

        private static void CmdPortOpen(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: portopen <port_number>");
                return;
            }
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            if (!int.TryParse(args[1], out int port))
            {
                os.write("Invalid port number");
                return;
            }
            tgt.openPort(port, os.thisComputer.ip);
            os.write("Opened port " + port + " on " + tgt.name);
        }

        private static void CmdPortClose(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: portclose <port_number>");
                return;
            }
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            if (!int.TryParse(args[1], out int port))
            {
                os.write("Invalid port number");
                return;
            }
            tgt.closePort(port, os.thisComputer.ip);
            os.write("Closed port " + port + " on " + tgt.name);
        }

        private static void CmdMailSend(OS os, string[] args)
        {
            if (args.Length < 4)
            {
                os.write("Usage: mailsend <to_user> <subject> <body...>");
                return;
            }
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            string toUser = args[1];
            string subject = args[2];
            string body = string.Join(" ", args, 3, args.Length - 3);
            try
            {
                var mailDaemon = tgt.getDaemon(typeof(Hacknet.MailServer)) as Hacknet.MailServer;
                if (mailDaemon != null)
                {
                    mailDaemon.addMail(Hacknet.MailServer.generateEmail(subject, body, os.thisComputer.name), toUser);
                    os.write("Email sent to '" + toUser + "' on " + tgt.name);
                }
                else
                {
                    os.write("No mail server found on target");
                }
            }
            catch (Exception ex)
            {
                os.write("Failed to send email: " + ex.Message);
            }
        }

        private static void CmdTerminal(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: terminal <height_in_chars>");
                os.write("  Current: " + (os.terminal?.history?.Count.ToString() ?? "unknown"));
                return;
            }
            if (!int.TryParse(args[1], out int lines))
            {
                os.write("Invalid line count");
                return;
            }
            os.write("Terminal history size set to " + lines + " (visual change requires reconnect)");
        }

        private static void CmdApprX(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            string status;
            if (tgt.hasProxy && tgt.proxyActive)
            {
                tgt.proxyActive = false;
                status = "DISABLED";
            }
            else if (tgt.hasProxy)
            {
                status = "No active proxy";
            }
            else
            {
                status = "No proxy on target";
            }
            os.write(tgt.name + " @" + tgt.ip + " proxy: " + status);
        }

        private static void CmdCrash(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: crash <ip_or_name>");
                return;
            }
            var tgt = Programs.getComputer(os, args[1]);
            if (tgt == null)
            {
                os.write("Computer not found: " + args[1]);
                return;
            }
            tgt.crash(os.thisComputer.ip);
            os.write("Fork bomb launched on " + tgt.name + " @" + tgt.ip);
        }

        private static void CmdSecLevel(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            int sec = tgt.securityLevel;
            string secLabel = sec switch { 1 => "HOME", 2 => "SERVER", 3 => "CORPORATE", 4 => "EMPTY", 5 => "EOS", _ => $"LVL{sec}" };
            os.write("== " + tgt.name + " @" + tgt.ip + " ==");
            os.write("  Security: " + sec + " (" + secLabel + ")");
            os.write("  Trace Time: " + (tgt.traceTime > 0 ? Math.Round(tgt.traceTime, 1) + "s" : "None"));
            os.write("  Proxy: " + (tgt.hasProxy ? Math.Round(tgt.proxyOverloadTicks, 1) + "s remaining" : "None"));
            os.write("  Firewall: " + (tgt.firewall != null ? "Active (complexity " + tgt.firewall.complexity + ")" : "None"));
            os.write("  Users: " + tgt.users.Count + " | Ports: " + tgt.ports.Count + "/" + tgt.portsOpen.Count + " open");
        }

        private static void CmdNoteSearch(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: notesearch <keyword>");
                return;
            }
            string keyword = args[1].ToLower();
            bool found = false;
            foreach (var exe in os.exes)
            {
                if (exe is NotesExe notesExe)
                {
                    for (int i = 0; i < notesExe.notes.Count; i++)
                    {
                        if (notesExe.notes[i].ToLower().Contains(keyword))
                        {
                            os.write("  [Note " + (i + 1) + "] " + notesExe.notes[i]);
                            found = true;
                        }
                    }
                }
            }
            if (!found)
                os.write("No matching notes found");
        }

        private static void CmdPortProbe(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            os.write("== Ports on " + tgt.name + " @" + tgt.ip + " ==");
            for (int i = 0; i < tgt.ports.Count && i < tgt.portsOpen.Count; i++)
            {
                os.write("  Port " + tgt.ports[i].ToString("D4") + ": " + (tgt.portsOpen[i] == 1 ? "OPEN" : "CLOSED"));
            }
        }

        private static void CmdDisco(OS os)
        {
            os.connectedComp = null;
            os.connectedIP = "";
            os.terminal.prompt = "> ";
        }

        private static void CmdTrace(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            // 在目标机器上触发追踪（与 hostileActionTaken 相同逻辑）
            if (!os.traceTracker.active && tgt.traceTime > 0f)
            {
                os.traceTracker.start(tgt.traceTime);
                os.write("Trace started on " + tgt.name + " @" + tgt.ip);
            }
            else if (os.traceTracker.active)
            {
                float pct = os.traceTracker.startingTimer > 0
                    ? (os.traceTracker.timer / os.traceTracker.startingTimer * 100f)
                    : 0f;
                os.write("CTRACE [" + pct.ToString("F1") + "%] -> "
                    + (os.traceTracker.target?.name ?? "?"));
            }
            else
            {
                os.write("No trace time on " + tgt.name + " (security too low)");
            }
        }

        private static void CmdTraceOff(OS os)
        {
            os.traceTracker.stop();
            os.write("Trace stopped");
        }

        private static void CmdFwAdd(OS os, string[] args)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            if (tgt.currentUser.type != 0)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            int level;
            if (args.Length > 1)
            {
                if (!int.TryParse(args[1], out level))
                {
                    os.write("Invalid level: " + args[1]);
                    return;
                }
                if (level < 1 || level > 999999)
                {
                    os.write("Level out of range (1-999999), use: cfwadd <level>");
                    return;
                }
            }
            else { level = 1; }
            tgt.addFirewall(level);
            os.write("Firewall level " + level + " added to " + tgt.name);
        }

        private static void CmdFwRemove(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            if (tgt.currentUser.type != 0)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            tgt.firewall = null;
            os.write("Firewall removed from " + tgt.name);
        }

        private static void CmdProxyLife(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            if (!tgt.hasProxy)
            {
                os.write("No proxy on " + tgt.name);
                return;
            }
            os.write(tgt.name + " @" + tgt.ip + " proxy: " + tgt.proxyOverloadTicks.ToString("F1") + "s remaining");
        }

        private static void CmdCompScan(OS os)
        {
            var tgt = os.connectedComp ?? os.thisComputer;
            int openPorts = 0;
            for (int i = 0; i < tgt.portsOpen.Count; i++)
                if (tgt.portsOpen[i] == 1) openPorts++;

            os.write("== " + tgt.name + " @" + tgt.ip + " ==");
            os.write("  Security: " + tgt.securityLevel);
            os.write("  Trace: " + (tgt.traceTime > 0 ? Math.Round(tgt.traceTime, 1) + "s" : "none"));
            os.write("  Users: " + tgt.users.Count + " | Ports: " + tgt.ports.Count + " (" + openPorts + " open)");
            os.write("  Daemons: " + tgt.daemons.Count + " | Files: ~" + CountFiles(tgt.files.root));
            foreach (var d in tgt.daemons)
                os.write("    Daemon: " + d.GetType().Name);
        }

        private static int CountFiles(Folder f)
        {
            int n = f.files.Count;
            foreach (var sf in f.folders)
                n += CountFiles(sf);
            return n;
        }

        private static void CmdMirror(OS os)
        {
            var sys = os.thisComputer.files.root.searchForFolder("sys");
            if (sys == null)
            {
                os.write("No /sys folder on this computer");
                return;
            }
            var backup = os.thisComputer.files.root.searchForFolder("backup");
            if (backup == null)
            {
                os.thisComputer.files.root.folders.Add(new Folder("backup"));
                backup = os.thisComputer.files.root.searchForFolder("backup");
            }
            int copied = 0;
            foreach (var f in sys.files)
            {
                backup.files.Add(new FileEntry(f.data, f.name));
                os.write("  " + f.name + " -> /backup/");
                copied++;
            }
            if (copied == 0)
                os.write("No files in /sys/ to mirror");
            os.write(copied + " file(s) mirrored to /backup");
        }

        private static void CmdLogShow(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            var log = tgt.files.root.searchForFolder("log");
            if (log == null)
            {
                os.write("No /log folder on " + tgt.ip);
                return;
            }
            os.write("Files in /log on " + tgt.name + ":");
            foreach (var f in log.files)
                os.write("  " + f.name);
            foreach (var d in log.folders)
                os.write("  " + d.name + "/");
            if (log.files.Count == 0 && log.folders.Count == 0)
                os.write("  (empty)");
        }

        private static void CmdDelNote(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: delnote <note_text_part>");
                os.write("  Searches all local and remote notes for the keyword");
                return;
            }
            string kw = args[1].ToLower();
            bool found = false;
            // Search local notes
            foreach (var exe in os.exes)
            {
                if (exe is NotesExe ne)
                {
                    for (int i = ne.notes.Count - 1; i >= 0; i--)
                    {
                        if (ne.notes[i].ToLower().Contains(kw))
                        {
                            ne.notes.RemoveAt(i);
                            ne.SaveNotesToDrive();
                            os.write("Deleted local note containing: " + kw);
                            found = true;
                        }
                    }
                }
            }
            // Search remote notes from Notes.txt on connected computer
            var tgt = os.connectedComp;
            if (tgt != null)
            {
                var home = tgt.files.root.searchForFolder("home");
                if (home != null)
                {
                    var nf = home.searchForFile("Notes.txt");
                    if (nf != null)
                    {
                        var parts = nf.data.Split(new string[] { "\n\n----------\n\n" }, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = parts.Length - 1; i >= 0; i--)
                        {
                            if (parts[i].Trim().ToLower().Contains(kw))
                            {
                                // Rebuild without the deleted note
                                var sb = new System.Text.StringBuilder();
                                int count = 0;
                                for (int j = 0; j < parts.Length; j++)
                                {
                                    if (parts[j].Trim().ToLower().Contains(kw)) continue;
                                    if (count > 0) sb.Append("\n\n----------\n\n");
                                    sb.Append(parts[j]);
                                    count++;
                                }
                                nf.data = sb.ToString();
                                tgt.makeFile(os.thisComputer.ip, "Notes.txt", nf.data,
                                    Programs.getNavigationPathAtPath("home", os, tgt.files.root));
                                os.write("Deleted remote note containing: " + kw);
                                found = true;
                            }
                        }
                    }
                }
            }
            if (!found)
                os.write("No note found containing: " + kw);
        }

        private static void CmdRepl(OS os, string[] args)
        {
            if (args.Length < 3)
            {
                os.write("Usage: crepl <file_path> <new_data>");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            string filePath = args[1];
            string data = string.Join(" ", args, 2, args.Length - 2);
            Folder folder = Programs.getCurrentFolder(os);
            string fileName = System.IO.Path.GetFileName(filePath);
            if (filePath.Contains("/") || filePath.Contains("\\"))
            {
                var dir = Programs.getFolderAtPath(filePath, os, null, false);
                if (dir == null) { os.write("Path not found: " + filePath); return; }
                folder = dir;
            }
            var file = folder.searchForFile(fileName);
            if (file == null)
            {
                os.write("File not found: " + fileName);
                return;
            }
            file.data = data;
            // Persist to remote computer via makeFile (network-synced)
            List<int> path = os.navigationPath;
            if (filePath.Contains("/") || filePath.Contains("\\"))
                path = Programs.getNavigationPathAtPath(filePath, os, folder);
            tgt.makeFile(os.thisComputer.ip, fileName, data, path);
            os.write("Replaced: " + fileName + " (" + data.Length + " bytes)");
        }

        private static void CmdAddMission(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: addmission <mission_filename.xml>");
                return;
            }
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            var hub = tgt.getDaemon(typeof(MissionHubServer)) as MissionHubServer;
            if (hub == null)
            {
                os.write("No mission hub on " + tgt.name);
                return;
            }
            hub.AddMissionToListings(args[1]);
            os.write("Mission added to " + tgt.name);
        }

        private static string BaseNameOf(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            int i = path.LastIndexOfAny(new[] { '/', '\\' });
            return i < 0 ? path : path.Substring(i + 1);
        }

        private static string DirNameOf(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            int i = path.LastIndexOfAny(new[] { '/', '\\' });
            if (i < 0) return "";
            return i == 0 ? "/" : path.Substring(0, i);
        }

        /// <summary>
        /// 在指定 Computer 上解析文件夹路径。
        /// startFromCurrent=true 时，相对路径基于目标当前目录；false 时基于根目录。
        /// </summary>
        private static Folder ResolveFolder(OS os, Computer comp, string dirPath, bool startFromCurrent, out List<int> nav)
        {
            nav = new List<int>();
            Folder cur = comp.files.root;
            bool isAbs = !string.IsNullOrEmpty(dirPath) && (dirPath[0] == '/' || dirPath[0] == '\\');
            if (startFromCurrent && !isAbs && ReferenceEquals(comp, os.connectedComp ?? os.thisComputer))
            {
                for (int i = 0; i < os.navigationPath.Count; i++)
                {
                    int idx = os.navigationPath[i];
                    if (idx < 0 || idx >= cur.folders.Count) break;
                    nav.Add(idx);
                    cur = cur.folders[idx];
                }
            }
            if (string.IsNullOrEmpty(dirPath)) return cur;
            foreach (var part in dirPath.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (part == ".") continue;
                if (part == "..")
                {
                    if (nav.Count > 0)
                    {
                        nav.RemoveAt(nav.Count - 1);
                        cur = comp.files.root;
                        for (int i = 0; i < nav.Count; i++) cur = cur.folders[nav[i]];
                    }
                    continue;
                }
                Folder next = cur.searchForFolder(part);
                if (next == null) return null;
                int idx = cur.folders.IndexOf(next);
                if (idx < 0) return null;
                nav.Add(idx);
                cur = next;
            }
            return cur;
        }

        private static FileEntry FindFile(Folder dir, string name)
        {
            if (dir == null || string.IsNullOrEmpty(name)) return null;
            var fe = dir.searchForFile(name);
            if (fe != null) return fe;
            for (int i = 0; i < dir.files.Count; i++)
                if (dir.files[i].name != null && dir.files[i].name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return dir.files[i];
            return null;
        }

        private static Folder LocalDestFolder(OS os, string fileName)
        {
            string folderName = "home";
            string lower = fileName.ToLower();
            if (lower.EndsWith(".exe")) folderName = "bin";
            else if (lower.EndsWith(".sys")) folderName = "sys";
            var root = os.thisComputer.files.root;
            var folder = root.searchForFolder(folderName);
            if (folder == null)
            {
                folder = new Folder(folderName);
                root.folders.Add(folder);
            }
            return folder;
        }

        private static void CmdDownload(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: download <remote_file> [local_name]");
                return;
            }
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected to remote host");
                return;
            }
            string path = args[1];
            string name = BaseNameOf(path);
            if (name.Length == 0)
            {
                os.write("Invalid file path");
                return;
            }
            List<int> nav;
            Folder dir = ResolveFolder(os, tgt, DirNameOf(path), true, out nav);
            if (dir == null)
            {
                os.write("Path not found: " + path);
                return;
            }
            FileEntry fe = FindFile(dir, name);
            if (fe == null)
            {
                os.write("File not found: " + path);
                return;
            }
            string localName = args.Length > 2 ? BaseNameOf(args[2]) : fe.name;
            if (localName.Length == 0) localName = fe.name;
            Folder dest = LocalDestFolder(os, localName);
            FileEntry existing = FindFile(dest, localName);
            if (existing != null) existing.data = fe.data;
            else dest.files.Add(new FileEntry(fe.data, localName));
            os.write("Downloaded " + fe.name + " -> /" + dest.name + "/" + localName + " (" + fe.data.Length + " bytes)");
        }

        private static void CmdUpload(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: upload <local_file> [remote_name]");
                return;
            }
            var tgt = os.connectedComp;
            if (tgt == null || ReferenceEquals(tgt, os.thisComputer))
            {
                os.write("Not connected to remote host");
                return;
            }
            if (!os.hasConnectionPermission(false))
            {
                os.write("Insufficient user permissions to upload");
                return;
            }
            string path = args[1];
            string name = BaseNameOf(path);
            List<int> nav;
            Folder ldir = ResolveFolder(os, os.thisComputer, DirNameOf(path), false, out nav);
            FileEntry fe = FindFile(ldir, name);
            if (fe == null && path.IndexOf('/') < 0 && path.IndexOf('\\') < 0)
            {
                var home = os.thisComputer.files.root.searchForFolder("home");
                if (home != null) fe = FindFile(home, name);
                if (fe == null) fe = FindFile(os.thisComputer.files.root, name);
            }
            if (fe == null)
            {
                os.write("Local file not found: " + path);
                return;
            }
            string remoteName = args.Length > 2 ? BaseNameOf(args[2]) : fe.name;
            if (remoteName.Length == 0) remoteName = fe.name;
            Folder rdir = Programs.getCurrentFolder(os);
            var rnav = new List<int>(os.navigationPath);
            bool ok = tgt.makeFile(os.thisComputer.ip, remoteName, fe.data, rnav, true);
            if (ok)
                os.write("Uploaded " + fe.name + " -> " + tgt.name + ":/" + (rdir != null ? rdir.name : "/") + "/" + remoteName + " (" + fe.data.Length + " bytes)");
            else
                os.write("Upload failed");
        }

        private static void CmdRmFile(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: rmfile <file>");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            string path = args[1];
            string name = BaseNameOf(path);
            if (name.Length == 0) name = path;
            List<int> nav;
            Folder dir = ResolveFolder(os, tgt, DirNameOf(path), true, out nav);
            if (dir == null)
            {
                os.write("Path not found: " + path);
                return;
            }
            if (name != "*")
            {
                FileEntry fe = FindFile(dir, name);
                if (fe == null)
                {
                    os.write("File not found: " + path);
                    return;
                }
                name = fe.name;
            }
            bool ok = tgt.deleteFile(os.thisComputer.ip, name, nav);
            if (ok) os.write("Deleted " + name + " from " + tgt.name + ":/" + dir.name);
            else os.write("Access Denied: Need admin");
        }

        private static void CmdRename(OS os, string[] args)
        {
            if (args.Length < 3)
            {
                os.write("Usage: rename <old_file> <new_name>");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            string path = args[1];
            string name = BaseNameOf(path);
            string newName = BaseNameOf(args[2]);
            if (newName.Length == 0) newName = args[2];
            List<int> nav;
            Folder dir = ResolveFolder(os, tgt, DirNameOf(path), true, out nav);
            if (dir == null)
            {
                os.write("Path not found: " + path);
                return;
            }
            FileEntry fe = FindFile(dir, name);
            if (fe == null)
            {
                os.write("File not found: " + path);
                return;
            }
            string oldName = fe.name;
            bool ok = tgt.moveFile(os.thisComputer.ip, oldName, newName, nav, new List<int>(nav));
            if (ok) os.write("Renamed " + oldName + " -> " + newName + " in " + tgt.name + ":/" + dir.name);
            else os.write("Access Denied: Need admin");
        }

        private static void CmdNewFile(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: newfile <name> [content...]");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            string name = BaseNameOf(args[1]);
            if (name.Length == 0)
            {
                os.write("Invalid file name");
                return;
            }
            string content = args.Length > 2 ? string.Join(" ", args, 2, args.Length - 2) : "";
            bool allowed = ReferenceEquals(tgt, os.thisComputer) || tgt.currentUser.type == 0
                || os.thisComputer.ip.Equals(tgt.adminIP) || tgt.silent;
            if (!allowed)
            {
                os.write("Access Denied: Need admin");
                return;
            }
            Folder dir = Programs.getCurrentFolder(os);
            var nav = new List<int>(os.navigationPath);
            FileEntry existing = FindFile(dir, name);
            if (existing != null) tgt.deleteFile(os.thisComputer.ip, existing.name, nav);
            bool ok = tgt.makeFile(os.thisComputer.ip, name, content, nav, true);
            if (ok) os.write("File written: " + name + " (" + content.Length + " bytes)");
            else os.write("Failed to create file");
        }

        private static void CmdSetSec(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: setsec <1-5>");
                return;
            }
            int sec;
            if (!int.TryParse(args[1], out sec) || sec < 1 || sec > 5)
            {
                os.write("Invalid security level (1-5)");
                return;
            }
            var tgt = os.connectedComp ?? os.thisComputer;
            tgt.securityLevel = sec;
            if (sec >= 4)
                tgt.traceTime = (float)Math.Max(10 - sec, 3) * Computer.BASE_TRACE_TIME;
            else
                tgt.traceTime = -1f;
            string trace = tgt.traceTime > 0f ? tgt.traceTime.ToString("F1") + "s" : "disabled";
            os.write("Security level set to " + sec + " on " + tgt.name + " (trace " + trace + ")");
        }

        private static void CmdOpenAll(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            if (tgt.ports.Count == 0 && PortExploits.portNums != null)
            {
                for (int i = 0; i < PortExploits.portNums.Count; i++)
                {
                    tgt.ports.Add((int)PortExploits.portNums[i]);
                    tgt.portsOpen.Add(0);
                }
            }
            int opened = 0;
            int n = Math.Min(tgt.ports.Count, tgt.portsOpen.Count);
            for (int i = 0; i < n; i++)
            {
                if (tgt.portsOpen[i] == 0)
                {
                    try { tgt.openPort(tgt.ports[i], os.thisComputer.ip); opened++; } catch { }
                }
            }
            os.write("Opened " + opened + " port(s) on " + tgt.name);
        }

        private static void CmdCloseAll(OS os)
        {
            var tgt = os.connectedComp;
            if (tgt == null)
            {
                os.write("Not connected");
                return;
            }
            int closed = 0;
            int n = Math.Min(tgt.ports.Count, tgt.portsOpen.Count);
            for (int i = 0; i < n; i++)
            {
                if (tgt.portsOpen[i] != 0)
                {
                    try { tgt.closePort(tgt.ports[i], os.thisComputer.ip); closed++; } catch { }
                }
            }
            os.write("Closed " + closed + " port(s) on " + tgt.name);
        }

        private static void CmdReboot(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: reboot <ip_or_name>");
                return;
            }
            var tgt = Programs.getComputer(os, args[1]);
            if (tgt == null && os.thisComputer != null
                && (os.thisComputer.ip.Equals(args[1]) || os.thisComputer.name.Equals(args[1])))
                tgt = os.thisComputer;
            if (tgt == null)
            {
                os.write("Computer not found: " + args[1]);
                return;
            }
            tgt.reboot(os.thisComputer.ip);
            os.write("Reboot initiated on " + tgt.name + " @" + tgt.ip);
        }

        private static void CmdAddNote(OS os, string[] args)
        {
            if (args.Length < 2)
            {
                os.write("Usage: addnote <text...>");
                return;
            }
            string text = string.Join(" ", args, 1, args.Length - 1);
            bool addedToExe = false;
            for (int i = 0; i < os.exes.Count; i++)
            {
                var ne = os.exes[i] as NotesExe;
                if (ne != null)
                {
                    ne.AddNote(text);
                    addedToExe = true;
                    break;
                }
            }
            if (!addedToExe)
            {
                var home = os.thisComputer.files.root.searchForFolder("home");
                if (home == null)
                {
                    home = new Folder("home");
                    os.thisComputer.files.root.folders.Add(home);
                }
                var nf = home.searchForFile("Notes.txt");
                if (nf == null)
                {
                    nf = new FileEntry("", "Notes.txt");
                    home.files.Add(nf);
                }
                if (nf.data.Length > 0) nf.data += "\n\n----------\n\n";
                nf.data += text;
            }
            os.write("Note added");
        }

        private static void TreeDir(OS os, Folder f, string ind)
        {
            foreach (var sf in f.folders)
            {
                os.write(ind + "+- " + sf.name + "/");
                TreeDir(os, sf, ind + "   ");
            }
            foreach (var fe in f.files)
                os.write(ind + "+- " + fe.name);
            if (f.folders.Count == 0 && f.files.Count == 0)
                os.write(ind + "(empty)");
        }
    }
}
