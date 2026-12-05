using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

internal class CuaSo : Form
{
	private WebView2 web;

	private Panel man;

	private Process server;

	private bool tuBat;

	private bool choDong;

	private bool dangDong;

	private IntPtr job = IntPtr.Zero;

	private CoreWebView2Environment env;

	private readonly string udf;

	private readonly string fileViTri;

	public CuaSo()
	{
		Program.CuaSoChinh = this;
		EventHandler value = delegate
		{
			Program.TieuDeToi(this);
		};
		base.HandleCreated += value;
		Text = "Dinh Hung Luu";
		try
		{
			base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch
		{
		}
		BackColor = Program.NEN;
		MinimumSize = new Size(1000, 620);
		udf = Path.Combine(Program.APP, "build", "cua-so-wv2");
		fileViTri = Path.Combine(udf, "vi-tri.txt");
		NapViTri();
		web = new WebView2();
		web.Dock = DockStyle.Fill;
		web.DefaultBackgroundColor = Program.NEN;
		man = TaoManCho();
		base.Controls.Add(web);
		base.Controls.Add(man);
		man.BringToFront();
		base.Load += async delegate
		{
			await BatDau();
		};
	}

	private Panel TaoManCho()
	{
		Panel p = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Program.NEN
		};
		PictureBox logo = null;
		string path = Path.Combine(Program.APP, "brand", "dinh-hung-luu.png");
		int num = (int)((float)(96 * base.DeviceDpi) / 96f);
		if (File.Exists(path))
		{
			logo = new PictureBox
			{
				SizeMode = PictureBoxSizeMode.Zoom,
				Size = new Size(num, num),
				BackColor = Color.Transparent
			};
			try
			{
				using MemoryStream stream = new MemoryStream(File.ReadAllBytes(path));
				using Image original = Image.FromStream(stream);
				logo.Image = new Bitmap(original);
			}
			catch
			{
				logo = null;
			}
		}
		Label ten = new Label
		{
			AutoSize = true,
			ForeColor = Program.CHU,
			Font = Program.FontGiaoDien(14f, FontStyle.Bold),
			Text = "Dinh Hung Luu"
		};
		Label dang = new Label
		{
			AutoSize = true,
			ForeColor = Program.MO,
			Font = Program.FontGiaoDien(11f),
			Text = Program.Chu("Opening…", "Đang mở…")
		};
		if (logo != null)
		{
			p.Controls.Add(logo);
		}
		p.Controls.Add(ten);
		p.Controls.Add(dang);
		p.Resize += delegate
		{
			int num2 = p.Height / 2 - 90;
			if (logo != null)
			{
				logo.Location = new Point((p.Width - logo.Width) / 2, num2);
				num2 += logo.Height + 18;
			}
			ten.Location = new Point((p.Width - ten.Width) / 2, num2);
			num2 += ten.Height + 8;
			dang.Location = new Point((p.Width - dang.Width) / 2, num2);
		};
		p.Tag = dang;
		return p;
	}

	private async Task BatDau()
	{
		StringBuilder nk = new StringBuilder();
		DateTime t0 = DateTime.Now;
		Action<string> ghi = delegate(string s)
		{
			nk.AppendLine((DateTime.Now - t0).TotalSeconds.ToString("0.00") + "s " + s);
		};
		try
		{
			Directory.CreateDirectory(udf);
			Task khung = TaoKhung(ghi);
			if (!(await SongChua()))
			{
				BatServer();
				ghi("bat server");
				while (!(await SongChua()))
				{
					if ((DateTime.Now - t0).TotalSeconds > 30.0)
					{
						throw new Exception("Server Studio chưa chạy được sau 30 giây.");
					}
					if (server != null && server.HasExited && (DateTime.Now - t0).TotalSeconds > 5.0)
					{
						throw new Exception("Server Studio dừng ngay khi mở (mã " + server.ExitCode + ").");
					}
					await Task.Delay(100);
				}
			}
			else if (!(await BanMoi()))
			{
				ghi("server ban cu: khoi dong lai");
				await Task.Run(delegate
				{
					try
					{
						Program.Hoi(Program.GOC + "api/khoi-dong-lai", "POST", 2000);
					}
					catch
					{
					}
				});
				DateTime t1 = DateTime.Now;
				while (!(await BanMoi()) && (DateTime.Now - t1).TotalSeconds < 20.0)
				{
					await Task.Delay(200);
				}
				tuBat = true;
			}
			ghi("server san sang" + (tuBat ? "" : " (da chay tu truoc)"));
			await khung;
			web.CoreWebView2.NavigationCompleted += delegate
			{
				ghi("trang da hien");
				try
				{
					File.WriteAllText(Path.Combine(udf, "mo-log.txt"), nk.ToString());
				}
				catch
				{
				}
				if (man.Visible)
				{
					man.Visible = false;
					web.Focus();
				}
			};
			web.CoreWebView2.Navigate(Program.GOC);
		}
		catch (Exception ex)
		{
			((Label)man.Tag).Text = Program.Chu("Could not open the editor", "Chưa mở được");
			HopThoai.Bao(this, Program.Chu("Could not open Dinh Hung Luu:\r\n", "Không mở được Dinh Hung Luu:\r\n") + ex.Message);
			choDong = true;
			Close();
		}
	}

