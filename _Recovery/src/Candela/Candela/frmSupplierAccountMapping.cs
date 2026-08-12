using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSupplierAccountMapping : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtSupplierBankAccount")]
	private uiCtrlGLAccount _txtSupplierBankAccount;

	[AccessedThroughProperty("lblSupplierBankAc")]
	private Label _lblSupplierBankAc;

	[AccessedThroughProperty("lblSupplierBank")]
	private Label _lblSupplierBank;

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

	internal virtual uiCtrlGLAccount txtSupplierBankAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSupplierBankAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSupplierBankAccount = value;
		}
	}

	internal virtual Label lblSupplierBankAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplierBankAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplierBankAc = value;
		}
	}

	internal virtual Label lblSupplierBank
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplierBank;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplierBank = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSupplierAccountMapping()
	{
		base.FormClosing += frmSupplierAccountMapping_FormClosing;
		base.Load += frmSupplierAccountMapping_Load;
		base.KeyDown += frmSupplierAccountMapping_KeyDown;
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
		this.txtSupplierBankAccount = new Candela.uiCtrlGLAccount();
		this.lblSupplierBank = new System.Windows.Forms.Label();
		this.lblSupplierBankAc = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(244, 32);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.Label1.TabIndex = 25;
		this.txtSupplierBankAccount.AccountNameLabel = this.lblSupplierBank;
		this.txtSupplierBankAccount.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj = this.txtSupplierBankAccount;
		location = new System.Drawing.Point(15, 49);
		obj.Location = location;
		this.txtSupplierBankAccount.Name = "txtSupplierBankAccount";
		this.txtSupplierBankAccount.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj2 = this.txtSupplierBankAccount;
		size = new System.Drawing.Size(129, 20);
		obj2.Size = size;
		this.txtSupplierBankAccount.TabIndex = 24;
		this.txtSupplierBankAccount.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblSupplierBank;
		location = new System.Drawing.Point(150, 49);
		label3.Location = location;
		this.lblSupplierBank.Name = "lblSupplierBank";
		System.Windows.Forms.Label label4 = this.lblSupplierBank;
		size = new System.Drawing.Size(189, 17);
		label4.Size = size;
		this.lblSupplierBank.TabIndex = 26;
		this.lblSupplierBank.Text = "Supplier Bank Account";
		System.Windows.Forms.Label label5 = this.lblSupplierBankAc;
		location = new System.Drawing.Point(12, 28);
		label5.Location = location;
		this.lblSupplierBankAc.Name = "lblSupplierBankAc";
		System.Windows.Forms.Label label6 = this.lblSupplierBankAc;
		size = new System.Drawing.Size(166, 17);
		label6.Size = size;
		this.lblSupplierBankAc.TabIndex = 23;
		this.lblSupplierBankAc.Text = "Supplier Payment Bank Account";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(348, 83);
		this.ClientSize = size;
		this.Controls.Add(this.lblSupplierBank);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtSupplierBankAccount);
		this.Controls.Add(this.lblSupplierBankAc);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSupplierAccountMapping";
		this.Tag = "frmSupplierAccountMapping";
		this.Text = "Supplier Account Mapping";
		this.ResumeLayout(false);
		this.PerformLayout();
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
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

	private void txtGLBank_GetGLAccount(uiCtrlGLAccount sender)
	{
		try
		{
			lblSupplierBank.Text = txtSupplierBankAccount.AccountNameLabel.Text;
			txtSupplierBankAccount.AccountNameLabel.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSupplierAccountMapping_KeyDown(object sender, KeyEventArgs e)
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
			ProjectData.ClearProjectError();
		}
	}

	private void frmSupplierAccountMapping_FormClosing(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
		Hide();
	}

	private void frmSupplierAccountMapping_Load(object sender, EventArgs e)
	{
		Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
	}
}
