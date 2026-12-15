# CSEL Extension v1.9.0

Hacknet 管理工具箱 BepInEx 插件（原版 Steam Hacknet / net472 / x86 / BepInEx 5 / 0Harmony）。

## 功能

### 终端命令（51 条）

每个命令都有两种形式：**终端命令**（`c` 前缀）与 **exe 形式**（同名 exe 文件）。
终端命令以 `c` 开头，避免与 exe 文件名重名。

| 终端命令 | exe 文件 | 说明 |
|---|---|---|
| `ccrackall` | `crackall.exe` | 一键破解目标所有端口（代理绕过 + 防火墙解除 + 全端口破解） |
| `cfind <kw>` | `find.exe` | 全网搜索匹配的主机名/IP/文件名/文件内容 |
| `cga` | `ga.exe` | 获取目标管理员权限（代理→防火墙→端口→设adminIP一步到位） |
| `cap` | `ap.exe` | 获取对方服务器超管登录密码（`adminPass`） |
| `csysinfo` | `sysinfo.exe` | 系统信息（OS版本、内存、玩家名、本机IP、当前连接） |
| `cwmi` | `wmi.exe` | 当前位置状态（主机名/IP/当前用户/代理/防火墙/端口开放数） |
| `cpscan` | `pscan.exe` | 递归网络拓扑扫描（两级节点连线可视） |
| `cclog` | `clog.exe` | 清除远程主机 `/log` 目录 |
| `ckfbs` | `kfbs.exe` | 杀掉所有正在运行的 ForkBomb 进程 |
| `cxrestore` | `xrestore.exe` | 恢复 x-server.sys 主题文件（HacknetBlue） |
| `cscall` | `scall.exe` | 自动取证序列：wireshark → MemDumpGenerator → eosDeviceScan → Mimikatz → pscan |
| `cusers` | `users.exe` | 列出目标用户（名称/类型/IP/密码掩码） |
| `cuseradd <name> <pass>` | `useradd.exe` | 添加用户（需 admin） |
| `cuserdel <name>` | `userdel.exe` | 删除用户（需 admin，不能删除最后一个 admin） |
| `cmkdir <dir>` | `mkdir.exe` | 在当前目录创建文件夹（需 admin） |
| `cportopen <port>` | `portopen.exe` | 打开目标指定端口 |
| `cportclose <port>` | `portclose.exe` | 关闭目标指定端口 |
| `cmailsend <to> <subject> <body...>` | `mailsend.exe` | 向目标邮件服务器发送邮件 |
| `cterminal [lines]` | — | 查询/设置终端历史行数 |
| `capprx` | `apprx.exe` | 禁用目标代理并报告状态 |
| `ccrash <ip_or_name>` | `crash.exe` | 向指定主机发起 ForkBomb |
| `cseclevel` | `seclevel.exe` | 显示服务器安全等级/追踪/代理/防火墙/用户/端口状态 |
| `cnotesearch <kw>` | `notesearch.exe` | 搜索 Notes 进程中的笔记 |
| `cportprobe` | `portprobe.exe` | 列出目标所有端口及开/关状态 |
| `cdisconnect`（别名 `cdisco`） | `disco.exe` | 静默断开当前连接 |
| `ctrace` | `trace.exe` | 在目标上启动追踪 / 显示当前 CTRACE 进度 |
| `ctraceoff` | `traceoff.exe` | 停止追踪 |
| `cfwadd [level]` | `fwadd.exe` | 给目标添加防火墙（默认 1 级，需 admin） |
| `cfwremove` | `fwremove.exe` | 移除目标防火墙（需 admin） |
| `cproxylife` | `proxylife.exe` | 查看目标代理剩余时间 |
| `ccompscan` | `compscan.exe` | 完整主机诊断（安全/追踪/用户/端口/守护进程/文件数） |
| `cmirror` | `mirror.exe` | 将本机 `/sys` 备份到 `/backup` |
| `clogshow` | `logshow.exe` | 查看远程 `/log` 目录文件列表 |
| `cdelnote <kw>` | `delnote.exe` | 删除本地/远程笔记中包含关键字的条目 |
| `crepl <path> <data>` | `crepl.exe` | 替换目标文件内容 |
| `caddmission <xml>` | `addmission.exe` | 向目标 MissionHub 添加任务 |
| `cdownload <file> [local]` | `download.exe` | 下载目标文件到本机（按扩展名存入 `home`/`bin`/`sys`） |
| `cupload <file> [name]` | `upload.exe` | 上传本机文件到目标当前目录 |
| `crmfile <file>` | `rmfile.exe` | 删除目标当前目录的文件（`*` 删除全部） |
| `crename <old> <new>` | `rename.exe` | 重命名目标文件 |
| `cnewfile <name> [content...]` | `newfile.exe` | 在目标当前目录创建/覆盖文件 |
| `csetsec <1-5>` | `setsec.exe` | 设置目标安全等级（同步更新追踪时间） |
| `copenall` | `openall.exe` | 打开目标全部端口 |
| `ccloseall` | `closeall.exe` | 关闭目标全部端口 |
| `creboot <ip_or_name>` | `reboot.exe` | 重启指定主机 |
| `caddnote <text...>` | `addnote.exe` | 向本地笔记添加一条笔记 |
| `clistmods` | `listmods.exe` | 列出当前加载的所有 BepInEx 插件 |
| `cmodinfo <n>` | `modinfo.exe` | 查看指定 Mod 的详细信息 |
| `clistdir [p]` | `listdir.exe` | 递归显示目录树（需管理员权限） |
| `cfullscreen` | `fullscreen.exe` | 切换全屏模式 |
| `ccredits` | `credits.exe` | 显示插件制作人员 |

