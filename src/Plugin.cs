// CSEL Extension - Hacknet mod (original Steam Hacknet / BepInEx 5)

using System;
using System.Reflection;
using BepInEx;
using BepInEx.Hacknet;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hacknet;
using Hacknet.Gui;

namespace CSEL
{
    [BepInPlugin("dev.csel.extension", "CSEL Extension", "1.9.0")]
    public class CSELPlugin : HacknetPlugin
    {
        public override bool Load()
        {
            var h = HarmonyInstance;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ╔═══════════════════════════════════════════════╗
  ║                                               ║
  ║          CSEL EXTENSION v1.9.0                ║
  ║                                               ║
  ║   Build: Original HN                          ║
  ║   Credits: CSEL-LIU | Hejuxiao | DreamDB      ║
  ║   Special Thanks:                             ║
  ║   Tester:                                     ║
  ║   - CSEL-Hejuxiao                             ║
  ║   - Dumplings(2747906201)                     ║
  ║                                               ║
  ║   Commands:                                   ║
  ║   ════════════════════════════════════════    ║
  ║   ccrackall  crackall  - crack all ports      ║
  ║   cga        ga        - gain admin           ║
  ║   cap        ap        - get admin password   ║
  ║   cfind      find      - search network       ║
  ║   csysinfo   sysinfo   - system info          ║
  ║   cwmi       wmi       - where am I           ║
  ║   cclog      clog      - clear remote /log    ║
  ║   ckfbs      kfbs      - kill fork bombs      ║
  ║   cxrestore  xrestore  - restore theme        ║
  ║   cpscan     pscan     - topology scan        ║
  ║   cscall     scall     - forensics sequence   ║
  ║   clistmods  listmods  - list all mods        ║
  ║   cmodinfo   modinfo   - mod patch stats      ║
  ║   clistdir   listdir   - directory tree       ║
  ║   cfullscreen fullscreen - toggle fullscreen  ║
  ║   ccredits   credits   - credits             ║
  ║   cusers     users     - list users           ║
  ║   cuseradd   useradd   - add user            ║
  ║   cuserdel   userdel   - delete user          ║
  ║   cmkdir     mkdir     - make folder         ║
  ║   cportopen  portopen  - open port           ║
  ║   cportclose portclose - close port           ║
  ║   cmailsend  mailsend  - send email           ║
  ║   cterminal  terminal  - query terminal       ║
  ║   capprx     apprx     - manage proxy         ║
  ║   ccrash     crash     - fork bomb attack    ║
  ║   cseclevel  seclevel  - server status       ║
  ║   cnotesearch notesearch - search notes       ║
  ║   cportprobe portprobe - port scanner        ║
  ║   cdisco     disco     - silent disconnect  ║
  ║   ctrace     trace     - start/view trace   ║
  ║   ctraceoff  traceoff  - stop trace          ║
  ║   cfwadd     fwadd     - add firewall        ║
  ║   cfwremove  fwremove  - remove firewall     ║
  ║   cproxylife proxylife - proxy time left      ║
  ║   ccompscan  compscan  - full diagnostics    ║
  ║   cmirror    mirror    - backup sys files    ║
  ║   clogshow   logshow   - view log files      ║
  ║   cdelnote   delnote   - delete note          ║
  ║   crepl      crepl     - replace file         ║
  ║   caddmission addmission - add mission        ║
  ║   cdownload  download  - download file        ║
  ║   cupload    upload    - upload file          ║
  ║   crmfile    rmfile    - delete file          ║
  ║   crename    rename    - rename file          ║
  ║   cnewfile   newfile   - write file           ║
  ║   csetsec    setsec    - set security level   ║
  ║   copenall   openall   - open all ports       ║
  ║   ccloseall  closeall  - close all ports      ║
  ║   creboot    reboot    - reboot target        ║
  ║   caddnote   addnote   - add note             ║
  ║                                               ║
  ║   F5  - Mod Info Panel                        ║
  ║   Mouse wheel  - scroll terminal output       ║
  ╚═══════════════════════════════════════════════╝
");
            Console.ResetColor();

            // P1: MainMenu draw postfix (F5 panel + version text)
            h.Patch(
                AccessTools.Method(typeof(MainMenu), "DrawBackgroundAndTitle"),
                postfix: new HarmonyMethod(
                    GetType().GetMethod("DrawPostfix",
                        BindingFlags.Static | BindingFlags.NonPublic)));
            Console.WriteLine("[CSEL] P1 OK");

            // P2: ProgramRunner prefix (intercept CSEL commands before
            //     fallthrough "No Command" error)
            h.Patch(
                AccessTools.Method(typeof(ProgramRunner), "ExecuteProgram"),
                prefix: new HarmonyMethod(
                    GetType().GetMethod("PrPrefix",
                        BindingFlags.Static | BindingFlags.NonPublic)));
            Console.WriteLine("[CSEL] P2 OK");

            // P3: Terminal draw prefix (mouse wheel scroll)
            h.Patch(
                AccessTools.Method(typeof(Terminal), "Draw"),
                prefix: new HarmonyMethod(typeof(TerminalScroll),
                    nameof(TerminalScroll.DrawPrefix)));
            Console.WriteLine("[CSEL] P3 (Terminal scroll) OK");

            // P4: Terminal executeLine postfix (reset scroll on command)
            h.Patch(
                AccessTools.Method(typeof(Terminal), "executeLine"),
                postfix: new HarmonyMethod(typeof(TerminalScroll),
                    nameof(TerminalScroll.OnExecuteLine)));
            Console.WriteLine("[CSEL] P4 (Scroll reset) OK");

            // P5: OS.launchExecutable prefix (CSEL exe forms)
            h.Patch(
                AccessTools.Method(typeof(OS), "launchExecutable"),
                prefix: new HarmonyMethod(
                    GetType().GetMethod("LaunchPrefix",
                        BindingFlags.Static | BindingFlags.NonPublic)));
            Console.WriteLine("[CSEL] P5 (Exe launch) OK");

            // P6: PortExploits.populate postfix (register CSEL exes)
            h.Patch(
                AccessTools.Method(typeof(PortExploits), "populate"),
                postfix: new HarmonyMethod(typeof(Exes),
                    nameof(Exes.RegisterIntoPortExploits)));
            Console.WriteLine("[CSEL] P6 (Exe register) OK");

            // P7: ComputerLoader.filter postfix (resolve #CSEL_XXX# placeholders)
            h.Patch(
                AccessTools.Method(typeof(ComputerLoader), "filter"),
                postfix: new HarmonyMethod(
                    GetType().GetMethod("FilterPostfix",
                        BindingFlags.Static | BindingFlags.NonPublic)));
            Console.WriteLine("[CSEL] P7 (Placeholder resolve) OK");

            // P8: TraceTracker.Draw prefix — 在原版 TRACE（红色 Kremlin 字体）上方叠加绿色 CTRACE
            h.Patch(
                AccessTools.Method(typeof(TraceTracker), "Draw"),
                prefix: new HarmonyMethod(typeof(TraceTrackerDraw),
                    nameof(TraceTrackerDraw.DrawPrefix)));
            Console.WriteLine("[CSEL] P8 (CTRACE overlay) OK");

            Console.WriteLine("[CSEL] Ready!");
            return true;
        }

