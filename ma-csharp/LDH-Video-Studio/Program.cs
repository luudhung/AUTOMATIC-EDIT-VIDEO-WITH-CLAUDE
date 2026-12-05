using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

internal static class Program
{
	public const string TEN = "Dinh Hung Luu";

	public const string HOP = "Dinh Hung Luu";

	public static int PORT = 8765;

	public static string GOC;

	public static string ROOT;

	public static string APP;

	public static readonly Color NEN = Color.FromArgb(17, 21, 28);

	public static readonly Color PANEL = Color.FromArgb(24, 30, 39);

	public static readonly Color CHU = Color.FromArgb(242, 245, 252);

	public static readonly Color MO = Color.FromArgb(174, 187, 208);

	public static readonly Color NHAN = Color.FromArgb(128, 178, 255);

	public static Form CuaSoChinh;

	private static bool giaoDienTiengViet;

	public static string Chu(string english, string vietnamese)
	{
		return giaoDienTiengViet ? vietnamese : english;
	}

	private static readonly PrivateFontCollection Fonts = new PrivateFontCollection();

	public static Font FontGiaoDien(float size, FontStyle style = FontStyle.Regular)
	{
		if (Fonts.Families.Length > 0 && Fonts.Families[0].IsStyleAvailable(style))
			return new Font(Fonts.Families[0], size, style);
		return new Font("Segoe UI", size, style);
	}

