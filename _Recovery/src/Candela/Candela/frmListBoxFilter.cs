using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmListBoxFilter : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lstSource")]
	private uiListControl _lstSource;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("btnRemove")]
	private Button _btnRemove;

	[AccessedThroughProperty("lstDestination")]
	private uiListControl _lstDestination;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("btnNO")]
	private Button _btnNO;

	[AccessedThroughProperty("lblSeparator")]
	private Label _lblSeparator;

	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[AccessedThroughProperty("lblSearch")]
	private Label _lblSearch;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	internal virtual uiListControl lstSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSource = value;
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual Button btnRemove
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRemove_Click;
			if (_btnRemove != null)
			{
				_btnRemove.Click -= value2;
			}
			_btnRemove = value;
			if (_btnRemove != null)
			{
				_btnRemove.Click += value2;
			}
		}
	}

	internal virtual uiListControl lstDestination
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDestination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDestination = value;
		}
	}

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal virtual Button btnNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnNO != null)
			{
				_btnNO.Click -= value2;
			}
			_btnNO = value;
			if (_btnNO != null)
			{
				_btnNO.Click += value2;
			}
		}
	}

	internal virtual Label lblSeparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeparator = value;
		}
	}

	internal virtual TextBox txtSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSearch_KeyUp;
			KeyEventHandler value3 = txtSearch_KeyDown;
			if (_txtSearch != null)
			{
				_txtSearch.KeyUp -= value2;
				_txtSearch.KeyDown -= value3;
			}
			_txtSearch = value;
			if (_txtSearch != null)
			{
				_txtSearch.KeyUp += value2;
				_txtSearch.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearch = value;
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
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
		this.lstSource = new Candela.uiListControl();
		this.btnAdd = new System.Windows.Forms.Button();
		this.btnRemove = new System.Windows.Forms.Button();
		this.lstDestination = new Candela.uiListControl();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnNO = new System.Windows.Forms.Button();
		this.lblSeparator = new System.Windows.Forms.Label();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.lblSearch = new System.Windows.Forms.Label();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.SuspendLayout();
		this.lstSource.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSource.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSource.BackColor = System.Drawing.Color.Transparent;
		this.lstSource.disableWhenChecked = false;
		this.lstSource.HeadingLabelName = null;
		this.lstSource.HeadingText = "All";
		Candela.uiListControl obj = this.lstSource;
		System.Drawing.Point location = new System.Drawing.Point(12, 52);
		obj.Location = location;
		this.lstSource.Name = "lstSource";
		this.lstSource.ShopOwnerID = null;
		this.lstSource.ShowAddNewButton = false;
		this.lstSource.ShowFilterButton = false;
		this.lstSource.ShowInverse = true;
		this.lstSource.ShowMagnifierButton = false;
		this.lstSource.ShowNoCheck = false;
		this.lstSource.ShowResetAllButton = false;
		this.lstSource.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstSource;
		System.Drawing.Size size = new System.Drawing.Size(200, 297);
		obj2.Size = size;
		this.lstSource.TabIndex = 0;
		this.lstSource.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button = this.btnAdd;
		location = new System.Drawing.Point(201, 131);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = ">>";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnRemove;
		location = new System.Drawing.Point(201, 160);
		button3.Location = location;
		this.btnRemove.Name = "btnRemove";
		System.Windows.Forms.Button button4 = this.btnRemove;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnRemove.TabIndex = 2;
		this.btnRemove.Text = "<<";
		this.btnRemove.UseVisualStyleBackColor = true;
		this.lstDestination.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDestination.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.lstDestination.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDestination.BackColor = System.Drawing.Color.Transparent;
		this.lstDestination.disableWhenChecked = false;
		this.lstDestination.HeadingLabelName = null;
		this.lstDestination.HeadingText = "Selected";
		Candela.uiListControl obj3 = this.lstDestination;
		location = new System.Drawing.Point(293, 12);
		obj3.Location = location;
		this.lstDestination.Name = "lstDestination";
		this.lstDestination.ShopOwnerID = null;
		this.lstDestination.ShowAddNewButton = false;
		this.lstDestination.ShowFilterButton = false;
		this.lstDestination.ShowInverse = true;
		this.lstDestination.ShowMagnifierButton = false;
		this.lstDestination.ShowNoCheck = false;
		this.lstDestination.ShowResetAllButton = false;
		this.lstDestination.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstDestination;
		size = new System.Drawing.Size(200, 348);
		obj4.Size = size;
		this.lstDestination.TabIndex = 3;
		this.lstDestination.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button5 = this.btnOK;
		location = new System.Drawing.Point(426, 380);
		button5.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button6 = this.btnOK;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnOK.TabIndex = 4;
		this.btnOK.Text = "OK";
		this.btnNO.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button7 = this.btnNO;
		location = new System.Drawing.Point(345, 380);
		button7.Location = location;
		this.btnNO.Name = "btnNO";
		System.Windows.Forms.Button button8 = this.btnNO;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.btnNO.TabIndex = 5;
		this.btnNO.Text = "Cancel";
		this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.Label label = this.lblSeparator;
		location = new System.Drawing.Point(12, 369);
		label.Location = location;
		this.lblSeparator.Name = "lblSeparator";
		System.Windows.Forms.Label label2 = this.lblSeparator;
		size = new System.Drawing.Size(489, 2);
		label2.Size = size;
		this.lblSeparator.TabIndex = 6;
		System.Windows.Forms.TextBox textBox = this.txtSearch;
		location = new System.Drawing.Point(12, 26);
		textBox.Location = location;
		this.txtSearch.Name = "txtSearch";
		System.Windows.Forms.TextBox textBox2 = this.txtSearch;
		size = new System.Drawing.Size(172, 20);
		textBox2.Size = size;
		this.txtSearch.TabIndex = 7;
		this.lblSearch.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblSearch;
		location = new System.Drawing.Point(13, 7);
		label3.Location = location;
		this.lblSearch.Name = "lblSearch";
		System.Windows.Forms.Label label4 = this.lblSearch;
		size = new System.Drawing.Size(65, 13);
		label4.Size = size;
		this.lblSearch.TabIndex = 8;
		this.lblSearch.Text = "Search here";
		System.Windows.Forms.Button button9 = this.btnLoadFile;
		location = new System.Drawing.Point(12, 380);
		button9.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button10 = this.btnLoadFile;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.btnLoadFile.TabIndex = 9;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnNO;
		size = new System.Drawing.Size(505, 407);
		this.ClientSize = size;
		this.Controls.Add(this.btnLoadFile);
		this.Controls.Add(this.lblSearch);
		this.Controls.Add(this.txtSearch);
		this.Controls.Add(this.lstDestination);
		this.Controls.Add(this.btnRemove);
		this.Controls.Add(this.btnAdd);
		this.Controls.Add(this.lstSource);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.btnNO);
		this.Controls.Add(this.lblSeparator);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.Name = "frmListBoxFilter";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "List Box Filter";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public frmListBoxFilter()
	{
		base.Load += frmListBoxFilter_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	private void frmListBoxFilter_Load(object sender, EventArgs e)
	{
		try
		{
			btnAdd.PerformClick();
			ActiveControl = txtSearch;
			txtSearch.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			List<object> list = new List<object>();
			foreach (object selectedItem in lstSource.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				lstDestination.ListItem.Items.Add(RuntimeHelpers.GetObjectValue(objectValue));
				list.Add(RuntimeHelpers.GetObjectValue(objectValue));
			}
			foreach (object item in list)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(item);
				lstSource.ListItem.Items.Remove(RuntimeHelpers.GetObjectValue(objectValue2));
			}
			lstDestination.CountSelected();
			lstSource.CountSelected();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		try
		{
			List<object> list = new List<object>();
			foreach (object selectedItem in lstDestination.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				lstSource.ListItem.Items.Add(RuntimeHelpers.GetObjectValue(objectValue));
				list.Add(RuntimeHelpers.GetObjectValue(objectValue));
			}
			foreach (object item in list)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(item);
				lstDestination.ListItem.Items.Remove(RuntimeHelpers.GetObjectValue(objectValue2));
			}
			lstDestination.CountSelected();
			lstSource.CountSelected();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		lstDestination.SelectAll();
		DialogResult = DialogResult.OK;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
	}

	/// <summary>
	///  this event is written to enter selected product destination list by pressing Enter Key
	///  CR # 6020
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void txtSearch_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (lstSource.ListItem.SelectedItems.Count != 0 && e.KeyCode == Keys.Return)
			{
				btnAdd.PerformClick();
				txtSearch.SelectAll();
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

	private void txtSearch_KeyUp(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return)))
				{
					return;
				}
				string text = txtSearch.Text.Trim();
				lstSource.DeSelect();
				int num = lstSource.ListItem.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (lstSource.ListItem.GetItemText(RuntimeHelpers.GetObjectValue(lstSource.ListItem.Items[num2])).ToLower().Contains(text.ToLower()))
						{
							lstSource.ListItem.SelectedIndex = num2;
							break;
						}
						num2++;
						continue;
					}
					break;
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text files (*.txt)|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetTextFileData();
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

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
				if (dataSet == null)
				{
					return;
				}
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						bool flag = false;
						int num5 = ((Operators.CompareString(lstSource.ListItem.ValueMember, "product_id", TextCompare: false) != 0) ? lstSource.ListItem.FindString("" + dataTable.Rows[num2][0].ToString().Trim() + "") : lstSource.ListItem.FindString("(" + dataTable.Rows[num2][0].ToString().Trim() + ")"));
						if (num5 != -1)
						{
							lstSource.ListItem.SetSelected(num5, value: true);
						}
						else
						{
							stringBuilder.AppendLine(dataTable.Rows[num2][0].ToString() + "   Invalid product code.");
						}
						num2++;
						continue;
					}
					break;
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
				Cursor = Cursors.Default;
			}
		}
	}
}
