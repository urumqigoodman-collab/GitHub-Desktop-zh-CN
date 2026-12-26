// GitHub Desktop 4.0.1 Windows x64 · 仅处理本机三个界面脚本中的指定字节段。
// 使用 .NET Framework 编译，patch.json 的 SHA-256 在编译时写入清单资源 patch.sha256。
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Win32;

[assembly: AssemblyTitle("GitHub Desktop 简体中文补丁（非官方）")]
[assembly: AssemblyVersion("4.0.1.0")]

internal static class DesktopZh
{
    const string VersionText = "4.0.1";
    static readonly string Local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    static readonly string Root = Path.Combine(Local, "GitHubDesktop");
    static readonly string App = Path.Combine(Root, "app-" + VersionText);
    static readonly string Exe = Path.Combine(App, "GitHubDesktop.exe");
    static readonly string Resources = Path.Combine(App, "resources", "app");
    static readonly string Backup = Path.Combine(Local, "GitHubDesktop-ZhCN", VersionText + "-x64");
    static readonly Encoding Utf8 = new UTF8Encoding(false, true);

    public sealed class Manifest {
        public string version { get; set; }
        public Entry[] files { get; set; }
    }
    public sealed class Entry {
        public string name { get; set; }
        public string before { get; set; }
        public string after { get; set; }
        public object[][] edits { get; set; }
        internal string Target, Original;
        internal byte[] Current, Raw, Desired;
    }
    static void Require(bool ok, string error) {
        if (!ok) throw new InvalidOperationException(error);
    }
    static string Hash(byte[] data) {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "");
    }
    static string FileHash(string path) { return Hash(File.ReadAllBytes(path)); }
    static void CheckLink(string path) {
        if (File.Exists(path) || Directory.Exists(path))
            Require((File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0, "检测到链接或重定向，为保护数据已停止：" + path);
    }
    static void VerifyVersion() {
        Require(Directory.Exists(Root) && File.Exists(Exe), "未找到当前用户的 GitHub Desktop 4.0.1，请确认已安装对应版本。");
        foreach (string path in new[] {Root, App, Exe, Path.Combine(App, "resources"), Resources, Path.GetDirectoryName(Backup), Backup}) CheckLink(path);
        string registered = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\GitHubDesktop", "DisplayVersion", "") as string;
        Require(String.IsNullOrEmpty(registered) || registered == VersionText || registered == VersionText + ".0",
                "系统登记的版本为 " + registered + "，本工具只适用于 4.0.1。");
        foreach (string path in Directory.GetDirectories(Root, "app-*")) {
            if (String.Equals(path, App, StringComparison.OrdinalIgnoreCase)) continue;
            Version other;
            Require(Version.TryParse(Path.GetFileName(path).Substring(4).Split('-', '+')[0], out other)
                && other < new Version(VersionText), "发现其他更新版本或无法识别的版本目录：" + Path.GetFileName(path));
        }
        string actual = FileVersionInfo.GetVersionInfo(Exe).ProductVersion;
        Require(actual == VersionText || actual == VersionText + ".0", "实际程序版本为 " + actual + "，本工具只适用于 4.0.1。");
        using (var reader = new BinaryReader(File.OpenRead(Exe))) {
            Require(reader.ReadUInt16() == 0x5A4D, "无法识别应用程序文件。");
            reader.BaseStream.Position = 0x3c;
            reader.BaseStream.Position = reader.ReadInt32();
            Require(reader.ReadUInt32() == 0x4550 && reader.ReadUInt16() == 0x8664, "此补丁只适用于 Windows x64 版。");
        }
    }
    static byte[] Translate(Entry entry) {
        using (var result = new MemoryStream()) {
            int cursor = 0;
            foreach (var edit in entry.edits) {
                Require(edit.Length == 3 && edit[0] is int && edit[1] is int && edit[2] is string, "补丁格式有误。");
                int start = (int)edit[0], length = (int)edit[1];
                Require(start >= cursor && length >= 0 && start <= entry.Raw.Length - length, "补丁位置与原文件不符。");
                result.Write(entry.Raw, cursor, start - cursor);
                var replacement = Utf8.GetBytes((string)edit[2]);
                result.Write(replacement, 0, replacement.Length);
                cursor = start + length;
            }
            result.Write(entry.Raw, cursor, entry.Raw.Length - cursor);
            byte[] translated = result.ToArray();
            Require(Hash(translated) == entry.after, entry.name + " 的生成结果与预期不符。");
            return translated;
        }
    }
    static Entry[] Prepare(bool restore) {
        byte[] bytes = File.ReadAllBytes(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "patch.json"));
        using (var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("patch.sha256")))
            Require(Hash(bytes) == reader.ReadToEnd().Trim(), "补丁数据已改变，请重新解压完整的原始工具包。");
        var manifest = new JavaScriptSerializer { MaxJsonLength = 33554432 }.Deserialize<Manifest>(Utf8.GetString(bytes).TrimStart('\uFEFF'));
        Require(manifest.version == VersionText && manifest.files.Length > 0, "补丁版本不匹配。");
        var allowed = new HashSet<string> { "main.js", "renderer.js", "crash.js" };
        foreach (Entry entry in manifest.files) {
            Require(allowed.Remove(entry.name), "补丁文件名重复或不在允许范围内。");
            entry.Target = Path.Combine(Resources, entry.name);
            entry.Original = Path.Combine(Backup, entry.name);
            CheckLink(entry.Target);
            CheckLink(entry.Original);
            entry.before = entry.before.ToUpperInvariant();
            entry.after = entry.after.ToUpperInvariant();
            entry.Current = File.ReadAllBytes(entry.Target);
            string current = Hash(entry.Current);
            Require(current == entry.before || current == entry.after, entry.name + " 与原版和本补丁均不匹配，为避免覆盖其他修改已停止。");
            bool stock = current == entry.before;
            Require(stock || File.Exists(entry.Original), entry.name + " 原始备份缺失，已停止。");
            entry.Raw = File.Exists(entry.Original) ? File.ReadAllBytes(entry.Original) : entry.Current;
            Require(Hash(entry.Raw) == entry.before, entry.name + " 原始备份校验失败，已停止。");
            entry.Desired = restore ? entry.Raw : Translate(entry);
            Console.WriteLine("  {0}  {1}", entry.name, stock ? "原版" : "简体中文");
        }
        return manifest.files;
    }
    // 同目录临时文件，校验成功后再切换。原始备份只允许新建。
    static void WriteChecked(string path, byte[] data, bool replace) {
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try {
            using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                output.Write(data, 0, data.Length);
                output.Flush(true);
            }
            Require(FileHash(temp) == Hash(data), "临时文件写入不完整。");
            if (replace) File.Replace(temp, path, null);
            else File.Move(temp, path);
        } finally {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
    static Process[] Running() {
        var active = new List<Process>();
        foreach (Process p in Process.GetProcessesByName("GitHubDesktop")) {
            try {
                if (p.SessionId != Process.GetCurrentProcess().SessionId || p.HasExited) continue;
                Require(String.Equals(p.MainModule.FileName, Exe, StringComparison.OrdinalIgnoreCase),
                        "检测到其他版本的 GitHub Desktop 正在运行，已停止。");
                active.Add(p);
            } catch (Exception) { if (!p.HasExited) throw; }
        }
        return active.ToArray();
    }
    static bool CloseNormally() {
        Process[] active = Running();
        if (active.Length == 0) return false;
        Console.WriteLine("正在请求 GitHub Desktop 正常退出，如有未完成操作请先处理。");
        foreach (var p in active) {
            if (!p.HasExited && p.MainWindowHandle != IntPtr.Zero) { p.CloseMainWindow(); break; }
        }
        for (int i = 0; i < 100; i++) {
            Thread.Sleep(250);
            if (Running().Length == 0) return true;
        }
        throw new InvalidOperationException("GitHub Desktop 未正常退出，未强制结束。请处理未完成操作后重试。");
    }
    static void StartAndWait() {
        Console.WriteLine("正在启动 GitHub Desktop…");
        if (Running().Length == 0)
            Process.Start(new ProcessStartInfo(Exe) { WorkingDirectory = App, UseShellExecute = true });
        int ready = 0;
        for (int i = 0; i < 120; i++) {
            Thread.Sleep(250);
            bool visible = Running().Any(p => !p.HasExited && p.MainWindowHandle != IntPtr.Zero && p.Responding);
            ready = visible ? ready + 1 : 0;
            if (ready >= 12) return;
        }
        throw new InvalidOperationException("未检测到持续响应的 GitHub Desktop 窗口。");
    }
    static void Execute(string action) {
        bool restore = action == "restore";
        VerifyVersion();
        Console.WriteLine("已确认 GitHub Desktop 4.0.1  Windows x64");
        var entries = Prepare(restore);
        if (action == "check") { Console.WriteLine("只读检查通过。"); return; }
        var changes = entries.Where(e => Hash(e.Current) != Hash(e.Desired)).ToList();
        if (changes.Count == 0) {
            Console.WriteLine(restore ? "当前已是原版，无需还原。" : "已安装本版汉化，无需重复操作。");
            return;
        }
        Directory.CreateDirectory(Backup);
        foreach (var entry in entries) {
            if (!File.Exists(entry.Original)) WriteChecked(entry.Original, entry.Raw, false);
            Require(FileHash(entry.Original) == entry.before, "备份校验失败：" + entry.name);
        }
        Console.WriteLine("原文件备份已核对：" + Backup);
        bool wasOpen = CloseNormally();
        bool committed = false;
        var touched = new List<Entry>();
        try {
            VerifyVersion();
            foreach (var entry in changes) {
                Require(Running().Length == 0 && FileHash(entry.Target) == Hash(entry.Current)
                    && FileHash(entry.Original) == entry.before, "应用已重新启动或文件发生变化。");
                touched.Add(entry);
                WriteChecked(entry.Target, entry.Desired, true);
            }
            foreach (var entry in entries)
                Require(FileHash(entry.Target) == Hash(entry.Desired), "写入后校验失败：" + entry.name);
            committed = true;
            StartAndWait();
            Console.WriteLine(restore ? "已还原原版，程序窗口正常响应。" : "已安装简体中文补丁，程序窗口正常响应。");
        } catch (Exception failure) {
            Console.Error.WriteLine("操作未通过：" + failure.Message);
            if (committed && restore) throw new InvalidOperationException("原版文件已还原并校验，未能确认窗口正常启动。");
            if (touched.Count > 0) {
                CloseNormally();
                var errors = new List<string>();
                foreach (var entry in touched) {
                    try {
                        string now = FileHash(entry.Target);
                        if (now == Hash(entry.Current)) continue;
                        Require(now == Hash(entry.Desired), "文件已被其他程序更改。");
                        WriteChecked(entry.Target, entry.Current, true);
                        Require(FileHash(entry.Target) == Hash(entry.Current), "回退校验失败。");
                    } catch (Exception e) { errors.Add(entry.name + " " + e.Message); }
                }
                Require(errors.Count == 0, "部分文件回退失败，请保留备份并核对：" + String.Join("、", errors));
                Console.WriteLine("已回退并核对本次写入的文件。");
            }
            if (wasOpen) StartAndWait();
            throw new InvalidOperationException("本次操作未完成。");
        }
    }
    static int Main(string[] args) {
        if (Console.IsOutputRedirected) Console.OutputEncoding = Utf8;
        try {
            string action = args.Length == 1 ? args[0].ToLowerInvariant() : "check";
            Require(action == "install" || action == "restore" || action == "check", "请使用一键汉化或一键还原。");
            bool created;
            using (var guard = new Mutex(true, @"Local\GitHubDesktopZhCN401", out created)) {
                Require(created, "已有另一个补丁工具正在运行。");
                Execute(action);
            }
            return 0;
        } catch (Exception e) { Console.Error.WriteLine("未完成：" + e.Message); return 1; }
    }
}
