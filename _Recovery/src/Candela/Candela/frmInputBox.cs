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
public class frmInputBox : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("optHelp")]
	private RadioButton _optHelp;

	[AccessedThroughProperty("optVideoScripts")]
	private RadioButton _optVideoScripts;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	public string Sel;

	internal virtual RadioButton optHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _optHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optHelp = value;
		}
	}

	internal virtual RadioButton optVideoScripts
	{
		[DebuggerNonUserCode]
		get
		{
			return _optVideoScripts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optVideoScripts = value;
		}
	}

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
		this.optHelp = new System.Windows.Forms.RadioButton();
		this.optVideoScripts = new System.Windows.Forms.RadioButton();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.optHelp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optHelp;
		System.Drawing.Point location = new System.Drawing.Point(29, 12);
		radioButton.Location = location;
		this.optHelp.Name = "optHelp";
		System.Windows.Forms.RadioButton radioButton2 = this.optHelp;
		System.Drawing.Size size = new System.Drawing.Size(98, 17);
		radioButton2.Size = size;
		this.optHelp.TabIndex = 0;
		this.optHelp.TabStop = true;
		this.optHelp.Text = "Download Help";
		this.optHelp.UseVisualStyleBackColor = true;
		this.optVideoScripts.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optVideoScripts;
		location = new System.Drawing.Point(144, 12);
		radioButton3.Location = location;
		this.optVideoScripts.Name = "optVideoScripts";
		System.Windows.Forms.RadioButton radioButton4 = this.optVideoScripts;
		size = new System.Drawing.Size(136, 17);
		radioButton4.Size = size;
		this.optVideoScripts.TabIndex = 1;
		this.optVideoScripts.TabStop = true;
		this.optVideoScripts.Text = "Download Video scripts";
		this.optVideoScripts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnOK;
		location = new System.Drawing.Point(72, 55);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnOK.TabIndex = 2;
		this.btnOK.Text = "Ok";
		this.btnOK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(163, 55);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(342, 100);
		this.ClientSize = size;
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.optVideoScripts);
		this.Controls.Add(this.optHelp);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmInputBox";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Download Selection";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		if (optHelp.Checked)
		{
			Sel = "Help";
		}
		else
		{
			Sel = "VideoScript";
		}
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Sel = null;
		Close();
	}

	private void frmInputBox_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	public frmInputBox()
	{
		base.FormClosing += frmInputBox_FormClosing;
		__ENCAddToList(this);
		InitializeComponent();
	}

	public frmInputBox(string Selection)
		: this()
	{
		Sel = Selection;
	}
}
