// CSEL Terminal Scroll — 鼠标滚轮翻动终端历史
// 适用于原版 Hacknet (BepInEx 5)
//
// 通过 Harmony Prefix 替换 Terminal.Draw()，在原绘制逻辑基础上
// 引入 scrollOffset，让用户滚动滚轮翻阅已滚出屏幕的历史输出。
//
// 原理：
//   原 Terminal.Draw() 总是从 history 末尾逆序绘制固定行数，
//   本补丁在绘制前读取 GuiData.getMouseWheelScroll() 检测滚轮，
//   偏移循环起点，使视口向上/下平移。命令执行后自动复位到底部。

using System;
using System.Collections.Generic;
using HarmonyLib;
using Hacknet;
using Hacknet.Gui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CSEL
{
    /// <summary>
    /// 终端历史滚动处理。
    /// 所有方法通过 Harmony 从 Plugin.cs 注册。
    /// </summary>
    internal static class TerminalScroll
    {
        // ── 每个 Terminal 实例的滚动偏移 ──
        private static readonly Dictionary<Terminal, int> _scrollOffsets =
            new Dictionary<Terminal, int>();

        // ── 公共 API（给 Panel / Commands 查询状态用） ──

        internal static int GetOffset(Terminal terminal)
        {
            if (terminal != null && _scrollOffsets.TryGetValue(terminal, out int v))
                return v;
            return 0;
        }

        internal static bool IsScrolled(Terminal terminal)
        {
            return GetOffset(terminal) > 0;
        }

        // ── Harmony Patch: Terminal.Draw ───────────────────────────

        // CSEL 自己的 Harmony owner（BepInPlugin GUID）
        private const string MyOwner = "dev.csel.extension";
        private static bool? _foreignDrawPatcher = null;

        /// <summary>
        /// 检测是否已有其他 mod（如 AptMod）替换了 Terminal.Draw。
        /// 若有则让位，避免两个补丁都处理输入导致双字符。
        /// </summary>
        private static bool ForeignDrawPatcherPresent()
        {
            if (_foreignDrawPatcher.HasValue)
                return _foreignDrawPatcher.Value;

            bool present = false;
            try
            {
                var method = AccessTools.Method(typeof(Terminal), "Draw");
                var info = Harmony.GetPatchInfo(method);
                if (info != null && info.Prefixes != null)
                {
                    foreach (var p in info.Prefixes)
                    {
                        if (!string.IsNullOrEmpty(p.owner) && p.owner != MyOwner)
                        {
                            present = true;
                            break;
                        }
                    }
                }
            }
            catch { present = false; }

            _foreignDrawPatcher = present;
            return present;
        }

        /// <summary>
        /// Prefix — 完全替换 Terminal.Draw()。
        /// 若其他 mod 已替换此方法（如 AptMod），则直接让位，避免输入重复处理。
        /// </summary>
        internal static bool DrawPrefix(Terminal __instance, float t)
        {
            if (ForeignDrawPatcherPresent())
                return true; // 交还给原版 / 其他 mod 的补丁

            return DrawWithScroll(__instance);
        }

        private static bool DrawWithScroll(Terminal __instance)
        {
            var history = __instance.history;
            var sb = __instance.spriteBatch;
            var bounds = __instance.bounds;
            var os = __instance.os;

            // ── 1. 鼠标滚轮输入 ──────────────────────────────
            float wheel = GuiData.getMouseWheelScroll();
            bool mouseOver = bounds.Contains(GuiData.getMousePoint());
            if (mouseOver && wheel != 0f)
            {
                int off = GetOffset(__instance);
                off -= (int)wheel;   // 上滚 → -1 → 偏移减小 → 视口上移（看老内容）
                int maxOff = Math.Max(0, history.Count - 1);
                if (off > maxOff) off = maxOff;
                if (off < 0) off = 0;
                _scrollOffsets[__instance] = off;
            }

            int scrollOff = GetOffset(__instance);

            // ── 2. 终端外框 ───────────────────────────────────
            __instance.drawFrame();

            // ── 3. 终端背景（黑色填充） ───────────────────────
            sb.Draw(Utils.white, bounds, os.displayModuleExtraLayerBackingColor);

            // ── 4. 计算可见区域 & 绘制历史 ────────────────────
            float ch = GuiData.ActiveFontConfig.tinyFontCharHeight;
            int fit = (int)((bounds.Height - 12f) / (ch + 1f)) - 3;

            // 从底部偏移 scrollOff 行开始
            int startIdx = history.Count - scrollOff;
            int avail = Math.Max(0, startIdx);
            fit = Math.Min(fit, avail);
            int endIdx = Math.Max(0, startIdx - fit);

            Vector2 pos = new Vector2(
                bounds.X + 4f,
                bounds.Y + bounds.Height - ch * 5f);

            if (startIdx > 0)
            {
                for (int i = startIdx; i > endIdx; i--)
                {
                    try
                    {
                        sb.DrawString(
                            GuiData.tinyfont,
                            history[i - 1],
                            Utils.ClipVec2ForTextRendering(pos),
                            os.terminalTextColor);
                    }
                    catch { /* 个别行可能包含非法字符 */ }
                    pos.Y -= ch + 1f;
                }
            }

            // ── 5. 输入框 ─────────────────────────────────────
            __instance.doGui();

            return false; // 跳过原始 Terminal.Draw()
        }

        // ── Harmony Patch: Terminal.executeLine ───────────────────

        /// <summary>
        /// Postfix — 命令执行后复位滚动到底部。
        /// </summary>
        internal static void OnExecuteLine(Terminal __instance)
        {
            _scrollOffsets[__instance] = 0;
        }
    }
}
