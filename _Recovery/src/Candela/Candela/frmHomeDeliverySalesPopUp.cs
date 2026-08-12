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
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmHomeDeliverySalesPopUp : Form
{
	public enum EnumGridOrders
	{
		OrderId,
		CustomerId,
		Customer,
		OrderAmount,
		SMSCommunicationNumber,
		DeliveryManName,
		Comments,
		isReturn,
		CustomerCode,
		Cancel,
		Delivered
	}

	public enum EnumGridBookOrders
	{
		OrderId,
		CustomerId,
		Customer,
		OrderAmount,
		SMSCommunicationNumber,
		Comments,
		isReturn,
		CustomerCode,
		Cancel,
		Delivered
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("cboDeliveryMan")]
	private ComboBox _cboDeliveryMan;

	[AccessedThroughProperty("lblDeliveryMan")]
	private Label _lblDeliveryMan;

	[AccessedThroughProperty("grdOrders")]
	private GridEX _grdOrders;

	[AccessedThroughProperty("chkDispatched")]
	private CheckBox _chkDispatched;

	[AccessedThroughProperty("txtInvoiceNumber")]
	private TextBox _txtInvoiceNumber;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

	[AccessedThroughProperty("lblReason")]
	private Label _lblReason;

	[AccessedThroughProperty("txtReason")]
	private TextBox _txtReason;

	private NameValueCollection mobjControlList;

	private int MappedShopForHomeDeliverySale;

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

	internal virtual ComboBox cboDeliveryMan
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboDeliveryMan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboDeliveryMan = value;
		}
	}

	internal virtual Label lblDeliveryMan
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDeliveryMan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDeliveryMan = value;
		}
	}

	internal virtual GridEX grdOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdOrders_ColumnButtonClick;
			RowActionEventHandler value3 = grdOrders_RowDoubleClick;
			if (_grdOrders != null)
			{
				_grdOrders.ColumnButtonClick -= value2;
				_grdOrders.RowDoubleClick -= value3;
			}
			_grdOrders = value;
			if (_grdOrders != null)
			{
				_grdOrders.ColumnButtonClick += value2;
				_grdOrders.RowDoubleClick += value3;
			}
		}
	}

	internal virtual CheckBox chkDispatched
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDispatched;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDispatched_CheckedChanged;
			if (_chkDispatched != null)
			{
				_chkDispatched.CheckedChanged -= value2;
			}
			_chkDispatched = value;
			if (_chkDispatched != null)
			{
				_chkDispatched.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtInvoiceNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNumber = value;
		}
	}

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpToDate_ValueChanged;
			if (_dtpToDate != null)
			{
				_dtpToDate.ValueChanged -= value2;
			}
			_dtpToDate = value;
			if (_dtpToDate != null)
			{
				_dtpToDate.ValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFromDate_ValueChanged;
			if (_dtpFromDate != null)
			{
				_dtpFromDate.ValueChanged -= value2;
			}
			_dtpFromDate = value;
			if (_dtpFromDate != null)
			{
				_dtpFromDate.ValueChanged += value2;
			}
		}
	}

	internal virtual Label lblDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateRange = value;
		}
	}

	internal virtual Label lblReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReason = value;
		}
	}

	internal virtual TextBox txtReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReason = value;
		}
	}

	public frmHomeDeliverySalesPopUp()
	{
		base.Load += frmHomeDeliverySalesPopUp_Load;
		__ENCAddToList(this);
		MappedShopForHomeDeliverySale = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmHomeDeliverySalesPopUp));
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblReason = new System.Windows.Forms.Label();
		this.txtReason = new System.Windows.Forms.TextBox();
		this.lblDateRange = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.chkDispatched = new System.Windows.Forms.CheckBox();
		this.txtInvoiceNumber = new System.Windows.Forms.TextBox();
		this.grdOrders = new Janus.Windows.GridEX.GridEX();
		this.lblDeliveryMan = new System.Windows.Forms.Label();
		this.cboDeliveryMan = new System.Windows.Forms.ComboBox();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOrders).BeginInit();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.lblReason);
		this.Panel1.Controls.Add(this.txtReason);
		this.Panel1.Controls.Add(this.lblDateRange);
		this.Panel1.Controls.Add(this.dtpToDate);
		this.Panel1.Controls.Add(this.dtpFromDate);
		this.Panel1.Controls.Add(this.chkDispatched);
		this.Panel1.Controls.Add(this.txtInvoiceNumber);
		this.Panel1.Controls.Add(this.grdOrders);
		this.Panel1.Controls.Add(this.lblDeliveryMan);
		this.Panel1.Controls.Add(this.cboDeliveryMan);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(534, 363);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.lblReason.AutoSize = true;
		System.Windows.Forms.Label label = this.lblReason;
		location = new System.Drawing.Point(46, 35);
		label.Location = location;
		this.lblReason.Name = "lblReason";
		System.Windows.Forms.Label label2 = this.lblReason;
		size = new System.Drawing.Size(44, 13);
		label2.Size = size;
		this.lblReason.TabIndex = 14;
		this.lblReason.Text = "Reason";
		System.Windows.Forms.TextBox textBox = this.txtReason;
		location = new System.Drawing.Point(117, 35);
		textBox.Location = location;
		this.txtReason.Multiline = true;
		this.txtReason.Name = "txtReason";
		System.Windows.Forms.TextBox textBox2 = this.txtReason;
		size = new System.Drawing.Size(219, 46);
		textBox2.Size = size;
		this.txtReason.TabIndex = 13;
		this.lblDateRange.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateRange;
		location = new System.Drawing.Point(49, 39);
		label3.Location = location;
		this.lblDateRange.Name = "lblDateRange";
		System.Windows.Forms.Label label4 = this.lblDateRange;
		size = new System.Drawing.Size(65, 13);
		label4.Size = size;
		this.lblDateRange.TabIndex = 10;
		this.lblDateRange.Text = "Date Range";
		this.lblDateRange.Visible = false;
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(235, 35);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(101, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 9;
		this.dtpToDate.Visible = false;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(117, 35);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 8;
		this.dtpFromDate.Visible = false;
		this.chkDispatched.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDispatched;
		location = new System.Drawing.Point(342, 14);
		checkBox.Location = location;
		this.chkDispatched.Name = "chkDispatched";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDispatched;
		size = new System.Drawing.Size(80, 17);
		checkBox2.Size = size;
		this.chkDispatched.TabIndex = 7;
		this.chkDispatched.Text = "Dispatched";
		this.chkDispatched.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceNumber;
		location = new System.Drawing.Point(117, 11);
		textBox3.Location = location;
		this.txtInvoiceNumber.Name = "txtInvoiceNumber";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceNumber;
		size = new System.Drawing.Size(219, 20);
		textBox4.Size = size;
		this.txtInvoiceNumber.TabIndex = 6;
		this.txtInvoiceNumber.Visible = false;
		this.grdOrders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grdOrders.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdOrders.EmptyRows = true;
		this.grdOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdOrders.GroupByBoxVisible = false;
		this.grdOrders.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdOrders;
		location = new System.Drawing.Point(3, 87);
		gridEX.Location = location;
		this.grdOrders.Name = "grdOrders";
		this.grdOrders.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdOrders;
		size = new System.Drawing.Size(531, 273);
		gridEX2.Size = size;
		this.grdOrders.TabIndex = 5;
		this.grdOrders.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdOrders.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lblDeliveryMan.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDeliveryMan;
		location = new System.Drawing.Point(46, 13);
		label5.Location = location;
		this.lblDeliveryMan.Name = "lblDeliveryMan";
		System.Windows.Forms.Label label6 = this.lblDeliveryMan;
		size = new System.Drawing.Size(69, 13);
		label6.Size = size;
		this.lblDeliveryMan.TabIndex = 1;
		this.lblDeliveryMan.Text = "Delivery Man";
		this.cboDeliveryMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboDeliveryMan.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboDeliveryMan;
		location = new System.Drawing.Point(117, 10);
		comboBox.Location = location;
		this.cboDeliveryMan.Name = "cboDeliveryMan";
		System.Windows.Forms.ComboBox comboBox2 = this.cboDeliveryMan;
		size = new System.Drawing.Size(219, 21);
		comboBox2.Size = size;
		this.cboDeliveryMan.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(537, 367);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmHomeDeliverySalesPopUp";
		this.Text = "Home Delivery Orders";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOrders).EndInit();
		this.ResumeLayout(false);
	}

	private void frmHomeDeliverySalesPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			MappedShopForHomeDeliverySale = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("MappedShopForHomeDeliverySale"));
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			FillCombo();
			FillOrderGrid("InProcess");
			dtpFromDate.CustomFormat = "dd/MMM/yyyy";
			dtpToDate.CustomFormat = "dd/MMM/yyyy";
			ShowIcon = true;
			ShowInTaskbar = false;
			FormBorderStyle = FormBorderStyle.FixedDialog;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		if (chkDispatched.Checked)
		{
			if (mobjControlList["ReturnHomeDel.Order"] == null)
			{
				grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("false");
			}
			else
			{
				grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("true");
			}
		}
		else if (mobjControlList["CancelHomeDel.Order"] == null)
		{
			grdOrders.RootTable.Columns[9].Visible = Conversions.ToBoolean("false");
		}
		else
		{
			grdOrders.RootTable.Columns[9].Visible = Conversions.ToBoolean("true");
		}
	}

	private void FillCombo()
	{
		try
		{
			DataTable deliveryManForShop = new BookOrderDAL().GetDeliveryManForShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataRow dataRow = deliveryManForShop.NewRow();
			dataRow["DeliveryManId"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			deliveryManForShop.Rows.InsertAt(dataRow, 0);
			cboDeliveryMan.DisplayMember = "Name";
			cboDeliveryMan.ValueMember = "DeliveryManId";
			cboDeliveryMan.DataSource = deliveryManForShop;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillOrderGrid(string status, string condition = "")
	{
		try
		{
			condition = ((MappedShopForHomeDeliverySale == 0) ? condition : "NewOrderButton");
			grdOrders.DataSource = RuntimeHelpers.GetObjectValue(new BookOrderDAL().GetInProcessOrderForSale(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, status, condition));
			grdOrders.RetrieveStructure();
			if (MappedShopForHomeDeliverySale != 0)
			{
				ApplyGridSettingBookOrder();
			}
			else
			{
				ApplyGridSetting();
			}
			if (chkDispatched.Checked)
			{
				if (mobjControlList["ReturnHomeDel.Order"] == null)
				{
					grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("false");
				}
				else
				{
					grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("true");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ApplyGridSetting()
	{
		checked
		{
			try
			{
				grdOrders.RootTable.Columns[1].Visible = false;
				grdOrders.RootTable.Columns[8].Visible = false;
				grdOrders.RootTable.Columns[0].Width = 50;
				grdOrders.RootTable.Columns[0].FormatString = "";
				grdOrders.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
				grdOrders.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdOrders.RootTable.Columns[7].ButtonText = "Return";
				grdOrders.RootTable.Columns[10].ButtonStyle = ButtonStyle.ButtonCell;
				grdOrders.RootTable.Columns[10].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdOrders.RootTable.Columns[10].ButtonText = "Deliver";
				grdOrders.RootTable.Columns[9].ButtonStyle = ButtonStyle.ButtonCell;
				grdOrders.RootTable.Columns[9].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdOrders.RootTable.Columns[9].ButtonText = "Cancel";
				grdOrders.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[6].Visible = false;
				grdOrders.RootTable.PreviewRow = true;
				grdOrders.RootTable.PreviewRowMember = "Comments";
				grdOrders.EmptyRows = false;
				grdOrders.FilterMode = FilterMode.Automatic;
				grdOrders.RootTable.AllowEdit = InheritableBoolean.False;
				if (chkDispatched.Checked)
				{
					grdOrders.RootTable.Columns[4].Width = 100;
					grdOrders.RootTable.Columns[2].Width = 100;
					grdOrders.RootTable.Columns[5].Visible = true;
					grdOrders.RootTable.Columns[7].Visible = true;
					grdOrders.RootTable.Columns[9].Visible = false;
					grdOrders.RootTable.Columns[10].Visible = true;
					grdOrders.RootTable.Columns[3].Visible = true;
				}
				else
				{
					grdOrders.RootTable.Columns[4].Width = 150;
					grdOrders.RootTable.Columns[2].Width = 150;
					grdOrders.RootTable.Columns[5].Visible = false;
					grdOrders.RootTable.Columns[7].Visible = false;
					grdOrders.RootTable.Columns[9].Visible = true;
					grdOrders.RootTable.Columns[10].Visible = false;
					grdOrders.RootTable.Columns[3].Visible = false;
				}
				grdOrders.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdOrders.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdOrders.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdOrders.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdOrders.RootTable.Columns[3].FilterRowComparison = ConditionOperator.BeginsWith;
				grdOrders.RootTable.Columns[3].DefaultFilterRowComparison = FilterConditionOperator.BeginsWith;
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					grdOrders.RootTable.Columns[0].Width = 80;
					grdOrders.RootTable.Columns[2].Width = 140;
					grdOrders.RootTable.Columns[4].Width = 250;
					grdOrders.RootTable.RowHeight = 40;
					grdOrders.HeaderFormatStyle.FontSize = 11f;
					grdOrders.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
					GridEX gridEX = grdOrders;
					Point location = new Point(grdOrders.Location.X, grdOrders.Location.Y - 80);
					gridEX.Location = location;
					grdOrders.Height += 80;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void ApplyGridSettingBookOrder()
	{
		checked
		{
			try
			{
				grdOrders.RootTable.Columns[1].Visible = false;
				grdOrders.RootTable.Columns[7].Visible = false;
				grdOrders.RootTable.Columns[0].Width = 50;
				grdOrders.RootTable.Columns[0].FormatString = "";
				grdOrders.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[6].ButtonStyle = ButtonStyle.ButtonCell;
				grdOrders.RootTable.Columns[6].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdOrders.RootTable.Columns[6].ButtonText = "Return";
				grdOrders.RootTable.Columns[9].ButtonStyle = ButtonStyle.ButtonCell;
				grdOrders.RootTable.Columns[9].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdOrders.RootTable.Columns[9].ButtonText = "Deliver";
				grdOrders.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
				grdOrders.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdOrders.RootTable.Columns[8].ButtonText = "Cancel";
				grdOrders.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[5].Visible = false;
				grdOrders.RootTable.PreviewRow = true;
				grdOrders.RootTable.PreviewRowMember = "Comments";
				grdOrders.EmptyRows = false;
				grdOrders.FilterMode = FilterMode.Automatic;
				grdOrders.RootTable.AllowEdit = InheritableBoolean.False;
				if (chkDispatched.Checked)
				{
					grdOrders.RootTable.Columns[4].Width = 100;
					grdOrders.RootTable.Columns[2].Width = 100;
					grdOrders.RootTable.Columns[6].Visible = true;
					grdOrders.RootTable.Columns[8].Visible = false;
					grdOrders.RootTable.Columns[9].Visible = true;
					grdOrders.RootTable.Columns[3].Visible = true;
				}
				else
				{
					grdOrders.RootTable.Columns[4].Width = 150;
					grdOrders.RootTable.Columns[2].Width = 150;
					grdOrders.RootTable.Columns[6].Visible = false;
					grdOrders.RootTable.Columns[8].Visible = true;
					grdOrders.RootTable.Columns[9].Visible = false;
					grdOrders.RootTable.Columns[3].Visible = false;
				}
				grdOrders.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdOrders.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdOrders.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdOrders.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdOrders.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdOrders.RootTable.Columns[3].FilterRowComparison = ConditionOperator.BeginsWith;
				grdOrders.RootTable.Columns[3].DefaultFilterRowComparison = FilterConditionOperator.BeginsWith;
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					grdOrders.RootTable.Columns[0].Width = 80;
					grdOrders.RootTable.Columns[2].Width = 140;
					grdOrders.RootTable.Columns[4].Width = 250;
					grdOrders.RootTable.RowHeight = 40;
					grdOrders.HeaderFormatStyle.FontSize = 11f;
					grdOrders.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
					GridEX gridEX = grdOrders;
					Point location = new Point(grdOrders.Location.X, grdOrders.Location.Y - 80);
					gridEX.Location = location;
					grdOrders.Height += 80;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void grdOrders_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			int num = 0;
			if (e.Row.RowType == RowType.FilterRow || chkDispatched.Checked || 1 == 0)
			{
				return;
			}
			if ((cboDeliveryMan.SelectedIndex <= 0 && !MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select delivery man.");
				cboDeliveryMan.Focus();
				return;
			}
			int num2 = checked((MappedShopForHomeDeliverySale == 0) ? ((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(1))))) : ((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(1))))));
			DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
			DataTable dataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Customer ID] = '" + Conversions.ToString(num2) + "' and [Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ").ToTable();
			if (dataTable2.Rows.Count < 1)
			{
				DataTable customerForCollection = new BookOrderDAL().GetCustomerForCollection(num2, ModUtlVariables.gObjUserInfo);
				dataTable.Merge(customerForCollection);
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString(), dataTable);
			}
			Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdOrders.GetValue(0).ToString()), 0, Convert.ToInt32(grdOrders.GetValue(0).ToString())));
			if (MappedShopForHomeDeliverySale != 0)
			{
				Tag = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Tag, ","), cboDeliveryMan.SelectedValue), ","), grdOrders.GetValue(7).ToString()), ","), grdOrders.GetValue(4).ToString()), ","), grdOrders.GetValue(5).ToString());
				string text = Conversions.ToString(grdOrders.GetValue(5));
			}
			else
			{
				Tag = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Tag, ","), cboDeliveryMan.SelectedValue), ","), grdOrders.GetValue(8).ToString()), ","), grdOrders.GetValue(4).ToString()), ","), grdOrders.GetValue(6).ToString());
				string text2 = Conversions.ToString(grdOrders.GetValue(6));
			}
			DialogResult = DialogResult.OK;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDispatched_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDispatched.Checked)
			{
				lblDeliveryMan.Text = "Invoice No.";
				cboDeliveryMan.Visible = false;
				txtInvoiceNumber.Visible = true;
				dtpFromDate.Visible = true;
				dtpToDate.Visible = true;
				lblDateRange.Visible = true;
				lblReason.Visible = false;
				txtReason.Visible = false;
				FillOrderGrid("Dispatched", " AND HM.orderDate >= '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND HM.orderDate<= '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "' ");
				if (mobjControlList["ReturnHomeDel.Order"] == null)
				{
					grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("false");
				}
				else
				{
					grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("true");
				}
			}
			else
			{
				lblDeliveryMan.Text = "Delivery Man";
				cboDeliveryMan.Visible = true;
				txtInvoiceNumber.Visible = false;
				dtpFromDate.Visible = false;
				dtpToDate.Visible = false;
				lblDateRange.Visible = false;
				FillOrderGrid("InProcess");
				lblReason.Visible = true;
				txtReason.Visible = true;
				if (mobjControlList["CancelHomeDel.Order"] == null)
				{
					grdOrders.RootTable.Columns[9].Visible = Conversions.ToBoolean("false");
				}
				else
				{
					grdOrders.RootTable.Columns[9].Visible = Conversions.ToBoolean("true");
				}
				grdOrders.RootTable.Columns[7].Visible = Conversions.ToBoolean("false");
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

	private void dtpToDate_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			FillOrderGrid("Dispatched", " AND HM.orderDate >= '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND HM.orderDate<= '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "' ");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtpFromDate_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			FillOrderGrid("Dispatched", " AND HM.orderDate >= '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND HM.orderDate<= '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "' ");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdOrders_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Caption, "Return", TextCompare: false) == 0)
				{
					if (Conversion.Val(txtInvoiceNumber.Text) <= 0.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please enter return invoice number.");
						txtInvoiceNumber.Focus();
						return;
					}
					DataTable orderReturnDetails = new BookOrderDAL().GetOrderReturnDetails((int)Math.Round(Conversion.Val(txtInvoiceNumber.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(0)))));
					DataTable orderSaleDetails = new BookOrderDAL().GetOrderSaleDetails((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(0)))));
					if (orderReturnDetails.Rows.Count <= 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("No return data found against invoice number " + txtInvoiceNumber.Text + ".");
						return;
					}
					RptRegularCustomerModel rptRegularCustomerModel = new RptRegularCustomerModel();
					rptRegularCustomerModel.OrderID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(0))));
					rptRegularCustomerModel.ReturnSaleId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(orderReturnDetails.Rows[0]["Sale_id"])));
					rptRegularCustomerModel.ReturnValue = Conversion.Val(RuntimeHelpers.GetObjectValue(orderReturnDetails.Rows[0]["ReturnAmount"]));
					rptRegularCustomerModel.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					rptRegularCustomerModel.DeliveryDate = CBOCollectionDAL.GetServerDateTime();
					foreach (DataRow row in orderReturnDetails.Rows)
					{
						foreach (DataRow row2 in orderSaleDetails.Rows)
						{
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(row["productItemId"])) == Conversion.Val(RuntimeHelpers.GetObjectValue(row2["productItemId"])))
							{
								BookOrderDetail bookOrderDetail = new BookOrderDetail();
								bookOrderDetail.ProductItemID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["productItemId"])));
								bookOrderDetail.Qty = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Qty"]));
								bookOrderDetail.ReturnAmount = Conversion.Val(RuntimeHelpers.GetObjectValue(row["ItemReturnAmont"]));
								rptRegularCustomerModel.lstOrderDetails.Add(bookOrderDetail);
							}
						}
					}
					if (rptRegularCustomerModel.lstOrderDetails.Count == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("This return does not contains any product of Order No. " + Conversions.ToString(rptRegularCustomerModel.OrderID) + ".");
						return;
					}
					if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to save return of amount " + Conversions.ToString(Math.Round(rptRegularCustomerModel.ReturnValue, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero)) + " ? ", MessageBoxDefaultButton.Button1) == DialogResult.Yes && new BookOrderDAL().UpdateReturnOfOrder(rptRegularCustomerModel))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Return saved successfully.");
						FillOrderGrid("Dispatched", " AND HM.orderDate >= '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND HM.orderDate<= '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "' ");
						txtInvoiceNumber.Text = string.Empty;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Caption, "Cancel", TextCompare: false) == 0)
				{
					if (txtReason.Text.Length <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please enter reason.");
						txtReason.Focus();
						return;
					}
					RptRegularCustomerModel rptRegularCustomerModel2 = new RptRegularCustomerModel();
					rptRegularCustomerModel2.OrderID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(0))));
					rptRegularCustomerModel2.Status = "Canceled";
					rptRegularCustomerModel2.CancelReason = txtReason.Text;
					rptRegularCustomerModel2.DeliveryDate = CBOCollectionDAL.GetServerDateTime();
					rptRegularCustomerModel2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to cancel?", MessageBoxDefaultButton.Button2) == DialogResult.Yes && new BookOrderDAL().updateOrderStatus(rptRegularCustomerModel2))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Canceled successfully.");
						FillOrderGrid("InProcess");
						txtReason.Text = string.Empty;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Caption, "Delivered", TextCompare: false) == 0)
				{
					RptRegularCustomerModel rptRegularCustomerModel3 = new RptRegularCustomerModel();
					rptRegularCustomerModel3.OrderID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOrders.GetValue(0))));
					rptRegularCustomerModel3.Status = "Delivered";
					rptRegularCustomerModel3.CancelReason = "";
					rptRegularCustomerModel3.DeliveryDate = CBOCollectionDAL.GetServerDateTime();
					rptRegularCustomerModel3.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to deliver?", MessageBoxDefaultButton.Button1) == DialogResult.Yes && new BookOrderDAL().updateOrderStatus(rptRegularCustomerModel3))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Delivered successfully.");
						FillOrderGrid("Dispatched", " AND HM.orderDate >= '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND HM.orderDate<= '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "' ");
						txtInvoiceNumber.Text = string.Empty;
					}
				}
				if (!MyProject.Forms.frmSaleAndReturn.bgOrderBookingIntimation.IsBusy)
				{
					MyProject.Forms.frmSaleAndReturn.bgOrderBookingIntimation.RunWorkerAsync();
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
}
