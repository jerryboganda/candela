using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlGLAccount : UserControl
{
	public enum GLAccountLevels
	{
		DetailLevel,
		ThirdLevel
	}

	public delegate void GLAccount(uiCtrlGLAccount sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("txtACCode")]
	private MaskedTextBox _txtACCode;

	private GLAccountLevels _ShowAccountLevel;

	private string _text;

	private Label _AccountNameLabel;

	private string _Tag;

	private int _GLAccountID;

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

	internal virtual MaskedTextBox txtACCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtACCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtACName_Validating;
			EventHandler value3 = txtACName_Resize;
			KeyEventHandler value4 = txtACName_KeyDown;
			if (_txtACCode != null)
			{
				_txtACCode.Validating -= value2;
				_txtACCode.Resize -= value3;
				_txtACCode.KeyDown -= value4;
			}
			_txtACCode = value;
			if (_txtACCode != null)
			{
				_txtACCode.Validating += value2;
				_txtACCode.Resize += value3;
				_txtACCode.KeyDown += value4;
			}
		}
	}

	public GLAccountLevels ShowAccountLevel
	{
		get
		{
			return _ShowAccountLevel;
		}
		set
		{
			_ShowAccountLevel = value;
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
			txtACCode.Text = value;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()], " [Account Code]='" + value + "'");
			if (!Information.IsNothing(filterDataFromDataTable) & (filterDataFromDataTable.Count > 0))
			{
				_GLAccountID = Conversions.ToInteger(filterDataFromDataTable[0]["GL Account ID"]);
			}
		}
	}

	public Label AccountNameLabel
	{
		get
		{
			return _AccountNameLabel;
		}
		set
		{
			_AccountNameLabel = value;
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
			txtACCode.Tag = value;
		}
	}

	public int GLAccountID
	{
		get
		{
			return _GLAccountID;
		}
		set
		{
			_GLAccountID = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event GLAccount GetGLAccount;

	public uiCtrlGLAccount()
	{
		__ENCAddToList(this);
		_ShowAccountLevel = GLAccountLevels.DetailLevel;
		_text = "";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlGLAccount));
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnHelp = new System.Windows.Forms.Button();
		this.txtACCode = new System.Windows.Forms.MaskedTextBox();
		this.SuspendLayout();
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		System.Drawing.Point location = new System.Drawing.Point(143, 0);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		System.Drawing.Size size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 9;
		this.btnHelp.Tag = "HideText";
		this.btnHelp.Text = " F";
		this.btnHelp.UseVisualStyleBackColor = true;
		this.txtACCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtACCode;
		location = new System.Drawing.Point(0, 0);
		maskedTextBox.Location = location;
		this.txtACCode.Name = "txtACCode";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtACCode;
		size = new System.Drawing.Size(143, 20);
		maskedTextBox2.Size = size;
		this.txtACCode.TabIndex = 10;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.Controls.Add(this.txtACCode);
		this.Controls.Add(this.btnHelp);
		this.Name = "uiCtrlGLAccount";
		size = new System.Drawing.Size(163, 20);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ShowHelp()
	{
		frmAccountHelp frmAccountHelp2 = new frmAccountHelp();
		frmAccountHelp2.ShowInTaskbar = false;
		ModUtlGlobalFunctions.ApplyStyleSheet(frmAccountHelp2, frmAccountHelp2.Name);
		frmAccountHelp2.ShowAccountLevel = (frmAccountHelp.GLAccountLevels)ShowAccountLevel;
		frmAccountHelp2.ShowDialog();
		if (frmAccountHelp2.Tag != null)
		{
			txtACCode.Text = Conversions.ToString(((GridEXRow)frmAccountHelp2.Tag).Cells[2].Value);
			GLAccountID = Conversions.ToInteger(((GridEXRow)frmAccountHelp2.Tag).Cells[0].Value);
			if (AccountNameLabel != null)
			{
				AccountNameLabel.Text = Conversions.ToString(((GridEXRow)frmAccountHelp2.Tag).Cells[3].Value);
			}
			GetGLAccount?.Invoke(this);
		}
	}

	private void txtACName_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F1)
		{
			ShowHelp();
		}
	}

	private void txtACName_Resize(object sender, EventArgs e)
	{
		Height = txtACCode.Size.Height;
	}

	internal void txtACName_Validating(object sender, CancelEventArgs e)
	{
		DataTable objDataTable = new DataTable();
		DataView dataView = new DataView();
		if (Information.IsDBNull(txtACCode.Text))
		{
			return;
		}
		if (Operators.CompareString(txtACCode.Text.ToString().Replace("-", "").Trim(), "", TextCompare: false) == 0)
		{
			txtACCode.Text = "";
			if ((_AccountNameLabel != null) & !Information.IsDBNull(_AccountNameLabel))
			{
				_AccountNameLabel.Text = string.Empty;
			}
			GLAccountID = 0;
			return;
		}
		if (_ShowAccountLevel == GLAccountLevels.DetailLevel)
		{
			objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()];
		}
		else if (_ShowAccountLevel == GLAccountLevels.ThirdLevel)
		{
			objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString()];
		}
		dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, $"[Account Code]='{Strings.Trim(txtACCode.Text)}'");
		if (dataView.Count <= 0)
		{
			txtACCode.Text = "";
			if ((_AccountNameLabel != null) & !Information.IsDBNull(_AccountNameLabel))
			{
				_AccountNameLabel.Text = string.Empty;
			}
			txtACCode.Focus();
			GLAccountID = 0;
			e.Cancel = true;
		}
		else
		{
			GLAccountID = Conversions.ToInteger(dataView[0][0].ToString());
			if ((_AccountNameLabel != null) & !Information.IsDBNull(_AccountNameLabel))
			{
				_AccountNameLabel.Text = dataView[0][3].ToString();
			}
			GetGLAccount?.Invoke(this);
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			txtACName_KeyDown(RuntimeHelpers.GetObjectValue(sender), new KeyEventArgs(Keys.F1));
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
