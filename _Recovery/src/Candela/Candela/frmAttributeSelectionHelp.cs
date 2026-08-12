using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAttributeSelectionHelp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabAttributeHelp")]
	private TabControl _TabAttributeHelp;

	[AccessedThroughProperty("TabPgAdvance")]
	private TabPage _TabPgAdvance;

	[AccessedThroughProperty("TabPgOther")]
	private TabPage _TabPgOther;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("lstProductVar1")]
	private uiListControl _lstProductVar1;

	[AccessedThroughProperty("lstProductGroup")]
	private uiListControl _lstProductGroup;

	[AccessedThroughProperty("lstSubCategory")]
	private uiListControl _lstSubCategory;

	[AccessedThroughProperty("lstCategory")]
	private uiListControl _lstCategory;

	[AccessedThroughProperty("lstProductVar3")]
	private uiListControl _lstProductVar3;

	[AccessedThroughProperty("lstProductVar5")]
	private uiListControl _lstProductVar5;

	[AccessedThroughProperty("lstProductVar4")]
	private uiListControl _lstProductVar4;

	[AccessedThroughProperty("lstProductVar2")]
	private uiListControl _lstProductVar2;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("grpPrice")]
	private GroupBox _grpPrice;

	[AccessedThroughProperty("grpProduct")]
	private GroupBox _grpProduct;

	[AccessedThroughProperty("rdbAll")]
	private RadioButton _rdbAll;

	[AccessedThroughProperty("rdbDeactivated")]
	private RadioButton _rdbDeactivated;

	[AccessedThroughProperty("rdbActivated")]
	private RadioButton _rdbActivated;

	[AccessedThroughProperty("grpDateCreation")]
	private GroupBox _grpDateCreation;

	[AccessedThroughProperty("lstAcquireType")]
	private uiListControl _lstAcquireType;

	[AccessedThroughProperty("lstManufacturer")]
	private uiListControl _lstManufacturer;

	[AccessedThroughProperty("lstDesign")]
	private uiListControl _lstDesign;

	[AccessedThroughProperty("lstCalSeason")]
	private uiListControl _lstCalSeason;

	[AccessedThroughProperty("lstSupplier")]
	private uiListControl _lstSupplier;

	[AccessedThroughProperty("lstPurchaseType")]
	private uiListControl _lstPurchaseType;

	[AccessedThroughProperty("grdResult")]
	private GridEX _grdResult;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblFromDate")]
	private Label _lblFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("lblFromPrice")]
	private Label _lblFromPrice;

	[AccessedThroughProperty("txtToPrice")]
	private TextBox _txtToPrice;

	[AccessedThroughProperty("lblToPrice")]
	private Label _lblToPrice;

	[AccessedThroughProperty("txtFromPrice")]
	private TextBox _txtFromPrice;

	[AccessedThroughProperty("txtPieces")]
	private TextBox _txtPieces;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("grdResultBar")]
	private uiCtrlGridBar _grdResultBar;

	[AccessedThroughProperty("chkDateCreation")]
	private CheckBox _chkDateCreation;

	[AccessedThroughProperty("TabPgAssortment")]
	private TabPage _TabPgAssortment;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lstCombinition")]
	private uiListControl _lstCombinition;

	[AccessedThroughProperty("lstSize")]
	private uiListControl _lstSize;

	private string _CategoryIDs;

	private string _SubCategoryIDs;

	private string _ProductGroupIDs;

	private string _ProductVar1IDs;

	private string _ProductVar2IDs;

	private string _ProductVar3IDs;

	private string _ProductVar4IDs;

	private string _ProductVar5IDs;

	private string _PurchaseTypeIDs;

	private string _SupplierIDs;

	private string _AcquireTypeIDs;

	private string _ManufacturerIDs;

	private string _DesignIDs;

	private string _CalSeasonIDs;

	private string _CreationDateFrom;

	private string _ProductStatus;

	private string _Pieces;

	private string _PriceFrom;

	private string _PriceTo;

	private string _CreationDateTo;

	private string _SearchCriteria;

	private string _CategoryNotIn;

	private string _SubCategoryNotIn;

	private string _CalSeasonNotIn;

	private string _SelectedDesignsNotIn;

	private string _ManufacturerNotIn;

	private string _AcquireTypeNotIn;

	private string _SupplierNotIn;

	private string _PurchaseTypeNotIn;

	private string _ProductVar5NotIn;

	private string _ProductVar4NotIn;

	private string _ProductVar3NotIn;

	private string _ProductVar2NotIn;

	private string _ProductVar1NotIn;

	private string _ProductGroupNotIn;

	private string _LineItemIDs;

	private string _WhereClause;

	private bool _EnableSizeAndColor;

	private string _CombinitionIDs;

	private string _SizeIDs;

	private string _CombinitionNotIn;

	private string _SizeNotIn;

	private string pvFields;

	private string pvTables;

	private string pvCriteriaConditions;

	private string pvCriteriaConditionsSelect;

	private string strSQL;

	private string pvJoinConditions;

	private string pvOrderByFields;

	private string pbSelectedProducts;

	private bool pvIsAnySelectionMade;

	private string pbTempCriteriaConditions;

	private bool IsExecuted;

	internal virtual TabControl TabAttributeHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAttributeHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAttributeHelp = value;
		}
	}

	internal virtual TabPage TabPgAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAdvance = value;
		}
	}

	internal virtual TabPage TabPgOther
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgOther;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgOther = value;
		}
	}

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual uiListControl lstProductVar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstProductVar1 != null)
			{
				_lstProductVar1.SelectedIndexChaned -= obj;
			}
			_lstProductVar1 = value;
			if (_lstProductVar1 != null)
			{
				_lstProductVar1.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstProductGroup != null)
			{
				_lstProductGroup.SelectedIndexChaned -= obj;
			}
			_lstProductGroup = value;
			if (_lstProductGroup != null)
			{
				_lstProductGroup.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstSubCategory != null)
			{
				_lstSubCategory.SelectedIndexChaned -= obj;
			}
			_lstSubCategory = value;
			if (_lstSubCategory != null)
			{
				_lstSubCategory.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstCategory != null)
			{
				_lstCategory.SelectedIndexChaned -= obj;
			}
			_lstCategory = value;
			if (_lstCategory != null)
			{
				_lstCategory.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductVar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstProductVar3 != null)
			{
				_lstProductVar3.SelectedIndexChaned -= obj;
			}
			_lstProductVar3 = value;
			if (_lstProductVar3 != null)
			{
				_lstProductVar3.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductVar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstProductVar5 != null)
			{
				_lstProductVar5.SelectedIndexChaned -= obj;
			}
			_lstProductVar5 = value;
			if (_lstProductVar5 != null)
			{
				_lstProductVar5.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductVar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstProductVar4 != null)
			{
				_lstProductVar4.SelectedIndexChaned -= obj;
			}
			_lstProductVar4 = value;
			if (_lstProductVar4 != null)
			{
				_lstProductVar4.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductVar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstProductVar2 != null)
			{
				_lstProductVar2.SelectedIndexChaned -= obj;
			}
			_lstProductVar2 = value;
			if (_lstProductVar2 != null)
			{
				_lstProductVar2.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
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

	internal virtual GroupBox grpPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrice = value;
		}
	}

	internal virtual GroupBox grpProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProduct = value;
		}
	}

	internal virtual RadioButton rdbAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbAll = value;
		}
	}

	internal virtual RadioButton rdbDeactivated
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbDeactivated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbDeactivated = value;
		}
	}

	internal virtual RadioButton rdbActivated
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbActivated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbActivated = value;
		}
	}

	internal virtual GroupBox grpDateCreation
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateCreation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateCreation = value;
		}
	}

	internal virtual uiListControl lstAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstAcquireType != null)
			{
				_lstAcquireType.SelectedIndexChaned -= obj;
			}
			_lstAcquireType = value;
			if (_lstAcquireType != null)
			{
				_lstAcquireType.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstManufacturer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstManufacturer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstManufacturer != null)
			{
				_lstManufacturer.SelectedIndexChaned -= obj;
			}
			_lstManufacturer = value;
			if (_lstManufacturer != null)
			{
				_lstManufacturer.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstDesign
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDesign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstDesign != null)
			{
				_lstDesign.SelectedIndexChaned -= obj;
			}
			_lstDesign = value;
			if (_lstDesign != null)
			{
				_lstDesign.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstCalSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCalSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstCalSeason != null)
			{
				_lstCalSeason.SelectedIndexChaned -= obj;
			}
			_lstCalSeason = value;
			if (_lstCalSeason != null)
			{
				_lstCalSeason.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstSupplier != null)
			{
				_lstSupplier.SelectedIndexChaned -= obj;
			}
			_lstSupplier = value;
			if (_lstSupplier != null)
			{
				_lstSupplier.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstPurchaseType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstPurchaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstPurchaseType != null)
			{
				_lstPurchaseType.SelectedIndexChaned -= obj;
			}
			_lstPurchaseType = value;
			if (_lstPurchaseType != null)
			{
				_lstPurchaseType.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual GridEX grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
		}
	}

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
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

	internal virtual Label lblFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromDate = value;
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
			_dtpToDate = value;
		}
	}

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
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
			_dtpFromDate = value;
		}
	}

	internal virtual Label lblFromPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromPrice = value;
		}
	}

	internal virtual TextBox txtToPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtToPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtToPrice = value;
		}
	}

	internal virtual Label lblToPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToPrice = value;
		}
	}

	internal virtual TextBox txtFromPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFromPrice = value;
		}
	}

	internal virtual TextBox txtPieces
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPieces;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPieces = value;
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

	internal virtual uiCtrlGridBar grdResultBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResultBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResultBar = value;
		}
	}

	internal virtual CheckBox chkDateCreation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDateCreation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDateCreation_CheckedChanged;
			if (_chkDateCreation != null)
			{
				_chkDateCreation.CheckedChanged -= value2;
			}
			_chkDateCreation = value;
			if (_chkDateCreation != null)
			{
				_chkDateCreation.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgAssortment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAssortment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAssortment = value;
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

	internal virtual uiListControl lstCombinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCombinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstCombinition != null)
			{
				_lstCombinition.SelectedIndexChaned -= obj;
			}
			_lstCombinition = value;
			if (_lstCombinition != null)
			{
				_lstCombinition.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCategory_SelectedIndexChaned;
			if (_lstSize != null)
			{
				_lstSize.SelectedIndexChaned -= obj;
			}
			_lstSize = value;
			if (_lstSize != null)
			{
				_lstSize.SelectedIndexChaned += obj;
			}
		}
	}

	public bool EnableSizeAndColor
	{
		get
		{
			return _EnableSizeAndColor;
		}
		set
		{
			_EnableSizeAndColor = value;
		}
	}

	public string CombinitionIDs => _CombinitionIDs;

	public string SizeIDs => _SizeIDs;

	public string CombinitionNotIn => _CombinitionNotIn;

	public string SizeNotIn => _SizeNotIn;

	public string WhereClause => _WhereClause;

	public string LineItemIDs => _LineItemIDs;

	public string ProductGroupNotIn => _ProductGroupNotIn;

	public string ProductVar5NotIn => _ProductVar5NotIn;

	public string ProductVar4NotIn => _ProductVar4NotIn;

	public string ProductVar3NotIn => _ProductVar3NotIn;

	public string ProductVar2NotIn => _ProductVar2NotIn;

	public string ProductVar1NotIn => _ProductVar1NotIn;

	public string PurchaseTypeNotIn => _PurchaseTypeNotIn;

	public string SupplierNotIn => _SupplierNotIn;

	public string AcquireTypeNotIn => _AcquireTypeNotIn;

	public string ManufacturerNotIn => _ManufacturerNotIn;

	public string SelectedDesignNotIn => _SelectedDesignsNotIn;

	public string CalSeasonNotIn => _CalSeasonNotIn;

	public string SubCategoryNotIn => _SubCategoryNotIn;

	public string CategoryNotIn => _CategoryNotIn;

	public string SearchCriteria => _SearchCriteria;

	public object CreationDateTo => _CreationDateTo;

	public string PriceTo => _PriceTo;

	public string PriceFrom => _PriceFrom;

	public string Pieces => _Pieces;

	public string ProductStatus => _ProductStatus;

	public string CreationDateFrom => _CreationDateFrom;

	public string CalSeasonIDs => _CalSeasonIDs;

	public string DesignIDs => _DesignIDs;

	public string ManufacturerIDs => _ManufacturerIDs;

	public string AcquireTypeIDs => _AcquireTypeIDs;

	public string SupplierIDs => _SupplierIDs;

	public string PurchaseTypeIDs => _PurchaseTypeIDs;

	public string ProductVar5IDs => _ProductVar5IDs;

	public string ProductVar4IDs => _ProductVar4IDs;

	public string ProductVar3IDs => _ProductVar3IDs;

	public string ProductVar2IDs => _ProductVar2IDs;

	public string ProductVar1IDs => _ProductVar1IDs;

	public string ProductGroupIDs => _ProductGroupIDs;

	public string SubCategoryIDs => _SubCategoryIDs;

	public string CategoryIDs => _CategoryIDs;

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
		this.TabAttributeHelp = new System.Windows.Forms.TabControl();
		this.TabPgAdvance = new System.Windows.Forms.TabPage();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.lstProductVar1 = new Candela.uiListControl();
		this.lstProductGroup = new Candela.uiListControl();
		this.lstSubCategory = new Candela.uiListControl();
		this.lstCategory = new Candela.uiListControl();
		this.lstProductVar3 = new Candela.uiListControl();
		this.lstProductVar5 = new Candela.uiListControl();
		this.lstProductVar4 = new Candela.uiListControl();
		this.lstProductVar2 = new Candela.uiListControl();
		this.TabPgAssortment = new System.Windows.Forms.TabPage();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lstSize = new Candela.uiListControl();
		this.lstCombinition = new Candela.uiListControl();
		this.TabPgOther = new System.Windows.Forms.TabPage();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkDateCreation = new System.Windows.Forms.CheckBox();
		this.txtPieces = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpPrice = new System.Windows.Forms.GroupBox();
		this.txtToPrice = new System.Windows.Forms.TextBox();
		this.lblToPrice = new System.Windows.Forms.Label();
		this.txtFromPrice = new System.Windows.Forms.TextBox();
		this.lblFromPrice = new System.Windows.Forms.Label();
		this.grpProduct = new System.Windows.Forms.GroupBox();
		this.rdbAll = new System.Windows.Forms.RadioButton();
		this.rdbDeactivated = new System.Windows.Forms.RadioButton();
		this.rdbActivated = new System.Windows.Forms.RadioButton();
		this.grpDateCreation = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.lblToDate = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblFromDate = new System.Windows.Forms.Label();
		this.lstAcquireType = new Candela.uiListControl();
		this.lstManufacturer = new Candela.uiListControl();
		this.lstDesign = new Candela.uiListControl();
		this.lstCalSeason = new Candela.uiListControl();
		this.lstSupplier = new Candela.uiListControl();
		this.lstPurchaseType = new Candela.uiListControl();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.grdResultBar = new Candela.uiCtrlGridBar();
		this.grdResult = new Janus.Windows.GridEX.GridEX();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.btnExecute = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.TabAttributeHelp.SuspendLayout();
		this.TabPgAdvance.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.TabPgAssortment.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.TabPgOther.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpPrice.SuspendLayout();
		this.grpProduct.SuspendLayout();
		this.grpDateCreation.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
		this.Panel7.SuspendLayout();
		this.SuspendLayout();
		this.TabAttributeHelp.Controls.Add(this.TabPgAdvance);
		this.TabAttributeHelp.Controls.Add(this.TabPgAssortment);
		this.TabAttributeHelp.Controls.Add(this.TabPgOther);
		this.TabAttributeHelp.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabAttributeHelp = this.TabAttributeHelp;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabAttributeHelp.Location = location;
		System.Windows.Forms.TabControl tabAttributeHelp2 = this.TabAttributeHelp;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabAttributeHelp2.Margin = margin;
		this.TabAttributeHelp.Name = "TabAttributeHelp";
		System.Windows.Forms.TabControl tabAttributeHelp3 = this.TabAttributeHelp;
		location = new System.Drawing.Point(0, 0);
		tabAttributeHelp3.Padding = location;
		this.TabAttributeHelp.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAttributeHelp4 = this.TabAttributeHelp;
		System.Drawing.Size size = new System.Drawing.Size(654, 505);
		tabAttributeHelp4.Size = size;
		this.TabAttributeHelp.TabIndex = 0;
		this.TabPgAdvance.Controls.Add(this.Panel4);
		System.Windows.Forms.TabPage tabPgAdvance = this.TabPgAdvance;
		location = new System.Drawing.Point(4, 22);
		tabPgAdvance.Location = location;
		this.TabPgAdvance.Name = "TabPgAdvance";
		System.Windows.Forms.TabPage tabPgAdvance2 = this.TabPgAdvance;
		margin = new System.Windows.Forms.Padding(3);
		tabPgAdvance2.Padding = margin;
		System.Windows.Forms.TabPage tabPgAdvance3 = this.TabPgAdvance;
		size = new System.Drawing.Size(646, 479);
		tabPgAdvance3.Size = size;
		this.TabPgAdvance.TabIndex = 0;
		this.TabPgAdvance.Text = "Advance";
		this.TabPgAdvance.UseVisualStyleBackColor = true;
		this.Panel4.BackColor = System.Drawing.SystemColors.Control;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.lstProductVar1);
		this.Panel4.Controls.Add(this.lstProductGroup);
		this.Panel4.Controls.Add(this.lstSubCategory);
		this.Panel4.Controls.Add(this.lstCategory);
		this.Panel4.Controls.Add(this.lstProductVar3);
		this.Panel4.Controls.Add(this.lstProductVar5);
		this.Panel4.Controls.Add(this.lstProductVar4);
		this.Panel4.Controls.Add(this.lstProductVar2);
		System.Windows.Forms.Panel panel = this.Panel4;
		location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel2 = this.Panel4;
		size = new System.Drawing.Size(646, 479);
		panel2.Size = size;
		this.Panel4.TabIndex = 11;
		this.lstProductVar1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar1.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar1.disableWhenChecked = false;
		this.lstProductVar1.HeadingLabelName = null;
		this.lstProductVar1.HeadingText = "Product Var 1";
		Candela.uiListControl obj = this.lstProductVar1;
		location = new System.Drawing.Point(488, 3);
		obj.Location = location;
		this.lstProductVar1.Name = "lstProductVar1";
		this.lstProductVar1.ShopOwnerID = null;
		this.lstProductVar1.ShowAddNewButton = false;
		this.lstProductVar1.ShowFilterButton = true;
		this.lstProductVar1.ShowInverse = true;
		this.lstProductVar1.ShowMagnifierButton = false;
		this.lstProductVar1.ShowNoCheck = false;
		this.lstProductVar1.ShowResetAllButton = false;
		this.lstProductVar1.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstProductVar1;
		size = new System.Drawing.Size(157, 214);
		obj2.Size = size;
		this.lstProductVar1.TabIndex = 69;
		this.lstProductVar1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductGroup.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductGroup.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductGroup.BackColor = System.Drawing.Color.Transparent;
		this.lstProductGroup.disableWhenChecked = false;
		this.lstProductGroup.HeadingLabelName = "lblHeading";
		this.lstProductGroup.HeadingText = "Product Group";
		Candela.uiListControl obj3 = this.lstProductGroup;
		location = new System.Drawing.Point(329, 3);
		obj3.Location = location;
		this.lstProductGroup.Name = "lstProductGroup";
		this.lstProductGroup.ShopOwnerID = null;
		this.lstProductGroup.ShowAddNewButton = false;
		this.lstProductGroup.ShowFilterButton = true;
		this.lstProductGroup.ShowInverse = true;
		this.lstProductGroup.ShowMagnifierButton = false;
		this.lstProductGroup.ShowNoCheck = false;
		this.lstProductGroup.ShowResetAllButton = false;
		this.lstProductGroup.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstProductGroup;
		size = new System.Drawing.Size(157, 214);
		obj4.Size = size;
		this.lstProductGroup.TabIndex = 68;
		this.lstProductGroup.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSubCategory.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSubCategory.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSubCategory.BackColor = System.Drawing.Color.Transparent;
		this.lstSubCategory.disableWhenChecked = false;
		this.lstSubCategory.HeadingLabelName = "lblHeading";
		this.lstSubCategory.HeadingText = "Sub Category";
		Candela.uiListControl obj5 = this.lstSubCategory;
		location = new System.Drawing.Point(166, 3);
		obj5.Location = location;
		this.lstSubCategory.Name = "lstSubCategory";
		this.lstSubCategory.ShopOwnerID = null;
		this.lstSubCategory.ShowAddNewButton = false;
		this.lstSubCategory.ShowFilterButton = true;
		this.lstSubCategory.ShowInverse = true;
		this.lstSubCategory.ShowMagnifierButton = false;
		this.lstSubCategory.ShowNoCheck = false;
		this.lstSubCategory.ShowResetAllButton = false;
		this.lstSubCategory.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstSubCategory;
		size = new System.Drawing.Size(157, 214);
		obj6.Size = size;
		this.lstSubCategory.TabIndex = 67;
		this.lstSubCategory.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCategory.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCategory.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCategory.BackColor = System.Drawing.Color.Transparent;
		this.lstCategory.disableWhenChecked = false;
		this.lstCategory.HeadingLabelName = "lblHeading";
		this.lstCategory.HeadingText = "Category";
		Candela.uiListControl obj7 = this.lstCategory;
		location = new System.Drawing.Point(3, 3);
		obj7.Location = location;
		this.lstCategory.Name = "lstCategory";
		this.lstCategory.ShopOwnerID = null;
		this.lstCategory.ShowAddNewButton = false;
		this.lstCategory.ShowFilterButton = true;
		this.lstCategory.ShowInverse = true;
		this.lstCategory.ShowMagnifierButton = false;
		this.lstCategory.ShowNoCheck = false;
		this.lstCategory.ShowResetAllButton = false;
		this.lstCategory.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstCategory;
		size = new System.Drawing.Size(157, 214);
		obj8.Size = size;
		this.lstCategory.TabIndex = 66;
		this.lstCategory.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductVar3.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar3.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar3.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar3.disableWhenChecked = false;
		this.lstProductVar3.HeadingLabelName = null;
		this.lstProductVar3.HeadingText = "Product Var 3";
		Candela.uiListControl obj9 = this.lstProductVar3;
		location = new System.Drawing.Point(488, 223);
		obj9.Location = location;
		this.lstProductVar3.Name = "lstProductVar3";
		this.lstProductVar3.ShopOwnerID = null;
		this.lstProductVar3.ShowAddNewButton = false;
		this.lstProductVar3.ShowFilterButton = true;
		this.lstProductVar3.ShowInverse = true;
		this.lstProductVar3.ShowMagnifierButton = false;
		this.lstProductVar3.ShowNoCheck = false;
		this.lstProductVar3.ShowResetAllButton = false;
		this.lstProductVar3.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstProductVar3;
		size = new System.Drawing.Size(157, 231);
		obj10.Size = size;
		this.lstProductVar3.TabIndex = 73;
		this.lstProductVar3.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductVar5.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar5.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar5.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar5.disableWhenChecked = false;
		this.lstProductVar5.HeadingLabelName = null;
		this.lstProductVar5.HeadingText = "Product Var 5";
		Candela.uiListControl obj11 = this.lstProductVar5;
		location = new System.Drawing.Point(329, 223);
		obj11.Location = location;
		this.lstProductVar5.Name = "lstProductVar5";
		this.lstProductVar5.ShopOwnerID = null;
		this.lstProductVar5.ShowAddNewButton = false;
		this.lstProductVar5.ShowFilterButton = true;
		this.lstProductVar5.ShowInverse = true;
		this.lstProductVar5.ShowMagnifierButton = false;
		this.lstProductVar5.ShowNoCheck = false;
		this.lstProductVar5.ShowResetAllButton = false;
		this.lstProductVar5.ShowSelectall = true;
		Candela.uiListControl obj12 = this.lstProductVar5;
		size = new System.Drawing.Size(157, 231);
		obj12.Size = size;
		this.lstProductVar5.TabIndex = 72;
		this.lstProductVar5.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductVar4.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar4.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar4.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar4.disableWhenChecked = false;
		this.lstProductVar4.HeadingLabelName = null;
		this.lstProductVar4.HeadingText = "Product Var 4";
		Candela.uiListControl obj13 = this.lstProductVar4;
		location = new System.Drawing.Point(166, 223);
		obj13.Location = location;
		this.lstProductVar4.Name = "lstProductVar4";
		this.lstProductVar4.ShopOwnerID = null;
		this.lstProductVar4.ShowAddNewButton = false;
		this.lstProductVar4.ShowFilterButton = true;
		this.lstProductVar4.ShowInverse = true;
		this.lstProductVar4.ShowMagnifierButton = false;
		this.lstProductVar4.ShowNoCheck = false;
		this.lstProductVar4.ShowResetAllButton = false;
		this.lstProductVar4.ShowSelectall = true;
		Candela.uiListControl obj14 = this.lstProductVar4;
		size = new System.Drawing.Size(157, 231);
		obj14.Size = size;
		this.lstProductVar4.TabIndex = 71;
		this.lstProductVar4.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductVar2.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar2.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar2.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar2.disableWhenChecked = false;
		this.lstProductVar2.HeadingLabelName = null;
		this.lstProductVar2.HeadingText = "Product Var 2";
		Candela.uiListControl obj15 = this.lstProductVar2;
		location = new System.Drawing.Point(3, 223);
		obj15.Location = location;
		this.lstProductVar2.Name = "lstProductVar2";
		this.lstProductVar2.ShopOwnerID = null;
		this.lstProductVar2.ShowAddNewButton = false;
		this.lstProductVar2.ShowFilterButton = true;
		this.lstProductVar2.ShowInverse = true;
		this.lstProductVar2.ShowMagnifierButton = false;
		this.lstProductVar2.ShowNoCheck = false;
		this.lstProductVar2.ShowResetAllButton = false;
		this.lstProductVar2.ShowSelectall = true;
		Candela.uiListControl obj16 = this.lstProductVar2;
		size = new System.Drawing.Size(157, 231);
		obj16.Size = size;
		this.lstProductVar2.TabIndex = 70;
		this.lstProductVar2.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgAssortment.Controls.Add(this.Panel2);
		System.Windows.Forms.TabPage tabPgAssortment = this.TabPgAssortment;
		location = new System.Drawing.Point(4, 22);
		tabPgAssortment.Location = location;
		this.TabPgAssortment.Name = "TabPgAssortment";
		System.Windows.Forms.TabPage tabPgAssortment2 = this.TabPgAssortment;
		margin = new System.Windows.Forms.Padding(3);
		tabPgAssortment2.Padding = margin;
		System.Windows.Forms.TabPage tabPgAssortment3 = this.TabPgAssortment;
		size = new System.Drawing.Size(646, 479);
		tabPgAssortment3.Size = size;
		this.TabPgAssortment.TabIndex = 3;
		this.TabPgAssortment.Text = "Size And Color";
		this.TabPgAssortment.UseVisualStyleBackColor = true;
		this.Panel2.BackColor = System.Drawing.SystemColors.Control;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.lstSize);
		this.Panel2.Controls.Add(this.lstCombinition);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(0, 2);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(646, 479);
		panel4.Size = size;
		this.Panel2.TabIndex = 12;
		this.lstSize.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSize.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSize.BackColor = System.Drawing.Color.Transparent;
		this.lstSize.disableWhenChecked = false;
		this.lstSize.HeadingLabelName = null;
		this.lstSize.HeadingText = "Size";
		Candela.uiListControl obj17 = this.lstSize;
		location = new System.Drawing.Point(331, 12);
		obj17.Location = location;
		this.lstSize.Name = "lstSize";
		this.lstSize.ShopOwnerID = null;
		this.lstSize.ShowAddNewButton = false;
		this.lstSize.ShowFilterButton = true;
		this.lstSize.ShowInverse = true;
		this.lstSize.ShowMagnifierButton = false;
		this.lstSize.ShowNoCheck = false;
		this.lstSize.ShowResetAllButton = false;
		this.lstSize.ShowSelectall = true;
		Candela.uiListControl obj18 = this.lstSize;
		size = new System.Drawing.Size(290, 458);
		obj18.Size = size;
		this.lstSize.TabIndex = 1;
		this.lstSize.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCombinition.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombinition.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombinition.BackColor = System.Drawing.Color.Transparent;
		this.lstCombinition.disableWhenChecked = false;
		this.lstCombinition.HeadingLabelName = null;
		this.lstCombinition.HeadingText = "Combinition";
		Candela.uiListControl obj19 = this.lstCombinition;
		location = new System.Drawing.Point(7, 12);
		obj19.Location = location;
		this.lstCombinition.Name = "lstCombinition";
		this.lstCombinition.ShopOwnerID = null;
		this.lstCombinition.ShowAddNewButton = false;
		this.lstCombinition.ShowFilterButton = true;
		this.lstCombinition.ShowInverse = true;
		this.lstCombinition.ShowMagnifierButton = false;
		this.lstCombinition.ShowNoCheck = false;
		this.lstCombinition.ShowResetAllButton = false;
		this.lstCombinition.ShowSelectall = true;
		Candela.uiListControl obj20 = this.lstCombinition;
		size = new System.Drawing.Size(287, 458);
		obj20.Size = size;
		this.lstCombinition.TabIndex = 0;
		this.lstCombinition.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgOther.Controls.Add(this.Panel5);
		System.Windows.Forms.TabPage tabPgOther = this.TabPgOther;
		location = new System.Drawing.Point(4, 22);
		tabPgOther.Location = location;
		this.TabPgOther.Name = "TabPgOther";
		System.Windows.Forms.TabPage tabPgOther2 = this.TabPgOther;
		margin = new System.Windows.Forms.Padding(3);
		tabPgOther2.Padding = margin;
		System.Windows.Forms.TabPage tabPgOther3 = this.TabPgOther;
		size = new System.Drawing.Size(646, 479);
		tabPgOther3.Size = size;
		this.TabPgOther.TabIndex = 1;
		this.TabPgOther.Text = "Other";
		this.TabPgOther.UseVisualStyleBackColor = true;
		this.Panel5.BackColor = System.Drawing.SystemColors.Control;
		this.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel5.Controls.Add(this.Panel1);
		this.Panel5.Controls.Add(this.lstAcquireType);
		this.Panel5.Controls.Add(this.lstManufacturer);
		this.Panel5.Controls.Add(this.lstDesign);
		this.Panel5.Controls.Add(this.lstCalSeason);
		this.Panel5.Controls.Add(this.lstSupplier);
		this.Panel5.Controls.Add(this.lstPurchaseType);
		this.Panel5.ImeMode = System.Windows.Forms.ImeMode.Off;
		System.Windows.Forms.Panel panel5 = this.Panel5;
		location = new System.Drawing.Point(0, 0);
		panel5.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel6 = this.Panel5;
		size = new System.Drawing.Size(646, 476);
		panel6.Size = size;
		this.Panel5.TabIndex = 12;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.chkDateCreation);
		this.Panel1.Controls.Add(this.txtPieces);
		this.Panel1.Controls.Add(this.Label4);
		this.Panel1.Controls.Add(this.grpPrice);
		this.Panel1.Controls.Add(this.grpProduct);
		this.Panel1.Controls.Add(this.grpDateCreation);
		System.Windows.Forms.Panel panel7 = this.Panel1;
		location = new System.Drawing.Point(327, 237);
		panel7.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel8 = this.Panel1;
		size = new System.Drawing.Size(315, 171);
		panel8.Size = size;
		this.Panel1.TabIndex = 74;
		this.chkDateCreation.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDateCreation;
		location = new System.Drawing.Point(292, 5);
		checkBox.Location = location;
		this.chkDateCreation.Name = "chkDateCreation";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDateCreation;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkDateCreation.TabIndex = 19;
		this.chkDateCreation.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPieces;
		location = new System.Drawing.Point(100, 106);
		textBox.Location = location;
		this.txtPieces.Name = "txtPieces";
		System.Windows.Forms.TextBox textBox2 = this.txtPieces;
		size = new System.Drawing.Size(138, 20);
		textBox2.Size = size;
		this.txtPieces.TabIndex = 21;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(9, 109);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(85, 15);
		label2.Size = size;
		this.Label4.TabIndex = 20;
		this.Label4.Text = "No of Pieces";
		this.grpPrice.Controls.Add(this.txtToPrice);
		this.grpPrice.Controls.Add(this.lblToPrice);
		this.grpPrice.Controls.Add(this.txtFromPrice);
		this.grpPrice.Controls.Add(this.lblFromPrice);
		System.Windows.Forms.GroupBox groupBox = this.grpPrice;
		location = new System.Drawing.Point(3, 129);
		groupBox.Location = location;
		this.grpPrice.Name = "grpPrice";
		System.Windows.Forms.GroupBox groupBox2 = this.grpPrice;
		size = new System.Drawing.Size(311, 37);
		groupBox2.Size = size;
		this.grpPrice.TabIndex = 14;
		this.grpPrice.TabStop = false;
		this.grpPrice.Text = "Prices";
		System.Windows.Forms.TextBox textBox3 = this.txtToPrice;
		location = new System.Drawing.Point(215, 13);
		textBox3.Location = location;
		this.txtToPrice.Name = "txtToPrice";
		System.Windows.Forms.TextBox textBox4 = this.txtToPrice;
		size = new System.Drawing.Size(93, 20);
		textBox4.Size = size;
		this.txtToPrice.TabIndex = 19;
		System.Windows.Forms.Label label3 = this.lblToPrice;
		location = new System.Drawing.Point(163, 16);
		label3.Location = location;
		this.lblToPrice.Name = "lblToPrice";
		System.Windows.Forms.Label label4 = this.lblToPrice;
		size = new System.Drawing.Size(42, 15);
		label4.Size = size;
		this.lblToPrice.TabIndex = 18;
		this.lblToPrice.Text = "To";
		System.Windows.Forms.TextBox textBox5 = this.txtFromPrice;
		location = new System.Drawing.Point(62, 13);
		textBox5.Location = location;
		this.txtFromPrice.Name = "txtFromPrice";
		System.Windows.Forms.TextBox textBox6 = this.txtFromPrice;
		size = new System.Drawing.Size(93, 20);
		textBox6.Size = size;
		this.txtFromPrice.TabIndex = 17;
		System.Windows.Forms.Label label5 = this.lblFromPrice;
		location = new System.Drawing.Point(6, 16);
		label5.Location = location;
		this.lblFromPrice.Name = "lblFromPrice";
		System.Windows.Forms.Label label6 = this.lblFromPrice;
		size = new System.Drawing.Size(50, 15);
		label6.Size = size;
		this.lblFromPrice.TabIndex = 16;
		this.lblFromPrice.Text = "From";
		this.grpProduct.Controls.Add(this.rdbAll);
		this.grpProduct.Controls.Add(this.rdbDeactivated);
		this.grpProduct.Controls.Add(this.rdbActivated);
		System.Windows.Forms.GroupBox groupBox3 = this.grpProduct;
		location = new System.Drawing.Point(3, 66);
		groupBox3.Location = location;
		this.grpProduct.Name = "grpProduct";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProduct;
		size = new System.Drawing.Size(311, 37);
		groupBox4.Size = size;
		this.grpProduct.TabIndex = 13;
		this.grpProduct.TabStop = false;
		this.grpProduct.Text = "Product";
		this.rdbAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbAll;
		location = new System.Drawing.Point(199, 12);
		radioButton.Location = location;
		this.rdbAll.Name = "rdbAll";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbAll;
		size = new System.Drawing.Size(36, 17);
		radioButton2.Size = size;
		this.rdbAll.TabIndex = 3;
		this.rdbAll.Text = "All";
		this.rdbAll.UseVisualStyleBackColor = true;
		this.rdbDeactivated.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdbDeactivated;
		location = new System.Drawing.Point(90, 12);
		radioButton3.Location = location;
		this.rdbDeactivated.Name = "rdbDeactivated";
		System.Windows.Forms.RadioButton radioButton4 = this.rdbDeactivated;
		size = new System.Drawing.Size(83, 17);
		radioButton4.Size = size;
		this.rdbDeactivated.TabIndex = 2;
		this.rdbDeactivated.Text = "Deactivated";
		this.rdbDeactivated.UseVisualStyleBackColor = true;
		this.rdbActivated.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdbActivated;
		location = new System.Drawing.Point(6, 12);
		radioButton5.Location = location;
		this.rdbActivated.Name = "rdbActivated";
		System.Windows.Forms.RadioButton radioButton6 = this.rdbActivated;
		size = new System.Drawing.Size(70, 17);
		radioButton6.Size = size;
		this.rdbActivated.TabIndex = 1;
		this.rdbActivated.Text = "Activated";
		this.rdbActivated.UseVisualStyleBackColor = true;
		this.grpDateCreation.Controls.Add(this.dtpToDate);
		this.grpDateCreation.Controls.Add(this.lblToDate);
		this.grpDateCreation.Controls.Add(this.dtpFromDate);
		this.grpDateCreation.Controls.Add(this.lblFromDate);
		this.grpDateCreation.Enabled = false;
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateCreation;
		location = new System.Drawing.Point(3, 17);
		groupBox5.Location = location;
		this.grpDateCreation.Name = "grpDateCreation";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateCreation;
		size = new System.Drawing.Size(311, 45);
		groupBox6.Size = size;
		this.grpDateCreation.TabIndex = 0;
		this.grpDateCreation.TabStop = false;
		this.grpDateCreation.Text = "Date Creation";
		this.dtpToDate.CustomFormat = "dd/MM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(216, 15);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(93, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 18;
		System.Windows.Forms.Label label7 = this.lblToDate;
		location = new System.Drawing.Point(160, 19);
		label7.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label8 = this.lblToDate;
		size = new System.Drawing.Size(50, 15);
		label8.Size = size;
		this.lblToDate.TabIndex = 17;
		this.lblToDate.Text = "To";
		this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(62, 15);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(93, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 16;
		System.Windows.Forms.Label label9 = this.lblFromDate;
		location = new System.Drawing.Point(6, 19);
		label9.Location = location;
		this.lblFromDate.Name = "lblFromDate";
		System.Windows.Forms.Label label10 = this.lblFromDate;
		size = new System.Drawing.Size(50, 15);
		label10.Size = size;
		this.lblFromDate.TabIndex = 15;
		this.lblFromDate.Text = "From";
		this.lstAcquireType.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstAcquireType.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstAcquireType.BackColor = System.Drawing.Color.Transparent;
		this.lstAcquireType.disableWhenChecked = false;
		this.lstAcquireType.HeadingLabelName = "lblHeading";
		this.lstAcquireType.HeadingText = "Acquire Type";
		Candela.uiListControl obj21 = this.lstAcquireType;
		location = new System.Drawing.Point(329, 3);
		obj21.Location = location;
		this.lstAcquireType.Name = "lstAcquireType";
		this.lstAcquireType.ShopOwnerID = null;
		this.lstAcquireType.ShowAddNewButton = false;
		this.lstAcquireType.ShowFilterButton = true;
		this.lstAcquireType.ShowInverse = true;
		this.lstAcquireType.ShowMagnifierButton = false;
		this.lstAcquireType.ShowNoCheck = false;
		this.lstAcquireType.ShowResetAllButton = false;
		this.lstAcquireType.ShowSelectall = true;
		Candela.uiListControl obj22 = this.lstAcquireType;
		size = new System.Drawing.Size(157, 218);
		obj22.Size = size;
		this.lstAcquireType.TabIndex = 73;
		this.lstAcquireType.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstManufacturer.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstManufacturer.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstManufacturer.BackColor = System.Drawing.Color.Transparent;
		this.lstManufacturer.disableWhenChecked = false;
		this.lstManufacturer.HeadingLabelName = "lblHeading";
		this.lstManufacturer.HeadingText = "Manufactured";
		Candela.uiListControl obj23 = this.lstManufacturer;
		location = new System.Drawing.Point(488, 3);
		obj23.Location = location;
		this.lstManufacturer.Name = "lstManufacturer";
		this.lstManufacturer.ShopOwnerID = null;
		this.lstManufacturer.ShowAddNewButton = false;
		this.lstManufacturer.ShowFilterButton = true;
		this.lstManufacturer.ShowInverse = true;
		this.lstManufacturer.ShowMagnifierButton = false;
		this.lstManufacturer.ShowNoCheck = false;
		this.lstManufacturer.ShowResetAllButton = false;
		this.lstManufacturer.ShowSelectall = true;
		Candela.uiListControl obj24 = this.lstManufacturer;
		size = new System.Drawing.Size(157, 218);
		obj24.Size = size;
		this.lstManufacturer.TabIndex = 72;
		this.lstManufacturer.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstDesign.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDesign.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDesign.BackColor = System.Drawing.Color.Transparent;
		this.lstDesign.disableWhenChecked = false;
		this.lstDesign.HeadingLabelName = "lblHeading";
		this.lstDesign.HeadingText = "Product Type";
		Candela.uiListControl obj25 = this.lstDesign;
		location = new System.Drawing.Point(3, 223);
		obj25.Location = location;
		this.lstDesign.Name = "lstDesign";
		this.lstDesign.ShopOwnerID = null;
		this.lstDesign.ShowAddNewButton = false;
		this.lstDesign.ShowFilterButton = true;
		this.lstDesign.ShowInverse = true;
		this.lstDesign.ShowMagnifierButton = false;
		this.lstDesign.ShowNoCheck = false;
		this.lstDesign.ShowResetAllButton = false;
		this.lstDesign.ShowSelectall = true;
		Candela.uiListControl obj26 = this.lstDesign;
		size = new System.Drawing.Size(157, 185);
		obj26.Size = size;
		this.lstDesign.TabIndex = 71;
		this.lstDesign.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCalSeason.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCalSeason.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCalSeason.BackColor = System.Drawing.Color.Transparent;
		this.lstCalSeason.disableWhenChecked = false;
		this.lstCalSeason.HeadingLabelName = "lblHeading";
		this.lstCalSeason.HeadingText = "Cal. Season";
		Candela.uiListControl obj27 = this.lstCalSeason;
		location = new System.Drawing.Point(166, 223);
		obj27.Location = location;
		this.lstCalSeason.Name = "lstCalSeason";
		this.lstCalSeason.ShopOwnerID = null;
		this.lstCalSeason.ShowAddNewButton = false;
		this.lstCalSeason.ShowFilterButton = true;
		this.lstCalSeason.ShowInverse = true;
		this.lstCalSeason.ShowMagnifierButton = false;
		this.lstCalSeason.ShowNoCheck = false;
		this.lstCalSeason.ShowResetAllButton = false;
		this.lstCalSeason.ShowSelectall = true;
		Candela.uiListControl obj28 = this.lstCalSeason;
		size = new System.Drawing.Size(157, 185);
		obj28.Size = size;
		this.lstCalSeason.TabIndex = 69;
		this.lstCalSeason.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSupplier.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSupplier.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSupplier.BackColor = System.Drawing.Color.Transparent;
		this.lstSupplier.disableWhenChecked = false;
		this.lstSupplier.HeadingLabelName = "lblHeading";
		this.lstSupplier.HeadingText = "Supplier";
		Candela.uiListControl obj29 = this.lstSupplier;
		location = new System.Drawing.Point(164, 3);
		obj29.Location = location;
		this.lstSupplier.Name = "lstSupplier";
		this.lstSupplier.ShopOwnerID = null;
		this.lstSupplier.ShowAddNewButton = false;
		this.lstSupplier.ShowFilterButton = true;
		this.lstSupplier.ShowInverse = true;
		this.lstSupplier.ShowMagnifierButton = false;
		this.lstSupplier.ShowNoCheck = false;
		this.lstSupplier.ShowResetAllButton = false;
		this.lstSupplier.ShowSelectall = true;
		Candela.uiListControl obj30 = this.lstSupplier;
		size = new System.Drawing.Size(157, 218);
		obj30.Size = size;
		this.lstSupplier.TabIndex = 68;
		this.lstSupplier.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstPurchaseType.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstPurchaseType.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstPurchaseType.BackColor = System.Drawing.Color.Transparent;
		this.lstPurchaseType.disableWhenChecked = false;
		this.lstPurchaseType.HeadingLabelName = "lblHeading";
		this.lstPurchaseType.HeadingText = "Purchase Type";
		Candela.uiListControl obj31 = this.lstPurchaseType;
		location = new System.Drawing.Point(3, 3);
		obj31.Location = location;
		this.lstPurchaseType.Name = "lstPurchaseType";
		this.lstPurchaseType.ShopOwnerID = null;
		this.lstPurchaseType.ShowAddNewButton = false;
		this.lstPurchaseType.ShowFilterButton = true;
		this.lstPurchaseType.ShowInverse = true;
		this.lstPurchaseType.ShowMagnifierButton = false;
		this.lstPurchaseType.ShowNoCheck = false;
		this.lstPurchaseType.ShowResetAllButton = false;
		this.lstPurchaseType.ShowSelectall = true;
		Candela.uiListControl obj32 = this.lstPurchaseType;
		size = new System.Drawing.Size(157, 218);
		obj32.Size = size;
		this.lstPurchaseType.TabIndex = 67;
		this.lstPurchaseType.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgResult.Controls.Add(this.grdResultBar);
		this.TabPgResult.Controls.Add(this.grdResult);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(646, 479);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 2;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar obj33 = this.grdResultBar;
		location = new System.Drawing.Point(3, 3);
		obj33.Location = location;
		this.grdResultBar.MyGrid = this.grdResult;
		this.grdResultBar.Name = "grdResultBar";
		Candela.uiCtrlGridBar obj34 = this.grdResultBar;
		size = new System.Drawing.Size(644, 25);
		obj34.Size = size;
		this.grdResultBar.TabIndex = 1;
		this.grdResult.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdResult.AlternatingColors = true;
		this.grdResult.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdResult;
		location = new System.Drawing.Point(3, 30);
		gridEX.Location = location;
		this.grdResult.Name = "grdResult";
		this.grdResult.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdResult;
		size = new System.Drawing.Size(640, 449);
		gridEX2.Size = size;
		this.grdResult.TabIndex = 0;
		this.grdResult.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.Panel7.BackColor = System.Drawing.SystemColors.Control;
		this.Panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel7.Controls.Add(this.btnExecute);
		this.Panel7.Controls.Add(this.btnExit);
		System.Windows.Forms.Panel panel9 = this.Panel7;
		location = new System.Drawing.Point(1, 507);
		panel9.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel10 = this.Panel7;
		size = new System.Drawing.Size(650, 58);
		panel10.Size = size;
		this.Panel7.TabIndex = 15;
		System.Windows.Forms.Button button = this.btnExecute;
		location = new System.Drawing.Point(2, 5);
		button.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button2 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExecute.TabIndex = 74;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.OK;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(597, 5);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 75;
		this.btnExit.Tag = "HideText";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(652, 567);
		this.ClientSize = size;
		this.Controls.Add(this.Panel7);
		this.Controls.Add(this.TabAttributeHelp);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAttributeSelectionHelp";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Product Selection Form ";
		this.TabAttributeHelp.ResumeLayout(false);
		this.TabPgAdvance.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.TabPgAssortment.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.TabPgOther.ResumeLayout(false);
		this.Panel5.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.grpPrice.ResumeLayout(false);
		this.grpPrice.PerformLayout();
		this.grpProduct.ResumeLayout(false);
		this.grpProduct.PerformLayout();
		this.grpDateCreation.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
		this.Panel7.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public frmAttributeSelectionHelp(string Ids, bool IsAssortment = false)
	{
		base.Load += frmAttributeSelectionHelp_Load;
		__ENCAddToList(this);
		_CategoryIDs = string.Empty;
		_SubCategoryIDs = string.Empty;
		_ProductGroupIDs = string.Empty;
		_ProductVar1IDs = string.Empty;
		_ProductVar2IDs = string.Empty;
		_ProductVar3IDs = string.Empty;
		_ProductVar4IDs = string.Empty;
		_ProductVar5IDs = string.Empty;
		_PurchaseTypeIDs = string.Empty;
		_SupplierIDs = string.Empty;
		_AcquireTypeIDs = string.Empty;
		_ManufacturerIDs = string.Empty;
		_DesignIDs = string.Empty;
		_CalSeasonIDs = string.Empty;
		_CreationDateFrom = string.Empty;
		_ProductStatus = string.Empty;
		_Pieces = string.Empty;
		_PriceFrom = string.Empty;
		_PriceTo = string.Empty;
		_CreationDateTo = string.Empty;
		_SearchCriteria = string.Empty;
		_CategoryNotIn = string.Empty;
		_SubCategoryNotIn = string.Empty;
		_CalSeasonNotIn = string.Empty;
		_SelectedDesignsNotIn = string.Empty;
		_ManufacturerNotIn = string.Empty;
		_AcquireTypeNotIn = string.Empty;
		_SupplierNotIn = string.Empty;
		_PurchaseTypeNotIn = string.Empty;
		_ProductVar5NotIn = string.Empty;
		_ProductVar4NotIn = string.Empty;
		_ProductVar3NotIn = string.Empty;
		_ProductVar2NotIn = string.Empty;
		_ProductVar1NotIn = string.Empty;
		_ProductGroupNotIn = string.Empty;
		_LineItemIDs = string.Empty;
		_WhereClause = string.Empty;
		_EnableSizeAndColor = true;
		_CombinitionIDs = string.Empty;
		_SizeIDs = string.Empty;
		_CombinitionNotIn = string.Empty;
		_SizeNotIn = string.Empty;
		pvFields = string.Empty;
		pvTables = string.Empty;
		pvCriteriaConditions = string.Empty;
		pvCriteriaConditionsSelect = string.Empty;
		strSQL = string.Empty;
		pvJoinConditions = string.Empty;
		pvOrderByFields = string.Empty;
		pbSelectedProducts = string.Empty;
		pvIsAnySelectionMade = false;
		IsExecuted = false;
		InitializeComponent();
		_LineItemIDs = Ids;
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Category Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstCategory.ListItem.DataSource = null;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + Ids + ")");
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
			{
				lstCategory.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Category Name"].ColumnName;
				lstCategory.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Category ID"].ColumnName;
				lstCategory.ListItem.DataSource = filterDataFromDataTable;
				lstCategory.ListItem.SelectedIndex = -1;
				lstSubCategory.ListItem.DataSource = null;
			}
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Product Group Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductGroup.ListItem.DataSource = null;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + Ids + ")");
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				lstProductGroup.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Product Group Name"].ColumnName;
				lstProductGroup.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Product Group ID"].ColumnName;
				lstProductGroup.ListItem.DataSource = filterDataFromDataTable;
				lstProductGroup.ListItem.SelectedIndex = -1;
			}
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductVar1.ListItem.DataSource = null;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + Ids + ")");
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				lstProductVar1.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name"].ColumnName;
				lstProductVar1.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["ProductVariable1 ID"].ColumnName;
				lstProductVar1.ListItem.DataSource = filterDataFromDataTable;
				lstProductVar1.ListItem.SelectedIndex = -1;
			}
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductVar2.ListItem.DataSource = null;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + Ids + ")");
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				lstProductVar2.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name"].ColumnName;
				lstProductVar2.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["ProductVariable2 ID"].ColumnName;
				lstProductVar2.ListItem.DataSource = filterDataFromDataTable;
				lstProductVar2.ListItem.SelectedIndex = -1;
			}
			if (IsAssortment)
			{
				DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
				if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["Combinition Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable2.Rows.RemoveAt(0);
				}
				lstCombinition.ListItem.DataSource = null;
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, " [Line Item ID] in (" + Ids + ")");
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
				{
					lstCombinition.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Combinition Name"].ColumnName;
					lstCombinition.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Combinition ID"].ColumnName;
					lstCombinition.ListItem.DataSource = filterDataFromDataTable;
					lstCombinition.ListItem.SelectedIndex = -1;
				}
				dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
				if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["Size Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable2.Rows.RemoveAt(0);
				}
				lstSize.ListItem.DataSource = null;
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, " [Line Item ID] in (" + Ids + ")");
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
				{
					lstSize.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Size Name"].ColumnName;
					lstSize.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Size ID"].ColumnName;
					lstSize.ListItem.DataSource = filterDataFromDataTable;
					lstSize.ListItem.SelectedIndex = -1;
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

	private void frmAttributeSelectionHelp_Load(object sender, EventArgs e)
	{
		try
		{
			if (!EnableSizeAndColor)
			{
				TabAttributeHelp.TabPages.Remove(TabPgAssortment);
			}
			TabAttributeHelp.SelectedTab = TabPgAdvance;
			lstProductVar1.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
			lstProductVar2.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
			lstProductVar3.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
			lstProductVar4.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
			lstProductVar5.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductVar3.ListItem.DisplayMember = dataTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name"].ColumnName;
			lstProductVar3.ListItem.ValueMember = dataTable.Columns["ProductVariable3 ID"].ColumnName;
			lstProductVar3.ListItem.DataSource = null;
			lstProductVar3.ListItem.DataSource = dataTable;
			lstProductVar3.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductVar4.ListItem.DisplayMember = dataTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name"].ColumnName;
			lstProductVar4.ListItem.ValueMember = dataTable.Columns["ProductVariable4 ID"].ColumnName;
			lstProductVar4.ListItem.DataSource = null;
			lstProductVar4.ListItem.DataSource = dataTable;
			lstProductVar4.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductVar5.ListItem.DisplayMember = dataTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name"].ColumnName;
			lstProductVar5.ListItem.ValueMember = dataTable.Columns["ProductVariable5 ID"].ColumnName;
			lstProductVar5.ListItem.DataSource = null;
			lstProductVar5.ListItem.DataSource = dataTable;
			lstProductVar5.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Supplier Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstSupplier.ListItem.DisplayMember = dataTable.Columns["Supplier Name"].ColumnName;
			lstSupplier.ListItem.ValueMember = dataTable.Columns["Supplier ID"].ColumnName;
			lstSupplier.ListItem.DataSource = null;
			lstSupplier.ListItem.DataSource = dataTable;
			lstSupplier.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Calendar Season Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstCalSeason.ListItem.DisplayMember = dataTable.Columns["Calendar Season Name"].ColumnName;
			lstCalSeason.ListItem.ValueMember = dataTable.Columns["Calendar Season ID"].ColumnName;
			lstCalSeason.ListItem.DataSource = null;
			lstCalSeason.ListItem.DataSource = dataTable;
			lstCalSeason.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Purchase Type Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstPurchaseType.ListItem.DisplayMember = dataTable.Columns["Purchase Type Name"].ColumnName;
			lstPurchaseType.ListItem.ValueMember = dataTable.Columns["Code"].ColumnName;
			lstPurchaseType.ListItem.DataSource = null;
			lstPurchaseType.ListItem.DataSource = dataTable;
			lstPurchaseType.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Acquire Type Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstAcquireType.ListItem.DisplayMember = dataTable.Columns["Acquire Type Name"].ColumnName;
			lstAcquireType.ListItem.ValueMember = dataTable.Columns["Code"].ColumnName;
			lstAcquireType.ListItem.DataSource = null;
			lstAcquireType.ListItem.DataSource = dataTable;
			lstAcquireType.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Manufacturer Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstManufacturer.ListItem.DisplayMember = dataTable.Columns["Manufacturer Name"].ColumnName;
			lstManufacturer.ListItem.ValueMember = dataTable.Columns["Code"].ColumnName;
			lstManufacturer.ListItem.DataSource = null;
			lstManufacturer.ListItem.DataSource = dataTable;
			lstManufacturer.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetDeginList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Design Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstDesign.ListItem.ValueMember = "Design ID";
			lstDesign.ListItem.DisplayMember = "Design Name";
			lstDesign.ListItem.DataSource = dataTable;
			lstDesign.ListItem.SelectedIndex = -1;
			SetButtonImages();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstCategory_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstCategory.Name, TextCompare: false) == 0)
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()]).Copy();
				if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["SubCategory Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstSubCategory.ListItem.DataSource = null;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" [Category ID] in (", Interaction.IIf(e.IDs.Length > 0, e.IDs, "0")), ")")));
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
				{
					lstSubCategory.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["SubCategory Name"].ColumnName;
					lstSubCategory.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["SubCategory ID"].ColumnName;
					lstSubCategory.ListItem.DataSource = filterDataFromDataTable;
					lstSubCategory.ListItem.SelectedIndex = -1;
				}
				_CategoryIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstCombinition.Name, TextCompare: false) == 0)
			{
				_CombinitionIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstSize.Name, TextCompare: false) == 0)
			{
				_SizeIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstSubCategory.Name, TextCompare: false) == 0)
			{
				_SubCategoryIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductGroup.Name, TextCompare: false) == 0)
			{
				_ProductGroupIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar1.Name, TextCompare: false) == 0)
			{
				_ProductVar1IDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar2.Name, TextCompare: false) == 0)
			{
				_ProductVar2IDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar3.Name, TextCompare: false) == 0)
			{
				_ProductVar3IDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar4.Name, TextCompare: false) == 0)
			{
				_ProductVar4IDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar5.Name, TextCompare: false) == 0)
			{
				_ProductVar5IDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstSupplier.Name, TextCompare: false) == 0)
			{
				_SupplierIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstCalSeason.Name, TextCompare: false) == 0)
			{
				_CalSeasonIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstPurchaseType.Name, TextCompare: false) == 0)
			{
				_PurchaseTypeIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstAcquireType.Name, TextCompare: false) == 0)
			{
				_AcquireTypeIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstManufacturer.Name, TextCompare: false) == 0)
			{
				_ManufacturerIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstDesign.Name, TextCompare: false) == 0)
			{
				_DesignIDs = e.IDs;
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

	private void FillOtherProperties()
	{
		try
		{
			_CreationDateFrom = Conversions.ToString(Interaction.IIf(chkDateCreation.Checked, dtpFromDate.Text, string.Empty));
			_CreationDateTo = Conversions.ToString(Interaction.IIf(chkDateCreation.Checked, dtpToDate.Text, string.Empty));
			_ProductStatus = Conversions.ToString(Interaction.IIf(rdbActivated.Checked, rdbActivated.Text, RuntimeHelpers.GetObjectValue(Interaction.IIf(rdbDeactivated.Checked, rdbDeactivated.Text, RuntimeHelpers.GetObjectValue(Interaction.IIf(rdbAll.Checked, rdbAll.Text, ""))))));
			_Pieces = Conversions.ToString(Interaction.IIf(Operators.CompareString(txtPieces.Text.Trim(), string.Empty, TextCompare: false) != 0, txtPieces.Text, ""));
			_PriceFrom = Conversions.ToString(Interaction.IIf(Operators.CompareString(txtFromPrice.Text, string.Empty, TextCompare: false) != 0, txtFromPrice.Text, ""));
			_PriceTo = Conversions.ToString(Interaction.IIf(Operators.CompareString(txtToPrice.Text, string.Empty, TextCompare: false) != 0, txtToPrice.Text, ""));
			_CategoryNotIn = Conversions.ToString(Interaction.IIf(lstCategory.ShowNoCheck, "Not In", "In"));
			_SubCategoryNotIn = Conversions.ToString(Interaction.IIf(lstSubCategory.ShowNoCheck, "Not In", "In"));
			_ProductVar1NotIn = Conversions.ToString(Interaction.IIf(lstProductVar1.ShowNoCheck, "Not In", "In"));
			_ProductVar2NotIn = Conversions.ToString(Interaction.IIf(lstProductVar2.ShowNoCheck, "Not In", "In"));
			_ProductVar3NotIn = Conversions.ToString(Interaction.IIf(lstProductVar3.ShowNoCheck, "Not In", "In"));
			_ProductVar4NotIn = Conversions.ToString(Interaction.IIf(lstProductVar4.ShowNoCheck, "Not In", "In"));
			_ProductVar5NotIn = Conversions.ToString(Interaction.IIf(lstProductVar5.ShowNoCheck, "Not In", "In"));
			_ProductGroupNotIn = Conversions.ToString(Interaction.IIf(lstProductGroup.ShowNoCheck, "Not In", "In"));
			_ManufacturerNotIn = Conversions.ToString(Interaction.IIf(lstManufacturer.ShowNoCheck, "Not In", "In"));
			_CalSeasonNotIn = Conversions.ToString(Interaction.IIf(lstCalSeason.ShowNoCheck, "Not In", "In"));
			_PurchaseTypeNotIn = Conversions.ToString(Interaction.IIf(lstPurchaseType.ShowNoCheck, "Not In", "In"));
			_AcquireTypeNotIn = Conversions.ToString(Interaction.IIf(lstAcquireType.ShowNoCheck, "Not In", "In"));
			_SelectedDesignsNotIn = Conversions.ToString(Interaction.IIf(lstDesign.ShowNoCheck, "Not In", "In"));
			_SupplierNotIn = Conversions.ToString(Interaction.IIf(lstSupplier.ShowNoCheck, "Not In", "In"));
			_CombinitionNotIn = Conversions.ToString(Interaction.IIf(lstCombinition.ShowNoCheck, "Not In", "In"));
			_SizeNotIn = Conversions.ToString(Interaction.IIf(lstCombinition.ShowNoCheck, "Not In", "In"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FilSearchCriteria()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (lstCategory.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Categories");
				stringBuilder.AppendLine(lstCategory.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstSubCategory.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Sub-Categories");
				stringBuilder.AppendLine(lstSubCategory.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstProductGroup.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Product Groups");
				stringBuilder.AppendLine(lstProductGroup.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstProductVar1.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected" + lstProductVar1.HeadingText);
				stringBuilder.AppendLine(lstProductVar1.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstProductVar2.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected" + lstProductVar2.HeadingText);
				stringBuilder.AppendLine(lstProductVar2.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstProductVar3.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected" + lstProductVar3.HeadingText);
				stringBuilder.AppendLine(lstProductVar3.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstProductVar4.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected" + lstProductVar4.HeadingText);
				stringBuilder.AppendLine(lstProductVar4.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstProductVar5.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected" + lstProductVar5.HeadingText);
				stringBuilder.AppendLine(lstProductVar5.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstPurchaseType.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Purchase Types");
				stringBuilder.AppendLine(lstPurchaseType.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstSupplier.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Suppliers");
				stringBuilder.AppendLine(lstSupplier.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstAcquireType.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Acquire Types");
				stringBuilder.AppendLine(lstAcquireType.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstManufacturer.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Manufactures");
				stringBuilder.AppendLine(lstManufacturer.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstDesign.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Designs");
				stringBuilder.AppendLine(lstDesign.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstCalSeason.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Calendar Seasons");
				stringBuilder.AppendLine(lstCalSeason.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (Operators.CompareString(CreationDateFrom, string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("Creation Date From");
				stringBuilder.AppendLine("'" + CreationDateFrom + "'");
				stringBuilder.AppendLine();
			}
			if (Operators.ConditionalCompareObjectNotEqual(CreationDateTo, string.Empty, TextCompare: false))
			{
				stringBuilder.AppendLine("Creation Date To");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("'", CreationDateTo), "'")));
				stringBuilder.AppendLine();
			}
			if (Operators.CompareString(ProductStatus, string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("Selected Product Status");
				stringBuilder.AppendLine("'" + ProductStatus + "'");
				stringBuilder.AppendLine();
			}
			if ((Operators.CompareString(Pieces.Trim(), string.Empty, TextCompare: false) != 0 && Operators.CompareString(Pieces, "0", TextCompare: false) != 0) ? true : false)
			{
				stringBuilder.AppendLine("Nnumber of Pieces");
				stringBuilder.AppendLine("'" + Pieces + "'");
				stringBuilder.AppendLine();
			}
			if ((Operators.CompareString(PriceFrom.Trim(), string.Empty, TextCompare: false) != 0 && Operators.CompareString(PriceFrom, "0", TextCompare: false) != 0) ? true : false)
			{
				stringBuilder.AppendLine("From Price");
				stringBuilder.AppendLine("'" + PriceFrom + "'");
				stringBuilder.AppendLine();
			}
			if ((Operators.CompareString(PriceTo.Trim(), string.Empty, TextCompare: false) != 0 && Operators.CompareString(PriceTo, "0", TextCompare: false) != 0) ? true : false)
			{
				stringBuilder.AppendLine("To Price");
				stringBuilder.AppendLine("'" + PriceTo + "'");
				stringBuilder.AppendLine();
			}
			if (lstCombinition.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Combinitions");
				stringBuilder.AppendLine(lstCombinition.SelectedItems);
				stringBuilder.AppendLine();
			}
			if (lstSize.SelectedItems.Length > 0)
			{
				stringBuilder.AppendLine("Selected Sizes");
				stringBuilder.AppendLine(lstSize.SelectedItems);
				stringBuilder.AppendLine();
			}
			_SearchCriteria = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		try
		{
			pvFields = "";
			pvTables = "";
			pvCriteriaConditions = "";
			pvCriteriaConditionsSelect = "";
			pvJoinConditions = "";
			SetDefaultFields();
			ProSetFields_2();
			strSQL = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Select " + pvFields, " FROM "), pvTables), " WHERE (1 = 1) "), Interaction.IIf(pvCriteriaConditionsSelect.Trim().Length > 0, "AND " + pvCriteriaConditionsSelect, " ")), pvJoinConditions));
			_WhereClause = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" From " + pvTables, " Where (1=1) "), Interaction.IIf(pvCriteriaConditions.Trim().Length > 0, "AND " + pvCriteriaConditions, " ")), pvJoinConditions));
			DataTable productsByAttributeSelection = new ProductDAL().GetProductsByAttributeSelection(strSQL);
			grdResult.DataSource = productsByAttributeSelection;
			grdResult.RetrieveStructure();
			ApplyGridSettings();
			if (grdResult.RowCount > 0)
			{
				grdResultBar.btnPrint.Visible = true;
				grdResultBar.btnExport.Visible = true;
			}
			else
			{
				grdResultBar.btnPrint.Visible = false;
				grdResultBar.btnExport.Visible = false;
			}
			TabAttributeHelp.SelectedTab = TabPgResult;
			IsExecuted = true;
			Font font = new Font(grdResult.Font.FontFamily, grdResult.Font.Size, FontStyle.Regular);
			grdResult.Font = font;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetDefaultFields()
	{
		pvFields = "";
		pvFields = "tblDefLineItems.field_name as \"Line Item\",  tblDefProducts.Product_Number AS \"Product No\", tblDefProducts.item_name AS \"Product Name\" ";
		pvOrderByFields = "";
		pvOrderByFields = "tblDefLineItems.field_name , tblDefProducts.item_name ";
		SetTables("tblDefProducts");
		SetTables("tblDefLineItems");
		SetWhere("tblDefLineItems", "line_item_id", "IN", "(" + LineItemIDs + ")");
		pbSelectedProducts = pbSelectedProducts + "[LINE ITEM in (" + LineItemIDs + ")] ";
		SetRelation("tblDefProducts", "line_item_id", "tblDefLineItems", "line_item_id");
	}

	private void SetTables(string tblName)
	{
		string @string = pvTables;
		if (Operators.CompareString(pvTables, "", TextCompare: false) == 0)
		{
			pvTables = tblName;
		}
		else if (Strings.InStr(1, @string, tblName, CompareMethod.Text) < 1)
		{
			pvTables = pvTables + ", " + tblName;
		}
	}

	private void SetWhere(string tableName, string FieldName, string FieldOperator, string FieldValue)
	{
		if (Operators.CompareString(pvCriteriaConditions, "", TextCompare: false) == 0)
		{
			pvCriteriaConditions = tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		else
		{
			pvCriteriaConditions = pvCriteriaConditions + "\r\n AND " + tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		if (Operators.CompareString(pvCriteriaConditionsSelect, "", TextCompare: false) == 0)
		{
			pvCriteriaConditionsSelect = tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		else
		{
			pvCriteriaConditionsSelect = pvCriteriaConditionsSelect + "\r\n AND " + tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
	}

	private void SetRelation(string Table1, string Table1Field, string Table2, string Table2Field)
	{
		if (Operators.CompareString(pvJoinConditions, "", TextCompare: false) == 0)
		{
			pvJoinConditions = "\r\n AND " + Table1 + "." + Table1Field + " = " + Table2 + "." + Table2Field;
		}
		else
		{
			pvJoinConditions = pvJoinConditions + "\r\n AND " + Table1 + "." + Table1Field + " = " + Table2 + "." + Table2Field;
		}
	}

	private void ProSetFields_2()
	{
		string text = "";
		if ((lstCategory.ListItem.SelectedItems.Count > 0) & (lstCategory.ListItem.SelectedItems.Count < lstCategory.ListItem.Items.Count))
		{
			text = CategoryIDs;
			string selectedItems = lstCategory.SelectedItems;
		}
		if ((lstCategory.ListItem.SelectedItems.Count > 0) & (lstCategory.ListItem.SelectedItems.Count <= lstCategory.ListItem.Items.Count))
		{
			pvFields += ", tblDefCategory.field_name as \"Category Name\"";
			SetTables("tblDefCategory");
			SetRelation("tblDefProducts", "category_ID", "tblDefCategory", "category_ID");
		}
		if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
		{
			proSetWhere("tblDefProducts", "category_ID", "IN", "(" + text + ")", 2);
		}
		string text2 = "";
		if ((lstSubCategory.ListItem.SelectedItems.Count > 0) & (lstSubCategory.ListItem.SelectedItems.Count < lstSubCategory.ListItem.Items.Count))
		{
			text2 = SubCategoryIDs;
			string selectedItems2 = lstSubCategory.SelectedItems;
		}
		if ((lstSubCategory.ListItem.SelectedItems.Count > 0) & (lstSubCategory.ListItem.SelectedItems.Count <= lstSubCategory.ListItem.Items.Count))
		{
			pvFields += ", tblDefDefects.field_name as \"SubCategory\"";
			SetTables("tblDefDefects");
			SetRelation("tblDefProducts", "subcategory_id", "tblDefDefects", "defect_id");
		}
		if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
		{
			proSetWhere("tblDefProducts", "subcategory_id", "IN", "(" + text2 + ")");
		}
		string text3 = "";
		string text4 = "";
		if ((lstProductVar4.ListItem.SelectedItems.Count > 0) & (lstProductVar4.ListItem.SelectedItems.Count < lstProductVar4.ListItem.Items.Count))
		{
			text3 = ProductVar4IDs;
			text4 = lstProductVar4.SelectedItems;
		}
		if ((lstProductVar4.ListItem.SelectedItems.Count > 0) & (lstProductVar4.ListItem.SelectedItems.Count <= lstProductVar4.ListItem.Items.Count))
		{
			pvFields = pvFields + ", cboProductGender.field_name as \"" + lstProductVar4.HeadingText + "\"";
			SetTables("cboProductGender");
			SetRelation("tblDefProducts", "Gender", "cboProductGender", "Product_Gender_ID");
		}
		if (Operators.CompareString(Strings.Trim(text3), "", TextCompare: false) != 0)
		{
			if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
			{
				proSetWhere("tblDefProducts", "Gender", "IN", "(" + text3 + ")");
			}
			else
			{
				proSetWhere("tblDefProducts", "Gender", "IN", "(" + text3 + ")", 2);
			}
		}
		string text5 = "";
		string text6 = "";
		if ((lstProductVar3.ListItem.SelectedItems.Count > 0) & (lstProductVar3.ListItem.SelectedItems.Count < lstProductVar3.ListItem.Items.Count))
		{
			text5 = lstProductVar3.SelectedIDs;
			text6 = lstProductVar3.SelectedItems;
		}
		if ((lstProductVar3.ListItem.SelectedItems.Count > 0) & (lstProductVar3.ListItem.SelectedItems.Count <= lstProductVar3.ListItem.Items.Count))
		{
			pvFields = pvFields + ", cboProductLifeType.field_name as \"" + lstProductVar3.HeadingText + "\"";
			SetTables("cboProductLifeType");
			SetRelation("tblDefProducts", "product_life_type", "cboProductLifeType", "Product_Life_Type_ID");
		}
		if (Operators.CompareString(Strings.Trim(text5), "", TextCompare: false) != 0)
		{
			if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
			{
				proSetWhere("tblDefProducts", "product_life_type", "IN", "(" + text5 + ")");
			}
			else
			{
				proSetWhere("tblDefProducts", "product_life_type", "IN", "(" + text5 + ")", 2);
			}
		}
		string text7 = "";
		if ((lstProductGroup.ListItem.SelectedItems.Count > 0) & (lstProductGroup.ListItem.SelectedItems.Count < lstProductGroup.ListItem.Items.Count))
		{
			text7 = ProductGroupIDs;
			string selectedItems3 = lstProductGroup.SelectedItems;
		}
		if ((lstProductGroup.ListItem.SelectedItems.Count > 0) & (lstProductGroup.ListItem.SelectedItems.Count <= lstProductGroup.ListItem.Items.Count))
		{
			pvFields += ", tblDefProductGroups.field_name as \"Product Group\"";
			SetTables("tblDefProductGroups");
			SetRelation("tblDefProducts", "product_group_id", "tblDefProductGroups", "product_group_id");
		}
		if (Operators.CompareString(Strings.Trim(text7), "", TextCompare: false) != 0)
		{
			if (Operators.CompareString(Strings.Trim(text3), "", TextCompare: false) != 0)
			{
				proSetWhere("tblDefProducts", "product_group_id", "IN", "(" + text7 + ")");
			}
			else
			{
				proSetWhere("tblDefProducts", "product_group_id", "IN", "(" + text7 + ")", 2);
			}
		}
		string text8 = "";
		if ((lstProductVar1.ListItem.SelectedItems.Count > 0) & (lstProductVar1.ListItem.SelectedItems.Count < lstProductVar1.ListItem.Items.Count))
		{
			text8 = ProductVar1IDs;
			string selectedItems4 = lstProductVar1.SelectedItems;
		}
		if ((lstProductVar1.ListItem.SelectedItems.Count > 0) & (lstProductVar1.ListItem.SelectedItems.Count <= lstProductVar1.ListItem.Items.Count))
		{
			pvFields = pvFields + ", tblDefAgeGroups.field_name as [" + lstProductVar1.HeadingText + "]";
			SetTables("tblDefAgeGroups");
			SetRelation("tblDefProducts", "age_groups_id", "tblDefAgeGroups", "age_group_id");
		}
		if (Operators.CompareString(Strings.Trim(text8), "", TextCompare: false) != 0)
		{
			if (Operators.CompareString(Strings.Trim(text7), "", TextCompare: false) != 0)
			{
				proSetWhere("tblDefProducts", "age_groups_id", "IN", "(" + text8 + ")");
			}
			else
			{
				proSetWhere("tblDefProducts", "age_groups_id", "IN", "(" + text8 + ")", 2);
			}
		}
		string text9 = "";
		if ((lstProductVar5.ListItem.SelectedItems.Count > 0) & (lstProductVar5.ListItem.SelectedItems.Count < lstProductVar5.ListItem.Items.Count))
		{
			text9 = lstProductVar5.SelectedIDs;
			string selectedItems5 = lstProductVar5.SelectedItems;
		}
		if ((lstProductVar5.ListItem.SelectedItems.Count > 0) & (lstProductVar5.ListItem.SelectedItems.Count <= lstProductVar5.ListItem.Items.Count))
		{
			pvFields = pvFields + ", tblDefProductValueAdditionBy.field_name as [" + lstProductVar5.HeadingText + "]";
			SetTables("tblDefProductValueAdditionBy");
			SetRelation("tblDefProducts", "Value_Addition_By_ID", "tblDefProductValueAdditionBy", "Value_Addition_By_ID");
		}
		if (Operators.CompareString(Strings.Trim(text9), "", TextCompare: false) != 0)
		{
			if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
			{
				proSetWhere("tblDefProducts", "Value_Addition_By_ID", "IN", "(" + text9 + ")");
			}
			else
			{
				proSetWhere("tblDefProducts", "Value_Addition_By_ID", "IN", "(" + text9 + ")", 2);
			}
		}
		string text10 = "";
		if ((lstProductVar2.ListItem.SelectedItems.Count > 0) & (lstProductVar2.ListItem.SelectedItems.Count < lstProductVar2.ListItem.Items.Count))
		{
			text10 = ProductVar2IDs;
			string selectedItems6 = lstProductVar2.SelectedItems;
		}
		if ((lstProductVar2.ListItem.SelectedItems.Count > 0) & (lstProductVar2.ListItem.SelectedItems.Count <= lstProductVar2.ListItem.Items.Count))
		{
			pvFields = pvFields + ", tblDefPackagingCodes.field_name as [" + lstProductVar2.HeadingText + "]";
			SetTables("tblDefPackagingCodes");
			SetRelation("tblDefProducts", "Packaging_code_id", "tblDefPackagingCodes", "Packaging_code_id");
		}
		if (Operators.CompareString(Strings.Trim(text10), "", TextCompare: false) != 0)
		{
			proSetWhere("tblDefProducts", "Packaging_code_id", "IN", "(" + text10 + ")");
		}
		string text11 = "";
		if ((lstCalSeason.ListItem.SelectedItems.Count > 0) & (lstCalSeason.ListItem.SelectedItems.Count < lstCalSeason.ListItem.Items.Count))
		{
			text11 = CalSeasonIDs;
			string selectedItems7 = lstCalSeason.SelectedItems;
		}
		if ((lstCalSeason.ListItem.SelectedItems.Count > 0) & (lstCalSeason.ListItem.SelectedItems.Count <= lstCalSeason.ListItem.Items.Count))
		{
			pvFields = pvFields + ", tblDefCalendarSeasons.field_name as [" + lstCalSeason.HeadingText + "]";
			SetTables("tblDefCalendarSeasons");
			SetRelation("tblDefProducts", "calendar_season_id", "tblDefCalendarSeasons", "calendar_season_id");
		}
		if (Operators.CompareString(Strings.Trim(text11), "", TextCompare: false) != 0)
		{
			proSetWhere("tblDefProducts", "calendar_season_id", "IN", "(" + text11 + ")");
		}
		string text12 = "";
		if ((lstSupplier.ListItem.SelectedItems.Count > 0) & (lstSupplier.ListItem.SelectedItems.Count < lstSupplier.ListItem.Items.Count))
		{
			text12 = SupplierIDs;
			string selectedItems8 = lstSupplier.SelectedItems;
		}
		if ((lstSupplier.ListItem.SelectedItems.Count > 0) & (lstSupplier.ListItem.SelectedItems.Count <= lstSupplier.ListItem.Items.Count))
		{
			pvFields = pvFields + ", tblDefSuppliers.field_name as [" + lstSupplier.HeadingText + "]";
			SetTables("tblDefSuppliers");
			SetRelation("tblDefProducts", "supplier_id", "tblDefSuppliers", "supplier_id");
		}
		if (Operators.CompareString(Strings.Trim(text12), "", TextCompare: false) != 0)
		{
			proSetWhere("tblDefProducts", "supplier_id", "IN", "(" + text12 + ")");
		}
		string text13 = string.Empty;
		string text14 = "";
		if ((lstDesign.ListItem.SelectedItems.Count > 0) & (lstDesign.ListItem.SelectedItems.Count <= lstDesign.ListItem.Items.Count))
		{
			text14 = lstDesign.SelectedItems;
			text13 = DesignIDs;
		}
		if ((lstDesign.ListItem.SelectedItems.Count > 0) & (lstDesign.ListItem.SelectedItems.Count <= lstDesign.ListItem.Items.Count))
		{
			pvFields = pvFields + ", d." + global::Utility.Utility.gstrSystemLanguage + " as [" + lstDesign.HeadingText + "]";
		}
		if (Operators.CompareString(Strings.Trim(text13), "", TextCompare: false) != 0)
		{
			proSetWhere("d", "CboTableName", "=", "'cboDesign'");
			proSetWhere("tblDefProducts", "Basic_designed", "IN", "(" + text13 + ")");
			SetTables("cbotablecollection d");
			SetRelation("tblDefProducts", "Basic_designed", "d", "CboID");
		}
		string text15 = "";
		string text16 = "";
		if ((lstAcquireType.ListItem.SelectedItems.Count > 0) & (lstAcquireType.ListItem.SelectedItems.Count <= lstAcquireType.ListItem.Items.Count))
		{
			text15 = AcquireTypeIDs;
			text16 = lstAcquireType.SelectedItems;
		}
		if ((lstAcquireType.ListItem.SelectedItems.Count > 0) & (lstAcquireType.ListItem.SelectedItems.Count <= lstAcquireType.ListItem.Items.Count))
		{
			pvFields = pvFields + ", a." + global::Utility.Utility.gstrSystemLanguage + " as [" + lstAcquireType.HeadingText + "]";
		}
		if (Operators.CompareString(Strings.Trim(text15), "", TextCompare: false) != 0)
		{
			proSetWhere("a", "CboTableName", "=", "'cboProductAcquireType'");
			proSetWhere("tblDefProducts", "acquire_type", "IN", "(" + text15 + ")");
			SetTables("cbotablecollection a");
			SetRelation("tblDefProducts", "acquire_type", "a", "CboID");
		}
		string text17 = "";
		string text18 = "";
		if ((lstPurchaseType.ListItem.SelectedItems.Count > 0) & (lstPurchaseType.ListItem.SelectedItems.Count <= lstPurchaseType.ListItem.Items.Count))
		{
			text18 = lstPurchaseType.SelectedItems;
			text17 = PurchaseTypeIDs;
		}
		if ((lstPurchaseType.ListItem.SelectedItems.Count > 0) & (lstPurchaseType.ListItem.SelectedItems.Count <= lstPurchaseType.ListItem.Items.Count))
		{
			pvFields = pvFields + ", p." + global::Utility.Utility.gstrSystemLanguage + " as [" + lstPurchaseType.HeadingText + "]";
		}
		if (Operators.CompareString(Strings.Trim(text17), "", TextCompare: false) != 0)
		{
			proSetWhere("p", "CboTableName", "=", "'CboProductPurchaseType'");
			proSetWhere("tblDefProducts", "Purchase_type", "IN", "(" + text17 + ")");
			SetTables("cbotablecollection p ");
			SetRelation("tblDefProducts", "Purchase_type", "p", "CboID");
		}
		string text19 = "";
		if ((lstManufacturer.ListItem.SelectedItems.Count > 0) & (lstManufacturer.ListItem.SelectedItems.Count <= lstManufacturer.ListItem.Items.Count))
		{
			text19 = lstManufacturer.SelectedItems;
		}
		if ((lstManufacturer.ListItem.SelectedItems.Count > 0) & (lstManufacturer.ListItem.SelectedItems.Count <= lstManufacturer.ListItem.Items.Count))
		{
			pvFields = pvFields + ", m." + global::Utility.Utility.gstrSystemLanguage + " as [" + lstManufacturer.HeadingText + "]";
		}
		if (Operators.CompareString(Strings.Trim(ManufacturerIDs), "", TextCompare: false) != 0)
		{
			proSetWhere("m", "CboTableName", "=", "'cboProductManufacturedBy'");
			proSetWhere("tblDefProducts", "Manufacture_type", "IN", "(" + ManufacturerIDs + ")");
			SetTables("cbotablecollection m");
			SetRelation("tblDefProducts", "Manufacture_type", "m", "CboID");
		}
		if (grpDateCreation.Enabled)
		{
			pvIsAnySelectionMade = true;
			pvFields += ", tblDefProducts.Creation_date as \"Creation Date\"";
			proSetWhere("tblDefProducts", "Creation_date", " Between ", "'" + dtpFromDate.Value.ToShortDateString() + "' AND '" + dtpToDate.Value.ToShortDateString() + "'");
		}
		if (Conversion.Val(txtPieces.Text) > 0.0)
		{
			pvFields += ", tblDefProducts.Number_of_Pieces as \"No of Pieces\"";
			proSetWhere("tblDefProducts", "Number_of_Pieces", " = ", txtPieces.Text);
		}
		if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(txtFromPrice.Text), false, Versioned.IsNumeric(txtFromPrice.Text))) && Conversion.Val(txtFromPrice.Text) > 0.0)
		{
			if (Conversions.ToBoolean(Operators.NotObject(Interaction.IIf(Information.IsDBNull(txtToPrice.Text), false, Versioned.IsNumeric(txtToPrice.Text)))))
			{
				txtToPrice.Text = txtFromPrice.Text;
				pvIsAnySelectionMade = true;
			}
			pvFields += ", tblDefProductPrice.product_price as \"Price\"";
			SetTables("tblProductitem");
			SetTables("tblDefProductPrice");
			SetRelation("tblProductItem", "Product_item_id", "tblDefProductPrice", "Product_item_id");
			SetRelation("tblDefProducts", "Product_id", "tblProductItem", "Product_id");
			proSetWhere("tblDefProductPrice", "end_date", " IS ", " NULL");
			proSetWhere("tblDefProductPrice", "product_price", " Between", "'" + Conversions.ToString(Conversion.Val(txtFromPrice.Text)) + "' and '" + Conversions.ToString(Conversion.Val(txtToPrice.Text)) + "'");
		}
		if (EnableSizeAndColor)
		{
			string text20 = "";
			if ((lstCombinition.ListItem.SelectedItems.Count > 0) & (lstCombinition.ListItem.SelectedItems.Count <= lstCombinition.ListItem.Items.Count))
			{
				text20 = CombinitionIDs;
				string selectedItems9 = lstCombinition.SelectedItems;
			}
			if (Operators.CompareString(Strings.Trim(text20), "", TextCompare: false) != 0)
			{
				SetTables("tblProductitem");
				SetRelation("tblDefProducts", "Product_ID", "tblProductitem", "Product_id");
				proSetWhere("tblProductitem", "Combinition_ID", "IN", "(" + text20 + ")", 2);
			}
			string text21 = "";
			if ((lstSize.ListItem.SelectedItems.Count > 0) & (lstSize.ListItem.SelectedItems.Count <= lstSize.ListItem.Items.Count))
			{
				text21 = SizeIDs;
				string selectedItems10 = lstSize.SelectedItems;
			}
			if (Operators.CompareString(Strings.Trim(text21), "", TextCompare: false) != 0)
			{
				SetTables("tblProductitem");
				SetRelation("tblDefProducts", "Product_ID", "tblProductitem", "Product_id");
				proSetWhere("tblProductitem", "Size_ID", "IN", "(" + text21 + ")", 2);
			}
		}
		if (rdbActivated.Checked | rdbDeactivated.Checked)
		{
			if (rdbActivated.Checked)
			{
				proSetWhere("tblDefProducts", "status", " <> ", Conversions.ToString(0));
			}
			else if (rdbDeactivated.Checked)
			{
				proSetWhere("tblDefProducts", "status", " = ", Conversions.ToString(0));
			}
			pvFields += ", tblDefProducts.Status as \"Active\"";
		}
		pbTempCriteriaConditions = pvCriteriaConditions;
	}

	private void proSetWhere(string tableName, string FieldName, string FieldOperator, string FieldValue, int intMod = 0)
	{
		if (Operators.CompareString(pvCriteriaConditions, "", TextCompare: false) == 0)
		{
			pvCriteriaConditions = tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		else if (intMod == 1)
		{
			pvCriteriaConditions = pvCriteriaConditions + "\r\n OR " + tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		else
		{
			pvCriteriaConditions = pvCriteriaConditions + "\r\n AND " + tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		if (Operators.CompareString(pvCriteriaConditionsSelect, "", TextCompare: false) == 0)
		{
			pvCriteriaConditionsSelect = tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		else if (intMod == 1)
		{
			pvCriteriaConditionsSelect = pvCriteriaConditionsSelect + "\r\n OR " + tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
		else
		{
			pvCriteriaConditionsSelect = pvCriteriaConditionsSelect + "\r\n AND " + tableName + "." + FieldName + " " + FieldOperator + " " + FieldValue;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		if (!IsExecuted)
		{
			ShowResult();
		}
		FillOtherProperties();
		FilSearchCriteria();
	}

	private void chkDateCreation_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDateCreation.CheckState == CheckState.Checked)
		{
			grpDateCreation.Enabled = true;
		}
		else
		{
			grpDateCreation.Enabled = false;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ApplyGridSettings()
	{
		try
		{
			foreach (GridEXColumn column in grdResult.RootTable.Columns)
			{
				column.FormatString = string.Empty;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdResult.Name, grdResult);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetButtonImages()
	{
		try
		{
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
