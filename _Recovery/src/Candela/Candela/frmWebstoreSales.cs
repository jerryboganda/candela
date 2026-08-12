using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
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
public class frmWebstoreSales : Form, IGeneral
{
	private enum EnumGridWebStore
	{
		OrderId,
		ShopId,
		OrderDate,
		CustomerNo,
		CustomerName,
		Address,
		City,
		State,
		Country,
		Telephone,
		Status,
		Quantity,
		Amount,
		DiscountPercent,
		ShippingCost,
		Total,
		RedeemedPoints,
		RedeemedPointsValue,
		IsProvisionalPoints,
		Cancel,
		Comments,
		ProvisionalPoints,
		ProvisionalPointsValue
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("grpBoxMain")]
	private GroupBox _grpBoxMain;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("txtSearchWebOrder")]
	private TextBox _txtSearchWebOrder;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("KeyTimer")]
	private System.Windows.Forms.Timer _KeyTimer;

	[AccessedThroughProperty("chkIsDispatched")]
	private CheckBox _chkIsDispatched;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("lblCourier")]
	private Label _lblCourier;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnUpdateWeight")]
	private Button _btnUpdateWeight;

	[AccessedThroughProperty("txtWeight")]
	private TextBox _txtWeight;

	[AccessedThroughProperty("TxtCourierNo")]
	private TextBox _TxtCourierNo;

	[AccessedThroughProperty("btnWeight")]
	private Button _btnWeight;

	[AccessedThroughProperty("txtOrderIdForUpdate")]
	private TextBox _txtOrderIdForUpdate;

	[AccessedThroughProperty("lblOrderId")]
	private Label _lblOrderId;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnloadOrders")]
	private Button _btnloadOrders;

	[AccessedThroughProperty("btnOsk")]
	private Button _btnOsk;

	private NameValueCollection mobjControlList;

	private bool byPassRest;

	private Process OSK;

	private string barcode;

	private DateTime lastTime;

	private static string GlobalString = string.Empty;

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
			EventHandler value2 = btnExit_Click;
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

	internal virtual GroupBox grpBoxMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxMain = value;
		}
	}

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			ColumnActionEventHandler value3 = grdAllRecords_ColumnButtonClick;
			EventHandler value4 = grdAllRecords_SelectionChanged;
			KeyEventHandler value5 = grdAllRecords_KeyDown;
			EventHandler value6 = grdAllRecords_Click;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
				_grdAllRecords.SelectionChanged -= value4;
				_grdAllRecords.KeyDown -= value5;
				_grdAllRecords.Click -= value6;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
				_grdAllRecords.ColumnButtonClick += value3;
				_grdAllRecords.SelectionChanged += value4;
				_grdAllRecords.KeyDown += value5;
				_grdAllRecords.Click += value6;
			}
		}
	}

	internal virtual TextBox txtSearchWebOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchWebOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSearchWebOrder_KeyPress;
			if (_txtSearchWebOrder != null)
			{
				_txtSearchWebOrder.KeyPress -= value2;
			}
			_txtSearchWebOrder = value;
			if (_txtSearchWebOrder != null)
			{
				_txtSearchWebOrder.KeyPress += value2;
			}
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

	internal virtual System.Windows.Forms.Timer KeyTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _KeyTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = KeyTimer_Tick;
			if (_KeyTimer != null)
			{
				_KeyTimer.Tick -= value2;
			}
			_KeyTimer = value;
			if (_KeyTimer != null)
			{
				_KeyTimer.Tick += value2;
			}
		}
	}

	internal virtual CheckBox chkIsDispatched
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsDispatched;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsDispatched_CheckedChanged;
			if (_chkIsDispatched != null)
			{
				_chkIsDispatched.CheckedChanged -= value2;
			}
			_chkIsDispatched = value;
			if (_chkIsDispatched != null)
			{
				_chkIsDispatched.CheckedChanged += value2;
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Label lblCourier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCourier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCourier = value;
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

	internal virtual Button btnUpdateWeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateWeight_Click;
			if (_btnUpdateWeight != null)
			{
				_btnUpdateWeight.Click -= value2;
			}
			_btnUpdateWeight = value;
			if (_btnUpdateWeight != null)
			{
				_btnUpdateWeight.Click += value2;
			}
		}
	}

	internal virtual TextBox txtWeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWeight = value;
		}
	}

	internal virtual TextBox TxtCourierNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtCourierNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = TxtCourierNo_KeyPress;
			if (_TxtCourierNo != null)
			{
				_TxtCourierNo.KeyPress -= value2;
			}
			_TxtCourierNo = value;
			if (_TxtCourierNo != null)
			{
				_TxtCourierNo.KeyPress += value2;
			}
		}
	}

	internal virtual Button btnWeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnWeight_Click;
			if (_btnWeight != null)
			{
				_btnWeight.Click -= value2;
			}
			_btnWeight = value;
			if (_btnWeight != null)
			{
				_btnWeight.Click += value2;
			}
		}
	}

	internal virtual TextBox txtOrderIdForUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOrderIdForUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOrderIdForUpdate = value;
		}
	}

	internal virtual Label lblOrderId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrderId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrderId = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	internal virtual Button btnloadOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnloadOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnloadOrders_Click;
			if (_btnloadOrders != null)
			{
				_btnloadOrders.Click -= value2;
			}
			_btnloadOrders = value;
			if (_btnloadOrders != null)
			{
				_btnloadOrders.Click += value2;
			}
		}
	}

	internal virtual Button btnOsk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOsk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOsk_Click;
			if (_btnOsk != null)
			{
				_btnOsk.Click -= value2;
			}
			_btnOsk = value;
			if (_btnOsk != null)
			{
				_btnOsk.Click += value2;
			}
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
		this.components = new System.ComponentModel.Container();
		this.btnExit = new System.Windows.Forms.Button();
		this.grpBoxMain = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnUpdateWeight = new System.Windows.Forms.Button();
		this.txtWeight = new System.Windows.Forms.TextBox();
		this.btnWeight = new System.Windows.Forms.Button();
		this.txtOrderIdForUpdate = new System.Windows.Forms.TextBox();
		this.lblOrderId = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnloadOrders = new System.Windows.Forms.Button();
		this.btnOsk = new System.Windows.Forms.Button();
		this.TxtCourierNo = new System.Windows.Forms.TextBox();
		this.lblCourier = new System.Windows.Forms.Label();
		this.txtSearchWebOrder = new System.Windows.Forms.TextBox();
		this.chkIsDispatched = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.KeyTimer = new System.Windows.Forms.Timer(this.components);
		this.grpBoxMain.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(671, 427);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 6;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.grpBoxMain.Controls.Add(this.UiCtrlGridBar1);
		this.grpBoxMain.Controls.Add(this.GroupBox2);
		this.grpBoxMain.Controls.Add(this.GroupBox1);
		this.grpBoxMain.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxMain;
		location = new System.Drawing.Point(4, 0);
		groupBox.Location = location;
		this.grpBoxMain.Name = "grpBoxMain";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxMain;
		size = new System.Drawing.Size(726, 421);
		groupBox2.Size = size;
		this.grpBoxMain.TabIndex = 7;
		this.grpBoxMain.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 139);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(712, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 14;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 175);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(712, 237);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.GroupBox2.Controls.Add(this.btnUpdateWeight);
		this.GroupBox2.Controls.Add(this.txtWeight);
		this.GroupBox2.Controls.Add(this.btnWeight);
		this.GroupBox2.Controls.Add(this.txtOrderIdForUpdate);
		this.GroupBox2.Controls.Add(this.lblOrderId);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(396, 7);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(324, 126);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 13;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Update";
		System.Windows.Forms.Button button3 = this.btnUpdateWeight;
		location = new System.Drawing.Point(48, 52);
		button3.Location = location;
		this.btnUpdateWeight.Name = "btnUpdateWeight";
		System.Windows.Forms.Button button4 = this.btnUpdateWeight;
		size = new System.Drawing.Size(270, 42);
		button4.Size = size;
		this.btnUpdateWeight.TabIndex = 15;
		this.btnUpdateWeight.Text = "Update";
		this.btnUpdateWeight.UseVisualStyleBackColor = true;
		this.txtWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtWeight;
		location = new System.Drawing.Point(251, 18);
		textBox.Location = location;
		this.txtWeight.Name = "txtWeight";
		this.txtWeight.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtWeight;
		size = new System.Drawing.Size(68, 30);
		textBox2.Size = size;
		this.txtWeight.TabIndex = 14;
		System.Windows.Forms.Button button5 = this.btnWeight;
		location = new System.Drawing.Point(172, 17);
		button5.Location = location;
		this.btnWeight.Name = "btnWeight";
		System.Windows.Forms.Button button6 = this.btnWeight;
		size = new System.Drawing.Size(75, 32);
		button6.Size = size;
		this.btnWeight.TabIndex = 13;
		this.btnWeight.Text = "Get Weight";
		this.btnWeight.UseVisualStyleBackColor = true;
		this.txtOrderIdForUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtOrderIdForUpdate;
		location = new System.Drawing.Point(48, 19);
		textBox3.Location = location;
		this.txtOrderIdForUpdate.Name = "txtOrderIdForUpdate";
		this.txtOrderIdForUpdate.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtOrderIdForUpdate;
		size = new System.Drawing.Size(118, 30);
		textBox4.Size = size;
		this.txtOrderIdForUpdate.TabIndex = 8;
		this.lblOrderId.AutoSize = true;
		System.Windows.Forms.Label label = this.lblOrderId;
		location = new System.Drawing.Point(1, 28);
		label.Location = location;
		this.lblOrderId.Name = "lblOrderId";
		System.Windows.Forms.Label label2 = this.lblOrderId;
		size = new System.Drawing.Size(47, 13);
		label2.Size = size;
		this.lblOrderId.TabIndex = 9;
		this.lblOrderId.Text = "Order ID";
		this.GroupBox1.Controls.Add(this.btnloadOrders);
		this.GroupBox1.Controls.Add(this.btnOsk);
		this.GroupBox1.Controls.Add(this.TxtCourierNo);
		this.GroupBox1.Controls.Add(this.lblCourier);
		this.GroupBox1.Controls.Add(this.txtSearchWebOrder);
		this.GroupBox1.Controls.Add(this.chkIsDispatched);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(8, 7);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(382, 126);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 11;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search";
		System.Windows.Forms.Button button7 = this.btnloadOrders;
		location = new System.Drawing.Point(85, 88);
		button7.Location = location;
		this.btnloadOrders.Name = "btnloadOrders";
		System.Windows.Forms.Button button8 = this.btnloadOrders;
		size = new System.Drawing.Size(186, 23);
		button8.Size = size;
		this.btnloadOrders.TabIndex = 16;
		this.btnloadOrders.Text = "Load Unprocessed Orders";
		this.btnloadOrders.UseVisualStyleBackColor = true;
		this.btnOsk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnOsk.FlatAppearance.BorderSize = 0;
		System.Windows.Forms.Button button9 = this.btnOsk;
		location = new System.Drawing.Point(278, 69);
		button9.Location = location;
		this.btnOsk.Name = "btnOsk";
		System.Windows.Forms.Button button10 = this.btnOsk;
		size = new System.Drawing.Size(98, 42);
		button10.Size = size;
		this.btnOsk.TabIndex = 64;
		this.btnOsk.UseVisualStyleBackColor = true;
		this.TxtCourierNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox txtCourierNo = this.TxtCourierNo;
		location = new System.Drawing.Point(85, 52);
		txtCourierNo.Location = location;
		this.TxtCourierNo.Name = "TxtCourierNo";
		System.Windows.Forms.TextBox txtCourierNo2 = this.TxtCourierNo;
		size = new System.Drawing.Size(186, 30);
		txtCourierNo2.Size = size;
		this.TxtCourierNo.TabIndex = 11;
		this.lblCourier.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblCourier;
		location = new System.Drawing.Point(0, 63);
		label3.Location = location;
		this.lblCourier.Name = "lblCourier";
		System.Windows.Forms.Label label4 = this.lblCourier;
		size = new System.Drawing.Size(86, 13);
		label4.Size = size;
		this.lblCourier.TabIndex = 12;
		this.lblCourier.Text = "Courier / AWB #";
		this.txtSearchWebOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtSearchWebOrder;
		location = new System.Drawing.Point(85, 19);
		textBox5.Location = location;
		this.txtSearchWebOrder.Name = "txtSearchWebOrder";
		System.Windows.Forms.TextBox textBox6 = this.txtSearchWebOrder;
		size = new System.Drawing.Size(186, 30);
		textBox6.Size = size;
		this.txtSearchWebOrder.TabIndex = 8;
		this.chkIsDispatched.AutoSize = true;
		this.chkIsDispatched.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chkIsDispatched;
		location = new System.Drawing.Point(278, 31);
		checkBox.Location = location;
		this.chkIsDispatched.Name = "chkIsDispatched";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsDispatched;
		size = new System.Drawing.Size(109, 24);
		checkBox2.Size = size;
		this.chkIsDispatched.TabIndex = 10;
		this.chkIsDispatched.Text = "Dispatched";
		this.chkIsDispatched.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(4, 27);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label6.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "Web Order";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(731, 485);
		this.ClientSize = size;
		this.Controls.Add(this.grpBoxMain);
		this.Controls.Add(this.btnExit);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmWebstoreSales";
		this.ShowInTaskbar = false;
		this.Text = "Online Sales";
		this.grpBoxMain.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	public frmWebstoreSales()
	{
		base.Activated += frmWebstoreSales_Activated;
		base.Load += frmWebstoreSales_Load;
		base.KeyDown += frmWebstoreSales_KeyDown;
		__ENCAddToList(this);
		try
		{
			InitializeComponent();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmWebstoreSales_Activated(object sender, EventArgs e)
	{
		txtSearchWebOrder.Focus();
	}

	private void frmWebstoreSales_Load(object sender, EventArgs e)
	{
		try
		{
			chkIsDispatched.Checked = false;
			txtSearchWebOrder.Text = "";
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmSaleAndReturn.Name.ToString());
			if ((mobjControlList["BypassEConnectRestr"] == null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsWebShop").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
			{
				byPassRest = false;
				txtSearchWebOrder.ShortcutsEnabled = false;
				txtSearchWebOrder.ContextMenu = new ContextMenu();
				grdAllRecords.Enabled = false;
			}
			else
			{
				byPassRest = true;
				grdAllRecords.Enabled = true;
			}
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.DataSource = ((DataTable)grdAllRecords.DataSource).Clone();
				ApplyGridSettings();
			}
			grdAllRecords.Col = 0;
			if (grdAllRecords.FilterMode != FilterMode.None)
			{
			}
			lblCourier.Visible = false;
			TxtCourierNo.Visible = false;
			GroupBox2.Visible = false;
			Application.DoEvents();
			txtSearchWebOrder.Focus();
			Application.DoEvents();
			btnOsk.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			btnOsk.BackgroundImageLayout = ImageLayout.Zoom;
			txtSearchWebOrder.Font = new Font(txtSearchWebOrder.Font.FontFamily, 15f, FontStyle.Regular);
			TxtCourierNo.Font = new Font(TxtCourierNo.Font.FontFamily, 15f, FontStyle.Regular);
			txtWeight.Font = new Font(txtWeight.Font.FontFamily, 15f, FontStyle.Regular);
			txtOrderIdForUpdate.Font = new Font(txtOrderIdForUpdate.Font.FontFamily, 15f, FontStyle.Regular);
			chkIsDispatched.Font = new Font(chkIsDispatched.Font.FontFamily, 12f, FontStyle.Regular);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetPendingOrders(string condition = "")
	{
		try
		{
			string text = "";
			string text2 = "";
			text2 = ((!chkIsDispatched.Checked) ? "Processing" : "Processed");
			text = " Select distinct (OrderId) as [Order ID], shopid as [Shop Id], orderdate as [Order Date], CustomerNo, firstname+' '+lastname as [CustomerName],    Address, City,State, Country, Telephone, Status, sum(Isnull( Qty, 0)) as Quantity, sum(Isnull(itemamount, 0)) as [Amount],    sum(Isnull(discountamount, 0))  as [Discount Percent],  sum(Isnull( shippingcost, 0)) as [Shipping Cost], sum(Isnull( itemtotal, 0)) as [Total],   isnull(RedeemedPoints,0) as [Redeemed Points], isnull(RedeemedPointsValue,0) as [Redeemed Points Value],CASE WHEN isnull(IsProvisionalPoints,'false') = 'True' THEN 'True' ELSE\t'False' END as IsProvisionalPoints, 'Cancel' as [Cancel],Comments,   isnull(ProvisionalPoints,0) as [ProvisionalPoints], isnull(ProvisionalPointsValue,0) as [ProvisionalPointsValue], ISNULL(CourierNumber,'') as [Courier Number] from tblwebstoresale where status = '" + text2 + "' and ShopId = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " " + condition + "  group by OrderId, shopid,orderdate, CustomerNo,firstname,lastname,Address,City,State,Country,Telephone,Status,ProvisionalPoints,ProvisionalPointsValue,RedeemedPoints,RedeemedPointsValue,IsProvisionalPoints,Comments,CourierNumber ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.DataSource = null;
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception(ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private DataTable FilterOrders(string orderid)
	{
		try
		{
			return (DataTable)((DataTable)grdAllRecords.DataSource).Compute("OrderId = " + orderid + " ", "");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to cancel this order?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				string text = " update tblwebstoresale set status = 'Cancelled' where orderid = '" + grdAllRecords.GetValue("Order ID").ToString() + "'  ";
				SqlTransaction trans = sqlTransaction;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblWebstoresale";
				activityLog.SQL = text;
				activityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				sqlTransaction.Commit();
				sqlConnection.Close();
				GetPendingOrders();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			sqlConnection.Close();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			MyProject.Forms.frmSaleAndReturn.ReSetControls();
			string text = grdAllRecords.GetValue(0).ToString();
			string text2 = "";
			string text3 = "";
			text3 = ((!chkIsDispatched.Checked) ? "Processing" : "Processed");
			text2 = "  Select OrderId, max(isnull(ShippingCost, 0)) as ShippingCost, isnull(DiscountAmount,0) as DiscountPercent , ProductCode, Isnull(Qty, 0) as Qty, itemamount ,firstname+' '+lastname as [CustomerName],isnull(Address,'') as Address ,isnull(City,'') as City ,isnull(State,'') as State, isnull(Country,'') as Country,isnull(CustomerNo,'') as CustomerNo, isnull(RedeemedPoints,0) RedeemedPoints, isnull(RedeemedPointsValue,0) as RedeemedPointsValue, isnull(ProvisionalPoints,0) as [ProvisionalPoints], isnull(ProvisionalPointsValue,0) as [ProvisionalPointsValue] ,isnull(IsProvisionalPoints,'false') as IsProvisionalPoints,Isnull(comments,'') as Comments, ItemTotal, Status , ISNULL(CourierNumber,'') as [Courier Number], store_currency_id as [Store Currency Id]   from tblwebstoresale where status = '" + text3 + "' and Orderid = '" + text + "' and shopid = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "  group by OrderId,ShopId,DiscountAmount,ProductCode,Qty,firstname,lastname,Address,City,State,Country,CustomerNo,RedeemedPoints,RedeemedPointsValue, IsProvisionalPoints,ProvisionalPoints,ProvisionalPointsValue,comments, ItemTotal, Status, itemamount, CourierNumber,store_currency_id ";
			MyProject.Forms.frmSaleAndReturn.dtWebstoreSales = new DAL.DALReports().GetDataTable(text2);
			if (MyProject.Forms.frmSaleAndReturn.dtWebstoreSales.Rows.Count > 0)
			{
				MyProject.Forms.frmSaleAndReturn.OnlineStoreAction = "Load";
				Close();
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception(ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[2].FormatString = "";
				grdAllRecords.RootTable.Columns[4].FormatString = "";
				grdAllRecords.RootTable.Columns[5].FormatString = "";
				grdAllRecords.RootTable.Columns[6].FormatString = "";
				grdAllRecords.RootTable.Columns[7].FormatString = "";
				grdAllRecords.RootTable.Columns[9].FormatString = "";
				grdAllRecords.RootTable.Columns[8].FormatString = "";
				grdAllRecords.RootTable.Columns[10].FormatString = "";
				grdAllRecords.RootTable.Columns[9].FormatString = "";
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[2].Width = 140;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[3].FormatString = "";
				grdAllRecords.RootTable.Columns[3].Caption = "Customer No.";
				grdAllRecords.RootTable.Columns[16].FormatString = "";
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].Width = 150;
				grdAllRecords.RootTable.Columns[22].Visible = false;
				grdAllRecords.RootTable.Columns[21].FormatString = "";
				grdAllRecords.RootTable.Columns[21].Position = grdAllRecords.RootTable.Columns[17].Position + 1;
				grdAllRecords.RootTable.Columns[22].Position = grdAllRecords.RootTable.Columns[21].Position + 1;
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].Width = 150;
				grdAllRecords.RootTable.Columns[18].FormatString = "";
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[18].Width = 120;
				grdAllRecords.GroupByBoxVisible = false;
				grdAllRecords.TotalRow = InheritableBoolean.False;
				grdAllRecords.RecordNavigator = true;
				grdAllRecords.RootTable.Columns[19].ButtonStyle = ButtonStyle.ButtonCell;
				grdAllRecords.RootTable.Columns[19].ButtonDisplayMode = CellButtonDisplayMode.Always;
				if (mobjControlList["CancelEConnectOrder"] == null)
				{
					grdAllRecords.RootTable.Columns["Cancel"].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns["Cancel"].Visible = true;
				}
				if (!byPassRest)
				{
					grdAllRecords.FilterMode = FilterMode.None;
				}
				else
				{
					grdAllRecords.FilterMode = FilterMode.Automatic;
				}
				txtSearchWebOrder.Focus();
				grdAllRecords.RootTable.RowHeight = 25;
				grdAllRecords.HeaderFormatStyle.FontSize = 13f;
				grdAllRecords.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdAllRecords.ScrollBarWidth = 25;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception(ex2.Message);
			}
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

	private void frmWebstoreSales_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
			}
			if (OSK != null && ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false))
			{
				try
				{
					OSK.Kill();
					OSK.Close();
					OSK = null;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		try
		{
			if (grdAllRecords.GetRow().RowType == RowType.Record)
			{
				RowActionEventArgs e2 = default(RowActionEventArgs);
				grdAllRecords_RowDoubleClick(RuntimeHelpers.GetObjectValue(sender), e2);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtSearchWebOrder_KeyPress(object sender, KeyPressEventArgs e)
	{
		barcode = string.Empty;
		try
		{
			if (e.KeyChar == '\r')
			{
				e.Handled = false;
				if (txtSearchWebOrder.Text.Length > 0)
				{
					DataTable dataSource = (DataTable)grdAllRecords.DataSource;
					GetPendingOrders(" and OrderId like '%" + txtSearchWebOrder.Text + "%' ");
					if (grdAllRecords.RowCount == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No record found against order number " + txtSearchWebOrder.Text + " ");
						grdAllRecords.DataSource = dataSource;
						ApplyGridSettings();
					}
					if (grdAllRecords.RowCount == 1)
					{
						grdAllRecords_RowDoubleClick(null, null);
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("There are multiple records against order number " + txtSearchWebOrder.Text + " ");
					}
				}
				txtSearchWebOrder.Text = "";
			}
			if (byPassRest)
			{
				return;
			}
			barcode += Conversions.ToString(e.KeyChar);
			if (DateTime.Compare(lastTime, default(DateTime)) > 0)
			{
				if (DateTime.Now.Subtract(lastTime).Milliseconds > 60)
				{
					if (e.KeyChar != '\r' && e.KeyChar != '\b' && txtSearchWebOrder.Text.Length != 0)
					{
						txtSearchWebOrder.Text = "";
						e.Handled = true;
					}
				}
				else
				{
					e.Handled = false;
				}
			}
			lastTime = DateTime.Now;
			KeyTimer.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void KeyTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Now.Subtract(lastTime).Milliseconds > 60 && txtSearchWebOrder.Text.Length <= 2)
			{
				KeyTimer.Enabled = false;
				txtSearchWebOrder.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkIsDispatched_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (txtSearchWebOrder.Text.Length > 0)
			{
				GetPendingOrders(" and OrderId like '%" + txtSearchWebOrder.Text + "%' ");
			}
			else
			{
				GetPendingOrders(" and OrderId = '' ");
			}
			if (chkIsDispatched.Checked)
			{
				lblCourier.Visible = true;
				TxtCourierNo.Visible = true;
				GroupBox2.Visible = true;
				TxtCourierNo.Text = string.Empty;
				txtOrderIdForUpdate.Text = string.Empty;
				txtWeight.Text = string.Empty;
				btnloadOrders.Visible = false;
			}
			else
			{
				lblCourier.Visible = false;
				TxtCourierNo.Visible = false;
				GroupBox2.Visible = false;
				btnloadOrders.Visible = true;
			}
			txtSearchWebOrder.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnWeight_Click(object sender, EventArgs e)
	{
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("WeightMachinePort");
			if ((systemConfigurationValue.Length < 1) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "---Select---", TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a valid weighing scale port from system configuration screen.");
				return;
			}
			SerialPort serialPort = new SerialPort(systemConfigurationValue);
			serialPort.BaudRate = 9600;
			serialPort.Parity = Parity.None;
			serialPort.StopBits = StopBits.One;
			serialPort.DataBits = 8;
			serialPort.Handshake = Handshake.None;
			serialPort.DataReceived += DataReceivedHandler;
			serialPort.Open();
			Thread.Sleep(2000);
			serialPort.Close();
			string text = GlobalString.Replace("kg", "");
			double num = 0.0;
			num = ((text.Length <= 1) ? 0.0 : Convert.ToDouble(text));
			txtWeight.Text = num.ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private static void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
	{
		try
		{
			SerialPort serialPort = (SerialPort)sender;
			string text = serialPort.ReadExisting();
			text = text.Replace("P000000T000000\r\u0001", "");
			string[] array = text.Split(' ');
			string text2 = "";
			try
			{
				if ((array.Length > 1 && array != null) ? true : false)
				{
					text2 = array[1];
					GlobalString = text2;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0 && grdAllRecords.GetRow().RowType == RowType.Record)
			{
				txtOrderIdForUpdate.Text = grdAllRecords.GetValue("Order ID").ToString();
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

	private void btnUpdateWeight_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtWeight.Text.Length < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Invalid Weight.");
				return;
			}
			if (txtOrderIdForUpdate.Text.Length < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select an order.");
				return;
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string text = " update tblwebstoresale set ActualWeight = " + txtWeight.Text + " where orderid = '" + txtOrderIdForUpdate.Text + "'  ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblWebstoresale";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			sqlConnection.Close();
			ModUtlGlobalFunctions.ShowInformationMessage("Weight updated successfully.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TxtCourierNo_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar == '\r')
			{
				GetPendingOrders(" and CourierNumber = '" + TxtCourierNo.Text + "' ");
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

	private void grdAllRecords_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow().RowType == RowType.Record && grdAllRecords.RowCount > 0)
			{
				txtOrderIdForUpdate.Text = grdAllRecords.GetValue("Order ID").ToString();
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

	private void btnloadOrders_Click(object sender, EventArgs e)
	{
		try
		{
			GetPendingOrders();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOsk_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			txtSearchWebOrder.Focus();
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
