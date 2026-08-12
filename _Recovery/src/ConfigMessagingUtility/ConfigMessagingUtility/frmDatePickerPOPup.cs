using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ConfigMessagingUtility;

[DesignerGenerated]
public class frmDatePickerPOPup : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[field: AccessedThroughProperty("Label1")]
	internal virtual Label Label1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("GroupBox1")]
	internal virtual GroupBox GroupBox1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("FlowLayoutPanel1")]
	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("TableLayoutPanel1")]
	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button OK_Button
	{
		[CompilerGenerated]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = OK_Button_Click;
			Button button = _OK_Button;
			if (button != null)
			{
				button.Click -= value2;
			}
			_OK_Button = value;
			button = _OK_Button;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Cancel_Button
	{
		[CompilerGenerated]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			Button button = _Cancel_Button;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Cancel_Button = value;
			button = _Cancel_Button;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("lblAlert")]
	internal virtual Label lblAlert
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("dtpConfigUtilityTransfer")]
	public virtual DateTimePicker dtpConfigUtilityTransfer
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	public frmDatePickerPOPup()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpConfigUtilityTransfer = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.OK_Button = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.lblAlert = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.TableLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Location = new System.Drawing.Point(13, 30);
		this.Label1.Name = "Label1";
		this.Label1.Size = new System.Drawing.Size(63, 13);
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Select Date";
		this.dtpConfigUtilityTransfer.CustomFormat = "dd/MM/yyyy";
		this.dtpConfigUtilityTransfer.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this.dtpConfigUtilityTransfer.Location = new System.Drawing.Point(82, 26);
		this.dtpConfigUtilityTransfer.Name = "dtpConfigUtilityTransfer";
		this.dtpConfigUtilityTransfer.Size = new System.Drawing.Size(101, 20);
		this.dtpConfigUtilityTransfer.TabIndex = 2;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpConfigUtilityTransfer);
		this.GroupBox1.Location = new System.Drawing.Point(12, 12);
		this.GroupBox1.Name = "GroupBox1";
		this.GroupBox1.Size = new System.Drawing.Size(222, 61);
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Transfer Date";
		this.FlowLayoutPanel1.Controls.Add(this.TableLayoutPanel1);
		this.FlowLayoutPanel1.Controls.Add(this.lblAlert);
		this.FlowLayoutPanel1.Location = new System.Drawing.Point(12, 79);
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		this.FlowLayoutPanel1.Size = new System.Drawing.Size(222, 73);
		this.FlowLayoutPanel1.TabIndex = 5;
		this.TableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.TableLayoutPanel1.ColumnCount = 2;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.Controls.Add(this.OK_Button, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.Cancel_Button, 1, 0);
		this.TableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 1;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.Size = new System.Drawing.Size(146, 29);
		this.TableLayoutPanel1.TabIndex = 5;
		this.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.OK_Button.Location = new System.Drawing.Point(3, 3);
		this.OK_Button.Name = "OK_Button";
		this.OK_Button.Size = new System.Drawing.Size(67, 23);
		this.OK_Button.TabIndex = 0;
		this.OK_Button.Text = "OK";
		this.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.Cancel_Button.Location = new System.Drawing.Point(76, 3);
		this.Cancel_Button.Name = "Cancel_Button";
		this.Cancel_Button.Size = new System.Drawing.Size(67, 23);
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Cancel";
		this.lblAlert.AutoSize = true;
		this.lblAlert.ForeColor = System.Drawing.Color.Red;
		this.lblAlert.Location = new System.Drawing.Point(3, 35);
		this.lblAlert.Name = "lblAlert";
		this.lblAlert.Size = new System.Drawing.Size(203, 26);
		this.lblAlert.TabIndex = 6;
		this.lblAlert.Text = "No physical audit exists so all data will be transferred.";
		this.lblAlert.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(236, 164);
		base.Controls.Add(this.FlowLayoutPanel1);
		base.Controls.Add(this.GroupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmDatePickerPOPup";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Configuration Utility Transfer";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.TableLayoutPanel1.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}
}
