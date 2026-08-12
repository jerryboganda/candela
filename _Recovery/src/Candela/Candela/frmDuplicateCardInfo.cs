using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmDuplicateCardInfo : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboReason")]
	private ComboBox _cboReason;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	private int _Reason;

	private DateTime _DuplicateDate;

	private string _Descrp;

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

	internal virtual ComboBox cboReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboReason = value;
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

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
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

	internal virtual TextBox txtDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDescription = value;
		}
	}

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
			}
		}
	}

	public int Reason
	{
		get
		{
			return _Reason;
		}
		set
		{
			_Reason = value;
		}
	}

	public DateTime DuplicateDate
	{
		get
		{
			return _DuplicateDate;
		}
		set
		{
			_DuplicateDate = value;
		}
	}

	public string Description
	{
		get
		{
			return _Descrp;
		}
		set
		{
			_Descrp = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDuplicateCardInfo()
	{
		base.KeyDown += frmDuplicateCardInfo_KeyDown;
		base.Load += frmDuplicateCardInfo_Load;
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
		this.cboReason = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(10, 20);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label3 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(44, 13);
		label3.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Reason";
		this.cboReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboReason.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboReason;
		location = new System.Drawing.Point(76, 20);
		comboBox.Location = location;
		System.Windows.Forms.ComboBox comboBox2 = this.cboReason;
		margin = new System.Windows.Forms.Padding(2);
		comboBox2.Margin = margin;
		this.cboReason.Name = "cboReason";
		System.Windows.Forms.ComboBox comboBox3 = this.cboReason;
		size = new System.Drawing.Size(134, 21);
		comboBox3.Size = size;
		this.cboReason.TabIndex = 1;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label4 = this.Label2;
		location = new System.Drawing.Point(10, 51);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.Label2;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Margin = margin;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Date";
		this.DateTimePicker1.Enabled = false;
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker1;
		location = new System.Drawing.Point(76, 51);
		dateTimePicker.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker1;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker2.Margin = margin;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker1;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker3.Size = size;
		this.DateTimePicker1.TabIndex = 3;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(10, 81);
		label7.Location = location;
		System.Windows.Forms.Label label8 = this.Label3;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Margin = margin;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label9 = this.Label3;
		size = new System.Drawing.Size(60, 13);
		label9.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Description";
		System.Windows.Forms.TextBox textBox = this.txtDescription;
		location = new System.Drawing.Point(76, 81);
		textBox.Location = location;
		System.Windows.Forms.TextBox textBox2 = this.txtDescription;
		margin = new System.Windows.Forms.Padding(2);
		textBox2.Margin = margin;
		this.txtDescription.MaxLength = 200;
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		System.Windows.Forms.TextBox textBox3 = this.txtDescription;
		size = new System.Drawing.Size(134, 67);
		textBox3.Size = size;
		this.txtDescription.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(142, 158);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnOk;
		margin = new System.Windows.Forms.Padding(2);
		button2.Margin = margin;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button3 = this.btnOk;
		size = new System.Drawing.Size(68, 19);
		button3.Size = size;
		this.btnOk.TabIndex = 6;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(272, 187);
		this.ClientSize = size;
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.txtDescription);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.DateTimePicker1);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.cboReason);
		this.Controls.Add(this.Label1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDuplicateCardInfo";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Duplicate Card Info";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectEqual(cboReason.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please select a valid reason.");
				return;
			}
			Reason = Conversions.ToInteger(cboReason.SelectedValue);
			DuplicateDate = DateTimePicker1.Value;
			Description = txtDescription.Text;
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

	private void frmDuplicateCardInfo_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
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

	private void frmDuplicateCardInfo_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			FillCombo();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void FillCombo()
	{
		try
		{
			DataTable all = new MemberConfigurationDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["ID"] = 0;
			dataRow["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboReason.DisplayMember = "Description";
			cboReason.ValueMember = "ID";
			cboReason.DataSource = all;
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
