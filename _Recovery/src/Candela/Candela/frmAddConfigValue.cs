using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAddConfigValue : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpBoxAddConfigValue")]
	private GroupBox _grpBoxAddConfigValue;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("chksizeandcolor")]
	private CheckBox _chksizeandcolor;

	private string _FormTitle;

	private string _TableName;

	private int _LineItemID;

	internal virtual GroupBox grpBoxAddConfigValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxAddConfigValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxAddConfigValue = value;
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

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtName_KeyPress;
			KeyPressEventHandler value3 = txtCode_KeyPress;
			if (_txtCode != null)
			{
				_txtCode.KeyPress -= value2;
				_txtCode.KeyPress -= value3;
			}
			_txtCode = value;
			if (_txtCode != null)
			{
				_txtCode.KeyPress += value2;
				_txtCode.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtName_Validating;
			if (_txtName != null)
			{
				_txtName.Validating -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.Validating += value2;
			}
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
			EventHandler value2 = btnCancel_Click;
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

	internal virtual CheckBox chksizeandcolor
	{
		[DebuggerNonUserCode]
		get
		{
			return _chksizeandcolor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chksizeandcolor = value;
		}
	}

	public string FormTitle
	{
		get
		{
			return _FormTitle;
		}
		set
		{
			_FormTitle = value;
		}
	}

	public string TableName
	{
		get
		{
			return _TableName;
		}
		set
		{
			_TableName = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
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
		this.grpBoxAddConfigValue = new System.Windows.Forms.GroupBox();
		this.chksizeandcolor = new System.Windows.Forms.CheckBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.grpBoxAddConfigValue.SuspendLayout();
		this.SuspendLayout();
		this.grpBoxAddConfigValue.Controls.Add(this.chksizeandcolor);
		this.grpBoxAddConfigValue.Controls.Add(this.btnExit);
		this.grpBoxAddConfigValue.Controls.Add(this.btnSave);
		this.grpBoxAddConfigValue.Controls.Add(this.lblCode);
		this.grpBoxAddConfigValue.Controls.Add(this.txtCode);
		this.grpBoxAddConfigValue.Controls.Add(this.txtName);
		this.grpBoxAddConfigValue.Controls.Add(this.lblName);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxAddConfigValue;
		System.Drawing.Point location = new System.Drawing.Point(5, 5);
		groupBox.Location = location;
		this.grpBoxAddConfigValue.Name = "grpBoxAddConfigValue";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxAddConfigValue;
		System.Drawing.Size size = new System.Drawing.Size(334, 139);
		groupBox2.Size = size;
		this.grpBoxAddConfigValue.TabIndex = 0;
		this.grpBoxAddConfigValue.TabStop = false;
		this.chksizeandcolor.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chksizeandcolor;
		location = new System.Drawing.Point(11, 94);
		checkBox.Location = location;
		this.chksizeandcolor.Name = "chksizeandcolor";
		System.Windows.Forms.CheckBox checkBox2 = this.chksizeandcolor;
		size = new System.Drawing.Size(119, 17);
		checkBox2.Size = size;
		this.chksizeandcolor.TabIndex = 13;
		this.chksizeandcolor.Text = "With Size and Color";
		this.chksizeandcolor.UseVisualStyleBackColor = true;
		this.chksizeandcolor.Visible = false;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(278, 85);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 12;
		this.btnExit.Tag = "Hide Text";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(224, 85);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 11;
		this.btnSave.Tag = "Hide Text";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblCode;
		location = new System.Drawing.Point(8, 62);
		label.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label2 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblCode.TabIndex = 10;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox = this.txtCode;
		location = new System.Drawing.Point(114, 59);
		textBox.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox2 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtCode.TabIndex = 9;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(114, 31);
		textBox3.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtName.TabIndex = 8;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblName;
		location = new System.Drawing.Point(8, 34);
		label3.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label4 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblName.TabIndex = 7;
		this.lblName.Text = "Name";
		this.AcceptButton = this.btnSave;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnExit;
		size = new System.Drawing.Size(345, 148);
		this.ClientSize = size;
		this.Controls.Add(this.grpBoxAddConfigValue);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAddConfigValue";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.grpBoxAddConfigValue.ResumeLayout(false);
		this.grpBoxAddConfigValue.PerformLayout();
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

	public void FillModel(string Condition = "")
	{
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
		if (Operators.CompareString(txtName.Text.Trim(), "", TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
			txtName.Focus();
			return false;
		}
		if (Operators.CompareString(txtCode.Text.Trim(), "", TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
			txtCode.Focus();
			return false;
		}
		if (!CBOCollectionDAL.ValidateConfigurationNameValue(TableName, txtName.Text, _LineItemID, FormTitle))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"));
			txtName.Focus();
			return false;
		}
		if (!CBOCollectionDAL.ValidateConfigurationCodeValue(TableName, txtCode.Text, _LineItemID, FormTitle))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"));
			txtCode.Focus();
			return false;
		}
		return true;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		txtName.Text = "";
		txtCode.Text = "";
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
				int isSizeandColor = 0;
				if (chksizeandcolor.Checked)
				{
					isSizeandColor = 1;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && CBOCollectionDAL.AddConfigurationValue(TableName, txtCode.Text, txtName.Text, LineItemID, FormTitle, isSizeandColor, ModUtlVariables.gObjUserInfo.UserID))
				{
					ReSetControls();
					Close();
				}
				DialogResult = DialogResult.OK;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				MessageBox.Show(ex2.Message);
				txtName.Focus();
			}
			else if (Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
			{
				MessageBox.Show(ex2.Message);
				txtCode.Focus();
			}
			else
			{
				if (Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
				{
					throw ex2;
				}
				txtName.Focus();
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmAddConfigValue_Load(object sender, EventArgs e)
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
		if (Operators.CompareString(TableName, "tblDefLineItems", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefLineItem.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			chksizeandcolor.Visible = true;
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("product_code_only");
			if (Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0)
			{
				chksizeandcolor.Visible = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefTemplate", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefTemplate.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefCalendarSeasons", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefCalendarSeason.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "cboProductGender", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefProductVariable4.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefProductValueAdditionBy", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefProductVariable5.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "cboProductLifeType", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefProdcutVariable3.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefCategory", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefCategory.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefDefects", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefSubCategory.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefProductGroups", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefProductGroups.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefAgeGroups", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductVariable1.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefPackagingCodes", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefProductVariable2.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefSizes", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefSizes.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "tblDefCombinitions", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefCombinitions.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		else if (Operators.CompareString(TableName, "cboTableCollection", TextCompare: false) == 0)
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefAquireType.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
		}
		checked
		{
			if ((Operators.CompareString(FormTitle, "Add Size", TextCompare: false) == 0) | (Operators.CompareString(FormTitle, "Add Combination", TextCompare: false) == 0))
			{
				txtCode.MaxLength = 3;
				txtCode.Validating += txtCode_Validating;
			}
			else if (Operators.CompareString(FormTitle, "Add Line Item", TextCompare: false) == 0)
			{
				txtCode.MaxLength = 2;
			}
			else if (Operators.CompareString(FormTitle, "Add Product Template", TextCompare: false) == 0)
			{
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()];
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Line Item ID] = " + Conversions.ToString(LineItemID));
				if (Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size Color"]))
				{
					txtCode.MaxLength = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("ProductTemplateCode")));
				}
				else if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
				{
					txtCode.MaxLength = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("variable_product_code_length")) - Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("ProductTemplateCode")));
				}
				else
				{
					txtCode.MaxLength = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("ProductTemplateCode")));
				}
			}
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Save();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtCode_Validating(object sender, CancelEventArgs e)
	{
		if (Operators.CompareString(FormTitle, "Add Line Item", TextCompare: false) != 0)
		{
			txtCode.Text = new string('0', checked(3 - txtCode.Text.Trim().Length)) + txtCode.Text;
		}
	}

	private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((Operators.CompareString(_FormTitle, "Add Size", TextCompare: false) == 0) | (Operators.CompareString(_FormTitle, "Add Combination", TextCompare: false) == 0))
		{
			if (!char.IsLetterOrDigit(e.KeyChar) & !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}
		else if (!char.IsLetterOrDigit(e.KeyChar) & !char.IsControl(e.KeyChar) & (e.KeyChar != ' '))
		{
			e.Handled = true;
		}
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
		if (Operators.CompareString(_FormTitle, "Add Line Item", TextCompare: false) == 0)
		{
			txtCode.Text = Strings.Mid(txtName.Text, 1, 2).ToUpper();
		}
		else if ((Operators.CompareString(_FormTitle, "Add Size", TextCompare: false) != 0) & (Operators.CompareString(_FormTitle, "Add Combination", TextCompare: false) != 0) & (Operators.CompareString(_FormTitle, "Add Product Template", TextCompare: false) != 0))
		{
			txtCode.Text = txtName.Text;
		}
	}

	public frmAddConfigValue()
	{
		base.Load += frmAddConfigValue_Load;
		__ENCAddToList(this);
		_LineItemID = 0;
		InitializeComponent();
	}

	private void txtName_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Operators.CompareString(TableName, "tblDefTemplate", TextCompare: false) == 0 && !((Strings.Asc(e.KeyChar) >= 45) | ((Strings.Asc(e.KeyChar) >= 97) & (Strings.Asc(e.KeyChar) <= 122)) | ((Strings.Asc(e.KeyChar) >= 64) & (Strings.Asc(e.KeyChar) <= 90))) && !(((Strings.Asc(e.KeyChar) >= 47) & (Strings.Asc(e.KeyChar) <= 58)) | (Strings.Asc(e.KeyChar) <= 8)))
			{
				e.KeyChar = '\0';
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
