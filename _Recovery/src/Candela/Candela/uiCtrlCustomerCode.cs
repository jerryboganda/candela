using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlCustomerCode : UserControl
{
	public enum CardsFromat
	{
		NewCards,
		OldCards
	}

	public delegate void KeyDownEventHandler(object sender, KeyEventArgs e);

	public delegate void Customer(uiCtrlCustomerCode sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtCustomerCode")]
	private MaskedTextBox _txtCustomerCode;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnAddCustomer")]
	private Button _btnAddCustomer;

	[AccessedThroughProperty("CustomerCardSecurityTimer")]
	private Timer _CustomerCardSecurityTimer;

	private string strMemberCode;

	private string strMemberSecurityCode;

	private string txtMemberSecurityCode;

	private string strMemberShipCardCode;

	private int intKeyCounter;

	private frmCustomerHelp frm;

	private CardsFromat _ScanningMode;

	private bool _HelpKeyPressed;

	private bool _EnableSecurity;

	private bool _ValidateByIds;

	private bool _ShowTerminatedCustomers;

	private bool _ApplyCustomerTypeSecurity;

	private string _AlternateRedCardNumber;

	private string strRedCardPostfix;

	private bool _CustomerCardSecurityFlag;

	private Stopwatch _CustomerCardSecurityTimeSpanned;

	private long _CustomerCardSecurityTimeOut;

	private bool _EnableCustomerCardSecurity;

	private int _keyNo;

	private double MAKCutomerDiscount;

	private string _text;

	private string _Tag;

	private int _CustomerID;

	private string _CustomerName;

	private string _CustomerAddress;

	private long _CustomerCreditLimit;

	private bool _ShowOnlyCreditCustomers;

	private double _DiscountPercentage;

	private string _MobilePhone;

	private bool _IsShopUser;

	private int _CustomerTypeID;

	private bool _isCreditAllow;

	private bool _HaveEndDate;

	private decimal _Card_Cash_Discount;

	private decimal _Card_Points;

	private decimal _One_Point_Value;

	private string _Pin_Code;

	private int _Min_PointFor_Redemption;

	private bool _Card_Status;

	private string _Alternate_Card_No;

	private bool _Allow_CreditSale_On_AllShops;

	private DateTime _ExpiryDate;

	private string _NTNNO;

	private string _NICNO;

	private string _customerEmailAddress;

	private int _FilterByShopID;

	private int _SelectedCustomerShopID;

	private bool _ShowAddCustomer;

	private bool _IsHomeDelivery;

	private int _Mobile_Network;

	internal virtual MaskedTextBox txtCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtCustomerCode_Validating;
			PreviewKeyDownEventHandler value3 = txtCustomerCode_PreviewKeyDown;
			EventHandler value4 = txtCustomerCode_Resize;
			KeyPressEventHandler value5 = txtCustomerCode_KeyPress;
			KeyEventHandler value6 = txtCustomerCode_KeyDown;
			if (_txtCustomerCode != null)
			{
				_txtCustomerCode.Validating -= value2;
				_txtCustomerCode.PreviewKeyDown -= value3;
				_txtCustomerCode.Resize -= value4;
				_txtCustomerCode.KeyPress -= value5;
				_txtCustomerCode.KeyDown -= value6;
			}
			_txtCustomerCode = value;
			if (_txtCustomerCode != null)
			{
				_txtCustomerCode.Validating += value2;
				_txtCustomerCode.PreviewKeyDown += value3;
				_txtCustomerCode.Resize += value4;
				_txtCustomerCode.KeyPress += value5;
				_txtCustomerCode.KeyDown += value6;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnAddCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddCustomer_Click;
			if (_btnAddCustomer != null)
			{
				_btnAddCustomer.Click -= value2;
			}
			_btnAddCustomer = value;
			if (_btnAddCustomer != null)
			{
				_btnAddCustomer.Click += value2;
			}
		}
	}

	internal virtual Timer CustomerCardSecurityTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _CustomerCardSecurityTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CustomerCardSecurityTimer_Tick;
			if (_CustomerCardSecurityTimer != null)
			{
				_CustomerCardSecurityTimer.Tick -= value2;
			}
			_CustomerCardSecurityTimer = value;
			if (_CustomerCardSecurityTimer != null)
			{
				_CustomerCardSecurityTimer.Tick += value2;
			}
		}
	}

	public double MAKCustomer_discount
	{
		get
		{
			return MAKCutomerDiscount;
		}
		set
		{
			MAKCutomerDiscount = value;
		}
	}

	public CardsFromat ScanningMode
	{
		get
		{
			return _ScanningMode;
		}
		set
		{
			switch (value)
			{
			case CardsFromat.OldCards:
				txtCustomerCode.BackColor = Color.White;
				break;
			case CardsFromat.NewCards:
				txtCustomerCode.BackColor = Color.White;
				try
				{
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				break;
			}
			_ScanningMode = value;
		}
	}

	public bool HelpKeyPressed
	{
		get
		{
			return _HelpKeyPressed;
		}
		set
		{
			_HelpKeyPressed = value;
		}
	}

	public bool EnableSecurity
	{
		get
		{
			return _EnableSecurity;
		}
		set
		{
			_EnableSecurity = value;
		}
	}

	public bool ValidateByIds
	{
		get
		{
			return _ValidateByIds;
		}
		set
		{
			_ValidateByIds = value;
		}
	}

	public bool ShowTerminatedCustomers
	{
		get
		{
			return _ShowTerminatedCustomers;
		}
		set
		{
			_ShowTerminatedCustomers = value;
		}
	}

	public bool ApplyCustomerTypeSecurity
	{
		get
		{
			return _ApplyCustomerTypeSecurity;
		}
		set
		{
			_ApplyCustomerTypeSecurity = value;
		}
	}

	public bool EnableCustomerCardSecurity
	{
		get
		{
			return _EnableCustomerCardSecurity;
		}
		set
		{
			_EnableCustomerCardSecurity = value;
		}
	}

	public override string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
			txtCustomerCode.Text = value;
		}
	}

	public new string Tag
	{
		get
		{
			return _Tag;
		}
		set
		{
			_Tag = value;
			txtCustomerCode.Tag = value;
		}
	}

	public int CustomerID
	{
		get
		{
			return _CustomerID;
		}
		set
		{
			_CustomerID = value;
		}
	}

	public string CustomerName
	{
		get
		{
			return _CustomerName;
		}
		set
		{
			_CustomerName = value;
		}
	}

	public string CustomerAddress
	{
		get
		{
			return _CustomerAddress;
		}
		set
		{
			_CustomerAddress = value;
		}
	}

	public long CustomerCreditLimit
	{
		get
		{
			return _CustomerCreditLimit;
		}
		set
		{
			_CustomerCreditLimit = value;
		}
	}

	public bool ShowOnlyCreditCustomers
	{
		get
		{
			return _ShowOnlyCreditCustomers;
		}
		set
		{
			_ShowOnlyCreditCustomers = value;
		}
	}

	public double DiscountPercentage
	{
		get
		{
			return _DiscountPercentage;
		}
		set
		{
			_DiscountPercentage = value;
		}
	}

	public string MobilePhone
	{
		get
		{
			return _MobilePhone;
		}
		set
		{
			_MobilePhone = value;
		}
	}

	public bool IsShopUser
	{
		get
		{
			return _IsShopUser;
		}
		set
		{
			_IsShopUser = value;
			btnAddCustomer.Enabled = value;
			try
			{
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if (Operators.CompareString(left, "1", TextCompare: false) == 0)
				{
					btnAddCustomer.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public int CustomerTypeID
	{
		get
		{
			return _CustomerTypeID;
		}
		set
		{
			_CustomerTypeID = value;
		}
	}

	public bool isCreditAllow
	{
		get
		{
			return _isCreditAllow;
		}
		set
		{
			_isCreditAllow = value;
		}
	}

	public bool HaveEndDate
	{
		get
		{
			return _HaveEndDate;
		}
		set
		{
			_HaveEndDate = value;
		}
	}

	public decimal Card_Cash_Discount
	{
		get
		{
			return _Card_Cash_Discount;
		}
		set
		{
			_Card_Cash_Discount = value;
		}
	}

	public decimal Card_Points
	{
		get
		{
			return _Card_Points;
		}
		set
		{
			_Card_Points = value;
		}
	}

	public decimal One_Point_Value
	{
		get
		{
			return _One_Point_Value;
		}
		set
		{
			_One_Point_Value = value;
		}
	}

	public string Pin_Code
	{
		get
		{
			return _Pin_Code;
		}
		set
		{
			_Pin_Code = value;
		}
	}

	public int Min_PointFor_Redemption
	{
		get
		{
			return _Min_PointFor_Redemption;
		}
		set
		{
			_Min_PointFor_Redemption = value;
		}
	}

	public bool Card_Status
	{
		get
		{
			return _Card_Status;
		}
		set
		{
			_Card_Status = value;
		}
	}

	public string Alternate_Card_No
	{
		get
		{
			return _Alternate_Card_No;
		}
		set
		{
			_Alternate_Card_No = value;
		}
	}

	public string Allow_CreditSale_On_AllShops
	{
		get
		{
			return Conversions.ToString(_Allow_CreditSale_On_AllShops);
		}
		set
		{
			_Allow_CreditSale_On_AllShops = Conversions.ToBoolean(value);
		}
	}

	public DateTime ExpiryDate
	{
		get
		{
			return _ExpiryDate;
		}
		set
		{
			_ExpiryDate = value;
		}
	}

	public string NTNNO
	{
		get
		{
			return _NTNNO;
		}
		set
		{
			_NTNNO = value;
		}
	}

	public string NICNO
	{
		get
		{
			return _NICNO;
		}
		set
		{
			_NICNO = value;
		}
	}

	public string customerEmailAddress
	{
		get
		{
			return _customerEmailAddress;
		}
		set
		{
			_customerEmailAddress = value;
		}
	}

	public int FilterByShopID
	{
		get
		{
			return _FilterByShopID;
		}
		set
		{
			_FilterByShopID = value;
		}
	}

	public int SelectedCustomerShopID
	{
		get
		{
			return _SelectedCustomerShopID;
		}
		set
		{
			_SelectedCustomerShopID = value;
		}
	}

	public bool ShowAddCustomer
	{
		get
		{
			return _ShowAddCustomer;
		}
		set
		{
			_ShowAddCustomer = value;
			btnAddCustomer.Visible = value;
			btnHelp.Visible = !value;
		}
	}

	public bool IsHomeDelivery
	{
		get
		{
			return _IsHomeDelivery;
		}
		set
		{
			_IsHomeDelivery = value;
		}
	}

	public int Mobile_Network
	{
		get
		{
			return _Mobile_Network;
		}
		set
		{
			_Mobile_Network = value;
		}
	}

	[method: DebuggerNonUserCode]
	public new event KeyDownEventHandler KeyDown;

	[method: DebuggerNonUserCode]
	public event Customer GetCustomer;

	public uiCtrlCustomerCode()
	{
		base.KeyDown += txtCustomerCode_KeyDown;
		base.Load += uiCtrlCustomerCode_Load;
		__ENCAddToList(this);
		intKeyCounter = 0;
		frm = new frmCustomerHelp();
		_ScanningMode = CardsFromat.OldCards;
		_HelpKeyPressed = false;
		_EnableSecurity = false;
		_ValidateByIds = false;
		_ShowTerminatedCustomers = true;
		_ApplyCustomerTypeSecurity = false;
		_AlternateRedCardNumber = string.Empty;
		strRedCardPostfix = "-R0E0D?";
		_CustomerCardSecurityFlag = true;
		_CustomerCardSecurityTimeSpanned = new Stopwatch();
		_CustomerCardSecurityTimeOut = 50L;
		_EnableCustomerCardSecurity = false;
		_keyNo = 1;
		_text = string.Empty;
		_IsShopUser = false;
		_ShowAddCustomer = false;
		_IsHomeDelivery = false;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlCustomerCode));
		this.txtCustomerCode = new System.Windows.Forms.MaskedTextBox();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnAddCustomer = new System.Windows.Forms.Button();
		this.CustomerCardSecurityTimer = new System.Windows.Forms.Timer(this.components);
		this.SuspendLayout();
		this.txtCustomerCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtCustomerCode;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		maskedTextBox.Location = location;
		this.txtCustomerCode.Name = "txtCustomerCode";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtCustomerCode;
		System.Drawing.Size size = new System.Drawing.Size(58, 20);
		maskedTextBox2.Size = size;
		this.txtCustomerCode.TabIndex = 12;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(59, 0);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 14;
		this.btnHelp.TabStop = false;
		this.btnHelp.Tag = "HideText";
		this.btnHelp.Text = " F";
		this.btnHelp.UseVisualStyleBackColor = true;
		this.btnAddCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddCustomer.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddCustomer.BackgroundImage");
		this.btnAddCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddCustomer.ImageKey = "Help.ico";
		System.Windows.Forms.Button button3 = this.btnAddCustomer;
		location = new System.Drawing.Point(59, 0);
		button3.Location = location;
		this.btnAddCustomer.Name = "btnAddCustomer";
		System.Windows.Forms.Button button4 = this.btnAddCustomer;
		size = new System.Drawing.Size(20, 20);
		button4.Size = size;
		this.btnAddCustomer.TabIndex = 16;
		this.btnAddCustomer.TabStop = false;
		this.btnAddCustomer.Tag = "HideText";
		this.btnAddCustomer.Text = " F";
		this.btnAddCustomer.UseVisualStyleBackColor = true;
		this.btnAddCustomer.Visible = false;
		this.CustomerCardSecurityTimer.Interval = 1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.btnAddCustomer);
		this.Controls.Add(this.txtCustomerCode);
		this.Controls.Add(this.btnHelp);
		this.Name = "uiCtrlCustomerCode";
		size = new System.Drawing.Size(80, 20);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ShowHelp()
	{
		checked
		{
			try
			{
				string text = "";
				ModUtlGlobalFunctions.ApplyStyleSheet(frm, frm.Name);
				frm.FilterByShopID = _FilterByShopID;
				frm.ShowOnlyCreditCustomers = _ShowOnlyCreditCustomers;
				frm.IsHomeDelivery = _IsHomeDelivery;
				frm.ApplySecurity = ApplyCustomerTypeSecurity;
				frm.ShowDialog();
				if (frm.Tag == null || ((GridEXRow)frm.Tag).Cells[0].Value == null || 1 == 0)
				{
					return;
				}
				Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(((GridEXRow)frm.Tag).Cells[2].Value)), "", RuntimeHelpers.GetObjectValue(((GridEXRow)frm.Tag).Cells[2].Value)));
				CustomerID = Conversions.ToInteger(((GridEXRow)frm.Tag).Cells[0].Value);
				CustomerName = Conversions.ToString(((GridEXRow)frm.Tag).Cells[3].Value);
				CustomerCreditLimit = (long)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[5].Value.ToString()));
				SelectedCustomerShopID = Conversions.ToInteger(((GridEXRow)frm.Tag).Cells[1].Value);
				isCreditAllow = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(((GridEXRow)frm.Tag).Cells[6].Value.ToString(), "", TextCompare: false) == 0, false, ((GridEXRow)frm.Tag).Cells[6].Value.ToString()));
				DiscountPercentage = Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[7].Value.ToString());
				CustomerTypeID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[9].Value.ToString()));
				_MobilePhone = ((GridEXRow)frm.Tag).Cells["Phone Mobile"].Value.ToString();
				customerEmailAddress = Conversions.ToString(((GridEXRow)frm.Tag).Cells[27].Value);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(((GridEXRow)frm.Tag).Cells[10].Value)))
				{
					if (Operators.ConditionalCompareObjectGreaterEqual(((GridEXRow)frm.Tag).Cells[10].Value, CBOCollectionDAL.GetServerDate(), TextCompare: false))
					{
						HaveEndDate = false;
					}
					else
					{
						HaveEndDate = true;
					}
				}
				else
				{
					HaveEndDate = false;
				}
				ExpiryDate = Conversions.ToDate(((GridEXRow)frm.Tag).Cells[25].Value);
				NTNNO = Conversions.ToString(((GridEXRow)frm.Tag).Cells["NTN #"].Value);
				NICNO = Conversions.ToString(((GridEXRow)frm.Tag).Cells["Customer CNIC"].Value);
				CustomerAddress = ((GridEXRow)frm.Tag).Cells[20].Value.ToString();
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					Card_Cash_Discount = new decimal(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[11].Value.ToString()));
					Card_Points = new decimal(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[12].Value.ToString()));
					One_Point_Value = new decimal(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[13].Value.ToString()));
					Pin_Code = global::Utility.Utility.SymmetricEncryption.Decrypt(((GridEXRow)frm.Tag).Cells["Pin Code"].Value.ToString(), "f");
					Min_PointFor_Redemption = Conversions.ToInteger(((GridEXRow)frm.Tag).Cells[15].Value.ToString());
					Card_Status = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[16].Value.ToString());
					Alternate_Card_No = ((GridEXRow)frm.Tag).Cells[17].Value.ToString();
				}
				Alternate_Card_No = ((GridEXRow)frm.Tag).Cells[17].Value.ToString();
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				if ((DateTime.Compare(ExpiryDate.Date, serverDateTime.Date) <= 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExpiredMembershipSale").ToUpper(), "FALSE", TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("This membership card has expired");
					txtCustomerCode.Clear();
					txtCustomerCode_Validating(txtCustomerCode, new CancelEventArgs());
				}
				else if (HaveEndDate)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Member is terminated!");
					txtCustomerCode.Clear();
					txtCustomerCode_Validating(txtCustomerCode, new CancelEventArgs());
				}
				else
				{
					Allow_CreditSale_On_AllShops = Conversions.ToString(Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(((GridEXRow)frm.Tag).Cells[18].Value.ToString(), "", TextCompare: false) == 0, false, ((GridEXRow)frm.Tag).Cells[18].Value.ToString())));
					Mobile_Network = Conversions.ToInteger(Interaction.IIf(Operators.CompareString(((GridEXRow)frm.Tag).Cells[23].Value.ToString(), "", TextCompare: false) == 0, 0, ((GridEXRow)frm.Tag).Cells[23].Value.ToString()));
					GetCustomer?.Invoke(this);
					KeyEventArgs e = new KeyEventArgs(Keys.Return);
					KeyDown?.Invoke(txtCustomerCode, e);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F1)
		{
			if (_EnableCustomerCardSecurity)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardSecurityRights"));
			}
			else if (EnableSecurity)
			{
				e.Handled = true;
				txtCustomerCode.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardSecurity"));
			}
			else
			{
				ShowHelp();
			}
		}
		else if (e.KeyCode == Keys.Return)
		{
			KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		}
		else if ((e.KeyCode == Keys.F2) & btnAddCustomer.Enabled)
		{
			btnAddCustomer_Click(RuntimeHelpers.GetObjectValue(sender), e);
		}
	}

	private void txtCustomerCode_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (txtCustomerCode.Text.Length > 14)
			{
				e.Handled = false;
			}
			if (_CustomerCardSecurityFlag)
			{
				e.Handled = false;
			}
			else
			{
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

	private void txtCustomerCode_Resize(object sender, EventArgs e)
	{
		Height = txtCustomerCode.Size.Height;
	}

	public void txtCustomerCode_Validating(object sender, CancelEventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(txtCustomerCode.Text, "", TextCompare: false) == 0)
				{
					ModUtlVariables.IsFinjaCustomer = false;
				}
				string empty = string.Empty;
				bool flag = false;
				if (_HelpKeyPressed)
				{
					_HelpKeyPressed = false;
					return;
				}
				if (txtCustomerCode.Text.Trim().Length <= 0)
				{
					ClearCustomerData();
					return;
				}
				DataView dataView = default(DataView);
				if (_ValidateByIds)
				{
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer Id] = '" + Conversions.ToString(CustomerID) + "' AND [Shop ID] =" + Conversions.ToString(SelectedCustomerShopID) + "");
					}
					else
					{
						dataView = new CustomerDAL().PopulateCustomerList(CustomerID, SelectedCustomerShopID).DefaultView;
					}
					if (dataView.Count > 0)
					{
						flag = true;
						CustomerID = Conversions.ToInteger(dataView[0][0].ToString());
						if (txtCustomerCode.Text.Trim().Length == 13 || Operators.CompareString(ParentForm.Text, "Sales And Return", TextCompare: false) == 0)
						{
							Text = dataView[0][2].ToString();
						}
						else
						{
							Text = dataView[0][4].ToString();
						}
						CustomerName = dataView[0][3].ToString();
						CustomerCreditLimit = (long)Math.Round(Conversion.Val(dataView[0][5].ToString()));
						SelectedCustomerShopID = Conversions.ToInteger(dataView[0][1].ToString());
						if (!Information.IsDBNull(dataView[0][6].ToString()) & (Operators.CompareString(dataView[0][6].ToString(), "", TextCompare: false) != 0))
						{
							isCreditAllow = Conversions.ToBoolean(dataView[0][6].ToString());
						}
						else
						{
							isCreditAllow = false;
						}
						DiscountPercentage = Conversion.Val(dataView[0][7].ToString());
						_MobilePhone = dataView[0]["Phone Mobile"].ToString();
						CustomerTypeID = (int)Math.Round(Conversion.Val(dataView[0][9].ToString()));
						if (!(Information.IsDBNull(dataView[0][10].ToString()) | (Operators.CompareString(dataView[0][10].ToString(), string.Empty, TextCompare: false) == 0)))
						{
							if (Operators.ConditionalCompareObjectGreaterEqual(dataView[0][10], CBOCollectionDAL.GetServerDate(), TextCompare: false))
							{
								HaveEndDate = false;
							}
							else
							{
								HaveEndDate = true;
							}
						}
						else
						{
							HaveEndDate = false;
						}
						ExpiryDate = Conversions.ToDate(dataView[0][25]);
						NTNNO = Conversions.ToString(dataView[0]["NTN #"]);
						NICNO = Conversions.ToString(dataView[0]["Customer CNIC"]);
						CustomerAddress = dataView[0][20].ToString();
						if (global::Utility.Utility.blnIsLoyaltyClubOn)
						{
							Card_Cash_Discount = new decimal(Conversion.Val(dataView[0][11].ToString()));
							Card_Points = new decimal(Conversion.Val(Conversion.Val(dataView[0][12].ToString())));
							One_Point_Value = new decimal(Conversion.Val(Conversion.Val(dataView[0][13].ToString())));
							Pin_Code = dataView[0][14].ToString();
							Pin_Code = global::Utility.Utility.SymmetricEncryption.Decrypt(dataView[0][14].ToString(), "f");
							Min_PointFor_Redemption = (int)Math.Round(Conversion.Val(dataView[0][15].ToString()));
							Card_Status = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataView[0][16]));
							Alternate_Card_No = dataView[0][17].ToString();
						}
						Alternate_Card_No = dataView[0][17].ToString();
						Allow_CreditSale_On_AllShops = Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataView[0][18])));
						_ValidateByIds = false;
						GetCustomer?.Invoke(this);
						return;
					}
				}
				if ((txtCustomerCode.Text.Trim().Length == 13 && Operators.ConditionalCompareObjectEqual(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), false, TextCompare: false)) ? true : false)
				{
					empty = " [Customer No] = '" + txtCustomerCode.Text.Trim().ToString() + "'";
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty);
					}
					else
					{
						empty = "RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)  = '" + txtCustomerCode.Text.Trim().ToString() + "'";
						dataView = new CustomerDAL().PopulateCustomerList(ModUtlVariables.gObjUserInfo, empty).DefaultView;
					}
				}
				else if ((txtCustomerCode.Text.Trim().Length == 15 && Operators.ConditionalCompareObjectEqual(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false)) ? true : false)
				{
					empty = " [Customer Security Code] = '" + txtCustomerCode.Text.Trim().ToString() + "'";
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty);
					}
					else
					{
						empty = "RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6) , tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code = '" + txtCustomerCode.Text.Trim().ToString() + "'";
						dataView = new CustomerDAL().PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo, empty).DefaultView;
					}
				}
				else if ((txtCustomerCode.Text.Trim().Length == 15 && Operators.ConditionalCompareObjectEqual(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), false, TextCompare: false)) ? true : false)
				{
					empty = " [Customer Security Code] = '" + txtCustomerCode.Text.Trim().ToString() + "'";
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty);
					}
					else
					{
						empty = "RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6) , tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code = '" + txtCustomerCode.Text.Trim().ToString() + "'";
						dataView = new CustomerDAL().PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo, empty).DefaultView;
					}
				}
				else if (Conversions.ToBoolean(Operators.AndObject((!Conversions.ToBoolean(txtCustomerCode.Text.Trim().Length == 13) || !Conversions.ToBoolean(Operators.CompareObjectEqual(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false))) ? ((object)false) : ((object)true), IsHomeDelivery)))
				{
					empty = " [Customer No] = '" + txtCustomerCode.Text.Trim().ToString() + "'";
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty);
					}
					else
					{
						empty = "RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)  = '" + txtCustomerCode.Text.Trim().ToString() + "'";
						dataView = new CustomerDAL().PopulateCustomerList(ModUtlVariables.gObjUserInfo, empty).DefaultView;
					}
				}
				if (dataView == null)
				{
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" [Alternate Card No] = '", Interaction.IIf(txtCustomerCode.Text.Trim().ToString().ToUpper()
						.EndsWith(strRedCardPostfix), global::Utility.Utility.SymmetricEncryption.Encrypt(txtCustomerCode.Text.Trim().ToString().ToUpper()
						.Replace(strRedCardPostfix, ""), "f") + strRedCardPostfix, txtCustomerCode.Text.Trim().ToString())), "'"));
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty);
					}
					else
					{
						empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ISnull(tblMemberInfo.Alternate_card_No,'') = '", Interaction.IIf(txtCustomerCode.Text.Trim().ToString().ToUpper()
							.EndsWith(strRedCardPostfix), global::Utility.Utility.SymmetricEncryption.Encrypt(txtCustomerCode.Text.Trim().ToString().ToUpper()
							.Replace(strRedCardPostfix, ""), "f") + strRedCardPostfix, txtCustomerCode.Text.Trim().ToString())), "'"));
						dataView = new CustomerDAL().PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo, empty).DefaultView;
					}
				}
				else if (dataView.Count == 0)
				{
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" [Alternate Card No] = '", Interaction.IIf(txtCustomerCode.Text.Trim().ToString().ToUpper()
						.EndsWith(strRedCardPostfix), global::Utility.Utility.SymmetricEncryption.Encrypt(txtCustomerCode.Text.Trim().ToString().ToUpper()
						.Replace(strRedCardPostfix, ""), "f") + strRedCardPostfix, txtCustomerCode.Text.Trim().ToString())), "'"));
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
					{
						DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()];
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty);
					}
					else
					{
						empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ISnull(tblMemberInfo.Alternate_card_No,'') = '", Interaction.IIf(txtCustomerCode.Text.Trim().ToString().ToUpper()
							.EndsWith(strRedCardPostfix), global::Utility.Utility.SymmetricEncryption.Encrypt(txtCustomerCode.Text.Trim().ToString().ToUpper()
							.Replace(strRedCardPostfix, ""), "f") + strRedCardPostfix, txtCustomerCode.Text.Trim().ToString())), "'"));
						dataView = new CustomerDAL().PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo, empty).DefaultView;
					}
				}
				if ((dataView != null && dataView.Count > 0) ? true : false)
				{
					flag = true;
					CustomerID = Conversions.ToInteger(dataView[0][0].ToString());
					if (txtCustomerCode.Text.Trim().Length == 13 || Operators.CompareString(ParentForm.Text, "Sales And Return", TextCompare: false) == 0)
					{
						Text = dataView[0][2].ToString();
					}
					else
					{
						Text = dataView[0][4].ToString();
					}
					CustomerName = dataView[0][3].ToString();
					CustomerCreditLimit = (long)Math.Round(Conversion.Val(dataView[0][5].ToString()));
					SelectedCustomerShopID = Conversions.ToInteger(dataView[0][1].ToString());
					if (!Information.IsDBNull(dataView[0][6].ToString()) & (Operators.CompareString(dataView[0][6].ToString(), "", TextCompare: false) != 0))
					{
						isCreditAllow = Conversions.ToBoolean(dataView[0][6].ToString());
					}
					else
					{
						isCreditAllow = false;
					}
					DiscountPercentage = Conversion.Val(dataView[0][7].ToString());
					_MobilePhone = dataView[0]["Phone Mobile"].ToString();
					CustomerTypeID = (int)Math.Round(Conversion.Val(dataView[0][9].ToString()));
					if (!(Information.IsDBNull(dataView[0][10].ToString()) | (Operators.CompareString(dataView[0][10].ToString(), string.Empty, TextCompare: false) == 0)))
					{
						if (Operators.ConditionalCompareObjectGreaterEqual(dataView[0][10], CBOCollectionDAL.GetServerDate(), TextCompare: false))
						{
							HaveEndDate = false;
						}
						else
						{
							HaveEndDate = true;
						}
					}
					else
					{
						HaveEndDate = false;
					}
					ExpiryDate = Conversions.ToDate(dataView[0]["Expiry Date"]);
					NTNNO = Conversions.ToString(dataView[0]["NTN #"]);
					NTNNO = dataView[0]["NTN #"].ToString();
					NICNO = dataView[0]["Customer CNIC"].ToString();
					DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
					if ((DateTime.Compare(ExpiryDate.Date, serverDateTime.Date) <= 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExpiredMembershipSale").ToUpper(), "FALSE", TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("This membership card has expired");
						txtCustomerCode.Clear();
						txtCustomerCode_Validating(txtCustomerCode, new CancelEventArgs());
						return;
					}
					if ((HaveEndDate && !ShowTerminatedCustomers) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Member is terminated!");
						txtCustomerCode.Clear();
						ClearCustomerData();
						return;
					}
					CustomerAddress = dataView[0][20].ToString();
					if (global::Utility.Utility.blnIsLoyaltyClubOn | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "TRUE", TextCompare: false) == 0))
					{
						Card_Cash_Discount = new decimal(Conversion.Val(dataView[0][11].ToString()));
						Card_Points = new decimal(Conversion.Val(Conversion.Val(dataView[0][12].ToString())));
						One_Point_Value = new decimal(Conversion.Val(Conversion.Val(dataView[0][13].ToString())));
						Pin_Code = dataView[0][14].ToString();
						Pin_Code = global::Utility.Utility.SymmetricEncryption.Decrypt(dataView[0][14].ToString(), "f");
						Min_PointFor_Redemption = (int)Math.Round(Conversion.Val(dataView[0][15].ToString()));
						Card_Status = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataView[0][16]));
						Alternate_Card_No = dataView[0][17].ToString();
					}
					Alternate_Card_No = dataView[0][17].ToString();
					Allow_CreditSale_On_AllShops = Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataView[0][18])));
					_ValidateByIds = false;
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && InternetConnectivity.CheckInternetConnectivity()) ? true : false)
					{
						if (Operators.CompareString(Alternate_Card_No, "", TextCompare: false) != 0)
						{
							object objectValue = RuntimeHelpers.GetObjectValue(SaleAndReturnDAL.IsValidCardNumber(Alternate_Card_No));
							if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue, null, "ResponseCode", new object[0], null, null, null), "1", TextCompare: false))
							{
								MAKCutomerDiscount = Conversions.ToDouble(Interaction.IIf(Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue, null, "DiscountPercentage", new object[0], null, null, null), "0", TextCompare: false), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "DiscountPercentage", new object[0], null, null, null)))));
							}
							else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue, null, "ResponseCode", new object[0], null, null, null), "0", TextCompare: false))
							{
								Text = "";
								_AlternateRedCardNumber = "";
								ModUtlGlobalFunctions.ShowErrorMessage("Invalid Customer Card Number");
								MAKCutomerDiscount = 0.0;
							}
						}
						else
						{
							MAKCutomerDiscount = 0.0;
						}
					}
					GetCustomer?.Invoke(this);
					return;
				}
				CustomerID = 0;
				CustomerName = "";
				CustomerCreditLimit = 0L;
				SelectedCustomerShopID = 0;
				isCreditAllow = false;
				DiscountPercentage = 0.0;
				_MobilePhone = string.Empty;
				CustomerTypeID = 0;
				HaveEndDate = false;
				CustomerAddress = "";
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
				{
					txtCustomerCode.Focus();
				}
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					Card_Cash_Discount = 0m;
					Card_Points = 0m;
					One_Point_Value = 0m;
					Pin_Code = string.Empty;
					Alternate_Card_No = string.Empty;
				}
				Allow_CreditSale_On_AllShops = Conversions.ToString(Value: false);
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && InternetConnectivity.CheckInternetConnectivity()) ? true : false)
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(SaleAndReturnDAL.IsValidCardNumber(txtCustomerCode.Text.Trim().ToString()));
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue2, null, "ResponseCode", new object[0], null, null, null), "1", TextCompare: false))
					{
						MAKCutomerDiscount = Conversions.ToDouble(Interaction.IIf(Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue2, null, "DiscountPercentage", new object[0], null, null, null), "0", TextCompare: false), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "DiscountPercentage", new object[0], null, null, null)))));
						Alternate_Card_No = txtCustomerCode.Text.Trim().ToString();
					}
					else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue2, null, "ResponseCode", new object[0], null, null, null), "0", TextCompare: false))
					{
						Text = "";
						Alternate_Card_No = "";
						ModUtlGlobalFunctions.ShowErrorMessage("Invalid Customer Card Number");
						MAKCutomerDiscount = 0.0;
					}
				}
				else if ((txtCustomerCode.Text.Trim().ToString().ToUpper()
					.EndsWith(strRedCardPostfix) && btnAddCustomer.Enabled && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
				{
					btnAddCustomer_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
				else
				{
					Text = "";
					_AlternateRedCardNumber = "";
					ModUtlGlobalFunctions.ShowErrorMessage("Invalid customer code");
					ModUtlVariables.IsFinjaCustomer = false;
				}
				GetCustomer?.Invoke(this);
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			KeyEventArgs e2 = new KeyEventArgs(Keys.F1);
			txtCustomerCode_KeyDown(Keys.F1, e2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public new void Focus()
	{
		txtCustomerCode.Focus();
	}

	private void btnAddCustomer_Click(object sender, EventArgs e)
	{
		try
		{
			frmHelpAddNewCustomer frmHelpAddNewCustomer2 = new frmHelpAddNewCustomer();
			if (Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("chkEnforceCustMob").ToString(), "", TextCompare: false) == 0, false, global::Utility.Utility.GetSystemConfigurationValue("chkEnforceCustMob").ToString())))
			{
				if (Operators.CompareString(txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
				{
					frmHelpAddNewCustomer2.Mode = "Edit";
					frmHelpAddNewCustomer2.SelectedCustomerId = CustomerID;
					frmHelpAddNewCustomer2.SelectedShopId = SelectedCustomerShopID;
					frmHelpAddNewCustomer2.EnforceCustomerMobileNo = true;
				}
				else
				{
					frmHelpAddNewCustomer2.EnforceCustomerMobileNo = true;
				}
			}
			frmHelpAddNewCustomer2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpAddNewCustomer2, frmHelpAddNewCustomer2.Name);
			frmHelpAddNewCustomer2.AlternateRedCardCustomerCode = txtCustomerCode.Text.ToString().Trim();
			frmHelpAddNewCustomer2.ShowDialog();
			if ((!frmHelpAddNewCustomer2.ApplyVAlidations & !frmHelpAddNewCustomer2.EnforceCustomerMobileNo) && frmHelpAddNewCustomer2.NewCustomerID == 0)
			{
				Text = "";
			}
			else
			{
				try
				{
					ModUtlGlobalFunctions.ShowProgressBar("Refreshing Customer's collection", this);
					Application.DoEvents();
					if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
					{
						ModUtlGlobalFunctions.AddGLAccountListToHashTable();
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
					ModUtlGlobalFunctions.EndProgressBar();
				}
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], "[shop id] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " AND [Customer ID] = " + Conversions.ToString(frmHelpAddNewCustomer2.NewCustomerID));
			if (!Information.IsNothing(filterDataFromDataTable) && filterDataFromDataTable.Count > 0)
			{
				if (Strings.Len(filterDataFromDataTable[0]["Customer No"].ToString()) == 16)
				{
					string text = Strings.Mid(filterDataFromDataTable[0]["Customer No"].ToString(), 5, 6);
					text = text + "-" + Strings.Mid(filterDataFromDataTable[0]["Customer No"].ToString().Trim(), 15, 2);
					txtCustomerCode.Text = text;
				}
				else
				{
					txtCustomerCode.Text = filterDataFromDataTable[0]["Customer No"].ToString();
				}
				CancelEventArgs e2 = new CancelEventArgs(cancel: false);
				txtCustomerCode_Validating(txtCustomerCode, e2);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private string SetCustomerMask()
	{
		if (ScanningMode == CardsFromat.NewCards)
		{
			txtCustomerCode.Mask = "###-######-##";
		}
		else if (ScanningMode == CardsFromat.OldCards)
		{
			txtCustomerCode.Mask = "######-##";
		}
		string result = default(string);
		return result;
	}

	private void uiCtrlCustomerCode_Load(object sender, EventArgs e)
	{
	}

	private void CustomerCardSecurityTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			if (_CustomerCardSecurityTimeSpanned.ElapsedMilliseconds > _CustomerCardSecurityTimeOut)
			{
				CustomerCardSecurityTimer.Enabled = false;
				txtCustomerCode.Text = "";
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

	private void txtCustomerCode_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		try
		{
			if (_EnableCustomerCardSecurity)
			{
				bool flag = false;
				_CustomerCardSecurityFlag = true;
				if (CustomerCardSecurityTimer.Enabled)
				{
					CustomerCardSecurityTimer.Enabled = false;
				}
				CustomerCardSecurityTimer.Enabled = true;
				if (((e.Control && e.KeyCode == Keys.V) || (e.Control && e.KeyCode == Keys.C)) ? true : false)
				{
					_CustomerCardSecurityFlag = false;
				}
				if (e.KeyCode == Keys.Return)
				{
					CustomerCardSecurityTimer.Enabled = false;
					_CustomerCardSecurityTimeSpanned.Stop();
					_CustomerCardSecurityTimeSpanned.Reset();
					flag = true;
					txtCustomerCode.Focus();
					_keyNo = 1;
				}
				if ((_keyNo == 2 && !flag) ? true : false)
				{
					_CustomerCardSecurityTimeSpanned.Stop();
					_CustomerCardSecurityTimeSpanned.Reset();
					_keyNo = 1;
				}
				if ((_keyNo == 1 && !flag) ? true : false)
				{
					_CustomerCardSecurityTimeSpanned.Start();
					_keyNo = 2;
				}
			}
			else
			{
				_CustomerCardSecurityFlag = true;
				CustomerCardSecurityTimer.Enabled = false;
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

	public void ClearCustomerData()
	{
		try
		{
			CustomerID = 0;
			Text = "";
			CustomerName = "";
			CustomerCreditLimit = 0L;
			SelectedCustomerShopID = 0;
			isCreditAllow = false;
			DiscountPercentage = 0.0;
			_MobilePhone = string.Empty;
			CustomerTypeID = 0;
			HaveEndDate = false;
			CustomerAddress = "";
			MAKCustomer_discount = 0.0;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				Card_Cash_Discount = 0m;
				Card_Points = 0m;
				One_Point_Value = 0m;
				Pin_Code = string.Empty;
				Alternate_Card_No = string.Empty;
			}
			Allow_CreditSale_On_AllShops = Conversions.ToString(Value: false);
			GetCustomer?.Invoke(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
