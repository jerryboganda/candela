using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSendEmail : Form, IGeneral
{
	private enum EnumGridEmail
	{
		Selected,
		CustomerName,
		CustomerType,
		EmailAddress
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSendMail")]
	private Button _btnSendMail;

	[AccessedThroughProperty("txtMessageBody")]
	private TextBox _txtMessageBody;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtEmailTo")]
	private TextBox _txtEmailTo;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lnkUsers")]
	private LinkLabel _lnkUsers;

	[AccessedThroughProperty("lnkVendors")]
	private LinkLabel _lnkVendors;

	[AccessedThroughProperty("lnkCustomer")]
	private LinkLabel _lnkCustomer;

	[AccessedThroughProperty("grpSelection")]
	private GroupBox _grpSelection;

	[AccessedThroughProperty("grdEmail")]
	private GridEX _grdEmail;

	[AccessedThroughProperty("btnSubmit")]
	private Button _btnSubmit;

	[AccessedThroughProperty("cancel")]
	private Button _cancel;

	private string txtFilepath;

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

	internal virtual Button btnSendMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSendMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSendMail_Click;
			if (_btnSendMail != null)
			{
				_btnSendMail.Click -= value2;
			}
			_btnSendMail = value;
			if (_btnSendMail != null)
			{
				_btnSendMail.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMessageBody
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessageBody;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMessageBody = value;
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

	internal virtual TextBox txtSubject
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubject = value;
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

	internal virtual TextBox txtEmailTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmailTo = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual LinkLabel lnkUsers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkUsers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkUsers_LinkClicked;
			if (_lnkUsers != null)
			{
				_lnkUsers.LinkClicked -= value2;
			}
			_lnkUsers = value;
			if (_lnkUsers != null)
			{
				_lnkUsers.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lnkVendors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkVendors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkVendors_LinkClicked;
			if (_lnkVendors != null)
			{
				_lnkVendors.LinkClicked -= value2;
			}
			_lnkVendors = value;
			if (_lnkVendors != null)
			{
				_lnkVendors.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lnkCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkCustomer_LinkClicked;
			if (_lnkCustomer != null)
			{
				_lnkCustomer.LinkClicked -= value2;
			}
			_lnkCustomer = value;
			if (_lnkCustomer != null)
			{
				_lnkCustomer.LinkClicked += value2;
			}
		}
	}

	internal virtual GroupBox grpSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSelection = value;
		}
	}

	internal virtual GridEX grdEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdEmail = value;
		}
	}

	internal virtual Button btnSubmit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSubmit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSubmit_Click;
			if (_btnSubmit != null)
			{
				_btnSubmit.Click -= value2;
			}
			_btnSubmit = value;
			if (_btnSubmit != null)
			{
				_btnSubmit.Click += value2;
			}
		}
	}

	internal virtual Button cancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _cancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cancel_Click;
			if (_cancel != null)
			{
				_cancel.Click -= value2;
			}
			_cancel = value;
			if (_cancel != null)
			{
				_cancel.Click += value2;
			}
		}
	}

	public frmSendEmail()
	{
		base.Load += frmSendEmail_Load;
		__ENCAddToList(this);
		txtFilepath = "";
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSendEmail));
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSendMail = new System.Windows.Forms.Button();
		this.txtMessageBody = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtEmailTo = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lnkUsers = new System.Windows.Forms.LinkLabel();
		this.lnkVendors = new System.Windows.Forms.LinkLabel();
		this.lnkCustomer = new System.Windows.Forms.LinkLabel();
		this.grpSelection = new System.Windows.Forms.GroupBox();
		this.grdEmail = new Janus.Windows.GridEX.GridEX();
		this.btnSubmit = new System.Windows.Forms.Button();
		this.cancel = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSelection.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnCancel);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.btnSendMail);
		this.GroupBox1.Controls.Add(this.txtMessageBody);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtSubject);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtEmailTo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(114, 12);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(313, 254);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "E-Mail Options";
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(232, 224);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnCancel.TabIndex = 7;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(6, 107);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Message:";
		System.Windows.Forms.Button button3 = this.btnSendMail;
		location = new System.Drawing.Point(151, 224);
		button3.Location = location;
		this.btnSendMail.Name = "btnSendMail";
		System.Windows.Forms.Button button4 = this.btnSendMail;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnSendMail.TabIndex = 6;
		this.btnSendMail.Text = "&Send Mail";
		this.btnSendMail.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMessageBody;
		location = new System.Drawing.Point(67, 104);
		textBox.Location = location;
		this.txtMessageBody.Multiline = true;
		this.txtMessageBody.Name = "txtMessageBody";
		System.Windows.Forms.TextBox textBox2 = this.txtMessageBody;
		size = new System.Drawing.Size(240, 114);
		textBox2.Size = size;
		this.txtMessageBody.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(6, 81);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(46, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Subject:";
		System.Windows.Forms.TextBox textBox3 = this.txtSubject;
		location = new System.Drawing.Point(67, 78);
		textBox3.Location = location;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox4 = this.txtSubject;
		size = new System.Drawing.Size(240, 20);
		textBox4.Size = size;
		this.txtSubject.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(6, 23);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label6.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "E-Mail To:";
		System.Windows.Forms.TextBox textBox5 = this.txtEmailTo;
		location = new System.Drawing.Point(67, 20);
		textBox5.Location = location;
		this.txtEmailTo.Multiline = true;
		this.txtEmailTo.Name = "txtEmailTo";
		System.Windows.Forms.TextBox textBox6 = this.txtEmailTo;
		size = new System.Drawing.Size(240, 52);
		textBox6.Size = size;
		this.txtEmailTo.TabIndex = 1;
		this.GroupBox2.Controls.Add(this.lnkUsers);
		this.GroupBox2.Controls.Add(this.lnkVendors);
		this.GroupBox2.Controls.Add(this.lnkCustomer);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(7, 12);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(101, 254);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Select for E-Mail";
		this.lnkUsers.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkUsers;
		location = new System.Drawing.Point(9, 91);
		linkLabel.Location = location;
		this.lnkUsers.Name = "lnkUsers";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkUsers;
		size = new System.Drawing.Size(34, 13);
		linkLabel2.Size = size;
		this.lnkUsers.TabIndex = 2;
		this.lnkUsers.TabStop = true;
		this.lnkUsers.Text = "Users";
		this.lnkVendors.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lnkVendors;
		location = new System.Drawing.Point(6, 59);
		linkLabel3.Location = location;
		this.lnkVendors.Name = "lnkVendors";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lnkVendors;
		size = new System.Drawing.Size(46, 13);
		linkLabel4.Size = size;
		this.lnkVendors.TabIndex = 1;
		this.lnkVendors.TabStop = true;
		this.lnkVendors.Text = "Vendors";
		this.lnkCustomer.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel5 = this.lnkCustomer;
		location = new System.Drawing.Point(6, 29);
		linkLabel5.Location = location;
		this.lnkCustomer.Name = "lnkCustomer";
		System.Windows.Forms.LinkLabel linkLabel6 = this.lnkCustomer;
		size = new System.Drawing.Size(56, 13);
		linkLabel6.Size = size;
		this.lnkCustomer.TabIndex = 0;
		this.lnkCustomer.TabStop = true;
		this.lnkCustomer.Text = "Customers";
		this.grpSelection.Controls.Add(this.cancel);
		this.grpSelection.Controls.Add(this.grdEmail);
		this.grpSelection.Controls.Add(this.btnSubmit);
		System.Windows.Forms.GroupBox groupBox5 = this.grpSelection;
		location = new System.Drawing.Point(7, 12);
		groupBox5.Location = location;
		this.grpSelection.Name = "grpSelection";
		System.Windows.Forms.GroupBox groupBox6 = this.grpSelection;
		size = new System.Drawing.Size(420, 254);
		groupBox6.Size = size;
		this.grpSelection.TabIndex = 8;
		this.grpSelection.TabStop = false;
		this.grpSelection.Text = "Select for E-Mail";
		this.grpSelection.Visible = false;
		gridEXLayout.LayoutString = resources.GetString("GridEXLayout1.LayoutString");
		this.grdEmail.DesignTimeLayout = gridEXLayout;
		this.grdEmail.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdEmail.EmptyRows = true;
		this.grdEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdEmail.GroupByBoxVisible = false;
		this.grdEmail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdEmail;
		location = new System.Drawing.Point(12, 19);
		gridEX.Location = location;
		this.grdEmail.Name = "grdEmail";
		this.grdEmail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdEmail;
		size = new System.Drawing.Size(399, 199);
		gridEX2.Size = size;
		this.grdEmail.TabIndex = 10;
		this.grdEmail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdEmail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button5 = this.btnSubmit;
		location = new System.Drawing.Point(336, 225);
		button5.Location = location;
		this.btnSubmit.Name = "btnSubmit";
		System.Windows.Forms.Button button6 = this.btnSubmit;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnSubmit.TabIndex = 11;
		this.btnSubmit.Text = "Submit";
		this.btnSubmit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.cancel;
		location = new System.Drawing.Point(255, 224);
		button7.Location = location;
		this.cancel.Name = "cancel";
		System.Windows.Forms.Button button8 = this.cancel;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.cancel.TabIndex = 12;
		this.cancel.Text = "Cancel";
		this.cancel.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnCancel;
		size = new System.Drawing.Size(430, 274);
		this.ClientSize = size;
		this.Controls.Add(this.grpSelection);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSendEmail";
		this.ShowInTaskbar = false;
		this.Text = "E-Mail";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpSelection.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdEmail).EndInit();
		this.ResumeLayout(false);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		ReSetControls();
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtEmailTo.Text = string.Empty;
			txtSubject.Text = string.Empty;
			txtMessageBody.Text = null;
			grpSelection.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdEmail.RootTable.Columns[0].Width = 20;
			grdEmail.RootTable.Columns[1].FormatString = "";
			grdEmail.RootTable.Columns[1].Width = 150;
			grdEmail.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdEmail.RootTable.Columns[2].Visible = false;
			grdEmail.RootTable.Columns[3].FormatString = "";
			grdEmail.RootTable.Columns[3].Width = 170;
			grdEmail.RootTable.Columns[3].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdEmail);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
		try
		{
			if (txtMessageBody.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMessageDescValidation"));
				txtMessageBody.Focus();
				result = false;
				return result;
			}
			if (txtMessageBody.Text.Trim().Length > 160)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLenSMSCntBeGreater"));
				txtMessageBody.Focus();
				result = false;
				return result;
			}
			if (txtEmailTo.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailvalidation"));
				txtEmailTo.Focus();
				result = false;
				return result;
			}
			if (txtSubject.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSubjectvalidation"));
				txtSubject.Focus();
				result = false;
				return result;
			}
			if (Operators.CompareString(global::Utility.Utility.MailSender, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageMailSender"));
				result = false;
				return result;
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls1(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls1
		this.ReSetControls1(Condition);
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

	public void GetRecords(int Condition = 0)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select Convert(bit,0) as selected, tbldefsuppliers.field_name as [Contact Name], 'Vendors' as [Contact Type], isnull(tblDefSuppliers.EMail, 'N/A') as [E Mail] from tblDefSuppliers ");
			stringBuilder.AppendLine(" union ");
			stringBuilder.AppendLine(" select Convert(bit,0),tblMemberInfo.member_name, 'Customers' as Type , isnull(tblMemberInfo.email, 'N/A') from tblMemberInfo ");
			stringBuilder.AppendLine(" union ");
			stringBuilder.AppendLine(" Select Convert(bit,0),TblSecurityUser.User_name, 'Users' as Type, isnull(TblSecurityUser.User_EMAIL,'N/A') from TblSecurityUser ");
			stringBuilder.AppendLine("Where 1 = 1 ");
			DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.TableName = "DTable";
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendLine(" ");
			switch (Condition)
			{
			case 0:
				stringBuilder2.AppendLine(" [Contact Type] = 'Customers'  ");
				break;
			case 1:
				stringBuilder2.AppendLine(" [Contact Type] = 'Vendors'  ");
				break;
			case 2:
				stringBuilder2.AppendLine(" [Contact Type] = 'Users' ");
				break;
			}
			grdEmail.DataSource = null;
			grdEmail.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, stringBuilder2.ToString());
			ApplyGridSettings();
			if (grdEmail.RecordCount > 0)
			{
				grpSelection.Visible = true;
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

	private void lnkCustomer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			GetRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lnkVendors_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			GetRecords(1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lnkUsers_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			GetRecords(2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSubmit_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = ((DataView)grdEmail.DataSource).ToTable("Email");
			if (grdEmail != null)
			{
				GridEXRow[] checkedRows = grdEmail.GetCheckedRows();
				string text = default(string);
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					if (((Operators.CompareString(gridEXRow.Cells[3].Text, "", TextCompare: false) != 0 && Operators.CompareString(gridEXRow.Cells[3].Text, "N/A", TextCompare: false) != 0) ? true : false) && Regex.IsMatch(gridEXRow.Cells[3].Text, "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$"))
					{
						text = text + gridEXRow.Cells[3].Text + ";";
					}
				}
				txtEmailTo.Text = text + txtEmailTo.Text;
			}
			grpSelection.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSendEmail_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			MaximizeBox = false;
			MinimizeBox = false;
			CancelButton = btnCancel;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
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

	private void btnSendMail_Click(object sender, EventArgs e)
	{
		try
		{
			object systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ReportExportPathforEmail");
			if (Operators.ConditionalCompareObjectEqual(systemConfigurationValue, "", TextCompare: false))
			{
				txtFilepath = "C:\\Report.xls";
			}
			else
			{
				txtFilepath = Conversions.ToString(Operators.AddObject(Operators.AddObject("", systemConfigurationValue), "Report.xls"));
			}
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssuranceSendEmail"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					global::Utility.Utility.SendMail(global::Utility.Utility.MailSender, "", txtEmailTo.Text, txtSubject.Text, txtMessageBody.Text, Conversions.ToString(Interaction.IIf(txtFilepath.Length > 0, txtFilepath, "")), IS_HTMLFormat: false);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailSentSucc"));
					Close();
					ReSetControls();
				}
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

	private void cancel_Click(object sender, EventArgs e)
	{
		grpSelection.Visible = false;
	}
}