	private static readonly HashSet<string> GIU = new HashSet<string> { "cut", "copy", "paste", "pasteAndMatchStyle", "selectAll", "undo", "redo", "emoji" };

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);

	public static void TieuDeToi(Form f)
	{
		try
		{
			int val = 1;
			int val2 = 1842204;
			int val3 = 15527148;
			if (DwmSetWindowAttribute(f.Handle, 20, ref val, 4) != 0)
			{
				DwmSetWindowAttribute(f.Handle, 19, ref val, 4);
			}
			DwmSetWindowAttribute(f.Handle, 35, ref val2, 4);
			DwmSetWindowAttribute(f.Handle, 36, ref val3, 4);
		}
		catch
		{
		}
	}

	public static bool LaTrangChinh(string u)
	{
		if (!CuaMinh(u))
		{
			return false;
		}
		string absolutePath = new Uri(u).AbsolutePath;
		if (!(absolutePath == "/"))
		{
			return absolutePath == "/index.html";
		}
		return true;
	}

	[DllImport("user32.dll")]
	private static extern bool SetProcessDpiAwarenessContext(IntPtr v);

	[DllImport("user32.dll")]
	private static extern bool SetProcessDPIAware();

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr h, int cmd);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr h);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr h);

	[STAThread]
	private static void Main(string[] args)
	{
		try
		{
			SetProcessDpiAwarenessContext(new IntPtr(-4));
		}
		catch
		{
			try
			{
				SetProcessDPIAware();
			}
			catch
			{
			}
		}
		ROOT = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
		APP = Path.Combine(ROOT, "app");
		for (int i = 0; i + 1 < args.Length; i++)
		{
			if (args[i] == "--port")
			{
				int.TryParse(args[i + 1], out PORT);
			}
		}
		GOC = "http://127.0.0.1:" + PORT + "/";
		bool createdNew;
		using Mutex mtx = new Mutex(initiallyOwned: true, "DinhHungLuu-Video-Studio-" + PORT, out createdNew);
		if (!createdNew)
		{
			DuaCuaSoCuLen();
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: true);
		foreach (string file in new[] { "fz-poppins-regular.ttf", "fz-poppins-bold.ttf" })
		{
			string fontPath = Path.Combine(APP, "fonts", file);
			if (File.Exists(fontPath))
				Fonts.AddFontFile(fontPath);
		}
		string value = null;
		try
		{
			value = CoreWebView2Environment.GetAvailableBrowserVersionString();
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(value))
		{
			ChayCachCu(mtx);
		}
		else
		{
			Application.Run(new CuaSo());
		}
	}

	private static void DuaCuaSoCuLen()
	{
		Process currentProcess = Process.GetCurrentProcess();
		Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
		foreach (Process process in processesByName)
		{
			if (process.Id != currentProcess.Id && !(process.MainWindowHandle == IntPtr.Zero))
			{
				if (IsIconic(process.MainWindowHandle))
				{
					ShowWindow(process.MainWindowHandle, 9);
				}
				SetForegroundWindow(process.MainWindowHandle);
				break;
			}
		}
	}

	private static void ChayCachCu(Mutex mtx)
	{
		MessageBox.Show("Máy chưa có Microsoft Edge WebView2 Runtime nên Studio mở bằng cửa sổ trình duyệt.\r\nCài WebView2 Runtime (miễn phí, của Microsoft) để dùng bản phần mềm.", "Dinh Hung Luu", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		Process process = null;
		if (!DangChay())
		{
			string text = Path.Combine(ROOT, "tools", "node", "node.exe");
			if (!File.Exists(text))
			{
				text = "node";
			}
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(text, "\"" + Path.Combine(APP, "server.mjs") + "\" --port " + PORT);
				processStartInfo.WorkingDirectory = APP;
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				process = Process.Start(processStartInfo);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không mở được Dinh Hung Luu:\r\n" + ex.Message, "Dinh Hung Luu", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			for (int i = 0; i < 120; i++)
			{
				if (DangChay())
				{
					break;
				}
				Thread.Sleep(250);
			}
		}
		string text2 = null;
		string[] array = new string[5]
		{
			Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? "", "Microsoft\\Edge\\Application\\msedge.exe"),
			Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles") ?? "", "Microsoft\\Edge\\Application\\msedge.exe"),
			Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles") ?? "", "Google\\Chrome\\Application\\chrome.exe"),
			Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? "", "Google\\Chrome\\Application\\chrome.exe"),
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google\\Chrome\\Application\\chrome.exe")
		};
		foreach (string text3 in array)
		{
			if (File.Exists(text3))
			{
				text2 = text3;
				break;
			}
		}
		if (text2 == null)
		{
			MoNgoai(GOC);
			return;
		}
		string text4 = Path.Combine(APP, "build", "cua-so");
		Directory.CreateDirectory(text4);
		Process process2;
		try
		{
			ProcessStartInfo processStartInfo2 = new ProcessStartInfo(text2, "--app=" + GOC + " --user-data-dir=\"" + text4 + "\" --start-maximized --no-first-run --no-default-browser-check --disable-features=Translate");
			processStartInfo2.UseShellExecute = false;
			process2 = Process.Start(processStartInfo2);
		}
		catch
		{
			MoNgoai(GOC);
			return;
		}
		try
		{
			mtx.ReleaseMutex();
		}
		catch
		{
		}
		if (process == null)
		{
			return;
		}
		Thread.Sleep(5000);
		for (bool? flag = CuaSoTrinhDuyetCon(text4); flag != false; flag = CuaSoTrinhDuyetCon(text4))
		{
			if (!flag.HasValue)
			{
				try
				{
					process2.WaitForExit();
				}
				catch
				{
				}
				break;
			}
			Thread.Sleep(2000);
		}
		try
		{
			Hoi(GOC + "api/tat", "POST", 2500);
		}
		catch
		{
		}
		try
		{
			if (!process.WaitForExit(3000))
			{
				process.Kill();
			}
		}
		catch
		{
		}
	}

	private static bool DangChay()
	{
		try
		{
			using (TcpClient tcpClient = new TcpClient())
			{
				IAsyncResult asyncResult = tcpClient.BeginConnect("127.0.0.1", PORT, null, null);
				if (!asyncResult.AsyncWaitHandle.WaitOne(300))
				{
					return false;
				}
				tcpClient.EndConnect(asyncResult);
			}
			Hoi(GOC + "api/phien-ban", "GET", 2000);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool? CuaSoTrinhDuyetCon(string prof)
	{
		try
		{
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT CommandLine FROM Win32_Process WHERE Name='msedge.exe' OR Name='chrome.exe'"))
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					if (item["CommandLine"] is string text && text.IndexOf(prof, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
			}
			return false;
		}
		catch
		{
			return null;
		}
	}

	public static bool CuaMinh(string u)
	{
		if (string.IsNullOrEmpty(u))
		{
			return false;
		}
		string text = u.ToLowerInvariant();
		if (text.StartsWith(GOC) || text.StartsWith("http://localhost:" + PORT + "/") || text.StartsWith("http://[::1]:" + PORT + "/"))
		{
			return text.IndexOf("/oauth/", StringComparison.Ordinal) < 0;
		}
		return false;
	}

	public static void MoNgoai(string u)
	{
		if (string.IsNullOrEmpty(u) || (!u.StartsWith("http://") && !u.StartsWith("https://") && !u.StartsWith("mailto:") && !LaSoGoi(u)))
		{
			return;
		}
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(u);
			processStartInfo.UseShellExecute = true;
			Process.Start(processStartInfo);
		}
		catch
		{
		}
	}

	private static bool LaSoGoi(string u)
	{
		if (!u.StartsWith("tel:") || u.Length < 10 || u.Length > 30)
		{
			return false;
		}
		string text = u.Substring(4);
		foreach (char c in text)
		{
			if (!char.IsDigit(c) && c != '+' && c != '-' && c != '.' && c != ' ')
			{
				return false;
			}
		}
		return true;
	}

	public static void CaiDat(CoreWebView2 core, Form chu)
	{
		CoreWebView2Settings settings = core.Settings;
		bool areBrowserAcceleratorKeysEnabled = (settings.AreDevToolsEnabled = Environment.GetEnvironmentVariable("ATD_DEVTOOLS") == "1");
		settings.AreBrowserAcceleratorKeysEnabled = areBrowserAcceleratorKeysEnabled;
		settings.IsZoomControlEnabled = false;
		settings.IsStatusBarEnabled = false;
		settings.AreDefaultScriptDialogsEnabled = false;
		settings.IsPasswordAutosaveEnabled = false;
		settings.IsGeneralAutofillEnabled = false;
		try
		{
			core.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Dark;
		}
		catch
		{
		}
		core.AddScriptToExecuteOnDocumentCreatedAsync("addEventListener('keydown',function(e){if(e.key==='F5'&&!e.ctrlKey&&!e.altKey){e.preventDefault();location.reload();}},true);");
		core.WebMessageReceived += (sender, message) =>
		{
			if (!CuaMinh(message.Source)) return;
			try
			{
				string value = message.TryGetWebMessageAsString();
				if (value == "studio-language:en" || value == "studio-language:vi")
					giaoDienTiengViet = value.EndsWith(":vi", StringComparison.Ordinal);
			}
			catch (ArgumentException)
			{
			}
		};
		core.ScriptDialogOpening += delegate(object s, CoreWebView2ScriptDialogOpeningEventArgs e)
		{
			HopThoaiTrang(chu, e);
		};
		core.ContextMenuRequested += MenuChuot;
		core.NavigationStarting += delegate(object s, CoreWebView2NavigationStartingEventArgs e)
		{
			if (!CuaMinh(e.Uri) && !e.Uri.StartsWith("about:") && !e.Uri.StartsWith("data:") && !e.Uri.StartsWith("blob:"))
			{
				e.Cancel = true;
				MoNgoai(e.Uri);
			}
		};
		core.ProcessFailed += delegate(object s, CoreWebView2ProcessFailedEventArgs e)
		{
			if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessExited || e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessUnresponsive)
			{
				chu.BeginInvoke((Action)delegate
				{
					try
					{
						core.Reload();
					}
					catch
					{
					}
				});
			}
		};
	}

	private static void MenuChuot(object sender, CoreWebView2ContextMenuRequestedEventArgs e)
	{
		CoreWebView2ContextMenuTarget contextMenuTarget = e.ContextMenuTarget;
		if (!contextMenuTarget.IsEditable && !contextMenuTarget.HasSelection)
		{
			e.Handled = true;
			return;
		}
		IList<CoreWebView2ContextMenuItem> menuItems = e.MenuItems;
		for (int num = menuItems.Count - 1; num >= 0; num--)
		{
			if (!GIU.Contains(menuItems[num].Name))
			{
				menuItems.RemoveAt(num);
			}
		}
		if (menuItems.Count == 0)
		{
			e.Handled = true;
		}
	}

	private static void HopThoaiTrang(Form chu, CoreWebView2ScriptDialogOpeningEventArgs e)
	{
		CoreWebView2Deferral hoan = e.GetDeferral();
		chu.BeginInvoke((Action)delegate
		{
			try
			{
				string ketQua;
				if (e.Kind == CoreWebView2ScriptDialogKind.Alert)
				{
					HopThoai.Hien(chu, e.Message, Chu("OK", "Đã hiểu"), null, nhap: false, null, out ketQua);
					e.Accept();
				}
				else if (e.Kind == CoreWebView2ScriptDialogKind.Confirm)
				{
					if (HopThoai.Hien(chu, e.Message, Chu("OK", "Đồng ý"), Chu("Cancel", "Hủy"), nhap: false, null, out ketQua) == DialogResult.OK)
					{
						e.Accept();
					}
				}
				else if (e.Kind == CoreWebView2ScriptDialogKind.Prompt)
				{
					if (HopThoai.Hien(chu, e.Message, Chu("OK", "Đồng ý"), Chu("Cancel", "Hủy"), nhap: true, e.DefaultText, out ketQua) == DialogResult.OK)
					{
						e.ResultText = ketQua;
						e.Accept();
					}
				}
				else
				{
					e.Accept();
				}
			}
			catch
			{
			}
			finally
			{
				hoan.Complete();
			}
		});
	}

	public static string Hoi(string url, string method, int ms)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = method;
		httpWebRequest.Timeout = ms;
		httpWebRequest.ReadWriteTimeout = ms;
		httpWebRequest.Proxy = null;
		httpWebRequest.Headers["X-ATD-App"] = "1";
		if (method == "POST")
		{
			httpWebRequest.ContentLength = 0L;
		}
		using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
		return streamReader.ReadToEnd();
	}
}
