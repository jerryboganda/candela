using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.HOWebService;
using Candela.My;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmInputRedemptionPassword : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtPinCode")]
	private TextBox _txtPinCode;

	[AccessedThroughProperty("lblPinCodeText")]
	private Label _lblPinCodeText;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblOverRide")]
	private LinkLabel _lblOverRide;

	[AccessedThroughProperty("lblChangePinCode")]
	private LinkLabel _lblChangePinCode;

	public bool IsPinCodeChanged;

	private string _PinCode;

	private string _Memberid;

	private string _CustomerPhoneMobile;

	private string _membershopid;

	private string _memberCode;

	private string _membername;

	private string _isValidPinCode;

	internal virtual TextBox txtPinCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPinCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPinCode = value;
		}
	}

	internal virtual Label lblPinCodeText
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPinCodeText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPinCodeText = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PictureBox1_Click;
			if (_PictureBox1 != null)
			{
				_PictureBox1.Click -= value2;
			}
			_PictureBox1 = value;
			if (_PictureBox1 != null)
			{
				_PictureBox1.Click += value2;
			}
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

	internal virtual Button btnClear
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.Click -= value2;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.Click += value2;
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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual LinkLabel lblOverRide
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOverRide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblOverRide_LinkClicked;
			if (_lblOverRide != null)
			{
				_lblOverRide.LinkClicked -= value2;
			}
			_lblOverRide = value;
			if (_lblOverRide != null)
			{
				_lblOverRide.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lblChangePinCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblChangePinCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblChangePinCode_LinkClicked;
			if (_lblChangePinCode != null)
			{
				_lblChangePinCode.LinkClicked -= value2;
			}
			_lblChangePinCode = value;
			if (_lblChangePinCode != null)
			{
				_lblChangePinCode.LinkClicked += value2;
			}
		}
	}

	public string PinCode
	{
		get
		{
			return _PinCode;
		}
		set
		{
			_PinCode = value;
		}
	}

	public string Memberid
	{
		get
		{
			return _Memberid;
		}
		set
		{
			_Memberid = value;
		}
	}

	public string CustomerPhoneMobile
	{
		get
		{
			return _CustomerPhoneMobile;
		}
		set
		{
			_CustomerPhoneMobile = value;
		}
	}

	public string Membershopid
	{
		get
		{
			return _membershopid;
		}
		set
		{
			_membershopid = value;
		}
	}

	public string MemberCode
	{
		get
		{
			return _memberCode;
		}
		set
		{
			_memberCode = value;
		}
	}

	public string Membername
	{
		get
		{
			return _membername;
		}
		set
		{
			_membername = value;
		}
	}

	public bool isValidPinCode
	{
		get
		{
			return Conversions.ToBoolean(_isValidPinCode);
		}
		set
		{
			_isValidPinCode = Conversions.ToString(value);
		}
	}

	public frmInputRedemptionPassword()
	{
		base.KeyDown += frmInputRedemptionPassword_KeyDown;
		base.Load += frmInputRedemptionPassword_Load;
		__ENCAddToList(this);
		IsPinCodeChanged = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmInputRedemptionPassword));
		this.txtPinCode = new System.Windows.Forms.TextBox();
		this.lblPinCodeText = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblOverRide = new System.Windows.Forms.LinkLabel();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblChangePinCode = new System.Windows.Forms.LinkLabel();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.txtPinCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtPinCode;
		System.Drawing.Point location = new System.Drawing.Point(3, -1);
		textBox.Location = location;
		this.txtPinCode.MaxLength = 4;
		this.txtPinCode.Name = "txtPinCode";
		this.txtPinCode.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtPinCode;
		System.Drawing.Size size = new System.Drawing.Size(192, 22);
		textBox2.Size = size;
		this.txtPinCode.TabIndex = 0;
		this.lblPinCodeText.AutoSize = true;
		this.lblPinCodeText.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPinCodeText.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Label label = this.lblPinCodeText;
		location = new System.Drawing.Point(7, 15);
		label.Location = location;
		this.lblPinCodeText.Name = "lblPinCodeText";
		System.Windows.Forms.Label label2 = this.lblPinCodeText;
		size = new System.Drawing.Size(339, 14);
		label2.Size = size;
		this.lblPinCodeText.TabIndex = 0;
		this.lblPinCodeText.Text = "Please enter your 4 digits Loyalty Club card's pin code";
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(0, -1);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(170, 95);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 2;
		this.PictureBox1.TabStop = false;
		this.btnOk.BackColor = System.Drawing.Color.Silver;
		this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(3, 66);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(59, 28);
		button2.Size = size;
		this.btnOk.TabIndex = 1;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = false;
		this.btnClear.BackColor = System.Drawing.Color.Silver;
		this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnClear;
		location = new System.Drawing.Point(69, 66);
		button3.Location = location;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button4 = this.btnClear;
		size = new System.Drawing.Size(59, 28);
		button4.Size = size;
		this.btnClear.TabIndex = 2;
		this.btnClear.Text = "Clear";
		this.btnClear.UseVisualStyleBackColor = false;
		this.btnCancel.BackColor = System.Drawing.Color.Silver;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(135, 66);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(59, 28);
		button6.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = false;
		this.Panel1.Controls.Add(this.lblChangePinCode);
		this.Panel1.Controls.Add(this.lblOverRide);
		this.Panel1.Controls.Add(this.txtPinCode);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnOk);
		this.Panel1.Controls.Add(this.btnClear);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(7, 37);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(198, 95);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.lblOverRide.AutoSize = true;
		this.lblOverRide.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblOverRide.LinkColor = System.Drawing.Color.White;
		System.Windows.Forms.LinkLabel linkLabel = this.lblOverRide;
		location = new System.Drawing.Point(3, 47);
		linkLabel.Location = location;
		this.lblOverRide.Name = "lblOverRide";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblOverRide;
		size = new System.Drawing.Size(110, 13);
		linkLabel2.Size = size;
		this.lblOverRide.TabIndex = 4;
		this.lblOverRide.TabStop = true;
		this.lblOverRide.Text = "Override Pin Code";
		this.Panel2.Controls.Add(this.PictureBox1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(208, 37);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(175, 96);
		panel4.Size = size;
		this.Panel2.TabIndex = 7;
		this.lblChangePinCode.AutoSize = true;
		this.lblChangePinCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblChangePinCode.LinkColor = System.Drawing.Color.White;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lblChangePinCode;
		location = new System.Drawing.Point(4, 28);
		linkLabel3.Location = location;
		this.lblChangePinCode.Name = "lblChangePinCode";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lblChangePinCode;
		size = new System.Drawing.Size(105, 13);
		linkLabel4.Size = size;
		this.lblChangePinCode.TabIndex = 5;
		this.lblChangePinCode.TabStop = true;
		this.lblChangePinCode.Text = "Change Pin Code";
		this.lblChangePinCode.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.SteelBlue;
		size = new System.Drawing.Size(383, 135);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.lblPinCodeText);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.KeyPreview = true;
		this.Name = "frmInputRedemptionPassword";
		this.Text = "frmInputRedemptionPassword";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		OK();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Cancel();
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		Clear();
	}

	private void OK()
	{
		try
		{
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
			{
				if (Operators.CompareString(txtPinCode.Text, GetPinCode(Conversions.ToInteger(Memberid), Conversions.ToInteger(Membershopid)), TextCompare: false) == 0)
				{
					_isValidPinCode = Conversions.ToString(Value: true);
					Close();
					return;
				}
				_isValidPinCode = Conversions.ToString(Value: false);
				MessageBox.Show("Your pin code is invalid", "Wrong Pin Code", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				txtPinCode.Text = "";
				txtPinCode.Focus();
				NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
				if (formSecurityControls["ChangePinCode"] != null)
				{
					lblChangePinCode.Visible = true;
					LinkLabel linkLabel = lblOverRide;
					Point location = new Point(3, 47);
					linkLabel.Location = location;
				}
				return;
			}
			try
			{
				Service service = new Service();
				string pinCode = service.GetPinCode(Conversions.ToInteger(Memberid), Conversions.ToInteger(Membershopid));
				if (Operators.CompareString(txtPinCode.Text, pinCode, TextCompare: false) == 0)
				{
					_isValidPinCode = Conversions.ToString(Value: true);
					Close();
					return;
				}
				_isValidPinCode = Conversions.ToString(Value: false);
				MessageBox.Show("Your pin code is invalid", "Wrong Pin Code", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				txtPinCode.Text = "";
				txtPinCode.Focus();
				NameValueCollection formSecurityControls2 = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
				if (formSecurityControls2["ChangePinCode"] != null)
				{
					lblChangePinCode.Visible = true;
					LinkLabel linkLabel2 = lblOverRide;
					Point location = new Point(3, 47);
					linkLabel2.Location = location;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Error While connecting to Server, either provided server connection is wrong or server/client or both are not connected with WAN", "Connection problem", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Cancel()
	{
		try
		{
			_isValidPinCode = Conversions.ToString(Value: false);
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Clear()
	{
		try
		{
			txtPinCode.Text = "";
			txtPinCode.Focus();
			lblChangePinCode.Visible = false;
			lblOverRide.Location = lblChangePinCode.Location;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void frmInputRedemptionPassword_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			OK();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Cancel();
		}
	}

	private void frmInputRedemptionPassword_Load(object sender, EventArgs e)
	{
		txtPinCode.Focus();
		lblChangePinCode.Visible = false;
		lblOverRide.Location = lblChangePinCode.Location;
	}

	private void lblOverRide_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			string memberid = Memberid;
			string membershopid = Membershopid;
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			if (formSecurityControls["OverridePinCode"] == null)
			{
				frmOverRidePinCode frmOverRidePinCode2 = new frmOverRidePinCode();
				ModUtlGlobalFunctions.ApplyStyleSheet(frmOverRidePinCode2, MyProject.Forms.frmOverRidePinCode.Name);
				frmOverRidePinCode2.StartPosition = FormStartPosition.CenterParent;
				frmOverRidePinCode2.ShowInTaskbar = false;
				frmOverRidePinCode2.Memberid = memberid;
				frmOverRidePinCode2.Membershopid = membershopid;
				frmOverRidePinCode2.PreviousPinCode = PinCode;
				frmOverRidePinCode2.Membername = Membername;
				frmOverRidePinCode2.CustomerPhoneMobile = CustomerPhoneMobile;
				frmOverRidePinCode2.MemberCode = MemberCode;
				frmOverRidePinCode2.ShowDialog();
				if (frmOverRidePinCode2.AllowOverRide)
				{
					_isValidPinCode = Conversions.ToString(Value: true);
					Close();
				}
				else
				{
					_isValidPinCode = Conversions.ToString(Value: false);
				}
				return;
			}
			try
			{
				if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
				{
					_isValidPinCode = Conversions.ToString(Value: true);
					Close();
				}
				else
				{
					_isValidPinCode = Conversions.ToString(Value: true);
					string nicNo = Conversions.ToString(Conversions.ToInteger(memberid + membershopid));
					string randomString = new CardActivationDAL().GetRandomString(nicNo);
					Service service = new Service();
					object obj = service.UpdatePinCode(Conversions.ToInteger(memberid), Conversions.ToInteger(membershopid), Membername, MemberCode, randomString, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, CustomerPhoneMobile, IsCallFromChangePinCode: false);
					Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				_isValidPinCode = Conversions.ToString(Value: true);
				Close();
				ProjectData.ClearProjectError();
			}
			_isValidPinCode = Conversions.ToString(Value: true);
			Close();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lblChangePinCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure to change Pin Code of selected customer?", MessageBoxDefaultButton.Button2) != DialogResult.Yes)
			{
				return;
			}
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
			{
				string nicNo = Conversions.ToString(Conversions.ToInteger(Memberid + Membershopid));
				string randomString = new CardActivationDAL().GetRandomString(nicNo);
				ChangePinCode(Conversions.ToInteger(Memberid), Conversions.ToInteger(Membershopid), randomString);
				ModUtlGlobalFunctions.ShowInformationMessage("Pin Code has been changed successfully");
				lblChangePinCode.Visible = false;
				lblOverRide.Location = lblChangePinCode.Location;
				IsPinCodeChanged = true;
				return;
			}
			try
			{
				string nicNo2 = Conversions.ToString(Conversions.ToInteger(Memberid + Membershopid));
				string randomString2 = new CardActivationDAL().GetRandomString(nicNo2);
				Service service = new Service();
				service.UpdatePinCode(Conversions.ToInteger(Memberid), Conversions.ToInteger(Membershopid), Membername, MemberCode, randomString2, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, CustomerPhoneMobile, IsCallFromChangePinCode: true);
				ModUtlGlobalFunctions.ShowInformationMessage("Pin Code has been changed successfully");
				IsPinCodeChanged = true;
				lblChangePinCode.Visible = false;
				lblOverRide.Location = lblChangePinCode.Location;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Error While connecting to Server, either provided server connection is wrong or server/client or both are not connected with WAN", "Connection problem", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool ChangePinCode(int MemberID, int ShopID, string PinCode)
	{
		bool result = default(bool);
		try
		{
			object membername = Membername;
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				object empty3 = string.Empty;
				empty2 = "update tblmemberinfo set card_pin_code='" + global::Utility.Utility.SymmetricEncryption.Encrypt(PinCode, "f") + "' where member_id=" + Conversions.ToString(MemberID) + " and shop_id=" + Conversions.ToString(ShopID) + "";
				using (SqlCommand sqlCommand = new SqlCommand(empty2))
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 9000;
					sqlCommand.Connection = sqlConnection;
					sqlCommand.Transaction = sqlTransaction;
					sqlCommand.ExecuteNonQuery();
				}
				empty3 = string.Empty;
				empty2 = "update tblmemberinfo set card_pin_code=''" + global::Utility.Utility.SymmetricEncryption.Encrypt(PinCode, "f") + "'' where member_id=" + Conversions.ToString(MemberID) + " and shop_id=" + Conversions.ToString(ShopID) + "";
				string cmdText = "Insert Into tblDatalogtemp (time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,shop_id) Values (GetDate(),'UPDATE','tblMemberInfo','" + empty2 + "',0,0,0)";
				using (SqlCommand sqlCommand2 = new SqlCommand(cmdText))
				{
					sqlCommand2.CommandType = CommandType.Text;
					sqlCommand2.CommandTimeout = 9000;
					sqlCommand2.Connection = sqlConnection;
					sqlCommand2.Transaction = sqlTransaction;
					sqlCommand2.ExecuteNonQuery();
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SendSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					SqlCommand sqlCommand3 = new SqlCommand("select sms_recipient,Send_SMS,isnull(SMS,'') as SMS,isnull(PhoneNumber,'') as PhoneNumber from tblSMSConfiguration where screen_name = 'sale & return' and mode = 'Change Pin Code' and send_sms=1", sqlConnection);
					sqlCommand3.CommandTimeout = 9000;
					sqlCommand3.Transaction = sqlTransaction;
					DataTable dataTable = new DataTable();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand3);
					sqlDataAdapter.Fill(dataTable);
					string empty4 = string.Empty;
					foreach (DataRow row in dataTable.Rows)
					{
						if ((Operators.CompareString(row["sms_recipient"].ToString(), "Customer", TextCompare: false) == 0) & (Operators.CompareString(CustomerPhoneMobile, "", TextCompare: false) != 0) & (Operators.CompareString(row["SMS"].ToString(), "", TextCompare: false) != 0))
						{
							empty2 = string.Empty;
							empty2 = "insert into tblsmslog(sms_number,sms_text,send_status) values('" + CustomerPhoneMobile + "','" + row["SMS"].ToString().Replace("?CustomerName?", Conversions.ToString(membername)).Replace("?NewPinCode?", PinCode)
								.Replace("?Customercode?", MemberCode)
								.Replace("?BranchName?", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName) + "',N'false')";
							using SqlCommand sqlCommand4 = new SqlCommand(empty2);
							sqlCommand4.CommandType = CommandType.Text;
							sqlCommand4.CommandTimeout = 9000;
							sqlCommand4.Connection = sqlConnection;
							sqlCommand4.Transaction = sqlTransaction;
							sqlCommand4.ExecuteNonQuery();
						}
						else if ((Operators.CompareString(row["sms_recipient"].ToString(), "Head Office", TextCompare: false) == 0) & (Operators.CompareString(row["SMS"].ToString(), "", TextCompare: false) != 0) & (Operators.CompareString(row["PhoneNumber"].ToString(), "", TextCompare: false) != 0))
						{
							empty2 = string.Empty;
							empty2 = "insert into tblsmslog(sms_number,sms_text,send_status) values('" + row["PhoneNumber"].ToString() + "','" + row["SMS"].ToString().Replace("?CustomerName?", Conversions.ToString(membername)).Replace("?NewPinCode?", PinCode)
								.Replace("?NewPinCode?", PinCode)
								.Replace("?Customercode?", MemberCode)
								.Replace("?BranchName?", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName) + "',N'false')";
							using SqlCommand sqlCommand5 = new SqlCommand(empty2);
							sqlCommand5.CommandType = CommandType.Text;
							sqlCommand5.CommandTimeout = 9000;
							sqlCommand5.Connection = sqlConnection;
							sqlCommand5.Transaction = sqlTransaction;
							sqlCommand5.ExecuteNonQuery();
						}
					}
				}
				sqlTransaction.Commit();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
			finally
			{
				sqlConnection.Close();
			}
			result = Conversions.ToBoolean("");
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string GetPinCode(int MemberID, int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			object empty3 = string.Empty;
			string text = "";
			SqlCommand sqlCommand = new SqlCommand("select Card_pin_code from tblmemberinfo where member_id=" + Conversions.ToString(MemberID) + " and shop_id=" + Conversions.ToString(ShopID) + "", sqlConnection);
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.Transaction = sqlTransaction;
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			string empty4 = string.Empty;
			if (dataTable != null)
			{
				text = Conversions.ToString(dataTable.Rows[0]["Card_pin_code"]);
			}
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}
}
