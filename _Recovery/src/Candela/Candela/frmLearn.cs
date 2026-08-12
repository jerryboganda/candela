using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmLearn : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("optUrdu")]
	private RadioButton _optUrdu;

	[AccessedThroughProperty("optEnglish")]
	private RadioButton _optEnglish;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	public string FormName;

	private DataTable dt;

	private DataTable dtHelp;

	private DataTable dtRelatedVideos;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual RadioButton optUrdu
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUrdu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optUrdu_CheckedChanged;
			if (_optUrdu != null)
			{
				_optUrdu.CheckedChanged -= value2;
			}
			_optUrdu = value;
			if (_optUrdu != null)
			{
				_optUrdu.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optEnglish
	{
		[DebuggerNonUserCode]
		get
		{
			return _optEnglish;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optEnglish_CheckedChanged;
			if (_optEnglish != null)
			{
				_optEnglish.CheckedChanged -= value2;
			}
			_optEnglish = value;
			if (_optEnglish != null)
			{
				_optEnglish.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmLearn()
	{
		base.Activated += frmLearn_Activated;
		base.FormClosing += frmLearn_FormClosing;
		base.Load += frmLearn_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmLearn));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.optUrdu = new System.Windows.Forms.RadioButton();
		this.optEnglish = new System.Windows.Forms.RadioButton();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(3, 4);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(1265, 600);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 2;
		this.TabPage1.Controls.Add(this.Panel3);
		this.TabPage1.Controls.Add(this.Panel2);
		this.TabPage1.Controls.Add(this.Panel1);
		this.TabPage1.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1257, 574);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Candela Videos and Help Documents";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.Panel3.AutoScroll = true;
		this.Panel3.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(1035, 13);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(215, 350);
		panel2.Size = size;
		this.Panel3.TabIndex = 4;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(3, 1);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(121, 18);
		label2.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Related Videos";
		this.Panel2.AutoScroll = true;
		this.Panel2.Controls.Add(this.Label3);
		this.Panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(6, 373);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(1244, 192);
		panel4.Size = size;
		this.Panel2.TabIndex = 3;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(0, -1);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(126, 18);
		label4.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Related Articles";
		this.Panel1.AutoScroll = true;
		this.Panel1.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(6, 13);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(1023, 350);
		panel6.Size = size;
		this.Panel1.TabIndex = 2;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(3, -2);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(59, 18);
		label6.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Videos";
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(678, 423);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(573, 145);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Related Articles";
		this.GroupBox2.Visible = false;
		this.optUrdu.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optUrdu;
		location = new System.Drawing.Point(1210, 3);
		radioButton.Location = location;
		this.optUrdu.Name = "optUrdu";
		System.Windows.Forms.RadioButton radioButton2 = this.optUrdu;
		size = new System.Drawing.Size(48, 17);
		radioButton2.Size = size;
		this.optUrdu.TabIndex = 3;
		this.optUrdu.TabStop = true;
		this.optUrdu.Text = "Urdu";
		this.optUrdu.UseVisualStyleBackColor = true;
		this.optEnglish.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optEnglish;
		location = new System.Drawing.Point(1146, 2);
		radioButton3.Location = location;
		this.optEnglish.Name = "optEnglish";
		System.Windows.Forms.RadioButton radioButton4 = this.optEnglish;
		size = new System.Drawing.Size(59, 17);
		radioButton4.Size = size;
		this.optEnglish.TabIndex = 2;
		this.optEnglish.TabStop = true;
		this.optEnglish.Text = "English";
		this.optEnglish.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1280, 606);
		this.ClientSize = size;
		this.Controls.Add(this.optEnglish);
		this.Controls.Add(this.optUrdu);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmLearn";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Videos and Documents";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Label1_Click(object sender, EventArgs e)
	{
		frmVideoLink frmVideoLink2 = new frmVideoLink();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmVideoLink2, frmVideoLink2.Name);
		frmVideoLink2.VideoLink = "https://www.youtube.com/watch?v=kcjszPetTq8";
		frmVideoLink2.ShowInTaskbar = false;
		frmVideoLink2.Show();
		Close();
	}

	private void frmLearn_Activated(object sender, EventArgs e)
	{
	}

	private void frmLearn_FormClosing(object sender, FormClosingEventArgs e)
	{
		dt = null;
		dtHelp = null;
		dtRelatedVideos = null;
	}

	private void frmLearn_Load(object sender, EventArgs e)
	{
		try
		{
			switch (global::Utility.Utility.GetSystemConfigurationValue("VideoLanguage"))
			{
			case "URDU":
				optUrdu.Checked = true;
				optEnglish.Checked = false;
				break;
			default:
				optEnglish.Checked = true;
				optUrdu.Checked = false;
				break;
			case null:
			case "":
				optUrdu.Checked = true;
				optEnglish.Checked = false;
				break;
			}
			Panel1.Font = new Font(Panel1.Font.FontFamily, 10f, FontStyle.Bold);
			if (Operators.CompareString(FormName, string.Empty, TextCompare: false) != 0)
			{
				LoadVideos();
				if (dt != null && dt.Rows.Count > 0)
				{
					CreateDynamicPictureBox(dt);
				}
				LoadHelp();
				if (dtHelp != null && dtHelp.Rows.Count > 0)
				{
					CreateDynamicLabel(dtHelp, Panel2);
				}
				LoadRelatedVideos();
				if (dtRelatedVideos != null && dtRelatedVideos.Rows.Count > 0)
				{
					CreateDynamicLabel(dtRelatedVideos, Panel3, 10, 0);
				}
			}
			optEnglish.BackColor = Color.FromArgb(168, 226, 238);
			optUrdu.BackColor = Color.FromArgb(168, 226, 238);
			Label3.Font = new Font(Label3.Font.FontFamily, 10f, FontStyle.Bold);
			Label2.Font = new Font(Label3.Font.FontFamily, 10f, FontStyle.Bold);
			Label1.Font = new Font(Label3.Font.FontFamily, 10f, FontStyle.Bold);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void LoadVideos()
	{
		try
		{
			string text = "Select HelpLink, HelpCaption from tblHelpVideo where Active = 1 and HelpType = 'Video' And FormName = '" + FormName + "'";
			text = ((!optEnglish.Checked) ? (text + " And VideoLanguage =  'Urdu'") : (text + " And VideoLanguage =  'English'"));
			dt = new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void LoadHelp()
	{
		try
		{
			string strSql = "Select HelpLink, HelpCaption from tblHelpVideo where Active = 1 and HelpType = 'Help' And FormName = '" + FormName + "'";
			dtHelp = new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void LoadRelatedVideos()
	{
		try
		{
			string strSql = "Select HelpLink, HelpCaption from tblHelpVideo where Active = 1 and HelpType = 'Related Videos' And FormName = '" + FormName + "'";
			dtRelatedVideos = new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void CreateDynamicButton(DataTable dt1)
	{
		checked
		{
			try
			{
				int num = 10;
				int top = 30;
				int num2 = 145;
				int num3 = 50;
				string filename = Application.StartupPath + "\\Images\\youtube.png";
				int num4 = dt1.Rows.Count - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 <= num7)
					{
						Button button = new Button();
						button.Text = Conversions.ToString(dt1.Rows[num5]["HelpCaption"]);
						button.Tag = RuntimeHelpers.GetObjectValue(dt1.Rows[num5]["HelpLink"]);
						button.ForeColor = Color.BlueViolet;
						button.BackgroundImage = Image.FromFile(filename);
						button.BackgroundImageLayout = ImageLayout.Stretch;
						button.Left = num;
						button.Top = top;
						button.Width = num2;
						button.Height = num3;
						button.Visible = true;
						button.Click += OnButton_click;
						num += num2 + 5;
						num5++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void OnButton_click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			frmVideoLink frmVideoLink2 = new frmVideoLink();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmVideoLink2, frmVideoLink2.Name);
			frmVideoLink2.VideoLink = Conversions.ToString(button.Tag);
			frmVideoLink2.ShowInTaskbar = false;
			frmVideoLink2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void CreateDynamicLabel(DataTable dt1, Control parent, int optLeft = 10, int optTop = 30)
	{
		checked
		{
			try
			{
				int num = optLeft;
				int num2 = optTop;
				int num3 = 325;
				int num4 = 20;
				int num5 = dt1.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num8 = num5;
					if (num7 <= num8)
					{
						if (num >= parent.Width - num3)
						{
							num = 10;
							num2 += 25;
						}
						LinkLabel linkLabel = new LinkLabel();
						linkLabel.Text = Conversions.ToString(dt1.Rows[num6]["HelpCaption"]);
						linkLabel.Tag = RuntimeHelpers.GetObjectValue(dt1.Rows[num6]["HelpLink"]);
						linkLabel.ForeColor = Color.BlueViolet;
						linkLabel.Name = "HelpLable" + Conversions.ToString(num6 + 1);
						linkLabel.Left = num;
						linkLabel.Top = num2;
						linkLabel.Width = num3;
						linkLabel.AutoEllipsis = true;
						linkLabel.Height = num4;
						linkLabel.Visible = true;
						linkLabel.Font = new Font(linkLabel.Font.FontFamily, 9f, FontStyle.Regular);
						linkLabel.LinkClicked += OnLabel_LinkClicked;
						parent.Controls.Add(linkLabel);
						linkLabel.BringToFront();
						num += linkLabel.Width + 25;
						num6++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private float CalculateHeight(Label lbl)
	{
		Graphics graphics = lbl.CreateGraphics();
		return graphics.MeasureString(lbl.Text, lbl.Font).Width;
	}

	private void OnLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		LinkLabel linkLabel = (LinkLabel)sender;
		Type typeFromHandle = typeof(Process);
		object[] array = new object[1];
		LinkLabel linkLabel2 = linkLabel;
		array[0] = RuntimeHelpers.GetObjectValue(linkLabel2.Tag);
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		NewLateBinding.LateCall(null, typeFromHandle, "Start", array2, null, null, array3, IgnoreReturn: true);
		if (array3[0])
		{
			linkLabel2.Tag = RuntimeHelpers.GetObjectValue(array2[0]);
		}
	}

	private void CreateDynamicPictureBox(DataTable dt1)
	{
		checked
		{
			try
			{
				int num = 10;
				int num2 = 30;
				int num3 = 180;
				int num4 = 120;
				int num5 = dt1.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num8 = num5;
					if (num7 > num8 || !dt1.Rows[num6]["HelpLink"].ToString().ToUpper().Contains("YOUTUBE.COM/WATCH"))
					{
						break;
					}
					if (num >= Panel1.Width - num3)
					{
						num = 10;
						num2 += 130;
					}
					PictureBox pictureBox = new PictureBox();
					pictureBox.Tag = RuntimeHelpers.GetObjectValue(dt1.Rows[num6]["HelpLink"]);
					pictureBox.ImageLocation = getYouTubeThumbnail(Conversions.ToString(dt1.Rows[num6]["HelpLink"]));
					pictureBox.Left = num;
					pictureBox.Top = num2;
					pictureBox.Width = num3;
					pictureBox.Height = num4;
					pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
					pictureBox.BorderStyle = BorderStyle.Fixed3D;
					pictureBox.Visible = true;
					pictureBox.Click += OnPictureBox_click;
					pictureBox.MouseHover += OnPictureBox_MouseHover;
					pictureBox.MouseLeave += OnPictureBox_MouseLeave;
					Panel1.Controls.Add(pictureBox);
					num += num3 + 15;
					num6++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void OnPictureBox_click(object sender, EventArgs e)
	{
		try
		{
			PictureBox pictureBox = (PictureBox)sender;
			frmVideoLink frmVideoLink2 = new frmVideoLink();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmVideoLink2, frmVideoLink2.Name);
			frmVideoLink2.VideoLink = Conversions.ToString(pictureBox.Tag);
			frmVideoLink2.ShowInTaskbar = false;
			frmVideoLink2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void OnPictureBox_MouseHover(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void OnPictureBox_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}

	public string getYouTubeThumbnail(string YoutubeUrl)
	{
		string text = string.Empty;
		string result;
		if (Operators.CompareString(YoutubeUrl, "", TextCompare: false) == 0)
		{
			result = "";
		}
		else
		{
			if (YoutubeUrl.IndexOf("=") > 0)
			{
				text = Strings.Replace(YoutubeUrl.Split('=')[1], "&list", "");
			}
			else if (YoutubeUrl.IndexOf("/v/") > 0)
			{
				string text2 = YoutubeUrl.Substring(checked(YoutubeUrl.IndexOf("/v/") + 3));
				int num = text2.IndexOf("?");
				text = text2.Substring(0, (num == -1) ? text2.Length : num);
			}
			else if (YoutubeUrl.IndexOf('/') < 6)
			{
				try
				{
					text = YoutubeUrl.Split('/')[3];
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					result = "";
					ProjectData.ClearProjectError();
					goto IL_0141;
				}
			}
			else if (YoutubeUrl.IndexOf('/') > 6)
			{
				text = YoutubeUrl.Split('/')[1];
			}
			result = "http://img.youtube.com/vi/" + text + "/mqdefault.jpg";
		}
		goto IL_0141;
		IL_0141:
		return result;
	}

	private void optUrdu_CheckedChanged(object sender, EventArgs e)
	{
		if (!optUrdu.Checked)
		{
			return;
		}
		LoadVideos();
		if (dt != null)
		{
			if (dt.Rows.Count > 0)
			{
				CreateDynamicPictureBox(dt);
			}
			else
			{
				Panel1.Controls.Clear();
			}
		}
		else
		{
			Panel1.Controls.Clear();
		}
	}

	private void optEnglish_CheckedChanged(object sender, EventArgs e)
	{
		if (!optEnglish.Checked)
		{
			return;
		}
		LoadVideos();
		if (dt != null)
		{
			if (dt.Rows.Count > 0)
			{
				CreateDynamicPictureBox(dt);
			}
			else
			{
				Panel1.Controls.Clear();
			}
		}
		else
		{
			Panel1.Controls.Clear();
		}
	}
}
