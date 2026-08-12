using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMobileSecurityCode : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnOverride")]
	private Button _btnOverride;

	[AccessedThroughProperty("txtsecuritycode")]
	private TextBox _txtsecuritycode;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("txtLoginPassword")]
	private TextBox _txtLoginPassword;

	[AccessedThroughProperty("btnOverrideMobileSecurity")]
	private Button _btnOverrideMobileSecurity;

	[AccessedThroughProperty("ByPassPanel")]
	private GroupBox _ByPassPanel;

	private string _PinCode;

	private string _isValidPinCode;

	private string _MobileNumber;

	private int _ByPassUserId;

	private string _ByPassUserPass;

	private int _ByPassUserGroupId;

	private int _Mobile_Network;

	private NameValueCollection mobjControlList;

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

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

	internal virtual Button btnOverride
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOverride;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOverride_Click;
			if (_btnOverride != null)
			{
				_btnOverride.Click -= value2;
			}
			_btnOverride = value;
			if (_btnOverride != null)
			{
				_btnOverride.Click += value2;
			}
		}
	}

	internal virtual TextBox txtsecuritycode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtsecuritycode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtsecuritycode = value;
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

	internal virtual Label lblLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLoginID = value;
		}
	}

	internal virtual TextBox txtLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginID = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual TextBox txtLoginPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginPassword = value;
		}
	}

	internal virtual Button btnOverrideMobileSecurity
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOverrideMobileSecurity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnByPassGo_Click;
			if (_btnOverrideMobileSecurity != null)
			{
				_btnOverrideMobileSecurity.Click -= value2;
			}
			_btnOverrideMobileSecurity = value;
			if (_btnOverrideMobileSecurity != null)
			{
				_btnOverrideMobileSecurity.Click += value2;
			}
		}
	}

	internal virtual GroupBox ByPassPanel
	{
		[DebuggerNonUserCode]
		get
		{
			return _ByPassPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ByPassPanel = value;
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

	public string MobileNumber
	{
		get
		{
			return _MobileNumber;
		}
		set
		{
			_MobileNumber = value;
		}
	}

	public int ByPassUserId
	{
		get
		{
			return _ByPassUserId;
		}
		set
		{
			_ByPassUserId = value;
		}
	}

	public string ByPassUserPass
	{
		get
		{
			return _ByPassUserPass;
		}
		set
		{
			_ByPassUserPass = value;
		}
	}

	public int ByPassUserGroupId
	{
		get
		{
			return _ByPassUserGroupId;
		}
		set
		{
			_ByPassUserGroupId = value;
		}
	}

	public int Mobile_Network
	{
		get
		{
			return _ByPassUserGroupId;
		}
		set
		{
			_ByPassUserGroupId = value;
		}
	}

	public frmMobileSecurityCode()
	{
		base.KeyPress += frmMobileSecurityCode_KeyPress;
		base.KeyDown += frmMobileSecurityCode_KeyDown;
		base.Load += frmMobileSecurityCode_Load;
		__ENCAddToList(this);
		_Mobile_Network = 0;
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
		this.btnOK = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnOverride = new System.Windows.Forms.Button();
		this.txtsecuritycode = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtLoginPassword = new System.Windows.Forms.TextBox();
		this.btnOverrideMobileSecurity = new System.Windows.Forms.Button();
		this.ByPassPanel = new System.Windows.Forms.GroupBox();
		this.GroupBox1.SuspendLayout();
		this.ByPassPanel.SuspendLayout();
		this.SuspendLayout();
		this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button = this.btnOK;
		System.Drawing.Point location = new System.Drawing.Point(171, 50);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		System.Drawing.Size size = new System.Drawing.Size(70, 23);
		button2.Size = size;
		this.btnOK.TabIndex = 2;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnOverride);
		this.GroupBox1.Controls.Add(this.txtsecuritycode);
		this.GroupBox1.Controls.Add(this.btnOK);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupBox1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(2, 1);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(246, 83);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Mobile Security Code";
		this.btnOverride.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOverride.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button3 = this.btnOverride;
		location = new System.Drawing.Point(94, 50);
		button3.Location = location;
		this.btnOverride.Name = "btnOverride";
		System.Windows.Forms.Button button4 = this.btnOverride;
		size = new System.Drawing.Size(70, 23);
		button4.Size = size;
		this.btnOverride.TabIndex = 2;
		this.btnOverride.Text = "By Pass";
		this.btnOverride.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtsecuritycode;
		location = new System.Drawing.Point(95, 19);
		textBox.Location = location;
		this.txtsecuritycode.MaxLength = 4;
		this.txtsecuritycode.Name = "txtsecuritycode";
		this.txtsecuritycode.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtsecuritycode;
		size = new System.Drawing.Size(146, 20);
		textBox2.Size = size;
		this.txtsecuritycode.TabIndex = 1;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(3, 22);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(86, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Security Code";
		this.lblLoginID.BackColor = System.Drawing.Color.Transparent;
		this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLoginID.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label3 = this.lblLoginID;
		location = new System.Drawing.Point(3, 24);
		label3.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label4 = this.lblLoginID;
		size = new System.Drawing.Size(77, 15);
		label4.Size = size;
		this.lblLoginID.TabIndex = 0;
		this.lblLoginID.Text = "User ID";
		this.txtLoginID.BackColor = System.Drawing.Color.White;
		this.txtLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtLoginID;
		location = new System.Drawing.Point(95, 20);
		textBox3.Location = location;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox4 = this.txtLoginID;
		size = new System.Drawing.Size(145, 22);
		textBox4.Size = size;
		this.txtLoginID.TabIndex = 1;
		this.lblPassword.BackColor = System.Drawing.Color.Transparent;
		this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPassword.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label5 = this.lblPassword;
		location = new System.Drawing.Point(3, 55);
		label5.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label6 = this.lblPassword;
		size = new System.Drawing.Size(68, 15);
		label6.Size = size;
		this.lblPassword.TabIndex = 2;
		this.lblPassword.Text = "Password";
		this.txtLoginPassword.BackColor = System.Drawing.Color.White;
		this.txtLoginPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtLoginPassword;
		location = new System.Drawing.Point(95, 51);
		textBox5.Location = location;
		this.txtLoginPassword.Name = "txtLoginPassword";
		this.txtLoginPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox6 = this.txtLoginPassword;
		size = new System.Drawing.Size(145, 22);
		textBox6.Size = size;
		this.txtLoginPassword.TabIndex = 3;
		this.btnOverrideMobileSecurity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOverrideMobileSecurity.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button5 = this.btnOverrideMobileSecurity;
		location = new System.Drawing.Point(171, 78);
		button5.Location = location;
		this.btnOverrideMobileSecurity.Name = "btnOverrideMobileSecurity";
		System.Windows.Forms.Button button6 = this.btnOverrideMobileSecurity;
		size = new System.Drawing.Size(69, 23);
		button6.Size = size;
		this.btnOverrideMobileSecurity.TabIndex = 4;
		this.btnOverrideMobileSecurity.Text = "OK";
		this.btnOverrideMobileSecurity.UseVisualStyleBackColor = true;
		this.ByPassPanel.Controls.Add(this.txtLoginID);
		this.ByPassPanel.Controls.Add(this.lblPassword);
		this.ByPassPanel.Controls.Add(this.btnOverrideMobileSecurity);
		this.ByPassPanel.Controls.Add(this.txtLoginPassword);
		this.ByPassPanel.Controls.Add(this.lblLoginID);
		this.ByPassPanel.Enabled = false;
		this.ByPassPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ByPassPanel.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.GroupBox byPassPanel = this.ByPassPanel;
		location = new System.Drawing.Point(2, 85);
		byPassPanel.Location = location;
		this.ByPassPanel.Name = "ByPassPanel";
		System.Windows.Forms.GroupBox byPassPanel2 = this.ByPassPanel;
		size = new System.Drawing.Size(246, 108);
		byPassPanel2.Size = size;
		this.ByPassPanel.TabIndex = 0;
		this.ByPassPanel.TabStop = false;
		this.ByPassPanel.Text = "Super User Login";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.SteelBlue;
		size = new System.Drawing.Size(251, 195);
		this.ClientSize = size;
		this.Controls.Add(this.ByPassPanel);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.KeyPreview = true;
		this.Name = "frmMobileSecurityCode";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmMobileSecurityCode";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ByPassPanel.ResumeLayout(false);
		this.ByPassPanel.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["btnOverride"] == null)
			{
				btnOverride.Enabled = false;
			}
			else
			{
				btnOverride.Enabled = true;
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

	private bool ValidatePinCode()
	{
		bool result = default(bool);
		try
		{
			if (Operators.CompareString(txtsecuritycode.Text, PinCode, TextCompare: false) == 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			txtLoginID.Text = "";
			txtLoginPassword.Text = "";
			if (txtsecuritycode.Text.ToString().Length > 0)
			{
				if (ValidatePinCode())
				{
					ByPassUserId = 0;
					_isValidPinCode = Conversions.ToString(Value: true);
					Close();
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardInvalidPin"));
				}
			}
			else
			{
				_isValidPinCode = Conversions.ToString(Value: false);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardEnterPin"));
			}
			txtsecuritycode.Text = "";
			txtsecuritycode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnByPassGo_Click(object sender, EventArgs e)
	{
		try
		{
			if ((txtLoginID.Text.Length > 0 && txtLoginPassword.Text.Length > 0) ? true : false)
			{
				ByPassUserId = ModUtlGlobalFunctions.FetchUserId(txtLoginID.Text.Trim());
				if (ByPassUserId == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("User doesn't exists");
					txtLoginID.Focus();
					return;
				}
				ByPassUserPass = ModUtlGlobalFunctions.FetchPassword(Conversions.ToString(ByPassUserId));
				if (Operators.CompareString(txtLoginPassword.Text.ToString(), global::Utility.Utility.SymmetricEncryption.Decrypt(ByPassUserPass, "f"), TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Invalid Password.");
					txtLoginPassword.Focus();
					return;
				}
				ByPassUserGroupId = ModUtlGlobalFunctions.FetchUserGroupId(ByPassUserId);
				if (ModUtlGlobalFunctions.HasUserRights("frmSalesAndReturns", "btncellSecurityOff", ByPassUserGroupId))
				{
					_isValidPinCode = Conversions.ToString(Value: true);
					Close();
					return;
				}
				_isValidPinCode = Conversions.ToString(Value: false);
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardNoRights"));
				txtsecuritycode.Text = "";
				txtsecuritycode.Focus();
			}
			else if (txtLoginID.Text.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardEnterId"));
				txtLoginID.Focus();
			}
			else if (txtLoginPassword.Text.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardEnterPass"));
				txtLoginPassword.Focus();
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

	private bool HasRights()
	{
		try
		{
			if (mobjControlList["btncellSecurityOff"] == null)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnOverride_Click(object sender, EventArgs e)
	{
		try
		{
			txtsecuritycode.Text = "";
			ByPassPanel.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmMobileSecurityCode_Load(object sender, EventArgs e)
	{
		try
		{
			if (!MyProject.Computer.Network.IsAvailable)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardNetDown"));
				return;
			}
			ByPassPanel.Enabled = false;
			ByPassUserId = 0;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV2", TextCompare: false) != 0 && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
			{
				CallToBizSMS();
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

	private void frmMobileSecurityCode_KeyDown(object sender, KeyEventArgs e)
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

	private bool CallToBizSMS()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string[] array = new string[1];
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			if (MobileNumber.Length > 0)
			{
				empty = ModUtlGlobalFunctions.BuildMobileForBizSMS(MobileNumber);
				frmEmail frmEmail2 = new frmEmail();
				string nicNo = Strings.Right(empty, 4);
				PinCode = new CardActivationDAL().GetRandomString(nicNo);
				int num = 0;
				int num2 = 0;
				empty2 = "Pin Code to avail loyalty facility:" + PinCode;
				array[0] = empty;
				SMSLogDAL sMSLogDAL = new SMSLogDAL();
				string text = sMSLogDAL.SendAtPortedBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), array, empty2, Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")), NewSMSAPI: true, "English", Mobile_Network);
				if (!text.Contains("SMS Sent Successfully."))
				{
					if (text.Contains("Invalid Number"))
					{
						throw new Exception("Cell number you entered is not Correct");
					}
					if (text.Contains("Insufficent Balance"))
					{
						throw new Exception("Insufficient Credit in account for this SMS.");
					}
					if (text.Contains("Your Package Has Been Expire"))
					{
						throw new Exception("Either your SMS package has been expired or you have provided invalid user name or password");
					}
					if (text.Contains("Invalid Short Code"))
					{
						throw new Exception(" Brand name is not correctly mentioned at System Configuration > SMS/Webstore tab. Kindly correct it and try again ");
					}
					throw new Exception(text.ToString());
				}
				result = true;
				return result;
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	private void frmMobileSecurityCode_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar == '\r')
			{
				if (txtsecuritycode.Text.Trim().Length > 0)
				{
					btnOK_Click(null, null);
				}
				else if ((txtLoginID.Text.Trim().Length > 0 && txtLoginPassword.Text.Trim().Length != 0) ? true : false)
				{
					btnByPassGo_Click(null, null);
				}
				e.Handled = true;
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