	private async Task TaoKhung(Action<string> ghi)
	{
		env = await CoreWebView2Environment.CreateAsync(null, udf, new CoreWebView2EnvironmentOptions(null, "vi"));
		ghi("tao moi truong WebView2");
		await web.EnsureCoreWebView2Async(env);
		ghi("khung WebView2 san sang");
		Program.CaiDat(web.CoreWebView2, this);
		web.CoreWebView2.NewWindowRequested += CuaSoMoi;
	}

	private void CuaSoMoi(object sender, CoreWebView2NewWindowRequestedEventArgs e)
	{
		e.Handled = true;
		if (Program.CuaMinh(e.Uri))
		{
			new CuaSoPhu(env, e.Uri, base.Icon).Show();
		}
		else
		{
			Program.MoNgoai(e.Uri);
		}
	}

	private static Task<bool> SongChua()
	{
		return Task.Run(delegate
		{
			try
			{
				using (TcpClient tcpClient = new TcpClient())
				{
					IAsyncResult asyncResult = tcpClient.BeginConnect("127.0.0.1", Program.PORT, null, null);
					if (!asyncResult.AsyncWaitHandle.WaitOne(300))
					{
						return false;
					}
					tcpClient.EndConnect(asyncResult);
				}
				Program.Hoi(Program.GOC + "api/phien-ban", "GET", 2000);
				return true;
			}
			catch
			{
				return false;
			}
		});
	}

	private static Task<bool> BanMoi()
	{
		return Task.Run(delegate
		{
			try
			{
				return Program.Hoi(Program.GOC + "api/dang-lam", "GET", 2000).IndexOf("\"viec\":", StringComparison.Ordinal) >= 0;
			}
			catch
			{
				return false;
			}
		});
	}

	private void BatServer()
	{
		string text = Path.Combine(Program.ROOT, "tools", "node", "node.exe");
		if (!File.Exists(text))
		{
			text = "node";
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo(text, "\"" + Path.Combine(Program.APP, "server.mjs") + "\" --port " + Program.PORT);
		processStartInfo.WorkingDirectory = Program.APP;
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		server = Process.Start(processStartInfo);
		tuBat = true;
		job = NhomTienTrinh.TaoVaGan(server);
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		bool flag = e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.TaskManagerClosing;
		if (!choDong && !flag)
		{
			e.Cancel = true;
			DongCuaSo();
		}
		else
		{
			LuuViTri();
			base.OnFormClosing(e);
		}
	}

	private async void DongCuaSo()
	{
		if (dangDong)
		{
			return;
		}
		dangDong = true;
		try
		{
			int viec = await Task.Run(delegate
			{
				try
				{
					string text = Program.Hoi(Program.GOC + "api/dang-lam", "GET", 1500);
					int num = text.IndexOf("\"viec\":");
					return (num >= 0) ? int.Parse(text.Substring(num + 7).Split(',', '}')[0]) : 0;
				}
				catch
				{
					return 0;
				}
			});
			if (viec > 0 && HopThoai.Hien(this, Program.Chu("Closing the editor will stop " + viec + " active tasks.", "Đóng phần mềm sẽ dừng " + viec + " việc đang chạy."), Program.Chu("Close anyway", "Vẫn đóng"), Program.Chu("Keep open", "Để chạy tiếp"), nhap: false, null, out var _) != DialogResult.OK)
			{
				return;
			}
		}
		finally
		{
			if (!choDong)
			{
				dangDong = false;
			}
		}
		choDong = true;
		Hide();
		if (tuBat)
		{
			await Task.Run(delegate
			{
				try
				{
					Program.Hoi(Program.GOC + "api/tat", "POST", 2500);
				}
				catch
				{
				}
				try
				{
					if (server != null && !server.WaitForExit(2000))
					{
						Process.Start(new ProcessStartInfo("taskkill", "/PID " + server.Id + " /T /F")
						{
							CreateNoWindow = true,
							UseShellExecute = false
						}).WaitForExit(3000);
					}
				}
				catch
				{
				}
			});
		}
		Close();
	}

	private void NapViTri()
	{
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Size = new Size(1440, 900);
		base.WindowState = FormWindowState.Maximized;
		try
		{
			string[] array = File.ReadAllText(fileViTri).Trim().Split(',');
			Rectangle rectangle = new Rectangle(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]), int.Parse(array[3]));
			bool flag = false;
			Screen[] allScreens = Screen.AllScreens;
			foreach (Screen screen in allScreens)
			{
				if (screen.WorkingArea.IntersectsWith(rectangle))
				{
					flag = true;
				}
			}
			if (flag && rectangle.Width >= 600 && rectangle.Height >= 400)
			{
				if (rectangle.X < 0 || rectangle.Y < 0)
				{
					base.Size = rectangle.Size;
				}
				else
				{
					base.StartPosition = FormStartPosition.Manual;
					base.Bounds = rectangle;
				}
				base.WindowState = ((array.Length > 4 && array[4] == "1") ? FormWindowState.Maximized : FormWindowState.Normal);
			}
		}
		catch
		{
		}
	}

	private void LuuViTri()
	{
		try
		{
			Rectangle rectangle = ((base.WindowState == FormWindowState.Normal) ? base.Bounds : base.RestoreBounds);
			Directory.CreateDirectory(udf);
			File.WriteAllText(fileViTri, rectangle.X + "," + rectangle.Y + "," + rectangle.Width + "," + rectangle.Height + "," + ((base.WindowState == FormWindowState.Maximized) ? "1" : "0"));
		}
		catch
		{
		}
	}
}
