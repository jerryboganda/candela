using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductSelection : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lstProductList")]
	private uiListControl _lstProductList;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

	[AccessedThroughProperty("btnRemove")]
	private Button _btnRemove;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	internal virtual uiListControl lstProductList
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstProductList = value;
		}
	}

	internal virtual uiCtrlProductCode txtProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProduct_GetProduct;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct -= obj;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct += obj;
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

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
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
		this.lstProductList = new Candela.uiListControl();
		this.txtProduct = new Candela.uiCtrlProductCode();
		this.btnRemove = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.lstProductList.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductList.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductList.BackColor = System.Drawing.Color.Transparent;
		this.lstProductList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lstProductList.disableWhenChecked = false;
		this.lstProductList.HeadingLabelName = null;
		this.lstProductList.HeadingText = null;
		Candela.uiListControl obj = this.lstProductList;
		System.Drawing.Point location = new System.Drawing.Point(12, 38);
		obj.Location = location;
		this.lstProductList.Name = "lstProductList";
		this.lstProductList.ShopOwnerID = null;
		this.lstProductList.ShowAddNewButton = false;
		this.lstProductList.ShowInverse = true;
		this.lstProductList.ShowMagnifierButton = false;
		this.lstProductList.ShowNoCheck = false;
		this.lstProductList.ShowResetAllButton = false;
		this.lstProductList.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstProductList;
		System.Drawing.Size size = new System.Drawing.Size(210, 282);
		obj2.Size = size;
		this.lstProductList.TabIndex = 0;
		this.lstProductList.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.txtProduct.AllowHold = true;
		this.txtProduct.AllowiWeightBarCodeScanning = false;
		this.txtProduct.ApplyLineItemFilter = false;
		this.txtProduct.ClearAfterSelection = true;
		this.txtProduct.CombinitionCode = "";
		this.txtProduct.CombinitionID = 0;
		this.txtProduct.CombinitionName = "";
		this.txtProduct.CostPrice = 0.0;
		this.txtProduct.CustomerBarCodeEnabled = false;
		this.txtProduct.EditMask = "";
		this.txtProduct.FilterByLineItemCombo = null;
		this.txtProduct.IsNewRecord = false;
		this.txtProduct.KeepFocus = true;
		this.txtProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProduct.LastSelectedLineItem = null;
		this.txtProduct.LineItemID = 0;
		this.txtProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtProduct;
		location = new System.Drawing.Point(12, 12);
		obj3.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.NewMode = false;
		this.txtProduct.Price = 0.0;
		this.txtProduct.ProductCode = "";
		this.txtProduct.ProductCombinitionID = 0;
		this.txtProduct.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductID = 0;
		this.txtProduct.ProductItemID = 0;
		this.txtProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtProduct;
		size = new System.Drawing.Size(210, 20);
		obj4.Size = size;
		this.txtProduct.SizeCode = "";
		this.txtProduct.SizeID = 0;
		this.txtProduct.SizeName = "";
		this.txtProduct.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProduct.Stock = 0.0;
		this.txtProduct.TabIndex = 1;
		this.txtProduct.Tag = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnRemove;
		location = new System.Drawing.Point(197, 100);
		button.Location = location;
		this.btnRemove.Name = "btnRemove";
		System.Windows.Forms.Button button2 = this.btnRemove;
		size = new System.Drawing.Size(20, 23);
		button2.Size = size;
		this.btnRemove.TabIndex = 2;
		this.btnRemove.Text = "R";
		this.btnRemove.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnOK;
		location = new System.Drawing.Point(12, 326);
		button3.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button4 = this.btnOK;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnOK.TabIndex = 3;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnClose;
		location = new System.Drawing.Point(149, 326);
		button5.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button6 = this.btnClose;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnClose.TabIndex = 4;
		this.btnClose.Text = "Cancel";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(236, 358);
		this.ClientSize = size;
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.btnRemove);
		this.Controls.Add(this.txtProduct);
		this.Controls.Add(this.lstProductList);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductSelection";
		this.Text = "Product Selection";
		this.ResumeLayout(false);
	}

	public frmProductSelection(string ProductCodes)
	{
		base.Load += frmProductSelection_Load;
		__ENCAddToList(this);
		InitializeComponent();
		try
		{
			if (Operators.CompareString(ProductCodes.Trim(), string.Empty, TextCompare: false) != 0)
			{
				ProductCodes = ProductCodes.Replace("'", "").Replace(" ", "");
				lstProductList.ListItem.Items.AddRange(ProductCodes.Split(','));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductSelection_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				short num = (short)(lstProductList.ListItem.SelectedItems.Count - 1);
				short num2 = 0;
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 <= num4)
					{
						lstProductList.ListItem.Items.Remove(RuntimeHelpers.GetObjectValue(lstProductList.ListItem.SelectedItems[0]));
						num2 = (short)unchecked(num2 + 1);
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

	private void txtProduct_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (lstProductList.ListItem.Items.Count < 50)
			{
				if (!lstProductList.ListItem.Items.Contains(sender.ProductCode))
				{
					lstProductList.ListItem.Items.Add(sender.ProductCode);
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You can add only 50 items only.");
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

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			lstProductList.SelectAll();
			Tag = lstProductList.SelectedItems;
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			Tag = string.Empty;
			DialogResult = DialogResult.Cancel;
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