        // ── Harmony patch methods ──────────────────────────────────

        private static void DrawPostfix()
        {
            try
            {
                TextItem.doFontLabel(
                    new Microsoft.Xna.Framework.Vector2(816f, 222f),
                    "+ CSEL v1.9.0",
                    GuiData.smallfont,
                    new Microsoft.Xna.Framework.Color?(
                        new Microsoft.Xna.Framework.Color(90, 190, 255)),
                    200f, 26f, false);
            }
            catch { }

            Panel.UpdateAndDraw();
        }

        /// <summary>
        /// Prefix on ProgramRunner.ExecuteProgram(object, string[]).
        /// Returns false to skip the original method (avoid "No Command" error).
        /// </summary>
        private static bool PrPrefix(object os_object, string[] arguments, ref bool __result)
        {
            var os = os_object as OS;
            if (os == null || arguments == null || arguments.Length == 0)
                return true;

            string cmd = arguments[0].ToLower();
            string[] builtins = { "ls","cd","connect","cat","help","ps","kill",
                "scp","rm","mv","nano","pico","vi","tutorial","mail","probe",
                "scan","solve","disconnect","clear","reboot","exit" };
            if (Array.IndexOf(builtins, cmd) >= 0)
                return true;

            // CSEL 命令：终端形式 (cxxx) 与 exe 形式 (xxx / Xxx.exe / ./Xxx.exe)
            if (Commands.IsCSELCommand(cmd) && Commands.Handle(arguments, os))
            {
                __result = true;
                return false; // skip original — no "No Command" message
            }

            return true;
        }

        /// <summary>
        /// Prefix on OS.launchExecutable(string, string, int, string[], string).
        /// 当 exe 通过游戏自身路径启动（如直接点击运行文件）时，
        /// 拦截 CSEL exe 名并执行对应命令。
        /// </summary>
        private static bool LaunchPrefix(OS __instance, string exeName, string exeFileData,
            int targetPort, string[] allParams, string originalName)
        {
            if (__instance == null) return true;

            string name = (exeName ?? "").ToLower().Replace(".exe", "");
            if (!Commands.IsCSELCommand(name))
                return true;

            string[] args = allParams;
            if (args == null || args.Length == 0)
                args = new string[] { exeName };
            Commands.Handle(args, __instance);
            return false; // skip original launchExecutable
        }

        /// <summary>
        /// Postfix on ComputerLoader.filter(string).
        /// 把 #CSEL_XXX# 占位符解析成真实 exe 数据，供任何扩展/模组引用。
        /// </summary>
        private static void FilterPostfix(ref string __result)
        {
            Exes.ResolvePlaceholders(ref __result);
        }
    }

    /// <summary>
    /// P8 补丁类 — TraceTracker.Draw 的 Harmony Prefix。
    /// 在原版红色 TRACE（Kremlin 字体，左下角）之上，叠加绿色 CTRACE 文字。
    /// </summary>
    internal static class TraceTrackerDraw
    {
        public static void DrawPrefix(TraceTracker __instance, SpriteBatch sb)
        {
            if (!__instance.active)
                return;

            float pct = __instance.startingTimer > 0
                ? (__instance.timer / __instance.startingTimer * 100f)
                : 0f;
            string text = pct.ToString("00.00");
            string label = "CTRACE :";

            var font = TraceTracker.font;
            if (font == null)
                return;

            Vector2 textSize = font.MeasureString(text);
            Vector2 labelSize = font.MeasureString(label);
            int viewportH = sb.GraphicsDevice.Viewport.Height;

            // 原版 TRACE 在 (10, viewportH - textHeight)
            // CTRACE 在其上方 25px
            int gap = 25;
            Vector2 ctracePos = new Vector2(10f, viewportH - (float)textSize.Y - gap);
            Vector2 ctraceLabelPos = new Vector2(10f, viewportH - (float)textSize.Y - gap - 25f);

            sb.DrawString(font, text, ctracePos, Color.Green);
            sb.DrawString(font, label, ctraceLabelPos, Color.Green, 0f,
                Vector2.Zero, new Vector2(0.3f), SpriteEffects.None, 0.5f);
        }
    }
}
