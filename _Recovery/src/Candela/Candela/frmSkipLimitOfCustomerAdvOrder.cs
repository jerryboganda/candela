using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSkipLimitOfCustomerAdvOrder : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ByPassPanel")]
	private GroupBox _ByPassPanel;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("btnOverrideMobileSecurity")]
	private Button _btnOverrideMobileSecurity;

	[AccessedThroughProperty("txtLoginPassword")]
	private TextBox _txtLoginPassword;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	private string _PinCode;

	private bool ApplySuperLogin;

	private string _isValidPinCode;

	private int _ByPassUserId;

	private string _ByPassUserPass;

	private int _ByPassUserGroupId;

	private NameValueCollection mobjControlList;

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

	[DebuggerNonUserCode]
	public frmSkipLimitOfCustomerAdvOrder()
	{
		base.Load += frmsLimitOfCustomerAdvOrder_Load;
		base.KeyDown += frmMobileSecurityCode_KeyDown;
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
		this.ByPassPanel = new System.Windows.Forms.GroupBox();
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.btnOverrideMobileSecurity = new System.Windows.Forms.Button();
		this.txtLoginPassword = new System.Windows.Forms.TextBox();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.ByPassPanel.SuspendLayout();
		this.SuspendLayout();
		this.ByPassPanel.Controls.Add(this.txtLoginID);
		this.ByPassPanel.Controls.Add(this.lblPassword);
		this.ByPassPanel.Controls.Add(this.btnOverrideMobileSecurity);
		this.ByPassPanel.Controls.Add(this.txtLoginPassword);
		this.ByPassPanel.Controls.Add(this.lblLoginID);
		this.ByPassPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ByPassPanel.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.GroupBox byPassPanel = this.ByPassPanel;
		System.Drawing.Point location = new System.Drawing.Point(3, 8);
		byPassPanel.Location = location;
		this.ByPassPanel.Name = "ByPassPanel";
		System.Windows.Forms.GroupBox byPassPanel2 = this.ByPassPanel;
		System.Drawing.Size size = new System.Drawing.Size(290, 119);
		byPassPanel2.Size = size;
		this.ByPassPanel.TabIndex = 1;
		this.ByPassPanel.TabStop = false;
		this.ByPassPanel.Text = "Super User Login";
		this.txtLoginID.BackColor = System.Drawing.Color.White;
		this.txtLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtLoginID;
		location = new System.Drawing.Point(111, 20);
		textBox.Location = location;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox2 = this.txtLoginID;
		size = new System.Drawing.Size(168, 22);
		textBox2.Size = size;
		this.txtLoginID.TabIndex = 1;
		this.lblPassword.BackColor = System.Drawing.Color.Transparent;
		this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPassword.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.lblPassword;
		location = new System.Drawing.Point(3, 55);
		label.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label2 = this.lblPassword;
		size = new System.Drawing.Size(79, 15);
		label2.Size = size;
		this.lblPassword.TabIndex = 2;
		this.lblPassword.Text = "Password";
		this.btnOverrideMobileSecurity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOverrideMobileSecurity.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button = this.btnOverrideMobileSecurity;
		location = new System.Drawing.Point(199, 83);
		button.Location = location;
		this.btnOverrideMobileSecurity.Name = "btnOverrideMobileSecurity";
		System.Windows.Forms.Button button2 = this.btnOverrideMobileSecurity;
		size = new System.Drawing.Size(80, 23);
		button2.Size = size;
		this.btnOverrideMobileSecurity.TabIndex = 4;
		this.btnOverrideMobileSecurity.Text = "OK";
		this.btnOverrideMobileSecurity.UseVisualStyleBackColor = true;
		this.txtLoginPassword.BackColor = System.Drawing.Color.White;
		this.txtLoginPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtLoginPassword;
		location = new System.Drawing.Point(111, 51);
		textBox3.Location = location;
		this.txtLoginPassword.Name = "txtLoginPassword";
		this.txtLoginPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtLoginPassword;
		size = new System.Drawing.Size(168, 22);
		textBox4.Size = size;
		this.txtLoginPassword.TabIndex = 3;
		this.lblLoginID.BackColor = System.Drawing.Color.Transparent;
		this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLoginID.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label3 = this.lblLoginID;
		location = new System.Drawing.Point(3, 24);
		label3.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label4 = this.lblLoginID;
		size = new System.Drawing.Size(90, 15);
		label4.Size = size;
		this.lblLoginID.TabIndex = 0;
		this.lblLoginID.Text = "User ID";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.SteelBlue;
		size = new System.Drawing.Size(295, 130);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.ByPassPanel);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSkipLimitOfCustomerAdvOrder";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "By Pass Advance Order limit";
		this.ByPassPanel.ResumeLayout(false);
		this.ByPassPanel.PerformLayout();
		this.ResumeLayout(false);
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
					ModUtlGlobalFunctions.ShowErrorMessage("User doesn't exist");
					txtLoginID.Focus();
					return;
				}
				ByPassUserPass = ModUtlGlobalFunctions.FetchPassword(Conversions.ToString(ByPassUserId));
				if (Operators.CompareString(txtLoginPassword.Text.ToString(), global::Utility.Utility.SymmetricEncryption.Decrypt(ByPassUserPass, "f"), TextCompare: false) != 0)
				{
					ByPassUserId = 0;
					ModUtlGlobalFunctions.ShowErrorMessage("Invalid Password.");
					txtLoginPassword.Focus();
					return;
				}
				ByPassUserGroupId = ModUtlGlobalFunctions.FetchUserGroupId(ByPassUserId);
				if (ModUtlGlobalFunctions.HasUserRights("frmSalesAndReturns", "btnAdvOrderSecOff", ByPassUserGroupId))
				{
					Close();
					return;
				}
				ByPassUserId = 0;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardNoRights"));
			}
			else if (txtLoginID.Text.Length == 0)
			{
				ByPassUserId = 0;
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCellAsCardEnterId"));
				txtLoginID.Focus();
			}
			else if (txtLoginPassword.Text.Length == 0)
			{
				ByPassUserId = 0;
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
			if (mobjControlList["btnAdvOrderSecOff"] == null)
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

	private void frmsLimitOfCustomerAdvOrder_Load(object sender, EventArgs e)
	{
		try
		{
			ByPassUserId = 0;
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
			if (e.KeyCode == Keys.Return)
			{
				btnByPassGo_Click(null, null);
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