### exe 占位符（供其他模组联动）

每个 CSEL exe 都有对应的 **占位符代号**，可在任意扩展/模组的节点 XML 中直接使用，
由 CSEL 插件在运行时解析为真实 exe 数据（机制与 `#SSH_CRACK#` 完全一致）：

| 占位符 | 对应 exe |
|---|---|
| `#CSEL_CRACKALL#` | `crackall.exe` |
| `#CSEL_GIVEADMIN#` | `ga.exe` |
| `#CSEL_FIND#` | `find.exe` |
| `#CSEL_SYSINFO#` | `sysinfo.exe` |
| `#CSEL_WMI#` | `wmi.exe` |
| `#CSEL_CLOG#` | `clog.exe` |
| `#CSEL_KFBS#` | `kfbs.exe` |
| `#CSEL_XRESTORE#` | `xrestore.exe` |
| `#CSEL_PSCAN#` | `pscan.exe` |
| `#CSEL_LISTMODS#` | `listmods.exe` |
| `#CSEL_MODINFO#` | `modinfo.exe` |
| `#CSEL_LISTDIR#` | `listdir.exe` |
| `#CSEL_FULLSCREEN#` | `fullscreen.exe` |
| `#CSEL_CREDITS#` | `credits.exe` |
| `#CSEL_GETADMINPASS#` | `ap.exe` |
| `#CSEL_SCALL#` | `scall.exe` |
| `#CSEL_USERS#` | `users.exe` |
| `#CSEL_USERADD#` | `useradd.exe` |
| `#CSEL_USERDEL#` | `userdel.exe` |
| `#CSEL_MKDIR#` | `mkdir.exe` |
| `#CSEL_PORTOPEN#` | `portopen.exe` |
| `#CSEL_PORTCLOSE#` | `portclose.exe` |
| `#CSEL_MAILSEND#` | `mailsend.exe` |
| `#CSEL_APPRX#` | `apprx.exe` |
| `#CSEL_CRASH#` | `crash.exe` |
| `#CSEL_SECLEVEL#` | `seclevel.exe` |
| `#CSEL_NOTESEARCH#` | `notesearch.exe` |
| `#CSEL_PORTPROBE#` | `portprobe.exe` |
| `#CSEL_DISCO#` | `disco.exe` |
| `#CSEL_TRACE#` | `trace.exe` |
| `#CSEL_TRACEOFF#` | `traceoff.exe` |
| `#CSEL_FWADD#` | `fwadd.exe` |
| `#CSEL_FWREMOVE#` | `fwremove.exe` |
| `#CSEL_PROXYLIFE#` | `proxylife.exe` |
| `#CSEL_COMPCAN#` | `compscan.exe` |
| `#CSEL_MIRROR#` | `mirror.exe` |
| `#CSEL_LOGSHOW#` | `logshow.exe` |
| `#CSEL_DELNOTE#` | `delnote.exe` |
| `#CSEL_REPL#` | `crepl.exe` |
| `#CSEL_ADDMISSION#` | `addmission.exe` |
| `#CSEL_DOWNLOAD#` | `download.exe` |
| `#CSEL_UPLOAD#` | `upload.exe` |
| `#CSEL_RMFILE#` | `rmfile.exe` |
| `#CSEL_RENAME#` | `rename.exe` |
| `#CSEL_NEWFILE#` | `newfile.exe` |
| `#CSEL_SETSEC#` | `setsec.exe` |
| `#CSEL_OPENALL#` | `openall.exe` |
| `#CSEL_CLOSEALL#` | `closeall.exe` |
| `#CSEL_REBOOT#` | `reboot.exe` |
| `#CSEL_ADDNOTE#` | `addnote.exe` |

节点 XML 中使用示例：

