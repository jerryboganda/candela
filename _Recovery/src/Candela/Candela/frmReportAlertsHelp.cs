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
public class frmReportAlertsHelp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReportAlertsHelp()
	{
		base.Load += frmReportAlertsHelp_Load;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(144, 13);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(172, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Help for Report Alert configurations";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(6, 37);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Label2";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(6, 64);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Label3";
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(6, 119);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label8.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Label4";
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(6, 171);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.Label6.TabIndex = 6;
		this.Label6.Text = "Label6";
		this.Label7.AutoSize = true;
		this.Label7.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(6, 144);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(39, 13);
		label12.Size = size;
		this.Label7.TabIndex = 5;
		this.Label7.Text = "Label7";
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(6, 255);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(39, 13);
		label14.Size = size;
		this.Label8.TabIndex = 8;
		this.Label8.Text = "Label8";
		this.Label9.AutoSize = true;
		this.Label9.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label15 = this.Label9;
		location = new System.Drawing.Point(6, 201);
		label15.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label16 = this.Label9;
		size = new System.Drawing.Size(39, 13);
		label16.Size = size;
		this.Label9.TabIndex = 7;
		this.Label9.Text = "Label9";
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(6, 311);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(45, 13);
		label18.Size = size;
		this.Label10.TabIndex = 10;
		this.Label10.Text = "Label10";
		this.Label11.AutoSize = true;
		this.Label11.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label19 = this.Label11;
		location = new System.Drawing.Point(6, 284);
		label19.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label20 = this.Label11;
		size = new System.Drawing.Size(45, 13);
		label20.Size = size;
		this.Label11.TabIndex = 9;
		this.Label11.Text = "Label11";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(519, 343);
		this.ClientSize = size;
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReportAlertsHelp";
		this.Text = "Report Alert Help";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmReportAlertsHelp_Load(object sender, EventArgs e)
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private object GetLanguageBasedControls()
	{
		Label2.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp1");
		Label3.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp2");
		Label4.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp3");
		Label6.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp5");
		Label7.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp6");
		Label8.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp7");
		Label9.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp8");
		Label10.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp9");
		Label11.Text = ModUtlGlobalFunctions.GetMessageString("gMsgAutoEmailHelp10");
		object result = default(object);
		return result;
	}

	private object AdjustControlsPosition()
	{
		checked
		{
			Label3.Top = Label2.Top + Label2.Height + 20;
			Label4.Top = Label3.Top + Label3.Height + 20;
			Label6.Top = Label4.Top + Label4.Height + 20;
			Label7.Top = Label6.Top + Label6.Height + 20;
			Label8.Top = Label7.Top + Label7.Height + 20;
			Label9.Top = Label8.Top + Label8.Height + 20;
			Label10.Top = Label9.Top + Label9.Height + 20;
			Label11.Top = Label10.Top + Label10.Height + 20;
			object result = default(object);
			return result;
		}
	}
}
