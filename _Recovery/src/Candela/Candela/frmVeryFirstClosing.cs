using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmVeryFirstClosing : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("dtpClosingDate")]
	private DateTimePicker _dtpClosingDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClosingDate = value;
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
	public frmVeryFirstClosing()
	{
		base.Load += frmVeryFirstClosing_Load;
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
		this.btnOK = new System.Windows.Forms.Button();
		this.dtpClosingDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnOK;
		System.Drawing.Point location = new System.Drawing.Point(75, 67);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		System.Drawing.Size size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnOK.TabIndex = 0;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.dtpClosingDate.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpClosingDate;
		location = new System.Drawing.Point(12, 26);
		dateTimePicker.Location = location;
		this.dtpClosingDate.Name = "dtpClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpClosingDate;
		size = new System.Drawing.Size(199, 20);
		dateTimePicker2.Size = size;
		this.dtpClosingDate.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 9);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(131, 13);
		label2.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Start closing from this date";
		this.AcceptButton = this.btnOK;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(250, 101);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.dtpClosingDate);
		this.Controls.Add(this.btnOK);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.Name = "frmVeryFirstClosing";
		this.ShowInTaskbar = false;
		this.Text = "Provide start date & time for very first closing";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.OK;
	}

	private void frmVeryFirstClosing_Load(object sender, EventArgs e)
	{
		dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime().AddDays(-1.0);
	}
}
