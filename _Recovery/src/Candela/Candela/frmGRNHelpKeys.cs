using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmGRNHelpKeys : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GRNHelpLabel1")]
	private Label _GRNHelpLabel1;

	[AccessedThroughProperty("GRNHelpLabel2")]
	private Label _GRNHelpLabel2;

	[AccessedThroughProperty("GRNHelpLabel3")]
	private Label _GRNHelpLabel3;

	[AccessedThroughProperty("GRNHelpLabel4")]
	private Label _GRNHelpLabel4;

	[AccessedThroughProperty("GRNHelpLabel5")]
	private Label _GRNHelpLabel5;

	[AccessedThroughProperty("GRNHelpLabel6")]
	private Label _GRNHelpLabel6;

	[AccessedThroughProperty("GRNHelpLabel7")]
	private Label _GRNHelpLabel7;

	[AccessedThroughProperty("GRNHelpLabel8")]
	private Label _GRNHelpLabel8;

	[AccessedThroughProperty("pnlMain")]
	private Panel _pnlMain;

	[AccessedThroughProperty("GRNHelpKey9")]
	private Label _GRNHelpKey9;

	internal virtual Label GRNHelpLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel1 = value;
		}
	}

	internal virtual Label GRNHelpLabel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel2 = value;
		}
	}

	internal virtual Label GRNHelpLabel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel3 = value;
		}
	}

	internal virtual Label GRNHelpLabel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel4 = value;
		}
	}

	internal virtual Label GRNHelpLabel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel5 = value;
		}
	}

	internal virtual Label GRNHelpLabel6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel6 = value;
		}
	}

	internal virtual Label GRNHelpLabel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel7 = value;
		}
	}

	internal virtual Label GRNHelpLabel8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpLabel8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpLabel8 = value;
		}
	}

	internal virtual Panel pnlMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlMain = value;
		}
	}

	internal virtual Label GRNHelpKey9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GRNHelpKey9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GRNHelpKey9 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmGRNHelpKeys()
	{
		base.KeyDown += frmGRNHelpKeys_KeyDown;
		base.Load += frmGRNHelpKeys_Load;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.GRNHelpLabel1 = new System.Windows.Forms.Label();
		this.GRNHelpLabel2 = new System.Windows.Forms.Label();
		this.GRNHelpLabel3 = new System.Windows.Forms.Label();
		this.GRNHelpLabel4 = new System.Windows.Forms.Label();
		this.GRNHelpLabel5 = new System.Windows.Forms.Label();
		this.GRNHelpLabel6 = new System.Windows.Forms.Label();
		this.GRNHelpLabel7 = new System.Windows.Forms.Label();
		this.GRNHelpLabel8 = new System.Windows.Forms.Label();
		this.pnlMain = new System.Windows.Forms.Panel();
		this.GRNHelpKey9 = new System.Windows.Forms.Label();
		this.pnlMain.SuspendLayout();
		this.SuspendLayout();
		this.GRNHelpLabel1.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel = this.GRNHelpLabel1;
		System.Drawing.Point location = new System.Drawing.Point(200, 7);
		gRNHelpLabel.Location = location;
		this.GRNHelpLabel1.Name = "GRNHelpLabel1";
		System.Windows.Forms.Label gRNHelpLabel2 = this.GRNHelpLabel1;
		System.Drawing.Size size = new System.Drawing.Size(82, 13);
		gRNHelpLabel2.Size = size;
		this.GRNHelpLabel1.TabIndex = 0;
		this.GRNHelpLabel1.Text = "GRN Help Keys";
		this.GRNHelpLabel2.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel3 = this.GRNHelpLabel2;
		location = new System.Drawing.Point(3, 47);
		gRNHelpLabel3.Location = location;
		this.GRNHelpLabel2.Name = "GRNHelpLabel2";
		System.Windows.Forms.Label gRNHelpLabel4 = this.GRNHelpLabel2;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel4.Size = size;
		this.GRNHelpLabel2.TabIndex = 1;
		this.GRNHelpLabel2.Text = "GRN Help Keys";
		this.GRNHelpLabel3.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel5 = this.GRNHelpLabel3;
		location = new System.Drawing.Point(3, 83);
		gRNHelpLabel5.Location = location;
		this.GRNHelpLabel3.Name = "GRNHelpLabel3";
		System.Windows.Forms.Label gRNHelpLabel6 = this.GRNHelpLabel3;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel6.Size = size;
		this.GRNHelpLabel3.TabIndex = 1;
		this.GRNHelpLabel3.Text = "GRN Help Keys";
		this.GRNHelpLabel4.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel7 = this.GRNHelpLabel4;
		location = new System.Drawing.Point(3, 118);
		gRNHelpLabel7.Location = location;
		this.GRNHelpLabel4.Name = "GRNHelpLabel4";
		System.Windows.Forms.Label gRNHelpLabel8 = this.GRNHelpLabel4;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel8.Size = size;
		this.GRNHelpLabel4.TabIndex = 1;
		this.GRNHelpLabel4.Text = "GRN Help Keys";
		this.GRNHelpLabel5.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel9 = this.GRNHelpLabel5;
		location = new System.Drawing.Point(3, 196);
		gRNHelpLabel9.Location = location;
		this.GRNHelpLabel5.Name = "GRNHelpLabel5";
		System.Windows.Forms.Label gRNHelpLabel10 = this.GRNHelpLabel5;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel10.Size = size;
		this.GRNHelpLabel5.TabIndex = 1;
		this.GRNHelpLabel5.Text = "GRN Help Keys";
		this.GRNHelpLabel6.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel11 = this.GRNHelpLabel6;
		location = new System.Drawing.Point(3, 228);
		gRNHelpLabel11.Location = location;
		this.GRNHelpLabel6.Name = "GRNHelpLabel6";
		System.Windows.Forms.Label gRNHelpLabel12 = this.GRNHelpLabel6;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel12.Size = size;
		this.GRNHelpLabel6.TabIndex = 1;
		this.GRNHelpLabel6.Text = "GRN Help Keys";
		this.GRNHelpLabel7.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel13 = this.GRNHelpLabel7;
		location = new System.Drawing.Point(3, 261);
		gRNHelpLabel13.Location = location;
		this.GRNHelpLabel7.Name = "GRNHelpLabel7";
		System.Windows.Forms.Label gRNHelpLabel14 = this.GRNHelpLabel7;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel14.Size = size;
		this.GRNHelpLabel7.TabIndex = 1;
		this.GRNHelpLabel7.Text = "GRN Help Keys";
		this.GRNHelpLabel8.AutoSize = true;
		System.Windows.Forms.Label gRNHelpLabel15 = this.GRNHelpLabel8;
		location = new System.Drawing.Point(3, 296);
		gRNHelpLabel15.Location = location;
		this.GRNHelpLabel8.Name = "GRNHelpLabel8";
		System.Windows.Forms.Label gRNHelpLabel16 = this.GRNHelpLabel8;
		size = new System.Drawing.Size(82, 13);
		gRNHelpLabel16.Size = size;
		this.GRNHelpLabel8.TabIndex = 1;
		this.GRNHelpLabel8.Text = "GRN Help Keys";
		this.pnlMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.pnlMain.AutoScroll = true;
		this.pnlMain.Controls.Add(this.GRNHelpKey9);
		this.pnlMain.Controls.Add(this.GRNHelpLabel2);
		this.pnlMain.Controls.Add(this.GRNHelpLabel1);
		this.pnlMain.Controls.Add(this.GRNHelpLabel8);
		this.pnlMain.Controls.Add(this.GRNHelpLabel3);
		this.pnlMain.Controls.Add(this.GRNHelpLabel7);
		this.pnlMain.Controls.Add(this.GRNHelpLabel4);
		this.pnlMain.Controls.Add(this.GRNHelpLabel6);
		this.pnlMain.Controls.Add(this.GRNHelpLabel5);
		System.Windows.Forms.Panel panel = this.pnlMain;
		location = new System.Drawing.Point(2, 2);
		panel.Location = location;
		this.pnlMain.Name = "pnlMain";
		System.Windows.Forms.Panel panel2 = this.pnlMain;
		size = new System.Drawing.Size(479, 420);
		panel2.Size = size;
		this.pnlMain.TabIndex = 2;
		this.GRNHelpKey9.AutoSize = true;
		System.Windows.Forms.Label gRNHelpKey = this.GRNHelpKey9;
		location = new System.Drawing.Point(3, 331);
		gRNHelpKey.Location = location;
		this.GRNHelpKey9.Name = "GRNHelpKey9";
		System.Windows.Forms.Label gRNHelpKey2 = this.GRNHelpKey9;
		size = new System.Drawing.Size(82, 13);
		gRNHelpKey2.Size = size;
		this.GRNHelpKey9.TabIndex = 2;
		this.GRNHelpKey9.Text = "GRN Help Keys";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(482, 424);
		this.ClientSize = size;
		this.Controls.Add(this.pnlMain);
		this.KeyPreview = true;
		this.Name = "frmGRNHelpKeys";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Help";
		this.pnlMain.ResumeLayout(false);
		this.pnlMain.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmGRNHelpKeys_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmGRNHelpKeys_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			GetLanguageBasedControls();
			AdjustControlsPosition();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private object GetLanguageBasedControls()
	{
		Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpFormTitle");
		GRNHelpLabel1.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpTitle");
		GRNHelpLabel2.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpF1");
		GRNHelpLabel3.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpF2");
		GRNHelpLabel4.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpF3");
		GRNHelpLabel5.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpF4");
		GRNHelpLabel6.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpF6");
		GRNHelpLabel7.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpF9");
		GRNHelpLabel8.Text = ModUtlGlobalFunctions.GetMessageString("gMsgGRNHelpGeneral");
		GRNHelpKey9.Text = ModUtlGlobalFunctions.GetMessageString("gmsgAdjAmntField");
		object result = default(object);
		return result;
	}

	private object AdjustControlsPosition()
	{
		checked
		{
			GRNHelpLabel3.Top = GRNHelpLabel2.Top + GRNHelpLabel2.Height + 20;
			GRNHelpLabel4.Top = GRNHelpLabel3.Top + GRNHelpLabel3.Height + 20;
			GRNHelpLabel5.Top = GRNHelpLabel4.Top + GRNHelpLabel4.Height + 20;
			GRNHelpLabel6.Top = GRNHelpLabel5.Top + GRNHelpLabel5.Height + 20;
			GRNHelpLabel7.Top = GRNHelpLabel6.Top + GRNHelpLabel6.Height + 20;
			GRNHelpLabel8.Top = GRNHelpLabel7.Top + GRNHelpLabel7.Height + 20;
			GRNHelpKey9.Top = GRNHelpLabel8.Top + GRNHelpLabel8.Height + 20;
			object result = default(object);
			return result;
		}
	}
}
