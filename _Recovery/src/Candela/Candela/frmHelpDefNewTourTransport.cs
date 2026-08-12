using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.HOWebService;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmHelpDefNewTourTransport : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbCommission")]
	private ComboBox _cmbCommission;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbMode")]
	private ComboBox _cmbMode;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtIDNumber")]
	private TextBox _txtIDNumber;

	[AccessedThroughProperty("txtDriverName")]
	private TextBox _txtDriverName;

	[AccessedThroughProperty("txtVehicleNumber")]
	private TextBox _txtVehicleNumber;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	private NameValueCollection mobjControlList;

	private Transport mobjModel;

	private int intPkId;

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual ComboBox cmbCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCommission = value;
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

	internal virtual ComboBox cmbMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMode = value;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual TextBox txtIDNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIDNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIDNumber = value;
		}
	}

	internal virtual TextBox txtDriverName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDriverName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDriverName = value;
		}
	}

	internal virtual TextBox txtVehicleNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVehicleNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVehicleNumber = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnUpdate = value;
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
			_btnCancel = value;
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

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNew_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmHelpDefNewTourTransport()
	{
		base.KeyDown += frmHelpDefNewTourTransport_KeyDown;
		base.Load += frmHelpDefNewTourTransport_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbCommission = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbMode = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtIDNumber = new System.Windows.Forms.TextBox();
		this.txtDriverName = new System.Windows.Forms.TextBox();
		this.txtVehicleNumber = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.cmbCommission);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.cmbMode);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtIDNumber);
		this.GroupBox1.Controls.Add(this.txtDriverName);
		this.GroupBox1.Controls.Add(this.txtVehicleNumber);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(8, 12);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(483, 149);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.cmbCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCommission;
		location = new System.Drawing.Point(114, 122);
		comboBox.Location = location;
		this.cmbCommission.Name = "cmbCommission";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCommission;
		size = new System.Drawing.Size(330, 21);
		comboBox2.Size = size;
		this.cmbCommission.TabIndex = 22;
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(8, 19);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Mode";
		this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbMode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbMode;
		location = new System.Drawing.Point(114, 16);
		comboBox3.Location = location;
		this.cmbMode.Name = "cmbMode";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbMode;
		size = new System.Drawing.Size(331, 21);
		comboBox4.Size = size;
		this.cmbMode.TabIndex = 1;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(6, 124);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label4.TabIndex = 8;
		this.Label4.Text = "Commission";
		System.Windows.Forms.Label label5 = this.lblSortOrder;
		location = new System.Drawing.Point(8, 98);
		label5.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label6 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblSortOrder.TabIndex = 6;
		this.lblSortOrder.Text = "ID Number";
		System.Windows.Forms.Label label7 = this.lblCode;
		location = new System.Drawing.Point(7, 70);
		label7.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label8 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblCode.TabIndex = 4;
		this.lblCode.Text = "Driver Name";
		System.Windows.Forms.TextBox textBox = this.txtIDNumber;
		location = new System.Drawing.Point(114, 96);
		textBox.Location = location;
		this.txtIDNumber.MaxLength = 250;
		this.txtIDNumber.Name = "txtIDNumber";
		System.Windows.Forms.TextBox textBox2 = this.txtIDNumber;
		size = new System.Drawing.Size(331, 20);
		textBox2.Size = size;
		this.txtIDNumber.TabIndex = 7;
		this.txtIDNumber.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox3 = this.txtDriverName;
		location = new System.Drawing.Point(113, 70);
		textBox3.Location = location;
		this.txtDriverName.MaxLength = 250;
		this.txtDriverName.Name = "txtDriverName";
		System.Windows.Forms.TextBox textBox4 = this.txtDriverName;
		size = new System.Drawing.Size(331, 20);
		textBox4.Size = size;
		this.txtDriverName.TabIndex = 5;
		this.txtDriverName.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtVehicleNumber;
		location = new System.Drawing.Point(114, 44);
		textBox5.Location = location;
		this.txtVehicleNumber.MaxLength = 250;
		this.txtVehicleNumber.Name = "txtVehicleNumber";
		System.Windows.Forms.TextBox textBox6 = this.txtVehicleNumber;
		size = new System.Drawing.Size(331, 20);
		textBox6.Size = size;
		this.txtVehicleNumber.TabIndex = 3;
		this.txtVehicleNumber.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblName;
		location = new System.Drawing.Point(7, 45);
		label9.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label10 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblName.TabIndex = 2;
		this.lblName.Text = "Vehicle Number";
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(8, 164);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(483, 51);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(421, 1);
		button.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button2 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnUpdate.TabIndex = 3;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnUpdate.Visible = false;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(259, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 30;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(367, 1);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 29;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnNew;
		location = new System.Drawing.Point(313, 1);
		button7.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button8 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnNew.TabIndex = 28;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(497, 218);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmHelpDefNewTourTransport";
		this.ShowInTaskbar = false;
		this.Text = "Register Transport";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		if (mobjControlList["btnSave"] == null)
		{
			btnSave.Enabled = false;
		}
		else
		{
			btnSave.Enabled = true;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable transportModes = new TransportDAL().GetTransportModes();
			cmbMode.DisplayMember = "Name";
			cmbMode.ValueMember = "CBOID";
			cmbMode.DataSource = transportModes;
			cmbMode.SelectedIndex = 0;
			DataTable dataTable = new TourCommissionDAL().PopulateCommissions();
			cmbCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbCommission.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new Transport();
			Transport transport = mobjModel;
			transport.ID = intPkId;
			transport.Mode = Conversions.ToInteger(cmbMode.SelectedValue);
			transport.VehiceNumber = txtVehicleNumber.Text.Trim();
			transport.Name = txtDriverName.Text.Trim();
			transport.Commission = Conversions.ToInteger(cmbCommission.SelectedValue);
			transport.IDNumber = txtIDNumber.Text.Trim();
			transport.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			transport.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			transport.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			transport.EditedDate = CBOCollectionDAL.GetServerDateTime();
			transport.ActivityLog = new Model.ActivityLog();
			transport.ActivityLog.ShopID = -1;
			transport.ActivityLog.ScreenTitle = "frmHelpDefNewTourTransport";
			transport.ActivityLog.LogGroup = "Definition";
			transport.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			transport = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVehicleNumber.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Vehicle Number");
					txtVehicleNumber.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDriverName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Driver Name");
					txtDriverName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtIDNumber.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Id Number");
					txtIDNumber.Focus();
					return false;
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new TransportDAL().IsValidateForDelete(mobjModel);
			}
			new TransportDAL().IsValidateForSave(mobjModel);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			txtVehicleNumber.Text = string.Empty;
			txtVehicleNumber.Tag = null;
			txtDriverName.Text = string.Empty;
			cmbCommission.SelectedValue = 0;
			cmbMode.SelectedIndex = 0;
			txtIDNumber.Text = string.Empty;
			ActiveControl = txtVehicleNumber;
			txtVehicleNumber.Focus();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					try
					{
						DateTime enteredDate = default(DateTime);
						if (IsReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
						{
							int iD = new Service().QuickDefineTourTransport(0, Conversions.ToInteger(cmbMode.SelectedValue), txtDriverName.Text.Trim(), txtVehicleNumber.Text.Trim(), Conversions.ToInteger(cmbCommission.SelectedValue), enteredDate, ModUtlVariables.gObjUserInfo.UserID, txtIDNumber.Text.Trim());
							mobjModel.ID = iD;
							if (new TransportDAL().Add(mobjModel))
							{
								ReSetControls();
								Close();
							}
						}
						else if (new TransportDAL().Add(mobjModel))
						{
							ReSetControls();
							Close();
						}
					}
					catch (WebException ex)
					{
						ProjectData.SetProjectError(ex);
						WebException ex2 = ex;
						if ((ex2.Status == WebExceptionStatus.ConnectFailure) | (ex2.Status == WebExceptionStatus.ProtocolError))
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine("Link with server is down. Following could be the reasons:");
							stringBuilder.AppendLine();
							stringBuilder.AppendLine("1. Internet connection is not working properly");
							stringBuilder.AppendLine("2. Web service path is not valid");
							throw new Exception(stringBuilder.ToString());
						}
						throw ex2;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						throw ex4;
					}
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message.ToUpper(), ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName").ToUpper(), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				txtDriverName.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, "IDNumber", TextCompare: false) != 0)
				{
					txtDriverName.Focus();
					throw ex6;
				}
				ModUtlGlobalFunctions.ShowErrorMessage("Duplicate ID Number is not allowed.");
				txtIDNumber.Focus();
			}
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmHelpDefNewTourTransport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmHelpDefNewTourTransport_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefRegisterTransport");
			SetButtonImages();
			FillCombos();
			ReSetControls();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		ReSetControls();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private static bool IsReplicatedShop(int ShopID)
	{
		try
		{
			string commandText = "Select isreplecatedShop from tbldefshops where shop_id=" + Conversions.ToString(ShopID) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToBoolean(sqlDataReader["isreplecatedShop"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}
}
