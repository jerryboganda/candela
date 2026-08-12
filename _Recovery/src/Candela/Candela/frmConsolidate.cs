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
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmConsolidate : Form, IGeneral
{
	private delegate void STRGeneratedEventHandler();

	private enum enumGrid
	{
		CR_id,
		Shop_id,
		Select_CR,
		Store,
		CR_Date,
		User_name,
		CR_Detail,
		Products_Detail,
		Buld_STR,
		ShopCode,
		ShopName
	}

	public enum GridCols
	{
		SR_No,
		Product_Pic,
		PrdCode,
		PrdName,
		PrdItemID,
		SizeCode,
		SizeName,
		SizeID,
		ColorID,
		ColorCode,
		ColorName,
		ArticleRate,
		SourceQty,
		ShopCodeQty,
		ShopCodePrevBal,
		TotalOrderQty,
		SrcBalQty,
		NetAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabReqDetail")]
	private TabControl _TabReqDetail;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkRaisePO")]
	private CheckBox _chkRaisePO;

	[AccessedThroughProperty("btnStep2")]
	private Button _btnStep2;

	[AccessedThroughProperty("ddlTempPOStore")]
	private ComboBox _ddlTempPOStore;

	[AccessedThroughProperty("lblTempPO")]
	private Label _lblTempPO;

	[AccessedThroughProperty("chkIncludeSourceQty")]
	private CheckBox _chkIncludeSourceQty;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnCloseCR")]
	private Button _btnCloseCR;

	private NameValueCollection mobjControlList;

	public string _CRIDs;

	public string _ShopIDs;

	public string _ConsolidateIDs;

	public string _RQs;

	public bool _ConsolidatedRQ;

	public string _ConsolidatedRQDetail;

	internal virtual TabControl TabReqDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabReqDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabReqDetail = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			ColumnActionEventHandler value3 = grdAllRecords_LinkClicked;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.LinkClicked -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.LinkClicked += value3;
			}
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

	internal virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShop = value;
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

	internal virtual CheckBox chkRaisePO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRaisePO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRaisePO_CheckedChanged;
			if (_chkRaisePO != null)
			{
				_chkRaisePO.CheckedChanged -= value2;
			}
			_chkRaisePO = value;
			if (_chkRaisePO != null)
			{
				_chkRaisePO.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnStep2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStep2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStep2_Click;
			if (_btnStep2 != null)
			{
				_btnStep2.Click -= value2;
			}
			_btnStep2 = value;
			if (_btnStep2 != null)
			{
				_btnStep2.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlTempPOStore
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlTempPOStore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlTempPOStore = value;
		}
	}

	internal virtual Label lblTempPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTempPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTempPO = value;
		}
	}

	internal virtual CheckBox chkIncludeSourceQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeSourceQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIncludeSourceQty = value;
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

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnFirst = value;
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
			_btnCancel = value;
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnPrevious = value;
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnDelete = value;
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnNext = value;
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnUpdate = value;
		}
	}

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnLast = value;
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
			_btnSave = value;
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnNew = value;
		}
	}

	internal virtual Button btnCloseCR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseCR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseCR_Click;
			if (_btnCloseCR != null)
			{
				_btnCloseCR.Click -= value2;
			}
			_btnCloseCR = value;
			if (_btnCloseCR != null)
			{
				_btnCloseCR.Click += value2;
			}
		}
	}

	public string CRIDs
	{
		get
		{
			return _CRIDs;
		}
		set
		{
			_CRIDs = value;
		}
	}

	public string ShopID
	{
		get
		{
			return _ShopIDs;
		}
		set
		{
			_ShopIDs = value;
		}
	}

	public string ConsolidateIDs
	{
		get
		{
			return _ConsolidateIDs;
		}
		set
		{
			_ConsolidateIDs = value;
		}
	}

	public string RQs
	{
		get
		{
			return _RQs;
		}
		set
		{
			_RQs = value;
		}
	}

	public bool ConsolidatedRQ
	{
		get
		{
			return _ConsolidatedRQ;
		}
		set
		{
			_ConsolidatedRQ = value;
		}
	}

	public string ConsolidatedRQDetail
	{
		get
		{
			return _ConsolidatedRQDetail;
		}
		set
		{
			_ConsolidatedRQDetail = value;
		}
	}

	[method: DebuggerNonUserCode]
	private event STRGeneratedEventHandler STRGenerated;

	public frmConsolidate()
	{
		STRGenerated += ConsolidatedReqAfterStr;
		base.KeyDown += frmConsolidate_KeyDown;
		base.Load += frmConsolidate_Load;
		__ENCAddToList(this);
		_ShopIDs = Conversions.ToString(0);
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
		this.TabReqDetail = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnCloseCR = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.chkRaisePO = new System.Windows.Forms.CheckBox();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnStep2 = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.chkIncludeSourceQty = new System.Windows.Forms.CheckBox();
		this.ddlTempPOStore = new System.Windows.Forms.ComboBox();
		this.lblTempPO = new System.Windows.Forms.Label();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabReqDetail.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.TabReqDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabReqDetail.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabReqDetail = this.TabReqDetail;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		tabReqDetail.Location = location;
		this.TabReqDetail.Name = "TabReqDetail";
		this.TabReqDetail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabReqDetail2 = this.TabReqDetail;
		System.Drawing.Size size = new System.Drawing.Size(1026, 664);
		tabReqDetail2.Size = size;
		this.TabReqDetail.TabIndex = 11;
		this.TabPage1.Controls.Add(this.Panel1);
		this.TabPage1.Controls.Add(this.chkIncludeSourceQty);
		this.TabPage1.Controls.Add(this.ddlTempPOStore);
		this.TabPage1.Controls.Add(this.lblTempPO);
		this.TabPage1.Controls.Add(this.ddlShop);
		this.TabPage1.Controls.Add(this.Label1);
		this.TabPage1.Controls.Add(this.grdAllRecords);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1018, 638);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Consolidated Requisition";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnCloseCR);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.chkRaisePO);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnStep2);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(3, 585);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1012, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 20;
		this.btnCloseCR.Anchor = System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnCloseCR;
		location = new System.Drawing.Point(619, 13);
		button.Location = location;
		this.btnCloseCR.Name = "btnCloseCR";
		System.Windows.Forms.Button button2 = this.btnCloseCR;
		size = new System.Drawing.Size(92, 23);
		button2.Size = size;
		this.btnCloseCR.TabIndex = 17;
		this.btnCloseCR.Text = "Close CR ";
		this.btnCloseCR.UseVisualStyleBackColor = true;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(964, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.chkRaisePO.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.chkRaisePO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkRaisePO;
		location = new System.Drawing.Point(842, 17);
		checkBox.Location = location;
		this.chkRaisePO.Name = "chkRaisePO";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRaisePO;
		size = new System.Drawing.Size(117, 17);
		checkBox2.Size = size;
		this.chkRaisePO.TabIndex = 16;
		this.chkRaisePO.Text = "Raise PO For Store";
		this.chkRaisePO.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnStep2.Anchor = System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnStep2;
		location = new System.Drawing.Point(717, 13);
		button13.Location = location;
		this.btnStep2.Name = "btnStep2";
		System.Windows.Forms.Button button14 = this.btnStep2;
		size = new System.Drawing.Size(119, 23);
		button14.Size = size;
		this.btnStep2.TabIndex = 15;
		this.btnStep2.Text = "Create Temp PO";
		this.btnStep2.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.chkIncludeSourceQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkIncludeSourceQty.Checked = true;
		this.chkIncludeSourceQty.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkIncludeSourceQty;
		location = new System.Drawing.Point(548, 9);
		checkBox3.Location = location;
		this.chkIncludeSourceQty.Name = "chkIncludeSourceQty";
		System.Windows.Forms.CheckBox checkBox4 = this.chkIncludeSourceQty;
		size = new System.Drawing.Size(172, 24);
		checkBox4.Size = size;
		this.chkIncludeSourceQty.TabIndex = 19;
		this.chkIncludeSourceQty.Text = "Include Source Order Quantity";
		this.chkIncludeSourceQty.UseVisualStyleBackColor = true;
		this.ddlTempPOStore.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlTempPOStore;
		location = new System.Drawing.Point(325, 9);
		comboBox.Location = location;
		this.ddlTempPOStore.Name = "ddlTempPOStore";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlTempPOStore;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.ddlTempPOStore.TabIndex = 18;
		this.lblTempPO.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTempPO;
		location = new System.Drawing.Point(236, 9);
		label.Location = location;
		this.lblTempPO.Name = "lblTempPO";
		System.Windows.Forms.Label label2 = this.lblTempPO;
		size = new System.Drawing.Size(80, 13);
		label2.Size = size;
		this.lblTempPO.TabIndex = 17;
		this.lblTempPO.Text = "Temp PO Store";
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlShop;
		location = new System.Drawing.Point(103, 9);
		comboBox3.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlShop;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.ddlShop.TabIndex = 14;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(8, 9);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(94, 13);
		label4.Size = size;
		this.Label1.TabIndex = 13;
		this.Label1.Text = "STR Source Shop";
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 74);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1008, 505);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 12;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(1, 45);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1017, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 11;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 668);
		this.ClientSize = size;
		this.Controls.Add(this.TabReqDetail);
		this.KeyPreview = true;
		this.Name = "frmConsolidate";
		this.ShowInTaskbar = false;
		this.Text = "Consolidated Requisition";
		this.TabReqDetail.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[2].ColumnType = ColumnType.CheckBox;
			grdAllRecords.RootTable.Columns[2].ActAsSelector = true;
			grdAllRecords.RootTable.Columns[6].ColumnType = ColumnType.Link;
			grdAllRecords.RootTable.Columns[7].ColumnType = ColumnType.Link;
			grdAllRecords.RootTable.Columns[0].Visible = true;
			grdAllRecords.RootTable.Columns[0].Caption = "CR No.";
			grdAllRecords.RootTable.Columns[0].Position = 3;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[8].ButtonText = "Build STR";
			grdAllRecords.RootTable.Columns[2].Width = 50;
			grdAllRecords.RootTable.Columns[3].Width = 150;
			grdAllRecords.RootTable.Columns[4].Width = 150;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].Width = 150;
			grdAllRecords.RootTable.Columns[5].Caption = "User Name";
			grdAllRecords.RootTable.Columns[6].Width = 150;
			grdAllRecords.RootTable.Columns[7].Width = 150;
			grdAllRecords.RootTable.Columns[8].Width = 150;
			grdAllRecords.RootTable.Columns[9].Width = 150;
			grdAllRecords.RootTable.Columns[10].Width = 150;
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
		try
		{
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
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
		try
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataTable dataSource2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = dataSource;
				ddlTempPOStore.DisplayMember = "Shop";
				ddlTempPOStore.ValueMember = "Shop ID";
				ddlTempPOStore.DataSource = dataSource2;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataTable dataSource2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable;
				ddlTempPOStore.DisplayMember = "Shop";
				ddlTempPOStore.ValueMember = "Shop ID";
				ddlTempPOStore.DataSource = filterDataFromDataTable2;
			}
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				if (ddlShop.Items.Count == 2)
				{
					ddlShop.SelectedIndex = 1;
				}
				else
				{
					ddlShop.SelectedIndex = 0;
				}
			}
			else
			{
				ddlShop.SelectedIndex = 0;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				if (ddlTempPOStore.Items.Count == 2)
				{
					ddlTempPOStore.SelectedIndex = 1;
				}
				else
				{
					ddlTempPOStore.SelectedIndex = 0;
				}
			}
			else
			{
				ddlTempPOStore.SelectedIndex = 0;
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
		try
		{
			string strSql = default(string);
			if (!ConsolidatedRQ)
			{
				strSql = "select distinct tblcrequisition.cr_id,tblcrequisition.shop_id,Cast(0 as bit) as [Select],tbldefshops.shop_name as [Received Shop],CR_date as [Date],tblsecurityuser.user_name,'CR Detail' as [CR Detail],'Products Detail' as [Products Detail],'' as [Build STR],tbldefshops.shop_code,tbldefshops.shop_name from tblcrequisition inner join tbldefshops on tbldefshops.shop_id=tblcrequisition.shop_id inner join tblRequisitionRequest on tblRequisitionRequest .consolidate_id=tblcrequisition.CR_id  inner join tblsecurityuser on tblsecurityuser.user_id=tblcrequisition.user_id where tblcrequisition.CR_id in (" + CRIDs + ") and tblcrequisition.shop_id in (" + ShopID + ") and tblRequisitionRequest.ro_id in (" + RQs + ") and tblRequisitionRequest.rq_status <> 'Close' ";
			}
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (grdAllRecords.GetCheckedRows().Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select any consolidated requisition to generate Temp PO.");
				return false;
			}
			GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(po_id,0)as POID from tblCRequistionDetail where cr_id=", gridEXRow.Cells[0].Value), " and PO_ID is not null  "));
				string value = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (!string.IsNullOrEmpty(value) && Convert.ToInt32(value) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Temp PO has already been created against CR: ", gridEXRow.Cells[0].Value)));
					grdAllRecords.Focus();
					return false;
				}
			}
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(!chkRaisePO.Checked, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ddlTempPOStore.SelectedValue, 0, TextCompare: false))))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select Temp PO Store.");
				ddlTempPOStore.Focus();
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

	private void frmConsolidate_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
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

	private void frmConsolidate_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProcessRequisitionReq.Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (ConsolidatedRQDetail == null)
			{
				GetAllRecords();
			}
			else
			{
				DataTable dataTable = new DALReports().GetDataTable(ConsolidatedRQDetail);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			ApplyGridSettings();
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				if (ddlShop.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					return;
				}
				int num = Conversions.ToInteger(grdAllRecords.GetValue(0));
				int num2 = Conversions.ToInteger(grdAllRecords.GetValue(1));
				string text = Conversions.ToString(grdAllRecords.GetValue(9));
				string shopName = Conversions.ToString(grdAllRecords.GetValue(10));
				string empty = string.Empty;
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT     NULL AS [sr no], '' AS product_pic, tblDefProducts.Product_code AS PrdCode, tblDefProducts.item_name AS PrdName,tblRequisitionRequestDetail.product_item_id as [PrdItemID], tblDefSizes.field_code AS sizecode,  tblDefSizes.field_name AS sizename, tblProductItem.Size_ID AS sizeid, tblProductItem.Combinition_id AS colorid, tblDefCombinitions.field_code AS colorcode,  tblDefCombinitions.field_name AS colorname, CONVERT(money, 0) AS [Source Qty],sum(tblRequisitionRequestDetail.approved_qty) - sum(ISNULL(tblRequisitionRequestDetail.STR_qty, 0)) AS [" + text, "], NULL AS ["), text), "-Prev Bal],sum(tblRequisitionRequestDetail.approved_qty )- sum(ISNULL(tblRequisitionRequestDetail.STR_qty, 0)) AS [Total Order Qty], CONVERT(money, 0) AS [Src.Bal Qty],cr_id,tblCRequisition.shop_id,"), ddlShop.SelectedValue), " as [From Shop ID],"), num2), " as [To Shop ID] "), " FROM         tblProductItem INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN "), " tblRequisitionRequestDetail ON tblProductItem.Product_Item_ID = tblRequisitionRequestDetail.product_item_id INNER JOIN "), " tblRequisitionRequest ON tblRequisitionRequestDetail.ro_id = tblRequisitionRequest.ro_id AND  "), " tblRequisitionRequestDetail.shop_id = tblRequisitionRequest.shop_id INNER JOIN "), " tblCRequisition ON tblRequisitionRequest.Consolidate_id = tblCRequisition.CR_id AND tblRequisitionRequest.shop_id = tblCRequisition.Shop_id "), " where tblCRequisition.cr_id="), num), " and tblCRequisition.shop_id="), num2), " and isnull(tblRequisitionRequestDetail.approved_qty,0) - ISNULL(tblRequisitionRequestDetail.STR_qty, 0) > 0 "), " group by tblRequisitionRequestDetail.product_item_id,tblDefProducts.Product_code,tblDefProducts.item_name,tblDefSizes.field_code,tblDefSizes.field_name,tblProductItem.Size_ID,tblProductItem.Combinition_id,tblDefCombinitions.field_code,tblDefCombinitions.field_name, tblCRequisition.CR_id,tblCRequisition.Shop_id"));
				DataTable dataTable = new DALReports().GetDataTable(empty);
				dataTable = GetProductsDetailForSTR(dataTable, text);
				STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
				STROneToOne sTROneToOne = new STROneToOne();
				sTROneToOne.FromShopID = Conversions.ToInteger(ddlShop.SelectedValue);
				sTROneToOne.ToShopID = num2;
				sTROneToOne.Inc_SourceQty = chkIncludeSourceQty.Checked;
				dataTable.AcceptChanges();
				int num3 = dataTable.Rows.Count - 1;
				int num4 = 0;
				string text2 = default(string);
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					text2 = text2 + "," + dataTable.Rows[num4][4].ToString();
					num4++;
				}
				sTROneToOne.Product_Item_IDs = Strings.Mid(text2, 2, Strings.Len(text2));
				DataTable dtShop = CreateDestinationShop(num2, shopName, text);
				Shop shop = new Shop();
				shop.ShopID = Conversions.ToInteger(ddlShop.SelectedValue);
				shop.ShopName = ddlShop.Text;
				shop.IncludeSourceQty = Conversions.ToBoolean("False");
				shop.STRMode = "OneToOne";
				MDIParent1 mdiParent = default(MDIParent1);
				foreach (Form openForm in Application.OpenForms)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
					{
						mdiParent = (MDIParent1)openForm;
					}
				}
				foreach (Form openForm2 in Application.OpenForms)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
					{
						openForm2.BringToFront();
						return;
					}
				}
				dataTable.Columns.RemoveAt(17);
				dataTable.Columns.RemoveAt(11);
				dataTable.Columns.Remove("cr_ID");
				dataTable.Columns.Remove("Shop_ID");
				dataTable.Columns.Remove("From Shop ID");
				dataTable.Columns.Remove("To Shop ID");
				frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dataTable, dtShop, shop, 0, 0, num, num2);
				ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration2, "frmSTRBeforeGeneration");
				frmSTRBeforeGeneration2.ControlBox = true;
				frmSTRBeforeGeneration2.FormBorderStyle = FormBorderStyle.Sizable;
				frmSTRBeforeGeneration2.MaximizeBox = true;
				frmSTRBeforeGeneration2.WindowState = FormWindowState.Maximized;
				frmSTRBeforeGeneration2.MdiParent = mdiParent;
				frmSTRBeforeGeneration2.Show();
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

	private void grdAllRecords_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 6)
			{
				MyProject.Forms.frmCRDetail.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmCRDetail.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmCRDetail.CRID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value);
				MyProject.Forms.frmCRDetail.ShopID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Value);
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmCRDetail, MyProject.Forms.frmCRDetail.Name);
				MyProject.Forms.frmCRDetail.ShowDialog();
			}
			else if (e.Column.Index == 7)
			{
				MyProject.Forms.frmProductDetail.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmProductDetail.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmProductDetail.CRID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value);
				MyProject.Forms.frmProductDetail.ShopID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Value);
				MyProject.Forms.frmProductDetail.SourceID = Conversions.ToInteger(ddlShop.SelectedValue);
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmProductDetail, MyProject.Forms.frmProductDetail.Name);
				MyProject.Forms.frmProductDetail.ShowDialog();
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

	private void btnStep2_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			if (!IsValidate())
			{
				return;
			}
			List<string> list = new List<string>();
			int tempPO_ShopID = 0;
			GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				if (num == 0)
				{
					num2 = Conversions.ToInteger(gridEXRow.Cells[1].Value);
				}
				tempPO_ShopID = Conversions.ToInteger(gridEXRow.Cells[1].Value);
				list.Add(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells[0].Value, ","), gridEXRow.Cells[1].Value)));
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(chkRaisePO.Checked & (num != 0), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num2, gridEXRow.Cells[1].Value, TextCompare: false))))
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select consolidated requisition of one store to generate Temp PO.");
					return;
				}
				num = checked(num + 1);
			}
			MyProject.Forms.frmTempPO.WindowState = FormWindowState.Normal;
			MyProject.Forms.frmTempPO._CR_Shop_IDs = list;
			if (chkRaisePO.Checked)
			{
				MyProject.Forms.frmTempPO.TempPO_ShopID = tempPO_ShopID;
				MyProject.Forms.frmTempPO.chkRaisePO = true;
			}
			else
			{
				MyProject.Forms.frmTempPO.TempPO_ShopID = Conversions.ToInteger(ddlTempPOStore.SelectedValue);
				MyProject.Forms.frmTempPO.chkRaisePO = false;
			}
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmTempPO, MyProject.Forms.frmTempPO.Name);
			MyProject.Forms.frmTempPO.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public DataTable GetProductsDetailForSTR(DataTable objDT, string shopCode)
	{
		checked
		{
			DataTable result = default(DataTable);
			try
			{
				STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
				objDT.Columns.Add("ProductPrice", typeof(double));
				objDT.Columns["ProductPrice"].Caption = "Article Rate";
				objDT.Columns["ProductPrice"].SetOrdinal(objDT.Columns.IndexOf("Source Qty"));
				objDT.Columns.Add("NetAmount", typeof(double), "isnull([ProductPrice],0) * isnull([" + shopCode + "],0)");
				objDT.Columns["NetAmount"].Caption = "Net Amount";
				objDT.Columns["NetAmount"].SetOrdinal(objDT.Columns.IndexOf("cr_id"));
				DataView defaultView = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy().DefaultView;
				int num = objDT.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					defaultView.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Item ID] = ", objDT.Rows[num2]["PrdItemID"]));
					if (defaultView.Count > 0)
					{
						objDT.Rows[num2]["ProductPrice"] = RuntimeHelpers.GetObjectValue(defaultView[0]["Price"]);
					}
					else
					{
						objDT.Rows[num2]["ProductPrice"] = 0;
					}
					objDT.Rows[num2]["sr No"] = num2 + 1;
					STROneToOne sTROneToOne = new STROneToOne();
					sTROneToOne.FromShopID = Conversions.ToInteger(objDT.Rows[num2]["From Shop ID"]);
					sTROneToOne.ToShopID = Conversions.ToInteger(objDT.Rows[num2]["To Shop ID"]);
					sTROneToOne.Product_Item_ID = Conversions.ToInteger(objDT.Rows[num2]["PrdItemID"]);
					double num5 = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne) : sTROneToOneDAL.SingleShopOrderedQty(sTROneToOne));
					double shopProductQtyInProcess = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
					objDT.Rows[num2]["Source Qty"] = num5;
					if (num5 <= 0.0)
					{
						objDT.Rows[num2][shopCode] = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(num5, objDT.Rows[num2][shopCode], TextCompare: false))
					{
						objDT.Rows[num2][shopCode] = num5;
					}
					objDT.Rows[num2][14] = shopProductQtyInProcess;
					objDT.Rows[num2]["Src.Bal Qty"] = num5 - shopProductQtyInProcess;
					num2++;
				}
				result = objDT;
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
	}

	private DataTable CreateDestinationShop(int shopID, string shopName, string shopCode)
	{
		DataTable dataTable = new DataTable();
		if (dataTable.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("ShopID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("ShopCode", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("ShopName", typeof(string));
			dataTable.Columns.Add(column3);
		}
		UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		DataRow dataRow = dataTable.NewRow();
		dataRow["ShopID"] = shopID;
		dataRow["ShopName"] = shopName;
		dataRow["ShopCode"] = shopCode;
		dataTable.Rows.Add(dataRow);
		return dataTable;
	}

	private void ConsolidatedReqAfterStr()
	{
		try
		{
			if (ConsolidatedRQDetail == null)
			{
				GetAllRecords();
			}
			else
			{
				DataTable dataTable = new DALReports().GetDataTable(ConsolidatedRQDetail);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			ApplyGridSettings();
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ConsolidatedReq()
	{
		STRGenerated?.Invoke();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCloseCR_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount == 0)
		{
			return;
		}
		if (grdAllRecords.GetCheckedRows().Length == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please select any consolidated requisition first.");
		}
		else
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to close CR?", MessageBoxDefaultButton.Button1) == DialogResult.No)
			{
				return;
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Update tblCRequisition set CStatus = 'Close' where CR_id = ", gridEXRow.Cells[0].Value), " "));
					SqlTransaction trans = sqlTransaction;
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblcrequisition";
					activityLog.SQL = text;
					activityLog.ShopID = Conversions.ToInteger(gridEXRow.Cells[1].Value);
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblRequisitionRequest set rq_status = 'Close' where Consolidate_id = ", gridEXRow.Cells[0].Value), " and shop_id = "), gridEXRow.Cells[1].Value), " "));
					SqlTransaction trans2 = sqlTransaction;
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
					activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblRequisitionRequest";
					activityLog.SQL = text;
					activityLog.ShopID = Conversions.ToInteger(gridEXRow.Cells[1].Value);
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
				sqlTransaction.Commit();
				if (!ConsolidatedRQ)
				{
					GetAllRecords();
				}
				else if (ConsolidatedRQDetail != null)
				{
					DataTable dataTable = new DALReports().GetDataTable(ConsolidatedRQDetail);
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	private void chkRaisePO_CheckedChanged(object sender, EventArgs e)
	{
		if (chkRaisePO.Checked)
		{
			if (ddlTempPOStore.DataSource == null)
			{
				ddlTempPOStore.Enabled = false;
				return;
			}
			ddlTempPOStore.SelectedIndex = 0;
			ddlTempPOStore.Enabled = false;
		}
		else
		{
			ddlTempPOStore.Enabled = true;
		}
	}
}
