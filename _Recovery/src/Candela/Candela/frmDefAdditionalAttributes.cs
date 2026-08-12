using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefAdditionalAttributes : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("AttributeNameDefScreen")]
	private TabControl _AttributeNameDefScreen;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lblAttrbute1")]
	private Label _lblAttrbute1;

	[AccessedThroughProperty("lblAttribute2")]
	private Label _lblAttribute2;

	[AccessedThroughProperty("lblAttribute5")]
	private Label _lblAttribute5;

	[AccessedThroughProperty("txtAttribute5")]
	private TextBox _txtAttribute5;

	[AccessedThroughProperty("lblAttribute4")]
	private Label _lblAttribute4;

	[AccessedThroughProperty("txtAttribute4")]
	private TextBox _txtAttribute4;

	[AccessedThroughProperty("lblAttribute3")]
	private Label _lblAttribute3;

	[AccessedThroughProperty("txtAttribute3")]
	private TextBox _txtAttribute3;

	[AccessedThroughProperty("lblAttribute17")]
	private Label _lblAttribute17;

	[AccessedThroughProperty("txtAttribute17")]
	private TextBox _txtAttribute17;

	[AccessedThroughProperty("lblAttribute16")]
	private Label _lblAttribute16;

	[AccessedThroughProperty("txtAttribute16")]
	private TextBox _txtAttribute16;

	[AccessedThroughProperty("lblAttribute15")]
	private Label _lblAttribute15;

	[AccessedThroughProperty("txtAttribute15")]
	private TextBox _txtAttribute15;

	[AccessedThroughProperty("lblAttribute14")]
	private Label _lblAttribute14;

	[AccessedThroughProperty("txtAttribute14")]
	private TextBox _txtAttribute14;

	[AccessedThroughProperty("lblAttribute13")]
	private Label _lblAttribute13;

	[AccessedThroughProperty("txtAttribute13")]
	private TextBox _txtAttribute13;

	[AccessedThroughProperty("lblAttribute12")]
	private Label _lblAttribute12;

	[AccessedThroughProperty("txtAttribute12")]
	private TextBox _txtAttribute12;

	[AccessedThroughProperty("lblAttribute11")]
	private Label _lblAttribute11;

	[AccessedThroughProperty("txtAttribute11")]
	private TextBox _txtAttribute11;

	[AccessedThroughProperty("lblAttribute10")]
	private Label _lblAttribute10;

	[AccessedThroughProperty("txtAttribute10")]
	private TextBox _txtAttribute10;

	[AccessedThroughProperty("lblAttribute9")]
	private Label _lblAttribute9;

	[AccessedThroughProperty("txtAttribute9")]
	private TextBox _txtAttribute9;

	[AccessedThroughProperty("lblAttribute8")]
	private Label _lblAttribute8;

	[AccessedThroughProperty("txtAttribute8")]
	private TextBox _txtAttribute8;

	[AccessedThroughProperty("lblAttribute7")]
	private Label _lblAttribute7;

	[AccessedThroughProperty("txtAttribute7")]
	private TextBox _txtAttribute7;

	[AccessedThroughProperty("lblAttribute6")]
	private Label _lblAttribute6;

	[AccessedThroughProperty("txtAttribute6")]
	private TextBox _txtAttribute6;

	[AccessedThroughProperty("txtAttribute18")]
	private TextBox _txtAttribute18;

	[AccessedThroughProperty("lblAttribute18")]
	private Label _lblAttribute18;

	[AccessedThroughProperty("txtAttribute19")]
	private TextBox _txtAttribute19;

	[AccessedThroughProperty("lblAttribute19")]
	private Label _lblAttribute19;

	[AccessedThroughProperty("txtAttribute21")]
	private TextBox _txtAttribute21;

	[AccessedThroughProperty("lblAttribute21")]
	private Label _lblAttribute21;

	[AccessedThroughProperty("txtAttribute20")]
	private TextBox _txtAttribute20;

	[AccessedThroughProperty("lblAttribute20")]
	private Label _lblAttribute20;

	[AccessedThroughProperty("txtAttribute30")]
	private TextBox _txtAttribute30;

	[AccessedThroughProperty("lblAttribute30")]
	private Label _lblAttribute30;

	[AccessedThroughProperty("txtAttribute29")]
	private TextBox _txtAttribute29;

	[AccessedThroughProperty("lblAttribute29")]
	private Label _lblAttribute29;

	[AccessedThroughProperty("txtAttribute28")]
	private TextBox _txtAttribute28;

	[AccessedThroughProperty("lblAttribute28")]
	private Label _lblAttribute28;

	[AccessedThroughProperty("txtAttribute27")]
	private TextBox _txtAttribute27;

	[AccessedThroughProperty("lblAttribute27")]
	private Label _lblAttribute27;

	[AccessedThroughProperty("txtAttribute26")]
	private TextBox _txtAttribute26;

	[AccessedThroughProperty("lblAttribute26")]
	private Label _lblAttribute26;

	[AccessedThroughProperty("txtAttribute25")]
	private TextBox _txtAttribute25;

	[AccessedThroughProperty("lblAttribute25")]
	private Label _lblAttribute25;

	[AccessedThroughProperty("txtAttribute24")]
	private TextBox _txtAttribute24;

	[AccessedThroughProperty("lblAttribute24")]
	private Label _lblAttribute24;

	[AccessedThroughProperty("txtAttribute23")]
	private TextBox _txtAttribute23;

	[AccessedThroughProperty("lblAttribute23")]
	private Label _lblAttribute23;

	[AccessedThroughProperty("txtAttribute22")]
	private TextBox _txtAttribute22;

	[AccessedThroughProperty("lblAttribute22")]
	private Label _lblAttribute22;

	[AccessedThroughProperty("txtAttribute2")]
	private TextBox _txtAttribute2;

	[AccessedThroughProperty("txtAttribute1")]
	private TextBox _txtAttribute1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnAttributeValues")]
	private ToolStripMenuItem _btnAttributeValues;

	private NameValueCollection mobjControlList;

	private AdditionalAttributes mobjModel;

	private DataTable dt;

	internal virtual TabControl AttributeNameDefScreen
	{
		[DebuggerNonUserCode]
		get
		{
			return _AttributeNameDefScreen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_AttributeNameDefScreen = value;
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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

	internal virtual Label lblAttrbute1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttrbute1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttrbute1 = value;
		}
	}

	internal virtual Label lblAttribute2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute2 = value;
		}
	}

	internal virtual Label lblAttribute5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute5 = value;
		}
	}

	internal virtual TextBox txtAttribute5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute5 = value;
		}
	}

	internal virtual Label lblAttribute4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute4 = value;
		}
	}

	internal virtual TextBox txtAttribute4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute4 = value;
		}
	}

	internal virtual Label lblAttribute3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute3 = value;
		}
	}

	internal virtual TextBox txtAttribute3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute3 = value;
		}
	}

	internal virtual Label lblAttribute17
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute17 = value;
		}
	}

	internal virtual TextBox txtAttribute17
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute17 = value;
		}
	}

	internal virtual Label lblAttribute16
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute16 = value;
		}
	}

	internal virtual TextBox txtAttribute16
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute16 = value;
		}
	}

	internal virtual Label lblAttribute15
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute15 = value;
		}
	}

	internal virtual TextBox txtAttribute15
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute15 = value;
		}
	}

	internal virtual Label lblAttribute14
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute14 = value;
		}
	}

	internal virtual TextBox txtAttribute14
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute14 = value;
		}
	}

	internal virtual Label lblAttribute13
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute13 = value;
		}
	}

	internal virtual TextBox txtAttribute13
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute13 = value;
		}
	}

	internal virtual Label lblAttribute12
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute12 = value;
		}
	}

	internal virtual TextBox txtAttribute12
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute12 = value;
		}
	}

	internal virtual Label lblAttribute11
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute11 = value;
		}
	}

	internal virtual TextBox txtAttribute11
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute11 = value;
		}
	}

	internal virtual Label lblAttribute10
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute10 = value;
		}
	}

	internal virtual TextBox txtAttribute10
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute10 = value;
		}
	}

	internal virtual Label lblAttribute9
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute9 = value;
		}
	}

	internal virtual TextBox txtAttribute9
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute9 = value;
		}
	}

	internal virtual Label lblAttribute8
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute8 = value;
		}
	}

	internal virtual TextBox txtAttribute8
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute8 = value;
		}
	}

	internal virtual Label lblAttribute7
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute7 = value;
		}
	}

	internal virtual TextBox txtAttribute7
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute7 = value;
		}
	}

	internal virtual Label lblAttribute6
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute6 = value;
		}
	}

	internal virtual TextBox txtAttribute6
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute6 = value;
		}
	}

	internal virtual TextBox txtAttribute18
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute18 = value;
		}
	}

	internal virtual Label lblAttribute18
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute18 = value;
		}
	}

	internal virtual TextBox txtAttribute19
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute19 = value;
		}
	}

	internal virtual Label lblAttribute19
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute19 = value;
		}
	}

	internal virtual TextBox txtAttribute21
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute21 = value;
		}
	}

	internal virtual Label lblAttribute21
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute21 = value;
		}
	}

	internal virtual TextBox txtAttribute20
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute20 = value;
		}
	}

	internal virtual Label lblAttribute20
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute20 = value;
		}
	}

	internal virtual TextBox txtAttribute30
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute30 = value;
		}
	}

	internal virtual Label lblAttribute30
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute30 = value;
		}
	}

	internal virtual TextBox txtAttribute29
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute29 = value;
		}
	}

	internal virtual Label lblAttribute29
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute29 = value;
		}
	}

	internal virtual TextBox txtAttribute28
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute28 = value;
		}
	}

	internal virtual Label lblAttribute28
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute28 = value;
		}
	}

	internal virtual TextBox txtAttribute27
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute27 = value;
		}
	}

	internal virtual Label lblAttribute27
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute27 = value;
		}
	}

	internal virtual TextBox txtAttribute26
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute26 = value;
		}
	}

	internal virtual Label lblAttribute26
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute26 = value;
		}
	}

	internal virtual TextBox txtAttribute25
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute25 = value;
		}
	}

	internal virtual Label lblAttribute25
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute25 = value;
		}
	}

	internal virtual TextBox txtAttribute24
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute24 = value;
		}
	}

	internal virtual Label lblAttribute24
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute24 = value;
		}
	}

	internal virtual TextBox txtAttribute23
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute23 = value;
		}
	}

	internal virtual Label lblAttribute23
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute23 = value;
		}
	}

	internal virtual TextBox txtAttribute22
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute22 = value;
		}
	}

	internal virtual Label lblAttribute22
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute22 = value;
		}
	}

	internal virtual TextBox txtAttribute2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute2 = value;
		}
	}

	internal virtual TextBox txtAttribute1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttribute1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttribute1 = value;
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

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnAttributeValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAttributeValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAttributeValues_Click;
			if (_btnAttributeValues != null)
			{
				_btnAttributeValues.Click -= value2;
			}
			_btnAttributeValues = value;
			if (_btnAttributeValues != null)
			{
				_btnAttributeValues.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmDefAdditionalAttributes()
	{
		base.FormClosing += frmDefAdditionalAttributes_FormClosing;
		base.Resize += frmDefAdditionalAttributes_Resize;
		base.Load += frmDefAdditionalAttributes_Load;
		base.Activated += frmDefAdditionalAttributes_Activated;
		base.KeyDown += frmDefAdditionalAttributes_KeyDown;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.AttributeNameDefScreen = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtAttribute2 = new System.Windows.Forms.TextBox();
		this.txtAttribute1 = new System.Windows.Forms.TextBox();
		this.txtAttribute30 = new System.Windows.Forms.TextBox();
		this.lblAttribute30 = new System.Windows.Forms.Label();
		this.txtAttribute29 = new System.Windows.Forms.TextBox();
		this.lblAttribute29 = new System.Windows.Forms.Label();
		this.txtAttribute28 = new System.Windows.Forms.TextBox();
		this.lblAttribute28 = new System.Windows.Forms.Label();
		this.txtAttribute27 = new System.Windows.Forms.TextBox();
		this.lblAttribute27 = new System.Windows.Forms.Label();
		this.txtAttribute26 = new System.Windows.Forms.TextBox();
		this.lblAttribute26 = new System.Windows.Forms.Label();
		this.txtAttribute25 = new System.Windows.Forms.TextBox();
		this.lblAttribute25 = new System.Windows.Forms.Label();
		this.txtAttribute24 = new System.Windows.Forms.TextBox();
		this.lblAttribute24 = new System.Windows.Forms.Label();
		this.txtAttribute23 = new System.Windows.Forms.TextBox();
		this.lblAttribute23 = new System.Windows.Forms.Label();
		this.txtAttribute22 = new System.Windows.Forms.TextBox();
		this.lblAttribute22 = new System.Windows.Forms.Label();
		this.txtAttribute21 = new System.Windows.Forms.TextBox();
		this.lblAttribute21 = new System.Windows.Forms.Label();
		this.txtAttribute20 = new System.Windows.Forms.TextBox();
		this.lblAttribute20 = new System.Windows.Forms.Label();
		this.txtAttribute19 = new System.Windows.Forms.TextBox();
		this.lblAttribute19 = new System.Windows.Forms.Label();
		this.txtAttribute18 = new System.Windows.Forms.TextBox();
		this.lblAttribute18 = new System.Windows.Forms.Label();
		this.lblAttribute17 = new System.Windows.Forms.Label();
		this.txtAttribute17 = new System.Windows.Forms.TextBox();
		this.lblAttribute16 = new System.Windows.Forms.Label();
		this.txtAttribute16 = new System.Windows.Forms.TextBox();
		this.lblAttribute15 = new System.Windows.Forms.Label();
		this.txtAttribute15 = new System.Windows.Forms.TextBox();
		this.lblAttribute14 = new System.Windows.Forms.Label();
		this.txtAttribute14 = new System.Windows.Forms.TextBox();
		this.lblAttribute13 = new System.Windows.Forms.Label();
		this.txtAttribute13 = new System.Windows.Forms.TextBox();
		this.lblAttribute12 = new System.Windows.Forms.Label();
		this.txtAttribute12 = new System.Windows.Forms.TextBox();
		this.lblAttribute11 = new System.Windows.Forms.Label();
		this.txtAttribute11 = new System.Windows.Forms.TextBox();
		this.lblAttribute10 = new System.Windows.Forms.Label();
		this.txtAttribute10 = new System.Windows.Forms.TextBox();
		this.lblAttribute9 = new System.Windows.Forms.Label();
		this.txtAttribute9 = new System.Windows.Forms.TextBox();
		this.lblAttribute8 = new System.Windows.Forms.Label();
		this.txtAttribute8 = new System.Windows.Forms.TextBox();
		this.lblAttribute7 = new System.Windows.Forms.Label();
		this.txtAttribute7 = new System.Windows.Forms.TextBox();
		this.lblAttribute6 = new System.Windows.Forms.Label();
		this.txtAttribute6 = new System.Windows.Forms.TextBox();
		this.lblAttribute5 = new System.Windows.Forms.Label();
		this.txtAttribute5 = new System.Windows.Forms.TextBox();
		this.lblAttribute4 = new System.Windows.Forms.Label();
		this.txtAttribute4 = new System.Windows.Forms.TextBox();
		this.lblAttribute3 = new System.Windows.Forms.Label();
		this.txtAttribute3 = new System.Windows.Forms.TextBox();
		this.lblAttribute2 = new System.Windows.Forms.Label();
		this.lblAttrbute1 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnAttributeValues = new System.Windows.Forms.ToolStripMenuItem();
		this.AttributeNameDefScreen.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.AttributeNameDefScreen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.AttributeNameDefScreen.Controls.Add(this.TabPgCity);
		System.Windows.Forms.TabControl attributeNameDefScreen = this.AttributeNameDefScreen;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		attributeNameDefScreen.Location = location;
		System.Windows.Forms.TabControl attributeNameDefScreen2 = this.AttributeNameDefScreen;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		attributeNameDefScreen2.Margin = margin;
		this.AttributeNameDefScreen.Name = "AttributeNameDefScreen";
		System.Windows.Forms.TabControl attributeNameDefScreen3 = this.AttributeNameDefScreen;
		location = new System.Drawing.Point(0, 0);
		attributeNameDefScreen3.Padding = location;
		this.AttributeNameDefScreen.SelectedIndex = 0;
		System.Windows.Forms.TabControl attributeNameDefScreen4 = this.AttributeNameDefScreen;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		attributeNameDefScreen4.Size = size;
		this.AttributeNameDefScreen.TabIndex = 0;
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1020, 530);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Define Caption for Attributes";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtAttribute2);
		this.GroupBox1.Controls.Add(this.txtAttribute1);
		this.GroupBox1.Controls.Add(this.txtAttribute30);
		this.GroupBox1.Controls.Add(this.lblAttribute30);
		this.GroupBox1.Controls.Add(this.txtAttribute29);
		this.GroupBox1.Controls.Add(this.lblAttribute29);
		this.GroupBox1.Controls.Add(this.txtAttribute28);
		this.GroupBox1.Controls.Add(this.lblAttribute28);
		this.GroupBox1.Controls.Add(this.txtAttribute27);
		this.GroupBox1.Controls.Add(this.lblAttribute27);
		this.GroupBox1.Controls.Add(this.txtAttribute26);
		this.GroupBox1.Controls.Add(this.lblAttribute26);
		this.GroupBox1.Controls.Add(this.txtAttribute25);
		this.GroupBox1.Controls.Add(this.lblAttribute25);
		this.GroupBox1.Controls.Add(this.txtAttribute24);
		this.GroupBox1.Controls.Add(this.lblAttribute24);
		this.GroupBox1.Controls.Add(this.txtAttribute23);
		this.GroupBox1.Controls.Add(this.lblAttribute23);
		this.GroupBox1.Controls.Add(this.txtAttribute22);
		this.GroupBox1.Controls.Add(this.lblAttribute22);
		this.GroupBox1.Controls.Add(this.txtAttribute21);
		this.GroupBox1.Controls.Add(this.lblAttribute21);
		this.GroupBox1.Controls.Add(this.txtAttribute20);
		this.GroupBox1.Controls.Add(this.lblAttribute20);
		this.GroupBox1.Controls.Add(this.txtAttribute19);
		this.GroupBox1.Controls.Add(this.lblAttribute19);
		this.GroupBox1.Controls.Add(this.txtAttribute18);
		this.GroupBox1.Controls.Add(this.lblAttribute18);
		this.GroupBox1.Controls.Add(this.lblAttribute17);
		this.GroupBox1.Controls.Add(this.txtAttribute17);
		this.GroupBox1.Controls.Add(this.lblAttribute16);
		this.GroupBox1.Controls.Add(this.txtAttribute16);
		this.GroupBox1.Controls.Add(this.lblAttribute15);
		this.GroupBox1.Controls.Add(this.txtAttribute15);
		this.GroupBox1.Controls.Add(this.lblAttribute14);
		this.GroupBox1.Controls.Add(this.txtAttribute14);
		this.GroupBox1.Controls.Add(this.lblAttribute13);
		this.GroupBox1.Controls.Add(this.txtAttribute13);
		this.GroupBox1.Controls.Add(this.lblAttribute12);
		this.GroupBox1.Controls.Add(this.txtAttribute12);
		this.GroupBox1.Controls.Add(this.lblAttribute11);
		this.GroupBox1.Controls.Add(this.txtAttribute11);
		this.GroupBox1.Controls.Add(this.lblAttribute10);
		this.GroupBox1.Controls.Add(this.txtAttribute10);
		this.GroupBox1.Controls.Add(this.lblAttribute9);
		this.GroupBox1.Controls.Add(this.txtAttribute9);
		this.GroupBox1.Controls.Add(this.lblAttribute8);
		this.GroupBox1.Controls.Add(this.txtAttribute8);
		this.GroupBox1.Controls.Add(this.lblAttribute7);
		this.GroupBox1.Controls.Add(this.txtAttribute7);
		this.GroupBox1.Controls.Add(this.lblAttribute6);
		this.GroupBox1.Controls.Add(this.txtAttribute6);
		this.GroupBox1.Controls.Add(this.lblAttribute5);
		this.GroupBox1.Controls.Add(this.txtAttribute5);
		this.GroupBox1.Controls.Add(this.lblAttribute4);
		this.GroupBox1.Controls.Add(this.txtAttribute4);
		this.GroupBox1.Controls.Add(this.lblAttribute3);
		this.GroupBox1.Controls.Add(this.txtAttribute3);
		this.GroupBox1.Controls.Add(this.lblAttribute2);
		this.GroupBox1.Controls.Add(this.lblAttrbute1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(1, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 524);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(600, 9);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(206, 15);
		label2.Size = size;
		this.Label4.TabIndex = 68;
		this.Label4.Text = "User Defined Caption";
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(488, 9);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(108, 15);
		label4.Size = size;
		this.Label3.TabIndex = 67;
		this.Label3.Text = "System Name";
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(120, 9);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(206, 15);
		label6.Size = size;
		this.Label2.TabIndex = 66;
		this.Label2.Text = "User Defined Caption";
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(6, 9);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(108, 15);
		label8.Size = size;
		this.Label1.TabIndex = 65;
		this.Label1.Text = "System Name";
		System.Windows.Forms.TextBox textBox = this.txtAttribute2;
		location = new System.Drawing.Point(114, 62);
		textBox.Location = location;
		this.txtAttribute2.MaxLength = 50;
		this.txtAttribute2.Name = "txtAttribute2";
		System.Windows.Forms.TextBox textBox2 = this.txtAttribute2;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtAttribute2.TabIndex = 64;
		this.txtAttribute2.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox3 = this.txtAttribute1;
		location = new System.Drawing.Point(114, 30);
		textBox3.Location = location;
		this.txtAttribute1.MaxLength = 50;
		this.txtAttribute1.Name = "txtAttribute1";
		System.Windows.Forms.TextBox textBox4 = this.txtAttribute1;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtAttribute1.TabIndex = 63;
		this.txtAttribute1.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtAttribute30;
		location = new System.Drawing.Point(594, 478);
		textBox5.Location = location;
		this.txtAttribute30.MaxLength = 50;
		this.txtAttribute30.Name = "txtAttribute30";
		System.Windows.Forms.TextBox textBox6 = this.txtAttribute30;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtAttribute30.TabIndex = 92;
		this.txtAttribute30.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblAttribute30;
		location = new System.Drawing.Point(488, 478);
		label9.Location = location;
		this.lblAttribute30.Name = "lblAttribute30";
		System.Windows.Forms.Label label10 = this.lblAttribute30;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblAttribute30.TabIndex = 61;
		this.lblAttribute30.Text = "Attribute 30";
		System.Windows.Forms.TextBox textBox7 = this.txtAttribute29;
		location = new System.Drawing.Point(594, 446);
		textBox7.Location = location;
		this.txtAttribute29.MaxLength = 50;
		this.txtAttribute29.Name = "txtAttribute29";
		System.Windows.Forms.TextBox textBox8 = this.txtAttribute29;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtAttribute29.TabIndex = 91;
		this.txtAttribute29.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblAttribute29;
		location = new System.Drawing.Point(488, 446);
		label11.Location = location;
		this.lblAttribute29.Name = "lblAttribute29";
		System.Windows.Forms.Label label12 = this.lblAttribute29;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblAttribute29.TabIndex = 59;
		this.lblAttribute29.Text = "Attribute 29";
		System.Windows.Forms.TextBox textBox9 = this.txtAttribute28;
		location = new System.Drawing.Point(594, 414);
		textBox9.Location = location;
		this.txtAttribute28.MaxLength = 50;
		this.txtAttribute28.Name = "txtAttribute28";
		System.Windows.Forms.TextBox textBox10 = this.txtAttribute28;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.txtAttribute28.TabIndex = 90;
		this.txtAttribute28.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblAttribute28;
		location = new System.Drawing.Point(488, 414);
		label13.Location = location;
		this.lblAttribute28.Name = "lblAttribute28";
		System.Windows.Forms.Label label14 = this.lblAttribute28;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblAttribute28.TabIndex = 57;
		this.lblAttribute28.Text = "Attribute 28";
		System.Windows.Forms.TextBox textBox11 = this.txtAttribute27;
		location = new System.Drawing.Point(594, 382);
		textBox11.Location = location;
		this.txtAttribute27.MaxLength = 50;
		this.txtAttribute27.Name = "txtAttribute27";
		System.Windows.Forms.TextBox textBox12 = this.txtAttribute27;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtAttribute27.TabIndex = 89;
		this.txtAttribute27.Tag = "IsRequired";
		System.Windows.Forms.Label label15 = this.lblAttribute27;
		location = new System.Drawing.Point(488, 382);
		label15.Location = location;
		this.lblAttribute27.Name = "lblAttribute27";
		System.Windows.Forms.Label label16 = this.lblAttribute27;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblAttribute27.TabIndex = 55;
		this.lblAttribute27.Text = "Attribute 27";
		System.Windows.Forms.TextBox textBox13 = this.txtAttribute26;
		location = new System.Drawing.Point(594, 350);
		textBox13.Location = location;
		this.txtAttribute26.MaxLength = 50;
		this.txtAttribute26.Name = "txtAttribute26";
		System.Windows.Forms.TextBox textBox14 = this.txtAttribute26;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtAttribute26.TabIndex = 88;
		this.txtAttribute26.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.lblAttribute26;
		location = new System.Drawing.Point(488, 350);
		label17.Location = location;
		this.lblAttribute26.Name = "lblAttribute26";
		System.Windows.Forms.Label label18 = this.lblAttribute26;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblAttribute26.TabIndex = 53;
		this.lblAttribute26.Text = "Attribute 26";
		System.Windows.Forms.TextBox textBox15 = this.txtAttribute25;
		location = new System.Drawing.Point(594, 318);
		textBox15.Location = location;
		this.txtAttribute25.MaxLength = 50;
		this.txtAttribute25.Name = "txtAttribute25";
		System.Windows.Forms.TextBox textBox16 = this.txtAttribute25;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtAttribute25.TabIndex = 87;
		this.txtAttribute25.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.lblAttribute25;
		location = new System.Drawing.Point(488, 318);
		label19.Location = location;
		this.lblAttribute25.Name = "lblAttribute25";
		System.Windows.Forms.Label label20 = this.lblAttribute25;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblAttribute25.TabIndex = 51;
		this.lblAttribute25.Text = "Attribute 25";
		System.Windows.Forms.TextBox textBox17 = this.txtAttribute24;
		location = new System.Drawing.Point(594, 286);
		textBox17.Location = location;
		this.txtAttribute24.MaxLength = 50;
		this.txtAttribute24.Name = "txtAttribute24";
		System.Windows.Forms.TextBox textBox18 = this.txtAttribute24;
		size = new System.Drawing.Size(212, 20);
		textBox18.Size = size;
		this.txtAttribute24.TabIndex = 86;
		this.txtAttribute24.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblAttribute24;
		location = new System.Drawing.Point(488, 286);
		label21.Location = location;
		this.lblAttribute24.Name = "lblAttribute24";
		System.Windows.Forms.Label label22 = this.lblAttribute24;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.lblAttribute24.TabIndex = 49;
		this.lblAttribute24.Text = "Attribute 24";
		System.Windows.Forms.TextBox textBox19 = this.txtAttribute23;
		location = new System.Drawing.Point(594, 254);
		textBox19.Location = location;
		this.txtAttribute23.MaxLength = 50;
		this.txtAttribute23.Name = "txtAttribute23";
		System.Windows.Forms.TextBox textBox20 = this.txtAttribute23;
		size = new System.Drawing.Size(212, 20);
		textBox20.Size = size;
		this.txtAttribute23.TabIndex = 85;
		this.txtAttribute23.Tag = "IsRequired";
		System.Windows.Forms.Label label23 = this.lblAttribute23;
		location = new System.Drawing.Point(488, 254);
		label23.Location = location;
		this.lblAttribute23.Name = "lblAttribute23";
		System.Windows.Forms.Label label24 = this.lblAttribute23;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.lblAttribute23.TabIndex = 47;
		this.lblAttribute23.Text = "Attribute 23";
		System.Windows.Forms.TextBox textBox21 = this.txtAttribute22;
		location = new System.Drawing.Point(594, 222);
		textBox21.Location = location;
		this.txtAttribute22.MaxLength = 50;
		this.txtAttribute22.Name = "txtAttribute22";
		System.Windows.Forms.TextBox textBox22 = this.txtAttribute22;
		size = new System.Drawing.Size(212, 20);
		textBox22.Size = size;
		this.txtAttribute22.TabIndex = 84;
		this.txtAttribute22.Tag = "IsRequired";
		System.Windows.Forms.Label label25 = this.lblAttribute22;
		location = new System.Drawing.Point(488, 222);
		label25.Location = location;
		this.lblAttribute22.Name = "lblAttribute22";
		System.Windows.Forms.Label label26 = this.lblAttribute22;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblAttribute22.TabIndex = 45;
		this.lblAttribute22.Text = "Attribute 22";
		System.Windows.Forms.TextBox textBox23 = this.txtAttribute21;
		location = new System.Drawing.Point(594, 190);
		textBox23.Location = location;
		this.txtAttribute21.MaxLength = 50;
		this.txtAttribute21.Name = "txtAttribute21";
		System.Windows.Forms.TextBox textBox24 = this.txtAttribute21;
		size = new System.Drawing.Size(212, 20);
		textBox24.Size = size;
		this.txtAttribute21.TabIndex = 83;
		this.txtAttribute21.Tag = "IsRequired";
		System.Windows.Forms.Label label27 = this.lblAttribute21;
		location = new System.Drawing.Point(488, 190);
		label27.Location = location;
		this.lblAttribute21.Name = "lblAttribute21";
		System.Windows.Forms.Label label28 = this.lblAttribute21;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.lblAttribute21.TabIndex = 43;
		this.lblAttribute21.Text = "Attribute 21";
		System.Windows.Forms.TextBox textBox25 = this.txtAttribute20;
		location = new System.Drawing.Point(594, 158);
		textBox25.Location = location;
		this.txtAttribute20.MaxLength = 50;
		this.txtAttribute20.Name = "txtAttribute20";
		System.Windows.Forms.TextBox textBox26 = this.txtAttribute20;
		size = new System.Drawing.Size(212, 20);
		textBox26.Size = size;
		this.txtAttribute20.TabIndex = 82;
		this.txtAttribute20.Tag = "IsRequired";
		System.Windows.Forms.Label label29 = this.lblAttribute20;
		location = new System.Drawing.Point(488, 158);
		label29.Location = location;
		this.lblAttribute20.Name = "lblAttribute20";
		System.Windows.Forms.Label label30 = this.lblAttribute20;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.lblAttribute20.TabIndex = 41;
		this.lblAttribute20.Text = "Attribute 20";
		System.Windows.Forms.TextBox textBox27 = this.txtAttribute19;
		location = new System.Drawing.Point(594, 125);
		textBox27.Location = location;
		this.txtAttribute19.MaxLength = 50;
		this.txtAttribute19.Name = "txtAttribute19";
		System.Windows.Forms.TextBox textBox28 = this.txtAttribute19;
		size = new System.Drawing.Size(212, 20);
		textBox28.Size = size;
		this.txtAttribute19.TabIndex = 81;
		this.txtAttribute19.Tag = "IsRequired";
		System.Windows.Forms.Label label31 = this.lblAttribute19;
		location = new System.Drawing.Point(488, 128);
		label31.Location = location;
		this.lblAttribute19.Name = "lblAttribute19";
		System.Windows.Forms.Label label32 = this.lblAttribute19;
		size = new System.Drawing.Size(100, 15);
		label32.Size = size;
		this.lblAttribute19.TabIndex = 39;
		this.lblAttribute19.Text = "Attribute 19";
		System.Windows.Forms.TextBox textBox29 = this.txtAttribute18;
		location = new System.Drawing.Point(594, 94);
		textBox29.Location = location;
		this.txtAttribute18.MaxLength = 50;
		this.txtAttribute18.Name = "txtAttribute18";
		System.Windows.Forms.TextBox textBox30 = this.txtAttribute18;
		size = new System.Drawing.Size(212, 20);
		textBox30.Size = size;
		this.txtAttribute18.TabIndex = 80;
		this.txtAttribute18.Tag = "IsRequired";
		System.Windows.Forms.Label label33 = this.lblAttribute18;
		location = new System.Drawing.Point(488, 96);
		label33.Location = location;
		this.lblAttribute18.Name = "lblAttribute18";
		System.Windows.Forms.Label label34 = this.lblAttribute18;
		size = new System.Drawing.Size(100, 15);
		label34.Size = size;
		this.lblAttribute18.TabIndex = 37;
		this.lblAttribute18.Text = "Attribute 18";
		System.Windows.Forms.Label label35 = this.lblAttribute17;
		location = new System.Drawing.Point(488, 64);
		label35.Location = location;
		this.lblAttribute17.Name = "lblAttribute17";
		System.Windows.Forms.Label label36 = this.lblAttribute17;
		size = new System.Drawing.Size(100, 15);
		label36.Size = size;
		this.lblAttribute17.TabIndex = 36;
		this.lblAttribute17.Text = "Attribute 17";
		System.Windows.Forms.TextBox textBox31 = this.txtAttribute17;
		location = new System.Drawing.Point(594, 62);
		textBox31.Location = location;
		this.txtAttribute17.MaxLength = 50;
		this.txtAttribute17.Name = "txtAttribute17";
		System.Windows.Forms.TextBox textBox32 = this.txtAttribute17;
		size = new System.Drawing.Size(212, 20);
		textBox32.Size = size;
		this.txtAttribute17.TabIndex = 79;
		this.txtAttribute17.Tag = "IsRequired";
		System.Windows.Forms.Label label37 = this.lblAttribute16;
		location = new System.Drawing.Point(488, 32);
		label37.Location = location;
		this.lblAttribute16.Name = "lblAttribute16";
		System.Windows.Forms.Label label38 = this.lblAttribute16;
		size = new System.Drawing.Size(100, 15);
		label38.Size = size;
		this.lblAttribute16.TabIndex = 34;
		this.lblAttribute16.Text = "Attribute 16";
		System.Windows.Forms.TextBox textBox33 = this.txtAttribute16;
		location = new System.Drawing.Point(594, 30);
		textBox33.Location = location;
		this.txtAttribute16.MaxLength = 50;
		this.txtAttribute16.Name = "txtAttribute16";
		System.Windows.Forms.TextBox textBox34 = this.txtAttribute16;
		size = new System.Drawing.Size(212, 20);
		textBox34.Size = size;
		this.txtAttribute16.TabIndex = 78;
		this.txtAttribute16.Tag = "IsRequired";
		System.Windows.Forms.Label label39 = this.lblAttribute15;
		location = new System.Drawing.Point(8, 478);
		label39.Location = location;
		this.lblAttribute15.Name = "lblAttribute15";
		System.Windows.Forms.Label label40 = this.lblAttribute15;
		size = new System.Drawing.Size(100, 15);
		label40.Size = size;
		this.lblAttribute15.TabIndex = 32;
		this.lblAttribute15.Text = "Attribute 15";
		System.Windows.Forms.TextBox textBox35 = this.txtAttribute15;
		location = new System.Drawing.Point(114, 478);
		textBox35.Location = location;
		this.txtAttribute15.MaxLength = 50;
		this.txtAttribute15.Name = "txtAttribute15";
		System.Windows.Forms.TextBox textBox36 = this.txtAttribute15;
		size = new System.Drawing.Size(212, 20);
		textBox36.Size = size;
		this.txtAttribute15.TabIndex = 77;
		this.txtAttribute15.Tag = "IsRequired";
		System.Windows.Forms.Label label41 = this.lblAttribute14;
		location = new System.Drawing.Point(8, 446);
		label41.Location = location;
		this.lblAttribute14.Name = "lblAttribute14";
		System.Windows.Forms.Label label42 = this.lblAttribute14;
		size = new System.Drawing.Size(100, 15);
		label42.Size = size;
		this.lblAttribute14.TabIndex = 30;
		this.lblAttribute14.Text = "Attribute 14";
		System.Windows.Forms.TextBox textBox37 = this.txtAttribute14;
		location = new System.Drawing.Point(114, 446);
		textBox37.Location = location;
		this.txtAttribute14.MaxLength = 50;
		this.txtAttribute14.Name = "txtAttribute14";
		System.Windows.Forms.TextBox textBox38 = this.txtAttribute14;
		size = new System.Drawing.Size(212, 20);
		textBox38.Size = size;
		this.txtAttribute14.TabIndex = 76;
		this.txtAttribute14.Tag = "IsRequired";
		System.Windows.Forms.Label label43 = this.lblAttribute13;
		location = new System.Drawing.Point(8, 414);
		label43.Location = location;
		this.lblAttribute13.Name = "lblAttribute13";
		System.Windows.Forms.Label label44 = this.lblAttribute13;
		size = new System.Drawing.Size(100, 15);
		label44.Size = size;
		this.lblAttribute13.TabIndex = 28;
		this.lblAttribute13.Text = "Attribute 13";
		System.Windows.Forms.TextBox textBox39 = this.txtAttribute13;
		location = new System.Drawing.Point(114, 414);
		textBox39.Location = location;
		this.txtAttribute13.MaxLength = 50;
		this.txtAttribute13.Name = "txtAttribute13";
		System.Windows.Forms.TextBox textBox40 = this.txtAttribute13;
		size = new System.Drawing.Size(212, 20);
		textBox40.Size = size;
		this.txtAttribute13.TabIndex = 75;
		this.txtAttribute13.Tag = "IsRequired";
		System.Windows.Forms.Label label45 = this.lblAttribute12;
		location = new System.Drawing.Point(8, 382);
		label45.Location = location;
		this.lblAttribute12.Name = "lblAttribute12";
		System.Windows.Forms.Label label46 = this.lblAttribute12;
		size = new System.Drawing.Size(100, 15);
		label46.Size = size;
		this.lblAttribute12.TabIndex = 26;
		this.lblAttribute12.Text = "Attribute 12";
		System.Windows.Forms.TextBox textBox41 = this.txtAttribute12;
		location = new System.Drawing.Point(114, 382);
		textBox41.Location = location;
		this.txtAttribute12.MaxLength = 50;
		this.txtAttribute12.Name = "txtAttribute12";
		System.Windows.Forms.TextBox textBox42 = this.txtAttribute12;
		size = new System.Drawing.Size(212, 20);
		textBox42.Size = size;
		this.txtAttribute12.TabIndex = 74;
		this.txtAttribute12.Tag = "IsRequired";
		System.Windows.Forms.Label label47 = this.lblAttribute11;
		location = new System.Drawing.Point(8, 350);
		label47.Location = location;
		this.lblAttribute11.Name = "lblAttribute11";
		System.Windows.Forms.Label label48 = this.lblAttribute11;
		size = new System.Drawing.Size(100, 15);
		label48.Size = size;
		this.lblAttribute11.TabIndex = 24;
		this.lblAttribute11.Text = "Attribute 11";
		System.Windows.Forms.TextBox textBox43 = this.txtAttribute11;
		location = new System.Drawing.Point(114, 350);
		textBox43.Location = location;
		this.txtAttribute11.MaxLength = 50;
		this.txtAttribute11.Name = "txtAttribute11";
		System.Windows.Forms.TextBox textBox44 = this.txtAttribute11;
		size = new System.Drawing.Size(212, 20);
		textBox44.Size = size;
		this.txtAttribute11.TabIndex = 73;
		this.txtAttribute11.Tag = "IsRequired";
		System.Windows.Forms.Label label49 = this.lblAttribute10;
		location = new System.Drawing.Point(8, 318);
		label49.Location = location;
		this.lblAttribute10.Name = "lblAttribute10";
		System.Windows.Forms.Label label50 = this.lblAttribute10;
		size = new System.Drawing.Size(100, 15);
		label50.Size = size;
		this.lblAttribute10.TabIndex = 22;
		this.lblAttribute10.Text = "Attribute 10";
		System.Windows.Forms.TextBox textBox45 = this.txtAttribute10;
		location = new System.Drawing.Point(114, 318);
		textBox45.Location = location;
		this.txtAttribute10.MaxLength = 50;
		this.txtAttribute10.Name = "txtAttribute10";
		System.Windows.Forms.TextBox textBox46 = this.txtAttribute10;
		size = new System.Drawing.Size(212, 20);
		textBox46.Size = size;
		this.txtAttribute10.TabIndex = 72;
		this.txtAttribute10.Tag = "IsRequired";
		System.Windows.Forms.Label label51 = this.lblAttribute9;
		location = new System.Drawing.Point(8, 286);
		label51.Location = location;
		this.lblAttribute9.Name = "lblAttribute9";
		System.Windows.Forms.Label label52 = this.lblAttribute9;
		size = new System.Drawing.Size(100, 15);
		label52.Size = size;
		this.lblAttribute9.TabIndex = 20;
		this.lblAttribute9.Text = "Attribute 9";
		System.Windows.Forms.TextBox textBox47 = this.txtAttribute9;
		location = new System.Drawing.Point(114, 286);
		textBox47.Location = location;
		this.txtAttribute9.MaxLength = 50;
		this.txtAttribute9.Name = "txtAttribute9";
		System.Windows.Forms.TextBox textBox48 = this.txtAttribute9;
		size = new System.Drawing.Size(212, 20);
		textBox48.Size = size;
		this.txtAttribute9.TabIndex = 71;
		this.txtAttribute9.Tag = "IsRequired";
		System.Windows.Forms.Label label53 = this.lblAttribute8;
		location = new System.Drawing.Point(8, 254);
		label53.Location = location;
		this.lblAttribute8.Name = "lblAttribute8";
		System.Windows.Forms.Label label54 = this.lblAttribute8;
		size = new System.Drawing.Size(100, 15);
		label54.Size = size;
		this.lblAttribute8.TabIndex = 18;
		this.lblAttribute8.Text = "Attribute 8";
		System.Windows.Forms.TextBox textBox49 = this.txtAttribute8;
		location = new System.Drawing.Point(114, 254);
		textBox49.Location = location;
		this.txtAttribute8.MaxLength = 50;
		this.txtAttribute8.Name = "txtAttribute8";
		System.Windows.Forms.TextBox textBox50 = this.txtAttribute8;
		size = new System.Drawing.Size(212, 20);
		textBox50.Size = size;
		this.txtAttribute8.TabIndex = 70;
		this.txtAttribute8.Tag = "IsRequired";
		System.Windows.Forms.Label label55 = this.lblAttribute7;
		location = new System.Drawing.Point(8, 222);
		label55.Location = location;
		this.lblAttribute7.Name = "lblAttribute7";
		System.Windows.Forms.Label label56 = this.lblAttribute7;
		size = new System.Drawing.Size(100, 15);
		label56.Size = size;
		this.lblAttribute7.TabIndex = 16;
		this.lblAttribute7.Text = "Attribute 7";
		System.Windows.Forms.TextBox textBox51 = this.txtAttribute7;
		location = new System.Drawing.Point(114, 222);
		textBox51.Location = location;
		this.txtAttribute7.MaxLength = 50;
		this.txtAttribute7.Name = "txtAttribute7";
		System.Windows.Forms.TextBox textBox52 = this.txtAttribute7;
		size = new System.Drawing.Size(212, 20);
		textBox52.Size = size;
		this.txtAttribute7.TabIndex = 69;
		this.txtAttribute7.Tag = "IsRequired";
		System.Windows.Forms.Label label57 = this.lblAttribute6;
		location = new System.Drawing.Point(8, 190);
		label57.Location = location;
		this.lblAttribute6.Name = "lblAttribute6";
		System.Windows.Forms.Label label58 = this.lblAttribute6;
		size = new System.Drawing.Size(100, 15);
		label58.Size = size;
		this.lblAttribute6.TabIndex = 14;
		this.lblAttribute6.Text = "Attribute 6";
		System.Windows.Forms.TextBox textBox53 = this.txtAttribute6;
		location = new System.Drawing.Point(114, 190);
		textBox53.Location = location;
		this.txtAttribute6.MaxLength = 50;
		this.txtAttribute6.Name = "txtAttribute6";
		System.Windows.Forms.TextBox textBox54 = this.txtAttribute6;
		size = new System.Drawing.Size(212, 20);
		textBox54.Size = size;
		this.txtAttribute6.TabIndex = 68;
		this.txtAttribute6.Tag = "IsRequired";
		System.Windows.Forms.Label label59 = this.lblAttribute5;
		location = new System.Drawing.Point(8, 158);
		label59.Location = location;
		this.lblAttribute5.Name = "lblAttribute5";
		System.Windows.Forms.Label label60 = this.lblAttribute5;
		size = new System.Drawing.Size(100, 15);
		label60.Size = size;
		this.lblAttribute5.TabIndex = 12;
		this.lblAttribute5.Text = "Attribute 5";
		System.Windows.Forms.TextBox textBox55 = this.txtAttribute5;
		location = new System.Drawing.Point(114, 158);
		textBox55.Location = location;
		this.txtAttribute5.MaxLength = 50;
		this.txtAttribute5.Name = "txtAttribute5";
		System.Windows.Forms.TextBox textBox56 = this.txtAttribute5;
		size = new System.Drawing.Size(212, 20);
		textBox56.Size = size;
		this.txtAttribute5.TabIndex = 67;
		this.txtAttribute5.Tag = "IsRequired";
		System.Windows.Forms.Label label61 = this.lblAttribute4;
		location = new System.Drawing.Point(8, 128);
		label61.Location = location;
		this.lblAttribute4.Name = "lblAttribute4";
		System.Windows.Forms.Label label62 = this.lblAttribute4;
		size = new System.Drawing.Size(100, 15);
		label62.Size = size;
		this.lblAttribute4.TabIndex = 10;
		this.lblAttribute4.Text = "Attribute 4";
		System.Windows.Forms.TextBox textBox57 = this.txtAttribute4;
		location = new System.Drawing.Point(114, 126);
		textBox57.Location = location;
		this.txtAttribute4.MaxLength = 50;
		this.txtAttribute4.Name = "txtAttribute4";
		System.Windows.Forms.TextBox textBox58 = this.txtAttribute4;
		size = new System.Drawing.Size(212, 20);
		textBox58.Size = size;
		this.txtAttribute4.TabIndex = 66;
		this.txtAttribute4.Tag = "IsRequired";
		System.Windows.Forms.Label label63 = this.lblAttribute3;
		location = new System.Drawing.Point(8, 96);
		label63.Location = location;
		this.lblAttribute3.Name = "lblAttribute3";
		System.Windows.Forms.Label label64 = this.lblAttribute3;
		size = new System.Drawing.Size(100, 15);
		label64.Size = size;
		this.lblAttribute3.TabIndex = 8;
		this.lblAttribute3.Text = "Attribute 3";
		System.Windows.Forms.TextBox textBox59 = this.txtAttribute3;
		location = new System.Drawing.Point(114, 94);
		textBox59.Location = location;
		this.txtAttribute3.MaxLength = 50;
		this.txtAttribute3.Name = "txtAttribute3";
		System.Windows.Forms.TextBox textBox60 = this.txtAttribute3;
		size = new System.Drawing.Size(212, 20);
		textBox60.Size = size;
		this.txtAttribute3.TabIndex = 65;
		this.txtAttribute3.Tag = "IsRequired";
		System.Windows.Forms.Label label65 = this.lblAttribute2;
		location = new System.Drawing.Point(8, 64);
		label65.Location = location;
		this.lblAttribute2.Name = "lblAttribute2";
		System.Windows.Forms.Label label66 = this.lblAttribute2;
		size = new System.Drawing.Size(100, 15);
		label66.Size = size;
		this.lblAttribute2.TabIndex = 6;
		this.lblAttribute2.Text = "Attribute 2";
		System.Windows.Forms.Label label67 = this.lblAttrbute1;
		location = new System.Drawing.Point(7, 32);
		label67.Location = location;
		this.lblAttrbute1.Name = "lblAttrbute1";
		System.Windows.Forms.Label label68 = this.lblAttrbute1;
		size = new System.Drawing.Size(100, 15);
		label68.Size = size;
		this.lblAttrbute1.TabIndex = 0;
		this.lblAttrbute1.Text = "Attribute 1";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button13.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button14 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button19.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button20 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(2, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(624, 6);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 58;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnAttributeValues });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnAttributeValues.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnAttributeValues.Name = "btnAttributeValues";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnAttributeValues;
		size = new System.Drawing.Size(180, 22);
		toolStripMenuItem.Size = size;
		this.btnAttributeValues.Text = "Attribute Values";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.AttributeNameDefScreen);
		this.KeyPreview = true;
		this.Name = "frmDefAdditionalAttributes";
		this.Text = "Define Caption for Attributes";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.AttributeNameDefScreen.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		DataTable all = new AdditionalAttributesDAL().GetAll();
		checked
		{
			int num = all.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					string key = "txtAttribute" + (num2 + 1);
					Control control = Controls.Find(key, searchAllChildren: true).FirstOrDefault();
					if ((control != null && control is TextBox) ? true : false)
					{
						((TextBox)control).Text = all.Rows[num2]["AttributeCaption"].ToString();
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			btnFirst.Visible = false;
			btnPrevious.Visible = false;
			btnNext.Visible = false;
			btnLast.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnNew.Enabled = false;
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = true;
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				List<string> list = new List<string>();
				bool flag = false;
				int num = 1;
				int num2;
				int num3;
				do
				{
					string key = "txtAttribute" + num;
					Control control = Controls.Find(key, searchAllChildren: true).FirstOrDefault();
					string item = ((TextBox)control).Text.Trim();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((TextBox)control).Text.Trim(), "", TextCompare: false) == 0)
					{
						item = "Attribute" + num;
					}
					if (list.Contains(item))
					{
						flag = true;
						break;
					}
					list.Add(item);
					num++;
					num2 = num;
					num3 = 30;
				}
				while (num2 <= num3);
				if (flag)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Duplicate attribute values found. Please ensure all attribute values are unique.");
				}
				else
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						int num4 = 1;
						int num5;
						do
						{
							string key2 = "txtAttribute" + num4;
							Control control2 = Controls.Find(key2, searchAllChildren: true).FirstOrDefault();
							string attributeCaption = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((TextBox)control2).Text.Trim(), "", TextCompare: false) != 0) ? ((TextBox)control2).Text.Trim() : ("Attribute" + num4));
							if ((control2 != null && control2 is TextBox) ? true : false)
							{
								AdditionalAttributes additionalAttributes = new AdditionalAttributes();
								AdditionalAttributes additionalAttributes2 = additionalAttributes;
								additionalAttributes2.AttributeID = num4;
								additionalAttributes2.AttributeCaption = attributeCaption;
								additionalAttributes2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
								additionalAttributes2.EditedDate = CBOCollectionDAL.GetServerDateTime();
								additionalAttributes2.ActivityLog.ShopID = -1;
								additionalAttributes2.ActivityLog.ScreenTitle = TabPgCity.Text;
								additionalAttributes2.ActivityLog.LogGroup = "Definition";
								additionalAttributes2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								additionalAttributes2 = null;
								if (!new AdditionalAttributesDAL().Update(additionalAttributes))
								{
								}
							}
							num4++;
							num5 = num4;
							num3 = 30;
						}
						while (num5 <= num3);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
						GetAllRecords();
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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

	private void frmDefAdditionalAttributes_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefAdditionalAttributes_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefAdditionalAttributes_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefAdditionalAttributes_Activated(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
				{
					GetAllRecords();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
				{
					Close();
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
		finally
		{
			mobjModel = null;
		}
	}

	private void frmDefAdditionalAttributes_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					GetAllRecords();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Additional Attributes");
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

	public bool Save(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	private void btnAttributeValues_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefAttrValues);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
