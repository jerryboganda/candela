using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPOSLogin : Form
{
	public delegate void OnLoginClick();

	public delegate void OnSwapClick();

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("txtPwd")]
	private TextBox _txtPwd;

	[AccessedThroughProperty("btnEnter")]
	private Button _btnEnter;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lstwaiter")]
	private ListBox _lstwaiter;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("UiCtrlPosNumPad1")]
	private UiCtrlPosNumPad _UiCtrlPosNumPad1;

	[AccessedThroughProperty("lblVersion")]
	private Label _lblVersion;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("StatusStrip1")]
	private StatusStrip _StatusStrip1;

	[AccessedThroughProperty("prgBar1")]
	private ToolStripProgressBar _prgBar1;

	[AccessedThroughProperty("lblStatusBarComment")]
	private ToolStripStatusLabel _lblStatusBarComment;

	[AccessedThroughProperty("ToolStripStatusLabel1")]
	private ToolStripStatusLabel _ToolStripStatusLabel1;

	[AccessedThroughProperty("lblSwapCard")]
	private Label _lblSwapCard;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("PictureBoxlogo")]
	private PictureBox _PictureBoxlogo;

	public bool isConnectionSwapped;

	public Process OSK;

	public string focusUserName;

	public string focusPwd;

	public string SwapVariable;

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtUserName_GotFocus;
			if (_txtUserName != null)
			{
				_txtUserName.GotFocus -= value2;
			}
			_txtUserName = value;
			if (_txtUserName != null)
			{
				_txtUserName.GotFocus += value2;
			}
		}
	}

	internal virtual TextBox txtPwd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPwd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPwd_GotFocus;
			if (_txtPwd != null)
			{
				_txtPwd.GotFocus -= value2;
			}
			_txtPwd = value;
			if (_txtPwd != null)
			{
				_txtPwd.GotFocus += value2;
			}
		}
	}

	internal virtual Button btnEnter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEnter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEnter_Click;
			if (_btnEnter != null)
			{
				_btnEnter.Click -= value2;
			}
			_btnEnter = value;
			if (_btnEnter != null)
			{
				_btnEnter.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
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

	internal virtual ListBox lstwaiter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstwaiter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstwaiter_SelectedIndexChanged;
			if (_lstwaiter != null)
			{
				_lstwaiter.SelectedIndexChanged -= value2;
			}
			_lstwaiter = value;
			if (_lstwaiter != null)
			{
				_lstwaiter.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual UiCtrlPosNumPad UiCtrlPosNumPad1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlPosNumPad1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UiCtrlPosNumPad.OnSwapClick obj = UiCtrlPosNumPad1_OnSwapButtonClick;
			UiCtrlPosNumPad.OnLoginClick obj2 = UiCtrlPosNumPad1_OnLoginButtonClick;
			if (_UiCtrlPosNumPad1 != null)
			{
				_UiCtrlPosNumPad1.OnSwapButtonClick -= obj;
				_UiCtrlPosNumPad1.OnLoginButtonClick -= obj2;
			}
			_UiCtrlPosNumPad1 = value;
			if (_UiCtrlPosNumPad1 != null)
			{
				_UiCtrlPosNumPad1.OnSwapButtonClick += obj;
				_UiCtrlPosNumPad1.OnLoginButtonClick += obj2;
			}
		}
	}

	internal virtual Label lblVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVersion = value;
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

	internal virtual StatusStrip StatusStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _StatusStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_StatusStrip1 = value;
		}
	}

	internal virtual ToolStripProgressBar prgBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _prgBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_prgBar1 = value;
		}
	}

	internal virtual ToolStripStatusLabel lblStatusBarComment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatusBarComment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatusBarComment = value;
		}
	}

	internal virtual ToolStripStatusLabel ToolStripStatusLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripStatusLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripStatusLabel1 = value;
		}
	}

	internal virtual Label lblSwapCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSwapCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSwapCard = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual PictureBox PictureBoxlogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBoxlogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBoxlogo = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event OnLoginClick OnLoginButtonClick;

	[method: DebuggerNonUserCode]
	public event OnSwapClick OnSwapButtonClick;

	public frmPOSLogin()
	{
		base.KeyDown += frmPOSLogin_KeyDown;
		base.EnabledChanged += frmPOSLogin_EnabledChanged;
		base.Activated += frmPOSLogin_Activated;
		base.Load += frmPOSLogin_Load;
		__ENCAddToList(this);
		isConnectionSwapped = false;
		focusUserName = string.Empty;
		focusPwd = string.Empty;
		SwapVariable = string.Empty;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPOSLogin));
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.txtPwd = new System.Windows.Forms.TextBox();
		this.btnEnter = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.PictureBoxlogo = new System.Windows.Forms.PictureBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.lblVersion = new System.Windows.Forms.Label();
		this.lstwaiter = new System.Windows.Forms.ListBox();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.StatusStrip1 = new System.Windows.Forms.StatusStrip();
		this.prgBar1 = new System.Windows.Forms.ToolStripProgressBar();
		this.lblStatusBarComment = new System.Windows.Forms.ToolStripStatusLabel();
		this.ToolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.lblSwapCard = new System.Windows.Forms.Label();
		this.UiCtrlPosNumPad1 = new Candela.UiCtrlPosNumPad();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxlogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.StatusStrip1.SuspendLayout();
		this.SuspendLayout();
		this.txtUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtUserName;
		System.Drawing.Point location = new System.Drawing.Point(109, 164);
		textBox.Location = location;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox2 = this.txtUserName;
		System.Drawing.Size size = new System.Drawing.Size(174, 29);
		textBox2.Size = size;
		this.txtUserName.TabIndex = 2;
		this.txtPwd.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtPwd;
		location = new System.Drawing.Point(108, 224);
		textBox3.Location = location;
		this.txtPwd.Name = "txtPwd";
		this.txtPwd.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtPwd;
		size = new System.Drawing.Size(174, 29);
		textBox4.Size = size;
		this.txtPwd.TabIndex = 3;
		this.btnEnter.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnEnter.BackColor = System.Drawing.Color.Red;
		this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnEnter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		System.Windows.Forms.Button button = this.btnEnter;
		location = new System.Drawing.Point(12, 333);
		button.Location = location;
		this.btnEnter.Name = "btnEnter";
		System.Windows.Forms.Button button2 = this.btnEnter;
		size = new System.Drawing.Size(174, 46);
		button2.Size = size;
		this.btnEnter.TabIndex = 4;
		this.btnEnter.UseVisualStyleBackColor = false;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnCancel.BackColor = System.Drawing.Color.Gray;
		this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(192, 333);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(83, 46);
		button4.Size = size;
		this.btnCancel.TabIndex = 5;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = false;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.BackColor = System.Drawing.Color.White;
		this.Panel1.Controls.Add(this.PictureBoxlogo);
		this.Panel1.Controls.Add(this.PictureBox1);
		this.Panel1.Controls.Add(this.lblVersion);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(-3, -2);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(836, 106);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.PictureBoxlogo.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.PictureBox pictureBoxlogo = this.PictureBoxlogo;
		location = new System.Drawing.Point(347, 14);
		pictureBoxlogo.Location = location;
		this.PictureBoxlogo.Name = "PictureBoxlogo";
		System.Windows.Forms.PictureBox pictureBoxlogo2 = this.PictureBoxlogo;
		size = new System.Drawing.Size(162, 77);
		pictureBoxlogo2.Size = size;
		this.PictureBoxlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.PictureBoxlogo.TabIndex = 9;
		this.PictureBoxlogo.TabStop = false;
		this.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(14, 14);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(187, 77);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 8;
		this.PictureBox1.TabStop = false;
		this.lblVersion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblVersion.BackColor = System.Drawing.Color.White;
		this.lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVersion.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblVersion;
		location = new System.Drawing.Point(584, 11);
		label.Location = location;
		this.lblVersion.Name = "lblVersion";
		System.Windows.Forms.Label label2 = this.lblVersion;
		size = new System.Drawing.Size(237, 24);
		label2.Size = size;
		this.lblVersion.TabIndex = 7;
		this.lblVersion.Text = "User ID";
		this.lstwaiter.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lstwaiter.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.lstwaiter.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lstwaiter.FormattingEnabled = true;
		this.lstwaiter.ItemHeight = 25;
		System.Windows.Forms.ListBox listBox = this.lstwaiter;
		location = new System.Drawing.Point(303, 129);
		listBox.Location = location;
		this.lstwaiter.Name = "lstwaiter";
		System.Windows.Forms.ListBox listBox2 = this.lstwaiter;
		size = new System.Drawing.Size(175, 250);
		listBox2.Size = size;
		this.lstwaiter.TabIndex = 11;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "candela2.ico");
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(7, 164);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(81, 24);
		label4.Size = size;
		this.Label1.TabIndex = 13;
		this.Label1.Text = "User ID";
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(7, 222);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(93, 24);
		label6.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Password";
		this.StatusStrip1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.StatusStrip1.BackColor = System.Drawing.Color.Transparent;
		this.StatusStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.StatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.prgBar1, this.lblStatusBarComment, this.ToolStripStatusLabel1 });
		System.Windows.Forms.StatusStrip statusStrip = this.StatusStrip1;
		location = new System.Drawing.Point(9, 390);
		statusStrip.Location = location;
		this.StatusStrip1.Name = "StatusStrip1";
		System.Windows.Forms.StatusStrip statusStrip2 = this.StatusStrip1;
		size = new System.Drawing.Size(119, 22);
		statusStrip2.Size = size;
		this.StatusStrip1.TabIndex = 15;
		this.StatusStrip1.Text = "StatusStrip1";
		this.StatusStrip1.Visible = false;
		this.prgBar1.Name = "prgBar1";
		System.Windows.Forms.ToolStripProgressBar toolStripProgressBar = this.prgBar1;
		size = new System.Drawing.Size(100, 16);
		toolStripProgressBar.Size = size;
		this.lblStatusBarComment.Name = "lblStatusBarComment";
		System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel = this.lblStatusBarComment;
		size = new System.Drawing.Size(0, 17);
		toolStripStatusLabel.Size = size;
		this.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1";
		System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2 = this.ToolStripStatusLabel1;
		size = new System.Drawing.Size(0, 17);
		toolStripStatusLabel2.Size = size;
		this.lblSwapCard.BackColor = System.Drawing.Color.Transparent;
		this.lblSwapCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSwapCard.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label7 = this.lblSwapCard;
		location = new System.Drawing.Point(47, 222);
		label7.Location = location;
		this.lblSwapCard.Name = "lblSwapCard";
		System.Windows.Forms.Label label8 = this.lblSwapCard;
		size = new System.Drawing.Size(196, 20);
		label8.Size = size;
		this.lblSwapCard.TabIndex = 16;
		this.lblSwapCard.Text = "Scan/Swipe your Secuirty Card";
		this.lblSwapCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblSwapCard.Visible = false;
		this.UiCtrlPosNumPad1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.UiCtrlPosNumPad1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlPosNumPad1.EnteredValue = "";
		Candela.UiCtrlPosNumPad uiCtrlPosNumPad = this.UiCtrlPosNumPad1;
		location = new System.Drawing.Point(489, 121);
		uiCtrlPosNumPad.Location = location;
		this.UiCtrlPosNumPad1.Name = "UiCtrlPosNumPad1";
		Candela.UiCtrlPosNumPad uiCtrlPosNumPad2 = this.UiCtrlPosNumPad1;
		size = new System.Drawing.Size(329, 280);
		uiCtrlPosNumPad2.Size = size;
		this.UiCtrlPosNumPad1.TabIndex = 12;
		this.UiCtrlPosNumPad1.TextValue = this.txtPwd;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(829, 421);
		this.ClientSize = size;
		this.Controls.Add(this.lblSwapCard);
		this.Controls.Add(this.StatusStrip1);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.UiCtrlPosNumPad1);
		this.Controls.Add(this.lstwaiter);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnEnter);
		this.Controls.Add(this.txtPwd);
		this.Controls.Add(this.txtUserName);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPOSLogin";
		this.Text = "Login";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PictureBoxlogo).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.StatusStrip1.ResumeLayout(false);
		this.StatusStrip1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void txtPwd_GotFocus(object sender, EventArgs e)
	{
		focusPwd = "Pwd";
		focusUserName = string.Empty;
	}

	private void txtUserName_GotFocus(object sender, EventArgs e)
	{
		focusUserName = "id";
		focusPwd = string.Empty;
	}

	private void frmPOSLogin_Activated(object sender, EventArgs e)
	{
		if ((Operators.CompareString(txtUserName.Text, string.Empty, TextCompare: false) == 0 && Operators.CompareString(txtPwd.Text, string.Empty, TextCompare: false) == 0) ? true : false)
		{
			txtUserName.Focus();
		}
		Visible = true;
		ShowInTaskbar = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void frmPOSLogin_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)Image.FromFile("images\\Candela2.ico")).GetHicon());
			StatusStrip1.Visible = false;
			UiCtrlPosNumPad1.btnBS.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\backspace.png");
			UiCtrlPosNumPad1.btnClear.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\cancel.png");
			UiCtrlPosNumPad1.btnKeyboard.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\keyboard.png");
			UiCtrlPosNumPad1.btncardSwap.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\card_swipe.png");
			UiCtrlPosNumPad1.btnBS.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\backspace.png");
			btnEnter.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\login_btn.png");
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\logo.jpg");
			if (File.Exists(text))
			{
				PictureBoxlogo.ImageLocation = text;
			}
			PictureBox1.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\candela.jpg");
			btnEnter.Enabled = true;
			frmLogin frmLogin2 = new frmLogin();
			frmLogin2.FillReplicatedTableList();
			fillListWaiters();
			bool result = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if ((Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
			{
				lblVersion.Text = ModUtlGlobalFunctions.GetMessageString("gMsgCandelaBasic") + " " + MyProject.Application.Info.Version.ToString(4);
			}
			else
			{
				lblVersion.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0, ModUtlVariables.gStrMsgPersonalEdition, RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 2.0, ModUtlVariables.gStrMsgProfessionalEdition, ModUtlVariables.gStrMsgEnterPriseEdition))), " "), MyProject.Application.Info.Version.ToString(4)));
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) != 0)
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Restaurant".ToUpper(), TextCompare: false) == 0)
				{
					lblVersion.Font = new Font(lblVersion.Font.FontFamily, 10f, FontStyle.Regular, GraphicsUnit.Point);
				}
				else
				{
					lblVersion.Font = new Font(lblVersion.Font.FontFamily, 10f, FontStyle.Bold, GraphicsUnit.Point);
				}
			}
			txtUserName.Focus();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message + " New Login Load");
			ProjectData.ClearProjectError();
		}
	}

	public void isValidateConnString()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			ProjectData.EndApp();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmPOSLogin_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Return) & btnEnter.Enabled)
			{
				btnEnter_Click(btnEnter, new EventArgs());
			}
			if (e.KeyCode == Keys.Escape)
			{
				Process[] processesByName = Process.GetProcessesByName("osk");
				if (processesByName.Length >= 1)
				{
					processesByName[0].Kill();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnEnter_Click(object sender, EventArgs e)
	{
		try
		{
			if (btnEnter.Enabled)
			{
				btnEnter.Enabled = false;
				Label label = new Label();
				label.Name = "btnLogin";
				frmLogin frmLogin2 = new frmLogin();
				frmLogin.poslogInId = txtUserName.Text;
				frmLogin.posLogPwd = txtPwd.Text;
				frmLogin2.Label1_Click(label, new EventArgs());
				StatusStrip1.Visible = false;
				if (frmLogin.isLoginSuccess)
				{
					Visible = false;
					txtUserName.Text = string.Empty;
					txtPwd.Text = string.Empty;
					btnEnter.Enabled = true;
					lstwaiter.SelectedIndex = -1;
					txtUserName.Focus();
				}
				else
				{
					Visible = true;
					btnEnter.Enabled = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UiCtrlPosNumPad1_OnLoginButtonClick()
	{
		try
		{
			if (btnEnter.Enabled)
			{
				btnEnter_Click(btnEnter, new EventArgs());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UiCtrlPosNumPad1_OnSwapButtonClick()
	{
		checked
		{
			try
			{
				if (Operators.ConditionalCompareObjectEqual(UiCtrlPosNumPad1.btncardSwap.Tag, "Back", TextCompare: false))
				{
					txtPwd.Visible = true;
					Label2.Visible = true;
					btnEnter.Visible = true;
					btnCancel.Visible = true;
					lstwaiter.Visible = true;
					txtUserName.PasswordChar = '\0';
					txtUserName.Text = string.Empty;
					txtPwd.Text = string.Empty;
					lstwaiter.SelectedIndex = -1;
					txtUserName.Focus();
					UiCtrlPosNumPad1.btncardSwap.Tag = "";
					UiCtrlPosNumPad1.btn9.Visible = true;
					UiCtrlPosNumPad1.btn8.Visible = true;
					UiCtrlPosNumPad1.btn7.Visible = true;
					UiCtrlPosNumPad1.btn6.Visible = true;
					UiCtrlPosNumPad1.btn5.Visible = true;
					UiCtrlPosNumPad1.btn4.Visible = true;
					UiCtrlPosNumPad1.btn3.Visible = true;
					UiCtrlPosNumPad1.btn2.Visible = true;
					UiCtrlPosNumPad1.btn1.Visible = true;
					UiCtrlPosNumPad1.btn0.Visible = true;
					UiCtrlPosNumPad1.btnBS.Visible = true;
					UiCtrlPosNumPad1.btnClear.Visible = true;
					UiCtrlPosNumPad1.btnEnter.Visible = true;
					UiCtrlPosNumPad1.btnKeyboard.Visible = true;
					UiCtrlPosNumPad1.btncardSwap.FlatStyle = FlatStyle.Standard;
					UiCtrlPosNumPad1.ToolTip1.SetToolTip(UiCtrlPosNumPad1.btncardSwap, "Scan/Swipe Card");
					UiCtrlPosNumPad1.btncardSwap.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\card_swipe.png");
					lblSwapCard.Visible = false;
					SwapVariable = "";
					Label1.Text = "User ID";
					Label label = Label1;
					Size size = new Size(81, 24);
					label.Size = size;
					TextBox textBox = txtUserName;
					Point location = new Point(txtUserName.Location.X - 70, txtUserName.Location.Y);
					textBox.Location = location;
					TextBox textBox2 = txtUserName;
					location = new Point(174, 29);
					textBox2.Size = (Size)location;
				}
				else
				{
					txtPwd.Visible = false;
					Label2.Visible = false;
					btnEnter.Visible = false;
					btnCancel.Visible = false;
					lstwaiter.Visible = false;
					txtUserName.PasswordChar = '*';
					txtUserName.Text = string.Empty;
					txtUserName.Focus();
					UiCtrlPosNumPad1.btncardSwap.Tag = "Back";
					UiCtrlPosNumPad1.btn9.Visible = false;
					UiCtrlPosNumPad1.btn8.Visible = false;
					UiCtrlPosNumPad1.btn7.Visible = false;
					UiCtrlPosNumPad1.btn6.Visible = false;
					UiCtrlPosNumPad1.btn5.Visible = false;
					UiCtrlPosNumPad1.btn4.Visible = false;
					UiCtrlPosNumPad1.btn3.Visible = false;
					UiCtrlPosNumPad1.btn2.Visible = false;
					UiCtrlPosNumPad1.btn1.Visible = false;
					UiCtrlPosNumPad1.btn0.Visible = false;
					UiCtrlPosNumPad1.btnBS.Visible = false;
					UiCtrlPosNumPad1.btnClear.Visible = false;
					UiCtrlPosNumPad1.btnEnter.Visible = false;
					UiCtrlPosNumPad1.btnKeyboard.Visible = false;
					UiCtrlPosNumPad1.btncardSwap.FlatStyle = FlatStyle.Flat;
					UiCtrlPosNumPad1.btncardSwap.FlatAppearance.BorderSize = 0;
					UiCtrlPosNumPad1.ToolTip1.SetToolTip(UiCtrlPosNumPad1.btncardSwap, "Back");
					UiCtrlPosNumPad1.btncardSwap.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\back.png");
					lblSwapCard.Visible = false;
					SwapVariable = "Back";
					Label1.Text = "Swipe Card Here";
					Label label2 = Label1;
					Size size = new Size(160, 24);
					label2.Size = size;
					TextBox textBox3 = txtUserName;
					Point location2 = new Point(txtUserName.Location.X + 70, txtUserName.Location.Y);
					textBox3.Location = location2;
					TextBox textBox4 = txtUserName;
					size = new Size(210, 29);
					textBox4.Size = size;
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

	public void fillListWaiters()
	{
		try
		{
			string empty = string.Empty;
			empty = ((!IsReplicationDone()) ? "select [user_id],user_log_id from tblsecurityuser where end_date is null " : ((!IsPublisher()) ? "select [user_id],user_log_id from tblsecurityuser where shop_id <> 0 and end_date is null " : "SELECT     [user_id],user_log_id  FROM         TblSecurityUser LEFT OUTER JOIN  tblDefShops ON TblSecurityUser.Shop_id = tblDefShops.shop_id  WHERE    ( (tblDefShops.IsReplecatedShop = 0) OR  (TblSecurityUser.Shop_id = 0) )   and TblSecurityUser.end_date is null "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(empty);
			lstwaiter.DisplayMember = "user_log_id";
			lstwaiter.ValueMember = "user_log_id";
			lstwaiter.DataSource = dataTable;
			lstwaiter.SelectedIndex = -1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void lstwaiter_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (lstwaiter.SelectedIndex > -1)
			{
				txtUserName.Text = Conversions.ToString(lstwaiter.SelectedValue);
				return;
			}
			txtUserName.Text = string.Empty;
			txtUserName.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmPOSLogin_EnabledChanged(object sender, EventArgs e)
	{
	}

	public bool IsReplicationDone()
	{
		DataTable dataTable = new DataTable();
		bool result = default(bool);
		try
		{
			dataTable = new CBOCollectionDAL().GetMushroomCommonList();
			if (dataTable.Rows.Count > 0)
			{
				result = Conversions.ToBoolean(dataTable.Rows[0]["replication status"]);
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
		finally
		{
			dataTable = null;
		}
		return result;
	}

	public bool IsPublisher(string ServerName = ".")
	{
		bool result = default(bool);
		try
		{
			ServerName = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("PublisherName");
			Regex regex = new Regex("\\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\b");
			if (regex.IsMatch(ServerName))
			{
				IPHostEntry iPHostEntry = Dns.Resolve(systemConfigurationValue);
				IPAddress[] addressList = iPHostEntry.AddressList;
				foreach (IPAddress iPAddress in addressList)
				{
					if (iPAddress.ToString().Equals(ServerName.Split('\\')[0]))
					{
						result = true;
						return result;
					}
				}
				result = false;
				return result;
			}
			if (ServerName.Contains(".cloudapp.net"))
			{
				ServerName = ServerName.Substring(0, ServerName.IndexOf(".cloudapp.net"));
			}
			if (ServerName.Split('\\')[0].Equals(systemConfigurationValue.ToString(), StringComparison.CurrentCultureIgnoreCase))
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
