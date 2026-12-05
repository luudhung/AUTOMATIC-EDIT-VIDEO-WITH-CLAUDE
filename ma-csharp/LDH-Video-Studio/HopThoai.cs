using System;
using System.Drawing;
using System.Windows.Forms;

internal class HopThoai : Form
{
	private TextBox o;

	private float k = 1f;

	private int S(int v)
	{
		return (int)Math.Round((float)v * k);
	}

	public static void Bao(IWin32Window chu, string chuoi)
	{
		Hien(chu, chuoi, "Đã hiểu", null, nhap: false, null, out var _);
	}

	public static DialogResult Hien(IWin32Window chu, string chuoi, string nutOk, string nutHuy, bool nhap, string macDinh, out string ketQua)
	{
		using HopThoai hopThoai = new HopThoai(chuoi, nutOk, nutHuy, nhap, macDinh);
		DialogResult result = ((chu == null) ? hopThoai.ShowDialog() : hopThoai.ShowDialog(chu));
		ketQua = ((hopThoai.o != null) ? hopThoai.o.Text : null);
		return result;
	}

	private HopThoai(string chuoi, string nutOk, string nutHuy, bool nhap, string macDinh)
	{
		EventHandler value = delegate
		{
			Program.TieuDeToi(this);
		};
		base.HandleCreated += value;
		Text = "Dinh Hung Luu";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.CenterParent;
		BackColor = Program.PANEL;
		ForeColor = Program.CHU;
		base.AutoScaleMode = AutoScaleMode.None;
		k = (float)base.DeviceDpi / 96f;
		Font = Program.FontGiaoDien(10.5f);
		Label label = new Label
		{
			AutoSize = true,
			MaximumSize = new Size(S(440), 0),
			Text = (chuoi ?? ""),
			Location = new Point(S(22), S(20)),
			ForeColor = Program.CHU
		};
		base.Controls.Add(label);
		int num = S(20) + label.PreferredSize.Height + S(16);
		if (nhap)
		{
			o = new TextBox
			{
				Location = new Point(S(22), num),
				Width = S(440),
				Text = (macDinh ?? ""),
				BackColor = Color.FromArgb(37, 37, 37),
				ForeColor = Program.CHU,
				BorderStyle = BorderStyle.FixedSingle
			};
			base.Controls.Add(o);
			num += o.Height + S(16);
		}
		Button ok = Nut(nutOk, chinh: true);
		ok.DialogResult = DialogResult.OK;
		base.AcceptButton = ok;
		int num2 = S(462) - ok.PreferredSize.Width;
		ok.Location = new Point(num2, num);
		base.Controls.Add(ok);
		if (nutHuy != null)
		{
			Button button = Nut(nutHuy, chinh: false);
			button.DialogResult = DialogResult.Cancel;
			base.CancelButton = button;
			button.Location = new Point(num2 - button.PreferredSize.Width - S(10), num);
			base.Controls.Add(button);
		}
		else
		{
			base.CancelButton = ok;
		}
		base.ClientSize = new Size(S(484), num + ok.PreferredSize.Height + S(20));
		base.Shown += delegate
		{
			if (o != null)
			{
				o.Focus();
				o.SelectAll();
			}
			else
			{
				ok.Focus();
			}
		};
	}

	private Button Nut(string chu, bool chinh)
	{
		Button button = new Button();
		button.Text = chu;
		button.AutoSize = true;
		button.MinimumSize = new Size(S(104), S(34));
		button.FlatStyle = FlatStyle.Flat;
		button.Cursor = Cursors.Hand;
		button.BackColor = (chinh ? Program.NHAN : Color.FromArgb(52, 52, 52));
		button.ForeColor = (chinh ? Color.FromArgb(0, 30, 33) : Program.CHU);
		button.Font = Program.FontGiaoDien(10f, chinh ? FontStyle.Bold : FontStyle.Regular);
		button.Padding = new Padding(10, 2, 10, 2);
		Button button2 = button;
		button2.FlatAppearance.BorderColor = (chinh ? Program.NHAN : Color.FromArgb(80, 80, 80));
		return button2;
	}
}
