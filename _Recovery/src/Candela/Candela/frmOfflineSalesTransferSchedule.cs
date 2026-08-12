using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmOfflineSalesTransferSchedule : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("nudTransferTime")]
	private NumericUpDown _nudTransferTime;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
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

	internal virtual NumericUpDown nudTransferTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _nudTransferTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_nudTransferTime = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmOfflineSalesTransferSchedule()
	{
		base.Load += frmOfflineSalesTransferSchedule_Load;
		base.KeyDown += frmOfflineSalesTransferSchedule_KeyDown;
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
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.nudTransferTime = new System.Windows.Forms.NumericUpDown();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.nudTransferTime).BeginInit();
		this.SuspendLayout();
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox8.Controls.Add(this.Label5);
		this.GroupBox8.Controls.Add(this.Label3);
		this.GroupBox8.Controls.Add(this.nudTransferTime);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox8;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		groupBox.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox8;
		System.Drawing.Size size = new System.Drawing.Size(281, 100);
		groupBox2.Size = size;
		this.GroupBox8.TabIndex = 8;
		this.GroupBox8.TabStop = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(192, 43);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(49, 13);
		label2.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "minute(s)";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(6, 43);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(126, 13);
		label4.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Transfer sales after every";
		System.Windows.Forms.NumericUpDown numericUpDown = this.nudTransferTime;
		location = new System.Drawing.Point(138, 39);
		numericUpDown.Location = location;
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.nudTransferTime;
		decimal maximum = new decimal(new int[4] { 999, 0, 0, 0 });
		numericUpDown2.Maximum = maximum;
		this.nudTransferTime.Name = "nudTransferTime";
		System.Windows.Forms.NumericUpDown numericUpDown3 = this.nudTransferTime;
		size = new System.Drawing.Size(51, 20);
		numericUpDown3.Size = size;
		this.nudTransferTime.TabIndex = 1;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(245, 118);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "Hide Text";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(191, 118);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 10;
		this.btnSave.Tag = "Hide Text";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(305, 178);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.GroupBox8);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(313, 212);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(313, 212);
		this.MinimumSize = size;
		this.Name = "frmOfflineSalesTransferSchedule";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Offline Sales Transfer Schedule";
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.nudTransferTime).EndInit();
		this.ResumeLayout(false);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (SaveSchedule())
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool SaveSchedule()
	{
		try
		{
			StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt");
			streamWriter.Write(nudTransferTime.Value.ToString());
			streamWriter.AutoFlush = true;
			streamWriter.Close();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmOfflineSalesTransferSchedule_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmOfflineSalesTransferSchedule_Load(object sender, EventArgs e)
	{
		try
		{
			if (File.Exists(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt"))
			{
				nudTransferTime.Value = new decimal(Conversion.Val(File.ReadAllText(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt")));
			}
			else
			{
				nudTransferTime.Value = 15m;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
