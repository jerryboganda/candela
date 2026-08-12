using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAlertRcmsConfigurations : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("dtpAlertDailyTime")]
	private DateTimePicker _dtpAlertDailyTime;

	[AccessedThroughProperty("cmbWeekDay")]
	private ComboBox _cmbWeekDay;

	[AccessedThroughProperty("cmbMonthDay")]
	private ComboBox _cmbMonthDay;

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual Button OK_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Button_Click;
			if (_OK_Button != null)
			{
				_OK_Button.Click -= value2;
			}
			_OK_Button = value;
			if (_OK_Button != null)
			{
				_OK_Button.Click += value2;
			}
		}
	}

	internal virtual Button Cancel_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click -= value2;
			}
			_Cancel_Button = value;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click += value2;
			}
		}
	}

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

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual DateTimePicker dtpAlertDailyTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAlertDailyTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAlertDailyTime = value;
		}
	}

	internal virtual ComboBox cmbWeekDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWeekDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWeekDay = value;
		}
	}

	internal virtual ComboBox cmbMonthDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMonthDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMonthDay = value;
		}
	}

	[DebuggerNonUserCode]
	public frmAlertRcmsConfigurations()
	{
		base.Load += frmAlertRcmsConfigurations_Load;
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
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.OK_Button = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.dtpAlertDailyTime = new System.Windows.Forms.DateTimePicker();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.cmbWeekDay = new System.Windows.Forms.ComboBox();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.cmbMonthDay = new System.Windows.Forms.ComboBox();
		this.TableLayoutPanel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.SuspendLayout();
		this.TableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.TableLayoutPanel1.ColumnCount = 2;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel1.Controls.Add(this.OK_Button, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.Cancel_Button, 1, 0);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		System.Drawing.Point location = new System.Drawing.Point(175, 131);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 1;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		System.Drawing.Size size = new System.Drawing.Size(146, 29);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 0;
		this.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.Button oK_Button = this.OK_Button;
		location = new System.Drawing.Point(3, 3);
		oK_Button.Location = location;
		this.OK_Button.Name = "OK_Button";
		System.Windows.Forms.Button oK_Button2 = this.OK_Button;
		size = new System.Drawing.Size(67, 23);
		oK_Button2.Size = size;
		this.OK_Button.TabIndex = 0;
		this.OK_Button.Text = "OK";
		this.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel_Button = this.Cancel_Button;
		location = new System.Drawing.Point(76, 3);
		cancel_Button.Location = location;
		this.Cancel_Button.Name = "Cancel_Button";
		System.Windows.Forms.Button cancel_Button2 = this.Cancel_Button;
		size = new System.Drawing.Size(67, 23);
		cancel_Button2.Size = size;
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Cancel";
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.TabPage3);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(12, 12);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(306, 113);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 1;
		this.TabPage1.Controls.Add(this.dtpAlertDailyTime);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(298, 87);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Daily Alert Time";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.dtpAlertDailyTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpAlertDailyTime;
		location = new System.Drawing.Point(91, 33);
		dateTimePicker.Location = location;
		this.dtpAlertDailyTime.Name = "dtpAlertDailyTime";
		this.dtpAlertDailyTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpAlertDailyTime;
		size = new System.Drawing.Size(121, 20);
		dateTimePicker2.Size = size;
		this.dtpAlertDailyTime.TabIndex = 0;
		this.TabPage2.Controls.Add(this.cmbWeekDay);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(298, 87);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Week day of Alert";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.cmbWeekDay.FormattingEnabled = true;
		this.cmbWeekDay.Items.AddRange(new object[7] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
		System.Windows.Forms.ComboBox comboBox = this.cmbWeekDay;
		location = new System.Drawing.Point(91, 33);
		comboBox.Location = location;
		this.cmbWeekDay.Name = "cmbWeekDay";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbWeekDay;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbWeekDay.TabIndex = 0;
		this.TabPage3.Controls.Add(this.cmbMonthDay);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		size = new System.Drawing.Size(298, 87);
		tabPage8.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "Month Day of Alert";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.cmbMonthDay.FormattingEnabled = true;
		this.cmbMonthDay.Items.AddRange(new object[31]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
			"21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
			"31"
		});
		System.Windows.Forms.ComboBox comboBox3 = this.cmbMonthDay;
		location = new System.Drawing.Point(91, 33);
		comboBox3.Location = location;
		this.cmbMonthDay.Name = "cmbMonthDay";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbMonthDay;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbMonthDay.TabIndex = 0;
		this.AcceptButton = this.OK_Button;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.Cancel_Button;
		size = new System.Drawing.Size(333, 172);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.TableLayoutPanel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAlertRcmsConfigurations";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Change Alert Settings";
		this.TableLayoutPanel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.TabPage3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		updateKeys();
		DialogResult = DialogResult.OK;
		Close();
		ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		Close();
	}

	private void frmAlertRcmsConfigurations_Load(object sender, EventArgs e)
	{
		cmbWeekDay.SelectedIndex = 0;
		cmbMonthDay.SelectedIndex = 0;
		cmbWeekDay.Text = global::Utility.Utility.GetSystemConfigurationValue("AlertWeekDay");
		cmbMonthDay.Text = global::Utility.Utility.GetSystemConfigurationValue("AlertMonthDay");
	}

	public bool updateKeys()
	{
		try
		{
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
			systemConfigurationDAL.UpdateRCMSKey("AlertMonthDay", cmbMonthDay.Text);
			systemConfigurationDAL.UpdateRCMSKey("AlertWeekDay", cmbWeekDay.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}
}
