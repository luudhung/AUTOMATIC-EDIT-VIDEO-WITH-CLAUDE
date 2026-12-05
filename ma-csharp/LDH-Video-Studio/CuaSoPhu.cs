using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

internal class CuaSoPhu : Form
{
	private WebView2 web;

	public CuaSoPhu(CoreWebView2Environment env, string url, Icon icon)
	{
		CuaSoPhu cuaSoPhu = this;
		EventHandler value = delegate
		{
			Program.TieuDeToi(this);
		};
		base.HandleCreated += value;
		Text = "Dinh Hung Luu";
		base.Icon = icon;
		BackColor = Program.NEN;
		base.Size = new Size(1200, 860);
		base.StartPosition = FormStartPosition.CenterScreen;
		web = new WebView2
		{
			Dock = DockStyle.Fill,
			DefaultBackgroundColor = Program.NEN
		};
		base.Controls.Add(web);
		base.Load += async delegate
		{
			await cuaSoPhu.web.EnsureCoreWebView2Async(env);
			Program.CaiDat(cuaSoPhu.web.CoreWebView2, cuaSoPhu);
			cuaSoPhu.web.CoreWebView2.NewWindowRequested += delegate(object s, CoreWebView2NewWindowRequestedEventArgs e)
			{
				e.Handled = true;
				if (Program.CuaMinh(e.Uri))
				{
					cuaSoPhu.web.CoreWebView2.Navigate(e.Uri);
				}
				else
				{
					Program.MoNgoai(e.Uri);
				}
			};
			cuaSoPhu.web.CoreWebView2.DocumentTitleChanged += delegate
			{
				cuaSoPhu.Text = (string.IsNullOrEmpty(cuaSoPhu.web.CoreWebView2.DocumentTitle) ? "Dinh Hung Luu" : cuaSoPhu.web.CoreWebView2.DocumentTitle);
			};
			cuaSoPhu.web.CoreWebView2.WindowCloseRequested += delegate
			{
				cuaSoPhu.Close();
			};
			cuaSoPhu.web.CoreWebView2.NavigationStarting += delegate(object s, CoreWebView2NavigationStartingEventArgs e)
			{
				if (Program.LaTrangChinh(e.Uri) && Program.CuaSoChinh != null)
				{
					e.Cancel = true;
					cuaSoPhu.BeginInvoke((Action)delegate
					{
						cuaSoPhu.Close();
						Program.CuaSoChinh.Activate();
					});
				}
			};
			cuaSoPhu.web.CoreWebView2.Navigate(url);
		};
	}
}
