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
public class frmAddSupplier : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("pnlGLAccount")]
	private Panel _pnlGLAccount;

	[AccessedThroughProperty("txtGLAccount")]
	private uiCtrlGLAccount _txtGLAccount;

	[AccessedThroughProperty("lblGLAccount")]
	private Label _lblGLAccount;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	private NameValueCollection mobjControlList;

	private Supplier mobjModel;

	private int intPkId;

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
			_txtCode = value;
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

	internal virtual Panel pnlGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlGLAccount = value;
		}
	}

	internal virtual uiCtrlGLAccount txtGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLAccount = value;
		}
	}

	internal virtual Label lblGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLAccount = value;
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
			EventHandler value2 = btnSave_Click;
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

	[DebuggerNonUserCode]
	public frmAddSupplier()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmCalendarSeason_Load;
		base.Activated += frmCalendarSeason_Activated;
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
		this.lblCode = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.pnlGLAccount = new System.Windows.Forms.Panel();
		this.txtGLAccount = new Candela.uiCtrlGLAccount();
		this.lblGLAccount = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.pnlGLAccount.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Label label = this.lblCode;
		System.Drawing.Point location = new System.Drawing.Point(5, 34);
		label.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label2 = this.lblCode;
		System.Drawing.Size size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblCode.TabIndex = 2;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox = this.txtCode;
		location = new System.Drawing.Point(112, 34);
		textBox.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox2 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtCode.TabIndex = 3;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(112, 7);
		textBox3.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtName.TabIndex = 1;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblName;
		location = new System.Drawing.Point(5, 7);
		label3.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label4 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		this.pnlGLAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlGLAccount.Controls.Add(this.txtGLAccount);
		this.pnlGLAccount.Controls.Add(this.lblGLAccount);
		System.Windows.Forms.Panel panel = this.pnlGLAccount;
		location = new System.Drawing.Point(8, 60);
		panel.Location = location;
		this.pnlGLAccount.Name = "pnlGLAccount";
		System.Windows.Forms.Panel panel2 = this.pnlGLAccount;
		size = new System.Drawing.Size(316, 28);
		panel2.Size = size;
		this.pnlGLAccount.TabIndex = 4;
		this.txtGLAccount.AccountNameLabel = null;
		this.txtGLAccount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.txtGLAccount.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj = this.txtGLAccount;
		location = new System.Drawing.Point(103, 3);
		obj.Location = location;
		this.txtGLAccount.Name = "txtGLAccount";
		this.txtGLAccount.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj2 = this.txtGLAccount;
		size = new System.Drawing.Size(208, 20);
		obj2.Size = size;
		this.txtGLAccount.TabIndex = 1;
		this.txtGLAccount.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblGLAccount;
		location = new System.Drawing.Point(3, 6);
		label5.Location = location;
		this.lblGLAccount.Name = "lblGLAccount";
		System.Windows.Forms.Label label6 = this.lblGLAccount;
		size = new System.Drawing.Size(93, 15);
		label6.Size = size;
		this.lblGLAccount.TabIndex = 0;
		this.lblGLAccount.Text = "GL Account";
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(276, 94);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 6;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(222, 94);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.txtName);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.lblName);
		this.Panel1.Controls.Add(this.pnlGLAccount);
		this.Panel1.Controls.Add(this.txtCode);
		this.Panel1.Controls.Add(this.lblCode);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(3, 3);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(331, 147);
		panel4.Size = size;
		this.Panel1.TabIndex = 7;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnExit;
		size = new System.Drawing.Size(337, 152);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.Name = "frmAddSupplier";
		this.Text = "Add Supplier";
		this.pnlGLAccount.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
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

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
				{
					pnlGLAccount.Enabled = false;
				}
				else
				{
					pnlGLAccount.Enabled = true;
				}
			}
			else
			{
				pnlGLAccount.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			if (pnlGLAccount.Enabled)
			{
				txtGLAccount.txtACCode.Text = string.Empty;
				txtGLAccount.GLAccountID = 0;
			}
			txtName.Focus();
			SetConfigurationBaseSetting();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) != 0)
			{
				pnlGLAccount.Visible = false;
			}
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtCode.Focus();
					return false;
				}
				if ((pnlGLAccount.Visible & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.Tag, "IsRequired", TextCompare: false) == 0)) && !Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.txtACCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
					txtGLAccount.txtACCode.Focus();
					return false;
				}
			}
			FillModel();
			new SupplierDAL().IsValidateForSave(mobjModel);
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

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new Supplier();
			Supplier supplier = mobjModel;
			supplier.SupplierID = intPkId;
			supplier.SupplierName = txtName.Text.Trim();
			supplier.SupplierCode = txtCode.Text.Trim();
			supplier.ContactPerson = string.Empty;
			supplier.Address = string.Empty;
			supplier.SupplierCity = new City();
			supplier.SupplierCity.CityName = string.Empty;
			supplier.OpeningBalance = 0.0;
			Supplier supplier2 = supplier;
			DateTime openingDate = new DateTime(CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Year, CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Month, CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Day, 23, 59, 0);
			supplier2.OpeningDate = openingDate;
			supplier.Phone1 = string.Empty;
			supplier.Phone2 = string.Empty;
			supplier.Mobile = string.Empty;
			supplier.EMail = string.Empty;
			supplier.Fax = string.Empty;
			supplier.SupplierNTN = string.Empty;
			supplier.Comments = string.Empty;
			supplier.SupplierGLAccount = new GLAccount();
			supplier.SupplierGLAccount.ID = txtGLAccount.GLAccountID;
			supplier.SupplierGLAccount.Code = txtGLAccount.txtACCode.Text.Trim();
			supplier.ThirdPartyIntg = "";
			supplier.GST_Reg_No = "";
			supplier.Company_Name = "";
			supplier.Supp_Region = 0;
			supplier.Buss_Reg_No = "";
			supplier.Lead_Time = "";
			supplier.Credit_limit = 0m;
			supplier.MOA = 0m;
			supplier.Terms = "";
			supplier.Remarks = "";
			supplier.Return_Policy = "";
			supplier.Is_Sub_Supp = false;
			supplier.Cmb_Po_To_Main = false;
			supplier.main_supp = 0;
			supplier.AdvanceTaxGLAccount = new GLAccount();
			supplier.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			supplier.ActivityLog.ScreenTitle = Text;
			supplier.ActivityLog.LogGroup = "Definition";
			supplier.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			supplier = null;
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
				if (dialogResult == DialogResult.Yes && new SupplierDAL().Add(mobjModel))
				{
					ModUtlGlobalFunctions.AddSupplierListToHashTable();
					ModUtlGlobalFunctions.AddGLAccountListToHashTable();
					ReSetControls();
					DialogResult = DialogResult.OK;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtName.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					txtName.Focus();
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtCode.Focus();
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

	private void frmCalendarSeason_Load(object sender, EventArgs e)
	{
		try
		{
			SetConfigurationBaseSetting();
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmDefSupplier.Name);
			if (formSecurityControls["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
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
			SetButtonImages();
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

	private void frmCalendarSeason_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.Focus();
					Save();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
		if (txtCode.Text.Trim().Length == 0)
		{
			txtCode.Text = txtName.Text.Trim();
		}
	}
}