```xml
<file path="bin" name="crackall.exe">#CSEL_CRACKALL#</file>
```

与 **AptMod**（Pathfinder 加载器）联动时，在扩展目录的 `Corresponding.txt` 中写入：

```
crackall #CSEL_CRACKALL# crackall.exe
ga       #CSEL_GIVEADMIN# ga.exe
```

### 终端鼠标滚轮翻动

支持用鼠标滚轮翻阅已滚出屏幕的历史输出。

- **向上滚轮** → 浏览历史输出
- **向下滚轮** → 回到最新输出
- **敲击回车执行命令** → 自动复位到底部
- 鼠标离开终端区域时滚轮不影响终端

### Mod Info 面板

主菜单按 **F5** 打开 Mod 信息面板，显示当前加载的所有插件。

## 构建

### 前置条件

仓库 `dependencies/` 目录下已包含所需全部 DLL：

| 文件 | 说明 |
|---|---|
| `BepInEx.Core.dll` | BepInEx 5 核心 |
| `BepInEx.Hacknet.dll` | BepInEx 5 Hacknet 扩展 |
| `0Harmony.dll` | Harmony 2 运行时补丁 |
| `Hacknet.exe` | 原版 Steam Hacknet 主程序（作为编译引用） |
| `FNA.dll` | FNA 游戏框架 |

### 编译

```bat
dotnet build CSEL.csproj
```

输出 → `bin\Debug\net472\CSEL.dll`。

### 部署

将编译产物放入游戏目录：

```
<gameDir>/
  BepInEx/plugins/CSEL.dll
```

## 技术架构

### Harmony 补丁

| 补丁 | 目标方法 | 方式 | 作用 |
|---|---|---|---|
| P1 | `MainMenu.DrawBackgroundAndTitle()` | Postfix | 主菜单叠加 CSEL 版本号 + F5 面板 |
| P2 | `ProgramRunner.ExecuteProgram()` | Prefix | 拦截终端命令，CSEL 命令跳过原处理器 |
| P3 | `Terminal.Draw()` | Prefix | 替换绘制逻辑，支持 scrollOffset 滚轮翻动 |
| P4 | `Terminal.executeLine()` | Postfix | 命令执行后复位滚动到底部 |
| P5 | `OS.launchExecutable()` | Prefix | 拦截 CSEL exe 并转为命令执行 |
| P6 | `PortExploits.populate()` | Postfix | 注册 CSEL exe |
| P7 | `ComputerLoader.filter()` | Postfix | 解析 `#CSEL_XXX#` 占位符 |
| P8 | `TraceTracker.Draw()` | Prefix | 在原版红色 TRACE 上方叠加绿色 CTRACE |

### 代码结构

```
CSEL/
├── CSEL.csproj              # MSBuild 项目文件
├── README.md
├── dependencies/            # 编译引用 DLL
└── src/
    ├── Plugin.cs            # 入口 + Harmony 补丁注册
    ├── Commands.cs          # 终端命令实现（51 个）
    ├── Exes.cs              # exe 注册与占位符解析（50 个）
    ├── Panel.cs             # F5 Mod Info 面板 UI
    └── TerminalScroll.cs    # 鼠标滚轮翻动终端历史
```

### 依赖

- **BepInEx 5** — 插件加载框架
- **BepInEx.Hacknet** — Hacknet 专用 BepInEx 扩展
- **Harmony 2** — 运行时方法补丁
- **FNA** — 开源 XNA4 实现（Hacknet 的图形框架）
- **Hacknet.exe** — 游戏主程序

## 版本历史

| 版本 | 日期 | 内容 |
|---|---|---|
| 1.9.0 | — | 新增 10 条命令：`cdownload` `cupload` `crmfile` `crename` `cnewfile` `csetsec` `copenall` `ccloseall` `creboot` `caddnote`，exe/占位符扩至 50 个 |
| 1.8.0 | — | 新增 26 条命令（用户/文件/端口/邮件/代理/崩溃/安全/笔记/追踪/防火墙/诊断/镜像/日志/笔记删除/文件替换/任务注入），exe 占位符扩至 40 个 |
| 1.3.0 | — | 每个命令增加真实 exe 形式 + 占位符系统；新增 `cap`/`ap` |
| 1.2.1 | 2026-07-30 | 新增终端鼠标滚轮翻动；移除滚动条指示器 |
| 1.2.0 | — | 命令重构为独立文件 |
| 1.1.3 | — | BepInEx 适配 |
| 1.1.2 | — | HLT 单文件版本 |

## 制作人员

- **CSEL-Liu** — 项目发起 & 开发
- **CSEL-Hejuxiao** — 技术 & 测试
- **CSEL-DreamDB** — 网络 & 安全
- **Dumplings(2747906201)** — 测试

## License

MIT
