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
public class frmProductDefinationKeysHelp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ProductDefHelpLabel2")]
	private Label _ProductDefHelpLabel2;

	[AccessedThroughProperty("ProductDefHelpLabel1")]
	private Label _ProductDefHelpLabel1;

	[AccessedThroughProperty("pnlMain")]
	private Panel _pnlMain;

	[AccessedThroughProperty("ProductDefHelpLabel3")]
	private Label _ProductDefHelpLabel3;

	[AccessedThroughProperty("ProductDefHelpLabel4")]
	private Label _ProductDefHelpLabel4;

	[AccessedThroughProperty("ProductDefHelpLabel5")]
	private Label _ProductDefHelpLabel5;

	[AccessedThroughProperty("ProductDefHelpLabel6")]
	private Label _ProductDefHelpLabel6;

	internal virtual Label ProductDefHelpLabel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDefHelpLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDefHelpLabel2 = value;
		}
	}

	internal virtual Label ProductDefHelpLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDefHelpLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDefHelpLabel1 = value;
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

	internal virtual Label ProductDefHelpLabel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDefHelpLabel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDefHelpLabel3 = value;
		}
	}

	internal virtual Label ProductDefHelpLabel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDefHelpLabel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDefHelpLabel4 = value;
		}
	}

	internal virtual Label ProductDefHelpLabel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDefHelpLabel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDefHelpLabel5 = value;
		}
	}

	internal virtual Label ProductDefHelpLabel6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDefHelpLabel6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDefHelpLabel6 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmProductDefinationKeysHelp()
	{
		base.KeyDown += frmProductDefinationKeysHelp_KeyDown;
		base.Load += frmProductDefinationKeysHelp_Load;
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
		this.ProductDefHelpLabel2 = new System.Windows.Forms.Label();
		this.ProductDefHelpLabel1 = new System.Windows.Forms.Label();
		this.pnlMain = new System.Windows.Forms.Panel();
		this.ProductDefHelpLabel3 = new System.Windows.Forms.Label();
		this.ProductDefHelpLabel4 = new System.Windows.Forms.Label();
		this.ProductDefHelpLabel6 = new System.Windows.Forms.Label();
		this.ProductDefHelpLabel5 = new System.Windows.Forms.Label();
		this.pnlMain.SuspendLayout();
		this.SuspendLayout();
		this.ProductDefHelpLabel2.AutoSize = true;
		System.Windows.Forms.Label productDefHelpLabel = this.ProductDefHelpLabel2;
		System.Drawing.Point location = new System.Drawing.Point(3, 47);
		productDefHelpLabel.Location = location;
		this.ProductDefHelpLabel2.Name = "ProductDefHelpLabel2";
		System.Windows.Forms.Label productDefHelpLabel2 = this.ProductDefHelpLabel2;
		System.Drawing.Size size = new System.Drawing.Size(82, 13);
		productDefHelpLabel2.Size = size;
		this.ProductDefHelpLabel2.TabIndex = 1;
		this.ProductDefHelpLabel2.Text = "GRN Help Keys";
		this.ProductDefHelpLabel1.AutoSize = true;
		System.Windows.Forms.Label productDefHelpLabel3 = this.ProductDefHelpLabel1;
		location = new System.Drawing.Point(177, 7);
		productDefHelpLabel3.Location = location;
		this.ProductDefHelpLabel1.Name = "ProductDefHelpLabel1";
		System.Windows.Forms.Label productDefHelpLabel4 = this.ProductDefHelpLabel1;
		size = new System.Drawing.Size(82, 13);
		productDefHelpLabel4.Size = size;
		this.ProductDefHelpLabel1.TabIndex = 0;
		this.ProductDefHelpLabel1.Text = "GRN Help Keys";
		this.pnlMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.pnlMain.AutoScroll = true;
		this.pnlMain.Controls.Add(this.ProductDefHelpLabel2);
		this.pnlMain.Controls.Add(this.ProductDefHelpLabel1);
		this.pnlMain.Controls.Add(this.ProductDefHelpLabel3);
		this.pnlMain.Controls.Add(this.ProductDefHelpLabel4);
		this.pnlMain.Controls.Add(this.ProductDefHelpLabel6);
		this.pnlMain.Controls.Add(this.ProductDefHelpLabel5);
		System.Windows.Forms.Panel panel = this.pnlMain;
		location = new System.Drawing.Point(2, 2);
		panel.Location = location;
		this.pnlMain.Name = "pnlMain";
		System.Windows.Forms.Panel panel2 = this.pnlMain;
		size = new System.Drawing.Size(479, 420);
		panel2.Size = size;
		this.pnlMain.TabIndex = 3;
		this.ProductDefHelpLabel3.AutoSize = true;
		System.Windows.Forms.Label productDefHelpLabel5 = this.ProductDefHelpLabel3;
		location = new System.Drawing.Point(3, 83);
		productDefHelpLabel5.Location = location;
		this.ProductDefHelpLabel3.Name = "ProductDefHelpLabel3";
		System.Windows.Forms.Label productDefHelpLabel6 = this.ProductDefHelpLabel3;
		size = new System.Drawing.Size(82, 13);
		productDefHelpLabel6.Size = size;
		this.ProductDefHelpLabel3.TabIndex = 1;
		this.ProductDefHelpLabel3.Text = "GRN Help Keys";
		this.ProductDefHelpLabel4.AutoSize = true;
		System.Windows.Forms.Label productDefHelpLabel7 = this.ProductDefHelpLabel4;
		location = new System.Drawing.Point(3, 118);
		productDefHelpLabel7.Location = location;
		this.ProductDefHelpLabel4.Name = "ProductDefHelpLabel4";
		System.Windows.Forms.Label productDefHelpLabel8 = this.ProductDefHelpLabel4;
		size = new System.Drawing.Size(82, 13);
		productDefHelpLabel8.Size = size;
		this.ProductDefHelpLabel4.TabIndex = 1;
		this.ProductDefHelpLabel4.Text = "GRN Help Keys";
		this.ProductDefHelpLabel6.AutoSize = true;
		System.Windows.Forms.Label productDefHelpLabel9 = this.ProductDefHelpLabel6;
		location = new System.Drawing.Point(3, 152);
		productDefHelpLabel9.Location = location;
		this.ProductDefHelpLabel6.Name = "ProductDefHelpLabel6";
		System.Windows.Forms.Label productDefHelpLabel10 = this.ProductDefHelpLabel6;
		size = new System.Drawing.Size(82, 13);
		productDefHelpLabel10.Size = size;
		this.ProductDefHelpLabel6.TabIndex = 1;
		this.ProductDefHelpLabel6.Text = "GRN Help Keys";
		this.ProductDefHelpLabel5.AutoSize = true;
		System.Windows.Forms.Label productDefHelpLabel11 = this.ProductDefHelpLabel5;
		location = new System.Drawing.Point(3, 226);
		productDefHelpLabel11.Location = location;
		this.ProductDefHelpLabel5.Name = "ProductDefHelpLabel5";
		System.Windows.Forms.Label productDefHelpLabel12 = this.ProductDefHelpLabel5;
		size = new System.Drawing.Size(82, 13);
		productDefHelpLabel12.Size = size;
		this.ProductDefHelpLabel5.TabIndex = 1;
		this.ProductDefHelpLabel5.Text = "GRN Help Keys";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(482, 424);
		this.ClientSize = size;
		this.Controls.Add(this.pnlMain);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductDefinationKeysHelp";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Help Document";
		this.pnlMain.ResumeLayout(false);
		this.pnlMain.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmProductDefinationKeysHelp_Load(object sender, EventArgs e)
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

	private void frmProductDefinationKeysHelp_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private object GetLanguageBasedControls()
	{
		Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpFormTitle");
		ProductDefHelpLabel1.Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpTitle");
		ProductDefHelpLabel2.Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpF1");
		ProductDefHelpLabel3.Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpF2");
		ProductDefHelpLabel4.Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpF3");
		ProductDefHelpLabel6.Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpF4");
		ProductDefHelpLabel5.Text = ModUtlGlobalFunctions.GetMessageString("gMsgProductDefHelpGeneral");
		object result = default(object);
		return result;
	}

	private object AdjustControlsPosition()
	{
		checked
		{
			ProductDefHelpLabel3.Top = ProductDefHelpLabel2.Top + ProductDefHelpLabel2.Height + 20;
			ProductDefHelpLabel4.Top = ProductDefHelpLabel3.Top + ProductDefHelpLabel3.Height + 20;
			ProductDefHelpLabel6.Top = ProductDefHelpLabel4.Top + ProductDefHelpLabel4.Height + 20;
			ProductDefHelpLabel5.Top = ProductDefHelpLabel6.Top + ProductDefHelpLabel6.Height + 20;
			object result = default(object);
			return result;
		}
	}
}
