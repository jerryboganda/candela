using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmTouchProduct : Form, IGeneral
{
	private enum EnumSubGroup
	{
		TouchGroupId,
		TouchSubGroupId,
		TouchSubGroupName,
		TouchhSubGroupOrder,
		TouchSubGroupColor,
		TouchSubGroupPicture
	}

	private enum EnumGridTouchScreen
	{
		Touch_Group_ID,
		Touch_Group_Name,
		Touch_Group_Order,
		Touch_Group_color_Code,
		Product_Pic
	}

	private enum EnumTab
	{
		Tab1,
		Tab2,
		Tab3
	}

	private enum EnumDtlGrid
	{
		Product_ItemId,
		Product_Code,
		Product_Name,
		Touch_Product_Name,
		Touch_Product_Order,
		Delete,
		ToucHSubGroupForProduct
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabTouchGroupDefinition")]
	private TabControl _tabTouchGroupDefinition;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtGroupOrder")]
	private TextBox _txtGroupOrder;

	[AccessedThroughProperty("txtGroupName")]
	private TextBox _txtGroupName;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboProductGroup")]
	private ComboBox _cboProductGroup;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("GridProductDefinition")]
	private GridEX _GridProductDefinition;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("ColorDialog1")]
	private ColorDialog _ColorDialog1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("btnProductPicture")]
	private Button _btnProductPicture;

	[AccessedThroughProperty("pbProductImage")]
	private PictureBox _pbProductImage;

	[AccessedThroughProperty("browseImage")]
	private OpenFileDialog _browseImage;

	[AccessedThroughProperty("btnDeletePict")]
	private LinkLabel _btnDeletePict;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("LblInfo")]
	private Label _LblInfo;

	[AccessedThroughProperty("ImgInfo")]
	private PictureBox _ImgInfo;

	[AccessedThroughProperty("lblSize")]
	private Label _lblSize;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("ImgInfoSub")]
	private PictureBox _ImgInfoSub;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnDeletePictSub")]
	private LinkLabel _btnDeletePictSub;

	[AccessedThroughProperty("btnProductPictureSub")]
	private Button _btnProductPictureSub;

	[AccessedThroughProperty("pbImageSub")]
	private PictureBox _pbImageSub;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtSubGroupName")]
	private TextBox _txtSubGroupName;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtSubGroupOrder")]
	private TextBox _txtSubGroupOrder;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("grdAllSubRecords")]
	private GridEX _grdAllSubRecords;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("cboSSGroup")]
	private ComboBox _cboSSGroup;

	[AccessedThroughProperty("browseImageSub")]
	private OpenFileDialog _browseImageSub;

	[AccessedThroughProperty("CboProSGroup")]
	private ComboBox _CboProSGroup;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	private NameValueCollection mobjControlList;

	private TouchScreen mobjModel;

	private int intPkId;

	private int intSubGId;

	private int vbMsgValue;

	private bool blnShowDuplicateMsg;

	private DataTable dtProductHelp;

	private List<TouchScreen> objTPList;

	private bool chack;

	private DataTable dtt;

	private DataTable delDT;

	private string strImageFileName;

	private string strImageSubFileName;

	private bool CheckDelePic;

	private bool IsForProductImgLoad;

	private bool IsValidationSub;

	private DataTable dt3;

	internal virtual TabControl tabTouchGroupDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabTouchGroupDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tabTouchGroupDefinition_Click;
			TabControlCancelEventHandler value3 = tabTouchGroupDefinition_Selecting;
			if (_tabTouchGroupDefinition != null)
			{
				_tabTouchGroupDefinition.Click -= value2;
				_tabTouchGroupDefinition.Selecting -= value3;
			}
			_tabTouchGroupDefinition = value;
			if (_tabTouchGroupDefinition != null)
			{
				_tabTouchGroupDefinition.Click += value2;
				_tabTouchGroupDefinition.Selecting += value3;
			}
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

	internal virtual TextBox txtGroupOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGroupOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtGroupOrder_KeyPress;
			if (_txtGroupOrder != null)
			{
				_txtGroupOrder.KeyPress -= value2;
			}
			_txtGroupOrder = value;
			if (_txtGroupOrder != null)
			{
				_txtGroupOrder.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtGroupName_Validating;
			if (_txtGroupName != null)
			{
				_txtGroupName.Validating -= value2;
			}
			_txtGroupName = value;
			if (_txtGroupName != null)
			{
				_txtGroupName.Validating += value2;
			}
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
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
			EventHandler value2 = btnSave_Click;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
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
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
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
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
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
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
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

	internal virtual ComboBox cboProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboProductGroup_SelectedValueChanged;
			EventHandler value3 = cboProductGroup_SelectedIndexChanged;
			if (_cboProductGroup != null)
			{
				_cboProductGroup.SelectedValueChanged -= value2;
				_cboProductGroup.SelectedIndexChanged -= value3;
			}
			_cboProductGroup = value;
			if (_cboProductGroup != null)
			{
				_cboProductGroup.SelectedValueChanged += value2;
				_cboProductGroup.SelectedIndexChanged += value3;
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
			_grdAllRecords = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual GroupBox gboxProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxProduct = value;
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual GridEX GridProductDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridProductDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = GridProductDefinition_UpdatingCell;
			ColumnActionEventHandler value3 = GridProductDefinition_ColumnButtonClick;
			if (_GridProductDefinition != null)
			{
				_GridProductDefinition.UpdatingCell -= value2;
				_GridProductDefinition.ColumnButtonClick -= value3;
			}
			_GridProductDefinition = value;
			if (_GridProductDefinition != null)
			{
				_GridProductDefinition.UpdatingCell += value2;
				_GridProductDefinition.ColumnButtonClick += value3;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual ColorDialog ColorDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ColorDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ColorDialog1 = value;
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

	internal virtual Button btnProductPicture
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductPicture_Click;
			if (_btnProductPicture != null)
			{
				_btnProductPicture.Click -= value2;
			}
			_btnProductPicture = value;
			if (_btnProductPicture != null)
			{
				_btnProductPicture.Click += value2;
			}
		}
	}

	internal virtual PictureBox pbProductImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbProductImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pbProductImage_MouseHover;
			if (_pbProductImage != null)
			{
				_pbProductImage.MouseHover -= value2;
			}
			_pbProductImage = value;
			if (_pbProductImage != null)
			{
				_pbProductImage.MouseHover += value2;
			}
		}
	}

	internal virtual OpenFileDialog browseImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _browseImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = browseImage_FileOk;
			if (_browseImage != null)
			{
				_browseImage.FileOk -= value2;
			}
			_browseImage = value;
			if (_browseImage != null)
			{
				_browseImage.FileOk += value2;
			}
		}
	}

	internal virtual LinkLabel btnDeletePict
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeletePict;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = btnDeletePict_LinkClicked;
			if (_btnDeletePict != null)
			{
				_btnDeletePict.LinkClicked -= value2;
			}
			_btnDeletePict = value;
			if (_btnDeletePict != null)
			{
				_btnDeletePict.LinkClicked += value2;
			}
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

	internal virtual Label LblInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblInfo = value;
		}
	}

	internal virtual PictureBox ImgInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImgInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImgInfo = value;
		}
	}

	internal virtual Label lblSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSize = value;
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual PictureBox ImgInfoSub
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImgInfoSub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImgInfoSub = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual LinkLabel btnDeletePictSub
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeletePictSub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			if (_btnDeletePictSub != null)
			{
				_btnDeletePictSub.LinkClicked -= value2;
			}
			_btnDeletePictSub = value;
			if (_btnDeletePictSub != null)
			{
				_btnDeletePictSub.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnProductPictureSub
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductPictureSub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductPictureSub_Click;
			if (_btnProductPictureSub != null)
			{
				_btnProductPictureSub.Click -= value2;
			}
			_btnProductPictureSub = value;
			if (_btnProductPictureSub != null)
			{
				_btnProductPictureSub.Click += value2;
			}
		}
	}

	internal virtual PictureBox pbImageSub
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbImageSub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbImageSub = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtSubGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubGroupName = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual TextBox txtSubGroupOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubGroupOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSubGroupOrder_KeyPress;
			if (_txtSubGroupOrder != null)
			{
				_txtSubGroupOrder.KeyPress -= value2;
			}
			_txtSubGroupOrder = value;
			if (_txtSubGroupOrder != null)
			{
				_txtSubGroupOrder.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual GridEX grdAllSubRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllSubRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdAllSubRecords_SelectionChanged;
			if (_grdAllSubRecords != null)
			{
				_grdAllSubRecords.SelectionChanged -= value2;
			}
			_grdAllSubRecords = value;
			if (_grdAllSubRecords != null)
			{
				_grdAllSubRecords.SelectionChanged += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	internal virtual ComboBox cboSSGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSSGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSSGroup_SelectedIndexChanged;
			if (_cboSSGroup != null)
			{
				_cboSSGroup.SelectedIndexChanged -= value2;
			}
			_cboSSGroup = value;
			if (_cboSSGroup != null)
			{
				_cboSSGroup.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual OpenFileDialog browseImageSub
	{
		[DebuggerNonUserCode]
		get
		{
			return _browseImageSub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = browseImageSub_FileOk;
			if (_browseImageSub != null)
			{
				_browseImageSub.FileOk -= value2;
			}
			_browseImageSub = value;
			if (_browseImageSub != null)
			{
				_browseImageSub.FileOk += value2;
			}
		}
	}

	internal virtual ComboBox CboProSGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _CboProSGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CboProSGroup_SelectedIndexChanged;
			if (_CboProSGroup != null)
			{
				_CboProSGroup.SelectedIndexChanged -= value2;
			}
			_CboProSGroup = value;
			if (_CboProSGroup != null)
			{
				_CboProSGroup.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	public frmTouchProduct()
	{
		base.FormClosing += frmTouchProduct_FormClosing;
		base.Load += frmTouchProduct_Load;
		base.Activated += frmTouchProduct_Activated;
		base.KeyDown += frmDefTouchScreen_KeyDown;
		__ENCAddToList(this);
		vbMsgValue = 6;
		blnShowDuplicateMsg = true;
		dtProductHelp = new DataTable();
		objTPList = new List<TouchScreen>();
		dtt = new DataTable();
		delDT = new DataTable();
		strImageFileName = "";
		strImageSubFileName = "";
		CheckDelePic = false;
		IsForProductImgLoad = false;
		IsValidationSub = false;
		dt3 = new DataTable();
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
		this.tabTouchGroupDefinition = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.ImgInfo = new System.Windows.Forms.PictureBox();
		this.LblInfo = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblSize = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnDeletePict = new System.Windows.Forms.LinkLabel();
		this.btnProductPicture = new System.Windows.Forms.Button();
		this.pbProductImage = new System.Windows.Forms.PictureBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtGroupName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtGroupOrder = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.ImgInfoSub = new System.Windows.Forms.PictureBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnDeletePictSub = new System.Windows.Forms.LinkLabel();
		this.btnProductPictureSub = new System.Windows.Forms.Button();
		this.pbImageSub = new System.Windows.Forms.PictureBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cboSSGroup = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtSubGroupName = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtSubGroupOrder = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.grdAllSubRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GridProductDefinition = new Janus.Windows.GridEX.GridEX();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.CboProSGroup = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboProductGroup = new System.Windows.Forms.ComboBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.ColorDialog1 = new System.Windows.Forms.ColorDialog();
		this.browseImage = new System.Windows.Forms.OpenFileDialog();
		this.browseImageSub = new System.Windows.Forms.OpenFileDialog();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.tabTouchGroupDefinition.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ImgInfo).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbProductImage).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPage3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ImgInfoSub).BeginInit();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbImageSub).BeginInit();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllSubRecords).BeginInit();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridProductDefinition).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabTouchGroupDefinition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabTouchGroupDefinition.Controls.Add(this.TabPage1);
		this.tabTouchGroupDefinition.Controls.Add(this.TabPage3);
		this.tabTouchGroupDefinition.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.tabTouchGroupDefinition;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.tabTouchGroupDefinition.Name = "tabTouchGroupDefinition";
		this.tabTouchGroupDefinition.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabTouchGroupDefinition;
		System.Drawing.Size size = new System.Drawing.Size(1028, 500);
		tabControl2.Size = size;
		this.tabTouchGroupDefinition.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
		this.tabTouchGroupDefinition.TabIndex = 0;
		this.TabPage1.Controls.Add(this.ImgInfo);
		this.TabPage1.Controls.Add(this.LblInfo);
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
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
		size = new System.Drawing.Size(1020, 474);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Touch Group Definition";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.ImgInfo.ErrorImage = null;
		System.Windows.Forms.PictureBox imgInfo = this.ImgInfo;
		location = new System.Drawing.Point(605, 27);
		imgInfo.Location = location;
		this.ImgInfo.Name = "ImgInfo";
		System.Windows.Forms.PictureBox imgInfo2 = this.ImgInfo;
		size = new System.Drawing.Size(30, 26);
		imgInfo2.Size = size;
		this.ImgInfo.TabIndex = 60;
		this.ImgInfo.TabStop = false;
		this.LblInfo.AutoSize = true;
		this.LblInfo.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label lblInfo = this.LblInfo;
		location = new System.Drawing.Point(653, 27);
		lblInfo.Location = location;
		System.Windows.Forms.Label lblInfo2 = this.LblInfo;
		size = new System.Drawing.Size(220, 0);
		lblInfo2.MaximumSize = size;
		this.LblInfo.Name = "LblInfo";
		System.Windows.Forms.Label lblInfo3 = this.LblInfo;
		size = new System.Drawing.Size(0, 13);
		lblInfo3.Size = size;
		this.LblInfo.TabIndex = 59;
		this.GroupBox2.Controls.Add(this.lblSize);
		this.GroupBox2.Controls.Add(this.Button1);
		this.GroupBox2.Controls.Add(this.Panel2);
		this.GroupBox2.Controls.Add(this.btnDeletePict);
		this.GroupBox2.Controls.Add(this.btnProductPicture);
		this.GroupBox2.Controls.Add(this.pbProductImage);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(351, 8);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(248, 176);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 58;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Group Customization";
		this.lblSize.AutoSize = true;
		this.lblSize.BackColor = System.Drawing.Color.SlateGray;
		this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSize.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Label label = this.lblSize;
		location = new System.Drawing.Point(133, 104);
		label.Location = location;
		this.lblSize.Name = "lblSize";
		System.Windows.Forms.Label label2 = this.lblSize;
		size = new System.Drawing.Size(105, 13);
		label2.Size = size;
		this.lblSize.TabIndex = 59;
		this.lblSize.Text = "Size must be 46 x 47";
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(8, 124);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(115, 43);
		button2.Size = size;
		this.Button1.TabIndex = 13;
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(10, 19);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(111, 100);
		panel2.Size = size;
		this.Panel2.TabIndex = 56;
		this.btnDeletePict.AutoSize = true;
		this.btnDeletePict.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDeletePict.LinkColor = System.Drawing.Color.Red;
		System.Windows.Forms.LinkLabel linkLabel = this.btnDeletePict;
		location = new System.Drawing.Point(216, 22);
		linkLabel.Location = location;
		this.btnDeletePict.Name = "btnDeletePict";
		System.Windows.Forms.LinkLabel linkLabel2 = this.btnDeletePict;
		size = new System.Drawing.Size(19, 13);
		linkLabel2.Size = size;
		this.btnDeletePict.TabIndex = 55;
		this.btnDeletePict.TabStop = true;
		this.btnDeletePict.Text = "    ";
		this.btnDeletePict.Visible = false;
		this.btnDeletePict.VisitedLinkColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button3 = this.btnProductPicture;
		location = new System.Drawing.Point(129, 125);
		button3.Location = location;
		this.btnProductPicture.Name = "btnProductPicture";
		System.Windows.Forms.Button button4 = this.btnProductPicture;
		size = new System.Drawing.Size(112, 42);
		button4.Size = size;
		this.btnProductPicture.TabIndex = 29;
		this.btnProductPicture.UseVisualStyleBackColor = true;
		this.pbProductImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.PictureBox pictureBox = this.pbProductImage;
		location = new System.Drawing.Point(130, 19);
		pictureBox.Location = location;
		this.pbProductImage.Name = "pbProductImage";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbProductImage;
		size = new System.Drawing.Size(111, 100);
		pictureBox2.Size = size;
		this.pbProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pbProductImage.TabIndex = 30;
		this.pbProductImage.TabStop = false;
		this.GroupBox1.Controls.Add(this.txtGroupName);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtGroupOrder);
		this.GroupBox1.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(8, 8);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(337, 176);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 57;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtGroupName;
		location = new System.Drawing.Point(90, 19);
		textBox.Location = location;
		this.txtGroupName.Name = "txtGroupName";
		System.Windows.Forms.TextBox textBox2 = this.txtGroupName;
		size = new System.Drawing.Size(235, 20);
		textBox2.Size = size;
		this.txtGroupName.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(13, 23);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(67, 13);
		label4.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "Group Name";
		System.Windows.Forms.TextBox textBox3 = this.txtGroupOrder;
		location = new System.Drawing.Point(90, 50);
		textBox3.Location = location;
		this.txtGroupOrder.Name = "txtGroupOrder";
		System.Windows.Forms.TextBox textBox4 = this.txtGroupOrder;
		size = new System.Drawing.Size(235, 20);
		textBox4.Size = size;
		this.txtGroupOrder.TabIndex = 1;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(15, 54);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(65, 13);
		label6.Size = size;
		this.Label3.TabIndex = 10;
		this.Label3.Text = "Group Order";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(11, 220);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 249);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 12;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPage3.Controls.Add(this.ImgInfoSub);
		this.TabPage3.Controls.Add(this.Label4);
		this.TabPage3.Controls.Add(this.GroupBox3);
		this.TabPage3.Controls.Add(this.GroupBox4);
		this.TabPage3.Controls.Add(this.grdAllSubRecords);
		this.TabPage3.Controls.Add(this.UiCtrlGridBar3);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage3;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage3;
		size = new System.Drawing.Size(1020, 474);
		tabPage6.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "Touch Sub Groups";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.ImgInfoSub.ErrorImage = null;
		System.Windows.Forms.PictureBox imgInfoSub = this.ImgInfoSub;
		location = new System.Drawing.Point(605, 27);
		imgInfoSub.Location = location;
		this.ImgInfoSub.Name = "ImgInfoSub";
		System.Windows.Forms.PictureBox imgInfoSub2 = this.ImgInfoSub;
		size = new System.Drawing.Size(30, 26);
		imgInfoSub2.Size = size;
		this.ImgInfoSub.TabIndex = 66;
		this.ImgInfoSub.TabStop = false;
		this.Label4.AutoSize = true;
		this.Label4.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(653, 27);
		label7.Location = location;
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(220, 0);
		label8.MaximumSize = size;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label9 = this.Label4;
		size = new System.Drawing.Size(0, 13);
		label9.Size = size;
		this.Label4.TabIndex = 65;
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.Button2);
		this.GroupBox3.Controls.Add(this.Panel3);
		this.GroupBox3.Controls.Add(this.btnDeletePictSub);
		this.GroupBox3.Controls.Add(this.btnProductPictureSub);
		this.GroupBox3.Controls.Add(this.pbImageSub);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(351, 8);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(248, 176);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 64;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Sub Group Customization";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.SlateGray;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Label label10 = this.Label5;
		location = new System.Drawing.Point(133, 104);
		label10.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label11 = this.Label5;
		size = new System.Drawing.Size(105, 13);
		label11.Size = size;
		this.Label5.TabIndex = 59;
		this.Label5.Text = "Size must be 46 x 47";
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(8, 124);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(115, 43);
		button6.Size = size;
		this.Button2.TabIndex = 13;
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(10, 19);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(111, 100);
		panel4.Size = size;
		this.Panel3.TabIndex = 56;
		this.btnDeletePictSub.AutoSize = true;
		this.btnDeletePictSub.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDeletePictSub.LinkColor = System.Drawing.Color.Red;
		System.Windows.Forms.LinkLabel linkLabel3 = this.btnDeletePictSub;
		location = new System.Drawing.Point(216, 22);
		linkLabel3.Location = location;
		this.btnDeletePictSub.Name = "btnDeletePictSub";
		System.Windows.Forms.LinkLabel linkLabel4 = this.btnDeletePictSub;
		size = new System.Drawing.Size(19, 13);
		linkLabel4.Size = size;
		this.btnDeletePictSub.TabIndex = 55;
		this.btnDeletePictSub.TabStop = true;
		this.btnDeletePictSub.Text = "    ";
		this.btnDeletePictSub.Visible = false;
		this.btnDeletePictSub.VisitedLinkColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button7 = this.btnProductPictureSub;
		location = new System.Drawing.Point(129, 125);
		button7.Location = location;
		this.btnProductPictureSub.Name = "btnProductPictureSub";
		System.Windows.Forms.Button button8 = this.btnProductPictureSub;
		size = new System.Drawing.Size(112, 42);
		button8.Size = size;
		this.btnProductPictureSub.TabIndex = 29;
		this.btnProductPictureSub.UseVisualStyleBackColor = true;
		this.pbImageSub.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.PictureBox pictureBox3 = this.pbImageSub;
		location = new System.Drawing.Point(130, 19);
		pictureBox3.Location = location;
		this.pbImageSub.Name = "pbImageSub";
		System.Windows.Forms.PictureBox pictureBox4 = this.pbImageSub;
		size = new System.Drawing.Size(111, 100);
		pictureBox4.Size = size;
		this.pbImageSub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pbImageSub.TabIndex = 30;
		this.pbImageSub.TabStop = false;
		this.GroupBox4.Controls.Add(this.cboSSGroup);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.txtSubGroupName);
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.txtSubGroupOrder);
		this.GroupBox4.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(8, 8);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(337, 176);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 63;
		this.GroupBox4.TabStop = false;
		this.cboSSGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSSGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSSGroup;
		location = new System.Drawing.Point(108, 20);
		comboBox.Location = location;
		this.cboSSGroup.Name = "cboSSGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSSGroup;
		size = new System.Drawing.Size(223, 21);
		comboBox2.Size = size;
		this.cboSSGroup.TabIndex = 13;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label12 = this.Label8;
		location = new System.Drawing.Point(15, 20);
		label12.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label13 = this.Label8;
		size = new System.Drawing.Size(36, 13);
		label13.Size = size;
		this.Label8.TabIndex = 12;
		this.Label8.Text = "Group";
		System.Windows.Forms.TextBox textBox5 = this.txtSubGroupName;
		location = new System.Drawing.Point(108, 52);
		textBox5.Location = location;
		this.txtSubGroupName.Name = "txtSubGroupName";
		System.Windows.Forms.TextBox textBox6 = this.txtSubGroupName;
		size = new System.Drawing.Size(223, 20);
		textBox6.Size = size;
		this.txtSubGroupName.TabIndex = 0;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label14 = this.Label6;
		location = new System.Drawing.Point(13, 52);
		label14.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label15 = this.Label6;
		size = new System.Drawing.Size(89, 13);
		label15.Size = size;
		this.Label6.TabIndex = 9;
		this.Label6.Text = "Sub Group Name";
		System.Windows.Forms.TextBox textBox7 = this.txtSubGroupOrder;
		location = new System.Drawing.Point(108, 83);
		textBox7.Location = location;
		this.txtSubGroupOrder.Name = "txtSubGroupOrder";
		System.Windows.Forms.TextBox textBox8 = this.txtSubGroupOrder;
		size = new System.Drawing.Size(223, 20);
		textBox8.Size = size;
		this.txtSubGroupOrder.TabIndex = 1;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label16 = this.Label7;
		location = new System.Drawing.Point(13, 86);
		label16.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label17 = this.Label7;
		size = new System.Drawing.Size(87, 13);
		label17.Size = size;
		this.Label7.TabIndex = 10;
		this.Label7.Text = "Sub Group Order";
		this.grdAllSubRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllSubRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllSubRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllSubRecords.EmptyRows = true;
		this.grdAllSubRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllSubRecords.GroupByBoxVisible = false;
		this.grdAllSubRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllSubRecords;
		location = new System.Drawing.Point(11, 220);
		gridEX3.Location = location;
		this.grdAllSubRecords.Name = "grdAllSubRecords";
		this.grdAllSubRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllSubRecords;
		size = new System.Drawing.Size(999, 249);
		gridEX4.Size = size;
		this.grdAllSubRecords.TabIndex = 62;
		this.grdAllSubRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllSubRecords.Tag = "";
		this.grdAllSubRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPage2.Controls.Add(this.GridProductDefinition);
		this.TabPage2.Controls.Add(this.gboxProduct);
		this.TabPage2.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage8.Padding = padding;
		System.Windows.Forms.TabPage tabPage9 = this.TabPage2;
		size = new System.Drawing.Size(1020, 474);
		tabPage9.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Touch Product Definition";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GridProductDefinition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridProductDefinition.ColumnAutoResize = true;
		this.GridProductDefinition.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridProductDefinition.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridProductDefinition.GroupByBoxVisible = false;
		this.GridProductDefinition.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridProductDefinition = this.GridProductDefinition;
		location = new System.Drawing.Point(7, 174);
		gridProductDefinition.Location = location;
		this.GridProductDefinition.Name = "GridProductDefinition";
		this.GridProductDefinition.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridProductDefinition2 = this.GridProductDefinition;
		size = new System.Drawing.Size(999, 297);
		gridProductDefinition2.Size = size;
		this.GridProductDefinition.TabIndex = 16;
		this.GridProductDefinition.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridProductDefinition.Tag = "NotSearchScreen";
		this.GridProductDefinition.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.gboxProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gboxProduct.Controls.Add(this.CboProSGroup);
		this.gboxProduct.Controls.Add(this.Label9);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.Label1);
		this.gboxProduct.Controls.Add(this.cboProductGroup);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.gboxProduct;
		location = new System.Drawing.Point(3, 16);
		groupBox9.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox10 = this.gboxProduct;
		size = new System.Drawing.Size(997, 120);
		groupBox10.Size = size;
		this.gboxProduct.TabIndex = 15;
		this.gboxProduct.TabStop = false;
		this.CboProSGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CboProSGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cboProSGroup = this.CboProSGroup;
		location = new System.Drawing.Point(113, 49);
		cboProSGroup.Location = location;
		this.CboProSGroup.Name = "CboProSGroup";
		System.Windows.Forms.ComboBox cboProSGroup2 = this.CboProSGroup;
		size = new System.Drawing.Size(204, 21);
		cboProSGroup2.Size = size;
		this.CboProSGroup.TabIndex = 12;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label18 = this.Label9;
		location = new System.Drawing.Point(9, 57);
		label18.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label19 = this.Label9;
		size = new System.Drawing.Size(98, 13);
		label19.Size = size;
		this.Label9.TabIndex = 11;
		this.Label9.Text = "Product Sub Group";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label20 = this.Label1;
		location = new System.Drawing.Point(9, 19);
		label20.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label21 = this.Label1;
		size = new System.Drawing.Size(76, 13);
		label21.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Product Group";
		this.cboProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboProductGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboProductGroup;
		location = new System.Drawing.Point(113, 16);
		comboBox3.Location = location;
		this.cboProductGroup.Name = "cboProductGroup";
		System.Windows.Forms.ComboBox comboBox4 = this.cboProductGroup;
		size = new System.Drawing.Size(204, 21);
		comboBox4.Size = size;
		this.cboProductGroup.TabIndex = 0;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(327, 86);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label22 = this.lblProduct;
		location = new System.Drawing.Point(9, 87);
		label22.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label23 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label23.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(0, 498);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel6.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(962, 1);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 1);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 1);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 1);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 1);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.browseImage.FileName = "OpenFileDialog1";
		this.browseImage.Filter = "BMP Files|*.bmp|GIF Files|*.gif|JPEG Files|*.jpg";
		this.browseImageSub.FileName = "browseImageSub";
		this.browseImageSub.Filter = "BMP Files|*.bmp|GIF Files|*.gif|JPEG Files|*.jpg";
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 189);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1002, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 11;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlGridBar3.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(8, 189);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllSubRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(1002, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 61;
		this.UiCtrlGridBar3.TabStop = false;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.HSCode = "";
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(114, 82);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.NotForDiscount = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.RRP = 0.0;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(204, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 0;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(3, 142);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridProductDefinition;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1003, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar2.TabIndex = 14;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 548);
		this.ClientSize = size;
		this.Controls.Add(this.tabTouchGroupDefinition);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmTouchProduct";
		this.Text = "Touch Screen ";
		this.tabTouchGroupDefinition.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ImgInfo).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbProductImage).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPage3.ResumeLayout(false);
		this.TabPage3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ImgInfoSub).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbImageSub).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllSubRecords).EndInit();
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridProductDefinition).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private DataTable GetProductHelp()
	{
		if ((GridProductDefinition.RowCount == 0) & (dtProductHelp != null))
		{
			dtProductHelp = null;
		}
		if (dtProductHelp == null)
		{
			dtProductHelp = new DataTable();
		}
		if ((dtProductHelp.Columns.Count <= 0) & (GridProductDefinition.RowCount == 0))
		{
			DataColumn column = new DataColumn("Product ItemId", typeof(int));
			dtProductHelp.Columns.Add(column);
			DataColumn column2 = new DataColumn("Product Code", typeof(string));
			dtProductHelp.Columns.Add(column2);
			DataColumn column3 = new DataColumn("Product Name", typeof(string));
			dtProductHelp.Columns.Add(column3);
			DataColumn column4 = new DataColumn("Touch Product Name", typeof(string));
			dtProductHelp.Columns.Add(column4);
			DataColumn column5 = new DataColumn("Touch Product Order", typeof(string));
			dtProductHelp.Columns.Add(column5);
			DataColumn column6 = new DataColumn("Delete", typeof(string));
			dtProductHelp.Columns.Add(column6);
		}
		if (GridProductDefinition.RowCount > 0)
		{
			dtProductHelp = (DataTable)GridProductDefinition.DataSource;
		}
		if (!dtProductHelp.Constraints.Contains("Product ItemId"))
		{
			UniqueConstraint constraint = new UniqueConstraint("Product ItemId", dtProductHelp.Columns["Product ItemId"], isPrimaryKey: true);
			dtProductHelp.Constraints.Add(constraint);
		}
		DataRow dataRow = dtProductHelp.Rows.Find(uiCtrlProductCode.ProductItemID);
		int count = dtProductHelp.Rows.Count;
		FillModel();
		if (!dtProductHelp.Columns.Contains("Touch_SubGroup_Id"))
		{
			dtProductHelp.Columns.Add("Touch_SubGroup_Id", typeof(int));
		}
		DataRow dataRow2 = dtProductHelp.NewRow();
		dataRow2["Product ItemId"] = uiCtrlProductCode.ProductItemID;
		dataRow2["Product Code"] = uiCtrlProductCode.ProductCode;
		dataRow2["Product Name"] = uiCtrlProductCode.ProductName;
		dataRow2["Touch Product Name"] = "";
		dataRow2["Touch Product Order"] = 0;
		dataRow2["Delete"] = "Delete";
		if (CboProSGroup.SelectedValue == null)
		{
			dataRow2["Touch_SubGroup_Id"] = 0;
		}
		else
		{
			dataRow2["Touch_SubGroup_Id"] = RuntimeHelpers.GetObjectValue(CboProSGroup.SelectedValue);
		}
		dtProductHelp.Rows.InsertAt(dataRow2, 0);
		GridProductDefinition.DataSource = null;
		GridProductDefinition.DataSource = dtProductHelp;
		GridProductDefinition.RetrieveStructure();
		GridProductDefinition.RootTable.Columns["Touch_SubGroup_Id"].Visible = false;
		ApplyProductGridSettings();
		if (dtProductHelp.Columns.Contains("Touch_SubGroup_Id"))
		{
			dtProductHelp.Columns.Remove("Touch_SubGroup_Id");
		}
		DataTable result = default(DataTable);
		return result;
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].Width = 200;
			grdAllRecords.RootTable.Columns[1].Width = 500;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[4].Caption = "Group Pic";
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySubGridSettings(string Condition = "")
	{
		pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
		grdAllSubRecords.RootTable.Columns[1].Visible = false;
		grdAllSubRecords.RootTable.Columns[4].Visible = false;
		grdAllSubRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
		grdAllSubRecords.RootTable.Columns[3].FormatString = "";
		txtSubGroupOrder.MaxLength = 9;
		txtSubGroupName.MaxLength = 50;
	}

	private void ApplyProductGridSettings()
	{
		try
		{
			GridProductDefinition.RootTable.Columns[0].Visible = false;
			GridProductDefinition.RootTable.Columns[4].FormatString = string.Empty;
			GridProductDefinition.RootTable.Columns[2].EditType = EditType.NoEdit;
			GridProductDefinition.RootTable.Columns[1].EditType = EditType.NoEdit;
			GridProductDefinition.RootTable.Columns[5].Visible = true;
			GridProductDefinition.RootTable.Columns[5].Selectable = true;
			GridProductDefinition.RootTable.Columns[5].ButtonStyle = ButtonStyle.ButtonCell;
			GridProductDefinition.RootTable.Columns[5].ButtonDisplayMode = CellButtonDisplayMode.Always;
			GridProductDefinition.RootTable.Columns[5].Width = 30;
			GridProductDefinition.RootTable.Columns[4].Width = 50;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, GridProductDefinition.Name, GridProductDefinition);
			GridProductDefinition.RootTable.Columns[6].FormatString = string.Empty;
			GridProductDefinition.RootTable.Columns[6].Visible = false;
			GridProductDefinition.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			GridProductDefinition.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (tabTouchGroupDefinition.SelectedIndex == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
					grdAllRecords.Enabled = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					if (mobjControlList["btnSave"] == null)
					{
						btnSave.Enabled = false;
					}
					else
					{
						btnSave.Enabled = true;
					}
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = true;
					SetNavigationButtons(Mode);
					grdAllRecords.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					if (mobjControlList["btnUpdate"] == null)
					{
						btnUpdate.Enabled = false;
					}
					else
					{
						btnUpdate.Enabled = true;
					}
					if (mobjControlList["btnDelete"] == null)
					{
						btnDelete.Enabled = false;
					}
					else
					{
						btnDelete.Enabled = true;
					}
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdAllRecords.Enabled = true;
					grdAllRecords.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdAllRecords.Enabled = true;
					grdAllRecords.Focus();
				}
			}
			else if (tabTouchGroupDefinition.SelectedIndex == 1)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					if (mobjControlList["btnUpdate"] == null)
					{
						btnUpdate.Enabled = false;
					}
					else
					{
						btnUpdate.Enabled = true;
					}
					if (mobjControlList["btnDelete"] == null)
					{
						btnDelete.Enabled = false;
					}
					else
					{
						btnDelete.Enabled = true;
					}
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdAllSubRecords.Enabled = true;
					grdAllSubRecords.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					if (mobjControlList["btnSave"] == null)
					{
						btnSave.Enabled = false;
					}
					else
					{
						btnSave.Enabled = true;
					}
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = true;
					SetNavigationButtons(Mode);
					grdAllSubRecords.Enabled = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (tabTouchGroupDefinition.SelectedIndex == 0)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
					{
						DialogResult dialogResult = DialogResult.Yes;
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
						if (dialogResult == DialogResult.Yes)
						{
							if (grdAllRecords.GetValue(4) != null)
							{
								if (grdAllRecords.GetValue(4).ToString().Trim()
									.Length > 0)
								{
									GC.Collect();
									GC.WaitForPendingFinalizers();
									File.Delete(Application.StartupPath + "\\Images\\Groups\\" + grdAllRecords.GetValue(4).ToString());
									pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								}
								else
								{
									pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
									strImageFileName = "";
								}
							}
							if (new TouchScreenDAL().Deleted(mobjModel))
							{
								int num = grdAllRecords.Row;
								GetAllRecords();
								FillCombos();
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
								CheckDelePic = false;
								grdAllRecords_SelectionChanged(null, null);
								if (num > grdAllRecords.RowCount - 1)
								{
									num = grdAllRecords.RowCount - 1;
								}
								if (num >= 0)
								{
									grdAllRecords.Row = num;
								}
							}
						}
					}
				}
				else if (tabTouchGroupDefinition.SelectedIndex == 1)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
					{
						DialogResult dialogResult2 = DialogResult.Yes;
						dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
						if (dialogResult2 == DialogResult.Yes)
						{
							if (grdAllSubRecords.GetValue(5) != null)
							{
								if (grdAllSubRecords.GetValue(5).ToString().Trim()
									.Length > 0)
								{
									GC.Collect();
									GC.WaitForPendingFinalizers();
									File.Delete(Application.StartupPath + "\\Images\\Groups\\" + grdAllSubRecords.GetValue(5).ToString());
									pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								}
								else
								{
									pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
									strImageSubFileName = "";
								}
							}
							if (new TouchScreenDAL().DeletedSub(mobjModel))
							{
								ReSetControls();
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
								GetAllRecords("SubGroups");
								grdAllSubRecords_SelectionChanged(null, null);
							}
						}
					}
				}
				else
				{
					DialogResult dialogResult3 = DialogResult.Yes;
					dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult3 == DialogResult.Yes)
					{
						TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
						if (touchScreenDAL.DeleteProducts(Conversions.ToInteger(cboProductGroup.SelectedValue), Conversions.ToInteger(CboProSGroup.SelectedValue), mobjModel))
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.New);
							cboProductGroup_SelectedIndexChanged(null, null);
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				txtGroupName.Focus();
				MessageBox.Show("Dependent record exists you can't delete this record", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		object instance = new TouchScreenDAL();
		dataTable = (DataTable)NewLateBinding.LateGet(instance, null, "GetTuchGroups", new object[0], null, null, null);
		dataTable2 = (DataTable)NewLateBinding.LateGet(instance, null, "GetTuchGroups", new object[0], null, null, null);
		cboProductGroup.ValueMember = dataTable.Columns["Touch_Group_ID"].ColumnName.ToString();
		cboProductGroup.DisplayMember = dataTable.Columns["Touch_Group_Name"].ColumnName.ToString();
		cboSSGroup.ValueMember = dataTable2.Columns["Touch_Group_ID"].ColumnName.ToString();
		cboSSGroup.DisplayMember = dataTable2.Columns["Touch_Group_Name"].ColumnName.ToString();
		DataRow dataRow = dataTable.NewRow();
		dataRow["Touch_Group_ID"] = 0;
		dataRow["Touch_Group_Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataTable.Rows.InsertAt(dataRow, 0);
		DataRow dataRow2 = dataTable2.NewRow();
		dataRow2["Touch_Group_ID"] = 0;
		dataRow2["Touch_Group_Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataTable2.Rows.InsertAt(dataRow2, 0);
		cboProductGroup.DataSource = dataTable;
		cboProductGroup.SelectedIndex = 0;
		cboSSGroup.DataSource = dataTable2;
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new TouchScreen();
			TouchScreen touchScreen = mobjModel;
			touchScreen.TouchGroupID = intPkId;
			touchScreen.Touch_Group_ID = Conversions.ToInteger(cboSSGroup.SelectedValue);
			touchScreen.TouchGroupName = txtGroupName.Text.Trim();
			touchScreen.TouchSubGroupName = txtSubGroupName.Text.Trim();
			touchScreen.ProductItemID = Conversions.ToString(uiCtrlProductCode.ProductItemID);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupOrder.Text, "", TextCompare: false) == 0)
			{
				touchScreen.TouchGroup_Orders = 0;
			}
			else
			{
				touchScreen.TouchGroup_Orders = Conversions.ToInteger(txtGroupOrder.Text.Trim());
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSubGroupOrder.Text, "", TextCompare: false) == 0)
			{
				touchScreen.TouchSubGroup_Orders = 0;
			}
			else
			{
				touchScreen.TouchSubGroup_Orders = Conversions.ToInteger(txtSubGroupOrder.Text.Trim());
			}
			touchScreen.SColor = $"#{ColorDialog1.Color.R:X2}{ColorDialog1.Color.G:X2}{ColorDialog1.Color.B:X2}";
			touchScreen.SColorSub = $"#{ColorDialog1.Color.R:X2}{ColorDialog1.Color.G:X2}{ColorDialog1.Color.B:X2}";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "SubGroups", TextCompare: false) == 0)
			{
				touchScreen.TouchSubGroupID = intSubGId;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(browseImageSub.FileName, "", TextCompare: false) != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(pbImageSub.ImageLocation, Application.StartupPath + "\\Images\\noImageAvailable.jpg", TextCompare: false) == 0)
					{
						touchScreen.SubProductPic = "";
					}
					else
					{
						touchScreen.SubProductPic = txtSubGroupName.Text + Path.GetExtension(browseImageSub.FileName);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(browseImage.FileName, "", TextCompare: false) != 0)
			{
				touchScreen.ProductPic = txtGroupName.Text + Path.GetExtension(browseImage.FileName);
			}
			touchScreen.ActivityLog.LogGroup = "Definition";
			touchScreen.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			touchScreen = null;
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "SubGroups", TextCompare: false) == 0)
			{
				DataTable dataTable = new DataTable();
				TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
				int touch_Group_ID = Conversions.ToInteger(cboSSGroup.SelectedValue);
				dataTable = (DataTable)touchScreenDAL.GetAllTuochSubGroups(touch_Group_ID);
				grdAllSubRecords.DataSource = dataTable;
				grdAllSubRecords.RetrieveStructure();
				ApplySubGridSettings();
			}
			else
			{
				DataTable all = new TouchScreenDAL().GetAll();
				grdAllRecords.DataSource = all;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				ModUtlGlobalFunctions.AddTouchScreenListToHashTable();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			if (tabTouchGroupDefinition.SelectedIndex == 0)
			{
				if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgTouchNameRequired"));
					txtGroupName.Focus();
					return false;
				}
				FillModel();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
				{
					return new TouchScreenDAL().IsValidateForDelete(mobjModel);
				}
				new TouchScreenDAL().IsValidateForSave(mobjModel);
			}
			else if (tabTouchGroupDefinition.SelectedIndex == 1)
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					if (cboSSGroup.SelectedIndex <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please Select any Group First");
						cboSSGroup.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSubGroupName.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Sub Group Name field is required.");
						txtSubGroupName.Focus();
						return false;
					}
				}
				FillModel("SubGroups");
				if (IsValidationSub)
				{
					new TouchScreenDAL().IsValidateForSaveSub(mobjModel);
				}
			}
			else if (tabTouchGroupDefinition.SelectedIndex == 2)
			{
				DataTable dataTable = (DataTable)GridProductDefinition.DataSource;
				dataTable.AcceptChanges();
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Touch Product Name"].ToString(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Product name should not be empty");
						return false;
					}
				}
			}
			else
			{
				if (tabTouchGroupDefinition.SelectedIndex == 1 && GridProductDefinition.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("There must be one record in the grid");
					return false;
				}
				FillModel();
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
		try
		{
			intPkId = 0;
			intSubGId = 0;
			txtGroupName.Text = string.Empty;
			txtGroupName.Tag = null;
			txtGroupOrder.Text = string.Empty;
			txtSubGroupName.Text = string.Empty;
			txtSubGroupOrder.Text = string.Empty;
			txtGroupName.Focus();
			Panel2.BackColor = Color.FromArgb(36, 99, 163);
			Panel3.BackColor = Color.FromArgb(36, 99, 163);
			ColorDialog1.Color = Color.FromArgb(36, 99, 163);
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			browseImage.FileName = "";
			browseImageSub.FileName = "";
			CheckDelePic = false;
			btnDeletePict.Visible = false;
			btnDeletePictSub.Visible = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (tabTouchGroupDefinition.SelectedIndex == 0)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.New))
					{
						DialogResult dialogResult = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult == DialogResult.Yes && new TouchScreenDAL().Add(mobjModel))
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
							if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
							{
								Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
							}
							if (strImageFileName.Trim().Length > 0)
							{
								string text = txtGroupName.Text + Path.GetExtension(strImageFileName);
								CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text);
							}
							GetAllRecords();
							FillCombos();
							short num = (short)(grdAllRecords.RowCount - 1);
							short num2 = 0;
							while (true)
							{
								short num3 = num2;
								short num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.TouchGroupID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
							ReSetControls();
						}
					}
				}
				else if (tabTouchGroupDefinition.SelectedIndex == 1)
				{
					IsValidationSub = true;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(pbImageSub.ImageLocation, Application.StartupPath + "\\Images\\noImageAvailable.jpg", TextCompare: false) == 0)
					{
						strImageSubFileName = "";
					}
					if (IsValidate(global::Utility.Utility.EnumDataMode.New))
					{
						DialogResult dialogResult2 = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult2 == DialogResult.Yes && new TouchScreenDAL().AddSub(mobjModel))
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
							if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
							{
								Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
							}
							if (strImageSubFileName.Trim().Length > 0)
							{
								string text2 = txtSubGroupName.Text + Path.GetExtension(strImageSubFileName);
								CreateImageThumbnailSub(strImageSubFileName, Application.StartupPath + "\\images\\Groups\\" + text2);
							}
							short num5 = (short)(grdAllRecords.RowCount - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[0].Value, mobjModel.TouchGroupID, TextCompare: false))
								{
									grdAllRecords.Row = num6;
									break;
								}
								num6 = (short)unchecked(num6 + 1);
							}
							GetAllRecords("SubGroups");
							ReSetControls();
						}
					}
				}
				else
				{
					DialogResult dialogResult3 = DialogResult.Yes;
					if (GridProductDefinition.RecordCount <= 0)
					{
						if (cboProductGroup.SelectedIndex <= 0)
						{
							MessageBox.Show("Please Select any Product Group First", "Select any Product Group", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						else if (dt3.Rows.Count > 0)
						{
							if (CboProSGroup.SelectedIndex <= 0)
							{
								MessageBox.Show("Please Select any Product Sub Group First", "Select any Product Sub Group", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							else
							{
								MessageBox.Show("Grid is Empty, Please Select any Product", "Grid is Empty", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
						else
						{
							MessageBox.Show("Grid is Empty, Please Select any Product", "Grid is Empty", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
					else
					{
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult3 == DialogResult.Yes)
						{
							if (CboProSGroup.SelectedIndex == 0)
							{
								MessageBox.Show("Please Select any Product Sub Group First", "Select any Product Sub Group", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							else if (IsValidate(global::Utility.Utility.EnumDataMode.New))
							{
								FillGridModel();
								if (CboProSGroup.SelectedIndex > 0)
								{
									CboProSGroup.SelectedIndex = 0;
								}
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (tabTouchGroupDefinition.SelectedIndex == 1)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("Sub group name already exists."), TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						txtSubGroupName.Focus();
					}
					else
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Sub Group order already exists", TextCompare: false) != 0)
						{
							txtSubGroupName.Focus();
							throw ex2;
						}
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						txtSubGroupOrder.Focus();
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtGroupName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Group order already exists", TextCompare: false) != 0)
					{
						txtGroupName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtGroupOrder.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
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
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				DialogResult dialogResult3;
				if (tabTouchGroupDefinition.SelectedIndex == 0)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
					{
						DialogResult dialogResult = DialogResult.Yes;
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						if (dialogResult == DialogResult.Yes && new TouchScreenDAL().Update(mobjModel))
						{
							if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
							{
								Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
							}
							if (CheckDelePic && grdAllRecords.GetValue(4) != null)
							{
								if (grdAllRecords.GetValue(4).ToString().Trim()
									.Length > 0)
								{
									GC.Collect();
									GC.WaitForPendingFinalizers();
									File.Delete(Application.StartupPath + "\\Images\\Groups\\" + grdAllRecords.GetValue(4).ToString());
									pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								}
								else
								{
									pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
									strImageFileName = "";
								}
							}
							if (strImageFileName.Length > 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Path.GetExtension(strImageFileName), "", TextCompare: false) != 0)
								{
									string text = txtGroupName.Text + Path.GetExtension(strImageFileName);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text, TextCompare: false) != 0)
									{
										CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text);
									}
								}
								strImageFileName = "";
							}
							GetAllRecords();
							FillCombos();
							short num = (short)(grdAllRecords.RowCount - 1);
							short num2 = 0;
							while (true)
							{
								short num3 = num2;
								short num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.TouchGroupID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								CheckDelePic = false;
							}
						}
					}
				}
				else if (tabTouchGroupDefinition.SelectedIndex == 1)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
					{
						DialogResult dialogResult2 = DialogResult.Yes;
						dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						if (dialogResult2 == DialogResult.Yes && new TouchScreenDAL().UpdateSub(mobjModel))
						{
							if (CheckDelePic && grdAllSubRecords.GetValue(5) != null)
							{
								if (grdAllSubRecords.GetValue(5).ToString().Trim()
									.Length > 0)
								{
									GC.Collect();
									GC.WaitForPendingFinalizers();
									File.Delete(Application.StartupPath + "\\Images\\Groups\\" + grdAllSubRecords.GetValue(5).ToString());
									pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								}
								else
								{
									pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
									strImageSubFileName = "";
								}
							}
							if (strImageSubFileName.Length > 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Path.GetExtension(strImageSubFileName), "", TextCompare: false) != 0)
								{
									string text2 = txtSubGroupName.Text + Path.GetExtension(strImageSubFileName);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strImageSubFileName, Application.StartupPath + "\\images\\Groups\\" + text2, TextCompare: false) != 0)
									{
										CreateImageThumbnailSub(strImageSubFileName, Application.StartupPath + "\\images\\Groups\\" + text2);
									}
								}
								strImageSubFileName = "";
							}
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							GetAllRecords("SubGroups");
							short num5 = (short)(grdAllSubRecords.RowCount - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllSubRecords.GetRow(num6).Cells[1].Value, mobjModel.TouchSubGroupID, TextCompare: false))
								{
									grdAllSubRecords.Row = num6;
									break;
								}
								num6 = (short)unchecked(num6 + 1);
							}
							grdAllSubRecords_SelectionChanged(null, null);
							CheckDelePic = false;
						}
					}
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					dialogResult3 = DialogResult.Yes;
					if (dt3.Rows.Count <= 0)
					{
						goto IL_05b9;
					}
					if (CboProSGroup.SelectedIndex > 0)
					{
						dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						goto IL_05b9;
					}
					MessageBox.Show("Please Select any Product Sub Group First", "Select any Product Sub Group", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				goto end_IL_0002;
				IL_05b9:
				if (CboProSGroup.SelectedIndex < 0)
				{
					dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult3 == DialogResult.Yes)
				{
					TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
					TouchScreen objTouchScreen = new TouchScreen();
					string text3 = "";
					text3 = Conversions.ToString(0);
					touchScreenDAL.DeleteProducts(Conversions.ToInteger(cboProductGroup.SelectedValue), Conversions.ToInteger(CboProSGroup.SelectedValue), objTouchScreen);
					FillGridModel();
					if (CboProSGroup.SelectedIndex > 0)
					{
						CboProSGroup.SelectedIndex = 0;
					}
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
				}
				end_IL_0002:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtGroupName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Group order already exists", TextCompare: false) != 0)
					{
						txtGroupName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtGroupOrder.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmTouchProduct_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmTouchProduct_Load(object sender, EventArgs e)
	{
		try
		{
			ImgInfo.Image = Image.FromFile(Application.StartupPath + "\\Images\\Candela_info.png");
			ImgInfoSub.Image = Image.FromFile(Application.StartupPath + "\\Images\\Candela_info.png");
			chack = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			GetAllRecords();
			ReSetControls();
			FillCombos();
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			btnDeletePict.Visible = false;
			btnDeletePictSub.Visible = false;
			Button1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_color.png");
			Button2.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_color.png");
			btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
			btnProductPictureSub.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
			btnDeletePict.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
			btnDeletePictSub.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmTouchProduct_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				if (tabTouchGroupDefinition.SelectedIndex == 0)
				{
					ReSetControls();
					return;
				}
				if (tabTouchGroupDefinition.SelectedIndex == 1)
				{
					ReSetControls();
					cboSSGroup.SelectedIndex = 0;
					return;
				}
				ReSetControls();
				cboProductGroup.SelectedIndex = 0;
				cboProductGroup_SelectedIndexChanged(null, null);
				GridProductDefinition.DataSource = null;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				if (tabTouchGroupDefinition.SelectedIndex == 0)
				{
					grdAllRecords_SelectionChanged(null, null);
					return;
				}
				if (tabTouchGroupDefinition.SelectedIndex == 1)
				{
					grdAllSubRecords_SelectionChanged(null, null);
					return;
				}
				cboProductGroup_SelectedIndexChanged(null, null);
				cboProductGroup.SelectedIndex = 0;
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
			if (tabTouchGroupDefinition.SelectedIndex == 1)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Sub Group Name already exists");
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (tabTouchGroupDefinition.SelectedIndex == 0)
				{
					Button button = (Button)sender;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						grdAllRecords.Row = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (grdAllRecords.Row > 0)
						{
							grdAllRecords.Row -= 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if (grdAllRecords.Row >= 0)
						{
							grdAllRecords.Row += 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						grdAllRecords.Row = grdAllRecords.RowCount - 1;
					}
					return;
				}
				Button button2 = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button2.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					GridProductDefinition.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button2.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (GridProductDefinition.Row > 0)
					{
						GridProductDefinition.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button2.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (GridProductDefinition.Row >= 0)
					{
						GridProductDefinition.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button2.Name, btnLast.Name, TextCompare: false) == 0)
				{
					GridProductDefinition.Row = GridProductDefinition.RowCount - 1;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (tabTouchGroupDefinition.SelectedIndex != 0)
			{
				return;
			}
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else
				{
					if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
					{
						return;
					}
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtGroupName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtGroupOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					try
					{
						string str = Strings.Replace(Conversions.ToString(grdAllRecords.GetValue(3)), "#", "");
						string value = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 1, 2)));
						string value2 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 3, 2)));
						string value3 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 5, 2)));
						Panel2.BackColor = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						ColorDialog1.Color = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						browseImage.FileName = Application.StartupPath + "\\Images\\Groups\\" + grdAllRecords.GetValue(4).ToString();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Panel2.BackColor = Color.FromArgb(36, 99, 163);
						ColorDialog1.Color = Color.FromArgb(36, 99, 163);
						ProjectData.ClearProjectError();
					}
					try
					{
						if (grdAllRecords.GetValue(4) != null)
						{
							if (grdAllRecords.GetValue(4).ToString().Trim()
								.Length > 0)
							{
								pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\Groups\\" + grdAllRecords.GetValue(4).ToString();
								strImageFileName = Application.StartupPath + "\\images\\Groups\\" + grdAllRecords.GetValue(4).ToString();
								btnDeletePict.Visible = true;
							}
							else
							{
								pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								strImageFileName = "";
								btnDeletePict.Visible = false;
							}
						}
					}
					catch (FileNotFoundException ex3)
					{
						ProjectData.SetProjectError(ex3);
						FileNotFoundException ex4 = ex3;
						pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
						strImageFileName = "";
						btnDeletePict.Visible = false;
						btnDeletePictSub.Visible = false;
						ProjectData.ClearProjectError();
					}
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
				string text = string.Empty;
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
				}
				e.Row.Cells[1].Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " (", grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[1], AggregateFunction.Count)), ") "));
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

	private void frmDefTouchScreen_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Touch Screen");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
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

	private void txtGroupName_Validating(object sender, CancelEventArgs e)
	{
	}

	public object PopulateProductGroups()
	{
		try
		{
			DataTable dataTable = new DataTable();
			object instance = new TouchScreenDAL();
			dataTable = (DataTable)NewLateBinding.LateGet(instance, null, "GetTuchGroups", new object[0], null, null, null);
			cboProductGroup.ValueMember = dataTable.Columns["Touch_Group_ID"].ColumnName.ToString();
			cboProductGroup.DisplayMember = dataTable.Columns["Touch_Group_Name"].ColumnName.ToString();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Touch_Group_ID"] = 0;
			dataRow["Touch_Group_Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboProductGroup.DataSource = dataTable;
			cboProductGroup.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (cboProductGroup.SelectedIndex > 0)
			{
				if (CboProSGroup.SelectedValue != null)
				{
					if (CboProSGroup.SelectedIndex <= 0)
					{
						MessageBox.Show("Please Select any Product Sub Group First", "Select any Product Sub Group", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						GetProductHelp();
					}
				}
				else
				{
					GetProductHelp();
				}
			}
			else
			{
				MessageBox.Show("Please Select any Product Group first.", "Candela");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("This Product already exist. Please select any other Product.", "Product already exist", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
	}

	private void cboProductGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (CboProSGroup.SelectedIndex >= 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		try
		{
			objTPList.Clear();
			if (cboProductGroup.SelectedIndex < 0)
			{
				return;
			}
			int groupId = Conversions.ToInteger(cboProductGroup.SelectedValue);
			dataTable = (DataTable)touchScreenDAL.GetAllTuochProducts(groupId, "ProductGroupQuerry");
			GridProductDefinition.DataSource = dataTable;
			GridProductDefinition.RetrieveStructure();
			ApplyProductGridSettings();
			if (tabTouchGroupDefinition.SelectedIndex == 2)
			{
				if (GridProductDefinition.RowCount > 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(2));
					chack = true;
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(2));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void FillGridModel()
	{
		try
		{
			DataTable dataTable = (DataTable)GridProductDefinition.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row in dataTable.Rows)
			{
				object obj = new TouchScreen();
				NewLateBinding.LateSet(obj, null, "TouchProduct_Item_ID", new object[1] { RuntimeHelpers.GetObjectValue(row["Product ItemID"]) }, null, null);
				NewLateBinding.LateSet(obj, null, "Touch_Group_ID", new object[1] { RuntimeHelpers.GetObjectValue(cboProductGroup.SelectedValue) }, null, null);
				NewLateBinding.LateSet(obj, null, "Touch_SubGroup_IDPRO", new object[1] { RuntimeHelpers.GetObjectValue(CboProSGroup.SelectedValue) }, null, null);
				NewLateBinding.LateSet(obj, null, "TouchProduct_Name", new object[1] { RuntimeHelpers.GetObjectValue(row["Touch Product Name"]) }, null, null);
				NewLateBinding.LateSet(obj, null, "Touch_Product_order", new object[1] { RuntimeHelpers.GetObjectValue(row["Touch Product Order"]) }, null, null);
				objTPList.Add((TouchScreen)obj);
			}
			TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
			touchScreenDAL.Add1(objTPList);
			objTPList.Clear();
			dtProductHelp.Dispose();
			dtProductHelp.Clear();
			cboProductGroup_SelectedIndexChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void RefrishGridModel()
	{
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GridProductDefinition_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		GridProductDefinition.AllowDelete = InheritableBoolean.True;
		if (GridProductDefinition.RowCount == 0)
		{
			GridProductDefinition.DataSource = null;
		}
		else
		{
			GridProductDefinition.Delete();
		}
	}

	private void txtGroupOrder_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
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

	private void GridProductDefinition_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 4 && !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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

	private void tabTouchGroupDefinition_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 0)
			{
				grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
			}
			else
			{
				cboProductGroup_SelectedIndexChanged(null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (ColorDialog1.ShowDialog() != DialogResult.Cancel)
			{
				Panel2.BackColor = ColorDialog1.Color;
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

	private void btnProductPicture_Click(object sender, EventArgs e)
	{
		IsForProductImgLoad = true;
		browseImage.ShowDialog();
	}

	private void browseImage_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			strImageFileName = browseImage.FileName;
			Image image = Image.FromFile(browseImage.FileName);
			pbProductImage.ImageLocation = strImageFileName;
			btnDeletePict.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidImgFile"));
			ProjectData.ClearProjectError();
		}
	}

	public void CreateImageThumbnail(string ImagePath, string newPath)
	{
		try
		{
			Bitmap bitmap = new Bitmap(ImagePath);
			int num = bitmap.Width;
			int num2 = bitmap.Height;
			string text = txtGroupName.Text + Path.GetExtension(strImageFileName);
			pbProductImage.Image.Save(Application.StartupPath + "\\images\\Groups\\" + text, ImageFormat.Jpeg);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void pbProductImage_MouseHover(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetValue(4) != null && grdAllRecords.GetValue(4).ToString().Trim()
				.Length > 0)
			{
				btnDeletePict.Visible = true;
				btnDeletePictSub.Visible = true;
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

	private void btnDeletePict_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			CheckDelePic = true;
			browseImage.FileName = "";
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			strImageFileName = "";
		}
		catch (FileNotFoundException ex)
		{
			ProjectData.SetProjectError(ex);
			FileNotFoundException ex2 = ex;
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			strImageFileName = "";
			ProjectData.ClearProjectError();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			if (ColorDialog1.ShowDialog() != DialogResult.Cancel)
			{
				Panel3.BackColor = ColorDialog1.Color;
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

	private void btnProductPictureSub_Click(object sender, EventArgs e)
	{
		IsForProductImgLoad = false;
		browseImageSub.ShowDialog();
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			CheckDelePic = true;
			browseImageSub.FileName = "";
			pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			strImageSubFileName = "";
		}
		catch (FileNotFoundException ex)
		{
			ProjectData.SetProjectError(ex);
			FileNotFoundException ex2 = ex;
			pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			strImageSubFileName = "";
			ProjectData.ClearProjectError();
		}
	}

	private void cboSSGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetAllRecords("SubGroups");
		if (cboSSGroup.SelectedIndex != 0)
		{
			ReSetControls();
		}
	}

	private void tabTouchGroupDefinition_Click(object sender, EventArgs e)
	{
		if (tabTouchGroupDefinition.SelectedIndex == 1)
		{
			txtSubGroupName.Text = "";
			txtSubGroupOrder.Text = "";
			pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			Panel3.BackColor = Color.FromArgb(36, 99, 163);
		}
	}

	private void grdAllSubRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllSubRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllSubRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllSubRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllSubRecords.Row = checked(grdAllSubRecords.Row - 1);
				}
				else
				{
					if (grdAllSubRecords.GetRow().RowType == RowType.FilterRow)
					{
						return;
					}
					intSubGId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllSubRecords.GetValue(1).ToString()), " ", grdAllSubRecords.GetValue(1).ToString()));
					txtSubGroupName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllSubRecords.GetValue(2).ToString()), " ", grdAllSubRecords.GetValue(2).ToString()));
					txtSubGroupOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllSubRecords.GetValue(3).ToString()), " ", grdAllSubRecords.GetValue(3).ToString()));
					try
					{
						string str = Strings.Replace(Conversions.ToString(grdAllSubRecords.GetValue(4)), "#", "");
						string value = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 1, 2)));
						string value2 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 3, 2)));
						string value3 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 5, 2)));
						Panel3.BackColor = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						ColorDialog1.Color = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						browseImageSub.FileName = Application.StartupPath + "\\Images\\Groups\\" + grdAllSubRecords.GetValue(5).ToString();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Panel3.BackColor = Color.FromArgb(36, 99, 163);
						ColorDialog1.Color = Color.FromArgb(36, 99, 163);
						ProjectData.ClearProjectError();
					}
					try
					{
						if (grdAllSubRecords.GetValue(5) != null)
						{
							if (grdAllSubRecords.GetValue(5).ToString().Trim()
								.Length > 0)
							{
								pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\Groups\\" + grdAllSubRecords.GetValue(5).ToString();
								strImageSubFileName = Application.StartupPath + "\\images\\Groups\\" + grdAllSubRecords.GetValue(5).ToString();
								btnDeletePictSub.Visible = true;
							}
							else
							{
								pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								strImageSubFileName = "";
								btnDeletePictSub.Visible = false;
							}
						}
					}
					catch (FileNotFoundException ex3)
					{
						ProjectData.SetProjectError(ex3);
						FileNotFoundException ex4 = ex3;
						pbImageSub.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
						strImageSubFileName = "";
						btnDeletePictSub.Visible = false;
						ProjectData.ClearProjectError();
					}
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtSubGroupOrder_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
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

	private void browseImageSub_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			strImageSubFileName = browseImageSub.FileName;
			Image image = Image.FromFile(browseImageSub.FileName);
			pbImageSub.ImageLocation = strImageSubFileName;
			btnDeletePictSub.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidImgFile"));
			ProjectData.ClearProjectError();
		}
	}

	public void CreateImageThumbnailSub(string ImagePath, string newPath)
	{
		try
		{
			Bitmap bitmap = new Bitmap(ImagePath);
			int num = bitmap.Width;
			int num2 = bitmap.Height;
			string text = txtSubGroupName.Text + Path.GetExtension(strImageSubFileName);
			pbImageSub.Image.Save(Application.StartupPath + "\\images\\Groups\\" + text, ImageFormat.Jpeg);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboProductGroup_SelectedValueChanged(object sender, EventArgs e)
	{
		object instance = new TouchScreenDAL();
		object[] array = new object[1];
		array[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "SelectedValue", new object[0], null, null, null));
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		object obj = NewLateBinding.LateGet(instance, null, "GetTuchSubGroups", array2, null, null, array3);
		if (array3[0])
		{
			NewLateBinding.LateSetComplex(sender, null, "SelectedValue", new object[1] { RuntimeHelpers.GetObjectValue(array2[0]) }, null, null, OptimisticSet: true, RValueBase: false);
		}
		dt3 = (DataTable)obj;
		if (dt3.Rows.Count == 0)
		{
			CboProSGroup.ValueMember = dt3.Columns["Touch_SubGroup_ID"].ColumnName.ToString();
			CboProSGroup.DisplayMember = dt3.Columns["Touch_SubGroup_Name"].ColumnName.ToString();
			DataRow dataRow = dt3.NewRow();
			CboProSGroup.DataSource = dt3;
			return;
		}
		CboProSGroup.ValueMember = dt3.Columns["Touch_SubGroup_ID"].ColumnName.ToString();
		CboProSGroup.DisplayMember = dt3.Columns["Touch_SubGroup_Name"].ColumnName.ToString();
		DataRow dataRow2 = dt3.NewRow();
		dataRow2["Touch_SubGroup_ID"] = 0;
		dataRow2["Touch_SubGroup_Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dt3.Rows.InsertAt(dataRow2, 0);
		CboProSGroup.DataSource = dt3;
		CboProSGroup.SelectedIndex = 0;
	}

	private void CboProSGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		try
		{
			objTPList.Clear();
			if (CboProSGroup.SelectedIndex < 0)
			{
				return;
			}
			int groupId = Conversions.ToInteger(CboProSGroup.SelectedValue);
			dataTable = (DataTable)touchScreenDAL.GetAllTuochProducts(groupId, "");
			GridProductDefinition.DataSource = dataTable;
			GridProductDefinition.RetrieveStructure();
			ApplyProductGridSettings();
			if (tabTouchGroupDefinition.SelectedIndex == 2)
			{
				if (GridProductDefinition.RowCount > 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(2));
					chack = true;
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(2));
				}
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
