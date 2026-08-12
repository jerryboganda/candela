using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDoctorQuick : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpCustomerBasicInfo")]
	private GroupBox _grpCustomerBasicInfo;

	[AccessedThroughProperty("lblMobilePhone")]
	private Label _lblMobilePhone;

	[AccessedThroughProperty("txtMobilePhone")]
	private TextBox _txtMobilePhone;

	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	[AccessedThroughProperty("txtLastName")]
	private TextBox _txtLastName;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("txtFirstName")]
	private TextBox _txtFirstName;

	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	[AccessedThroughProperty("txtSpcialiazation")]
	private TextBox _txtSpcialiazation;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtEducation")]
	private TextBox _txtEducation;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	private NameValueCollection mobjControlList;

	private Doctors mobjModel;

	private int intPKID;

	internal virtual GroupBox grpCustomerBasicInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerBasicInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerBasicInfo = value;
		}
	}

	internal virtual Label lblMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMobilePhone = value;
		}
	}

	internal virtual TextBox txtMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobilePhone_KeyPress;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.KeyPress -= value2;
			}
			_txtMobilePhone = value;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblLastName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastName = value;
		}
	}

	internal virtual TextBox txtLastName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLastName = value;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual TextBox txtFirstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFirstName = value;
		}
	}

	internal virtual Label lblFirstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFirstName = value;
		}
	}

	internal virtual TextBox txtSpcialiazation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSpcialiazation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSpcialiazation = value;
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

	internal virtual TextBox txtEducation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEducation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEducation = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDoctorQuick));
		this.grpCustomerBasicInfo = new System.Windows.Forms.GroupBox();
		this.txtSpcialiazation = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtEducation = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtMobilePhone = new System.Windows.Forms.TextBox();
		this.lblMobilePhone = new System.Windows.Forms.Label();
		this.txtFirstName = new System.Windows.Forms.TextBox();
		this.lblFirstName = new System.Windows.Forms.Label();
		this.txtLastName = new System.Windows.Forms.TextBox();
		this.lblLastName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.grpCustomerBasicInfo.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.grpCustomerBasicInfo.Controls.Add(this.txtSpcialiazation);
		this.grpCustomerBasicInfo.Controls.Add(this.Label2);
		this.grpCustomerBasicInfo.Controls.Add(this.txtEducation);
		this.grpCustomerBasicInfo.Controls.Add(this.Label1);
		this.grpCustomerBasicInfo.Controls.Add(this.txtMobilePhone);
		this.grpCustomerBasicInfo.Controls.Add(this.lblMobilePhone);
		this.grpCustomerBasicInfo.Controls.Add(this.txtFirstName);
		this.grpCustomerBasicInfo.Controls.Add(this.lblFirstName);
		this.grpCustomerBasicInfo.Controls.Add(this.txtLastName);
		this.grpCustomerBasicInfo.Controls.Add(this.lblLastName);
		this.grpCustomerBasicInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grpCustomerBasicInfo;
		System.Drawing.Point location = new System.Drawing.Point(3, -4);
		groupBox.Location = location;
		this.grpCustomerBasicInfo.Name = "grpCustomerBasicInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpCustomerBasicInfo;
		System.Drawing.Size size = new System.Drawing.Size(296, 173);
		groupBox2.Size = size;
		this.grpCustomerBasicInfo.TabIndex = 0;
		this.grpCustomerBasicInfo.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtSpcialiazation;
		location = new System.Drawing.Point(131, 139);
		textBox.Location = location;
		this.txtSpcialiazation.MaxLength = 50;
		this.txtSpcialiazation.Name = "txtSpcialiazation";
		System.Windows.Forms.TextBox textBox2 = this.txtSpcialiazation;
		size = new System.Drawing.Size(135, 20);
		textBox2.Size = size;
		this.txtSpcialiazation.TabIndex = 7;
		this.txtSpcialiazation.Tag = "";
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(23, 143);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(83, 15);
		label2.Size = size;
		this.Label2.TabIndex = 8;
		this.Label2.Text = "Specialization";
		System.Windows.Forms.TextBox textBox3 = this.txtEducation;
		location = new System.Drawing.Point(131, 111);
		textBox3.Location = location;
		this.txtEducation.MaxLength = 50;
		this.txtEducation.Name = "txtEducation";
		System.Windows.Forms.TextBox textBox4 = this.txtEducation;
		size = new System.Drawing.Size(135, 20);
		textBox4.Size = size;
		this.txtEducation.TabIndex = 5;
		this.txtEducation.Tag = "";
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(23, 115);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(58, 15);
		label4.Size = size;
		this.Label1.TabIndex = 6;
		this.Label1.Text = "Education";
		System.Windows.Forms.TextBox textBox5 = this.txtMobilePhone;
		location = new System.Drawing.Point(131, 83);
		textBox5.Location = location;
		this.txtMobilePhone.MaxLength = 50;
		this.txtMobilePhone.Name = "txtMobilePhone";
		System.Windows.Forms.TextBox textBox6 = this.txtMobilePhone;
		size = new System.Drawing.Size(135, 20);
		textBox6.Size = size;
		this.txtMobilePhone.TabIndex = 1;
		this.txtMobilePhone.Tag = "";
		System.Windows.Forms.Label label5 = this.lblMobilePhone;
		location = new System.Drawing.Point(23, 87);
		label5.Location = location;
		this.lblMobilePhone.Name = "lblMobilePhone";
		System.Windows.Forms.Label label6 = this.lblMobilePhone;
		size = new System.Drawing.Size(53, 15);
		label6.Size = size;
		this.lblMobilePhone.TabIndex = 4;
		this.lblMobilePhone.Text = "Mobile";
		System.Windows.Forms.TextBox textBox7 = this.txtFirstName;
		location = new System.Drawing.Point(131, 27);
		textBox7.Location = location;
		this.txtFirstName.MaxLength = 50;
		this.txtFirstName.Name = "txtFirstName";
		System.Windows.Forms.TextBox textBox8 = this.txtFirstName;
		size = new System.Drawing.Size(135, 20);
		textBox8.Size = size;
		this.txtFirstName.TabIndex = 0;
		this.txtFirstName.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblFirstName;
		location = new System.Drawing.Point(23, 30);
		label7.Location = location;
		this.lblFirstName.Name = "lblFirstName";
		System.Windows.Forms.Label label8 = this.lblFirstName;
		size = new System.Drawing.Size(70, 15);
		label8.Size = size;
		this.lblFirstName.TabIndex = 3;
		this.lblFirstName.Text = "First Name";
		System.Windows.Forms.TextBox textBox9 = this.txtLastName;
		location = new System.Drawing.Point(131, 55);
		textBox9.Location = location;
		this.txtLastName.MaxLength = 50;
		this.txtLastName.Name = "txtLastName";
		System.Windows.Forms.TextBox textBox10 = this.txtLastName;
		size = new System.Drawing.Size(135, 20);
		textBox10.Size = size;
		this.txtLastName.TabIndex = 0;
		this.txtLastName.Tag = "";
		System.Windows.Forms.Label label9 = this.lblLastName;
		location = new System.Drawing.Point(23, 59);
		label9.Location = location;
		this.lblLastName.Name = "lblLastName";
		System.Windows.Forms.Label label10 = this.lblLastName;
		size = new System.Drawing.Size(58, 15);
		label10.Size = size;
		this.lblLastName.TabIndex = 0;
		this.lblLastName.Text = "Last Name";
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(4, 178);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(295, 51);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(111, 1);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(57, 1);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnNew;
		location = new System.Drawing.Point(3, 1);
		button5.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button6 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AcceptButton = this.btnSave;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		size = new System.Drawing.Size(306, 240);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.grpCustomerBasicInfo);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDoctorQuick";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add New Doctor";
		this.grpCustomerBasicInfo.ResumeLayout(false);
		this.grpCustomerBasicInfo.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new Doctors();
			Doctors doctors = mobjModel;
			doctors.DoctorID = intPKID;
			doctors.FirstName = txtFirstName.Text.Trim();
			doctors.LastName = txtLastName.Text.Trim();
			doctors.Education = txtEducation.Text.Trim();
			doctors.Specialization = txtSpcialiazation.Text.Trim();
			doctors.Mobile1 = txtMobilePhone.Text.Trim();
			doctors.Mobile2 = string.Empty;
			doctors.Salutation = string.Empty;
			doctors.Landline = string.Empty;
			doctors.Description = string.Empty;
			doctors.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			doctors.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			doctors.EditedDate = DateTime.Now;
			doctors.EnteredDate = DateTime.Now;
			doctors.ActivityLog.ShopID = -1;
			doctors.ActivityLog.ScreenTitle = "Doctor Quick";
			doctors.ActivityLog.LogGroup = "Definition";
			doctors.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			doctors = null;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool flag = false;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFirstName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				txtFirstName.Focus();
				throw new Exception("Enter first name");
			}
			FillModel();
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
			mobjModel = new Doctors();
			intPKID = 0;
			txtFirstName.Text = string.Empty;
			txtLastName.Text = string.Empty;
			txtMobilePhone.Text = string.Empty;
			txtSpcialiazation.Text = string.Empty;
			txtEducation.Text = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			txtFirstName.Focus();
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
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (dialogResult == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
					Application.DoEvents();
					int num = new DoctorsDAL().Add(mobjModel);
					if (num > 0)
					{
						Application.DoEvents();
						Application.DoEvents();
					}
					Application.DoEvents();
					Tag = num;
					DialogResult = DialogResult.OK;
					result = true;
					return result;
				}
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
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

	public frmDoctorQuick()
	{
		base.KeyDown += frmHelpAddNewCustomer_KeyDown;
		base.Load += frmHelpAddNewCustomer_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	private void frmHelpAddNewCustomer_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnNew_Click(btnSave, e);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					btnNew_Click(btnNew, e);
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				btnNew_Click(btnCancel, e);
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

	private void frmHelpAddNewCustomer_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmCustomerInfo.Name.ToString());
			SetButtonImages();
			SetConfigurationBaseSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.EndProgressBar(MyProject.Forms.frmSaleAndReturn);
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				if (Save())
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Doctor Added");
					Close();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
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
		finally
		{
			mobjModel = null;
		}
	}

	private void txtMobilePhone_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}
}
