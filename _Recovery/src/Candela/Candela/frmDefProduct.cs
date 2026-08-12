using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefProduct : Form, IGeneral
{
	private enum EnumGridProduct
	{
		ProductID,
		LineItemID,
		ProductCode,
		ProductName,
		CategoryID,
		CategoryName,
		SubCategoryID,
		SubCategoryName,
		Gender,
		ProductGender,
		CalendarSeasonID,
		CalendarSeason,
		ProductGroupID,
		ProductGroup,
		AgeGroupsID,
		AgeGroup,
		NoOfPieces,
		CreationDate,
		BasicDesignedID,
		BasicDesigned,
		Status,
		AverageCost,
		ProductLifeTypeID,
		ProductLifeType,
		ManufactureTypeID,
		ManufactureType,
		PurchaseTypeID,
		PurchaseType,
		AcquireTypeID,
		AcquireType,
		SupplierID,
		SupplierName,
		PackagingCodeID,
		PackagingType,
		ValueAdditionByID,
		ValueAddition,
		TechnicalDetails,
		Sort,
		CostType,
		IsUserDefined,
		OtherCode,
		PurchaseConversionUnitID,
		PurchaseConversionUnit,
		PurchaseConversionFactor,
		TaxAtRetailPrice,
		SalesTax,
		BarcodePrint,
		VAT,
		VATType,
		ProductPic,
		ProductThumbnail,
		IsDefault,
		FloatingPrice,
		CurrencyID,
		TaxCode,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		InternalComments,
		AllowBestCost,
		AllowPriceChange,
		HSCode,
		RFIDEnabled,
		WebItem,
		NotForDiscount,
		WholeSalePrice,
		Attribute1Value,
		Attribute2Value,
		Attribute3Value,
		Attribute4Value,
		Attribute5Value,
		Attribute6Value,
		Attribute7Value,
		Attribute8Value,
		Attribute9Value,
		Attribute10Value,
		Attribute11Value,
		Attribute12Value,
		Attribute13Value,
		Attribute14Value,
		Attribute15Value,
		Attribute16Value,
		Attribute17Value,
		Attribute18Value,
		Attribute19Value,
		Attribute20Value,
		Attribute21Value,
		Attribute22Value,
		Attribute23Value,
		Attribute24Value,
		Attribute25Value,
		Attribute26Value,
		Attribute27Value,
		Attribute28Value,
		Attribute29Value,
		Attribute30Value
	}

	private enum EnumTabPages
	{
		TabPgProduct,
		TabPgProductPrice,
		TabPgBarCodeLabels,
		TabPgProductAssembly,
		TabPgOpeningStock,
		TabPgAllProducts,
		TabPgPromotion,
		TabPgAlternateBarcode,
		TabAdditionalAttributes
	}

	private enum EnumGridAlternateBarcode
	{
		Barcode,
		Qty,
		Price,
		AlternateBarcodeID,
		Unit,
		Delete
	}

	public enum EnumGridSKU
	{
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Combination,
		CustomerCode1,
		CustomerCode2,
		CustomerCode3,
		CustomerCode4,
		CustomerCode5
	}

	private enum EnumGridSizes
	{
		Selector,
		SizeID,
		SizeName
	}

	private enum EnumGridCombinations
	{
		Selector,
		CombinationID,
		CombinationName
	}

	private enum EnumGridProductSizes
	{
		Selector,
		SizeID,
		SizeName
	}

	private enum EnumGridProductCombinations
	{
		Selector,
		CombinationID,
		CombinationName
	}

	private enum EnumGridProductItems
	{
		ProductPriceID,
		ProductItemID,
		SizeID,
		SizeName,
		CombinationID,
		CombinationName,
		Price,
		RRP,
		StartDate,
		EndDate
	}

	private enum GridAssembly
	{
		ProductID,
		SRNo,
		ItemCode,
		ItemName,
		Qty,
		Price,
		Cost,
		RTotal,
		CTotal,
		Delete
	}

	private enum EnumProdCombos
	{
		Category,
		SubCategory,
		ProductGroup,
		ProductVariable1,
		ProductVariable2,
		CalSeason,
		ProductVariable4,
		ProductVariable5,
		ProductVariable3,
		Suppliers,
		AcquireType,
		PurchaseType,
		ManufacturedBy
	}

	private enum EnumGridOpening
	{
		ProductItemID,
		SizeName,
		SizeCode,
		ColorName,
		ColorCode,
		Cost,
		Retail,
		Pur_con_Factor,
		Opening,
		OpeningValue
	}

	private enum EnumDDLTemplateName
	{
		ID,
		TemplateName,
		Columns,
		Rows,
		LabelWidth,
		LabelHeight,
		LabelTopGap,
		LabelLeftGap,
		VerticalGap,
		HorizontalGap,
		BarWidth,
		BarHeight,
		SheetTopMargin,
		SheetLeftMargin,
		Scale,
		PrinterType
	}

	private enum EnumGridPromotion
	{
		ProductItemID,
		ProductCode,
		ProductName,
		Delete
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VB_0024StateMachine_0_GetDataSKU : IAsyncStateMachine
	{
		internal object _0024awaiter_0;

		internal AsyncTaskMethodBuilder<string> _0024Builder;

		internal object _0024Stack;

		internal int _0024State;

		internal string _0024VB_0024Local_apiLink;

		internal string _0024VB_0024Local_secretKey;

		internal string _0024VB_0024Local_strSku;

		internal object _0024VB_0024ResumableLocal_client_00241;

		internal SqlConnection _0024VB_0024ResumableLocal_conn_00241;

		internal string _0024VB_0024ResumableLocal_message_00241;

		internal object _0024VB_0024ResumableLocal_request_00241;

		internal object _0024VB_0024ResumableLocal_response_00241;

		internal string _0024VB_0024ResumableLocal_responseBody_00241;

		internal object _0024VB_0024ResumableLocal_responseStatus_00241;

		internal object _0024VB_0024ResumableLocal_responseText_00241;

		internal skuClass _0024VB_0024ResumableLocal_s_00241;

		internal object _0024VB_0024ResumableLocal_skuData_00241;

		internal string _0024VB_0024ResumableLocal_strSQL_00241;

		internal SqlTransaction _0024VB_0024ResumableLocal_trans_00241;

		internal object[] _0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241;

		internal object[] _0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241;

		internal bool[] _0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241;

		internal long _0024VB_0024ResumableLocal_VB_0024t_i8_0024S0_00241;

		internal HttpRequestMessage _0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241;

		[CompilerGenerated]
		internal void MoveNext()
		{
			bool flag = true;
			try
			{
				switch (_0024State)
				{
				default:
					try
					{
						object obj;
						object objectValue2;
						object objectValue;
						switch (_0024State)
						{
						default:
						{
							_0024VB_0024ResumableLocal_s_00241 = new skuClass();
							_0024VB_0024ResumableLocal_s_00241.sku = _0024VB_0024Local_strSku;
							_0024VB_0024ResumableLocal_skuData_00241 = JsonConvert.SerializeObject(_0024VB_0024ResumableLocal_s_00241);
							_0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241 = new HttpRequestMessage(HttpMethod.Post, _0024VB_0024Local_apiLink);
							_0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241.Content = new StringContent(Conversions.ToString(_0024VB_0024ResumableLocal_skuData_00241), Encoding.UTF8, "application/json");
							_0024VB_0024ResumableLocal_request_00241 = _0024VB_0024ResumableLocal_VB_0024t_ref_0024S0_00241;
							_0024VB_0024ResumableLocal_message_00241 = CreateToken(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(_0024VB_0024ResumableLocal_request_00241, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null)), _0024VB_0024Local_secretKey);
							_0024VB_0024ResumableLocal_client_00241 = new HttpClient();
							object instance = NewLateBinding.LateGet(_0024VB_0024ResumableLocal_client_00241, null, "DefaultRequestHeaders", new object[0], null, null, null);
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241 = new object[2];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241[0] = "x-tes-hmac-sha256";
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241[1] = _0024VB_0024ResumableLocal_message_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241 = _0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241;
							object[] arguments = _0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241 = new bool[2];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[0] = false;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[1] = true;
							NewLateBinding.LateCall(instance, null, "TryAddWithoutValidation", arguments, null, null, _0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241, IgnoreReturn: true);
							if (_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[1])
							{
								_0024VB_0024ResumableLocal_message_00241 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241[1]), typeof(string));
							}
							object instance2 = _0024VB_0024ResumableLocal_client_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241 = new object[1];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241[0] = RuntimeHelpers.GetObjectValue(_0024VB_0024ResumableLocal_request_00241);
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241 = _0024VB_0024ResumableLocal_VB_0024t_array_0024S1_00241;
							object[] arguments2 = _0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241;
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241 = new bool[1];
							_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[0] = true;
							object instance3 = NewLateBinding.LateGet(instance2, null, "SendAsync", arguments2, null, null, _0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241);
							if (_0024VB_0024ResumableLocal_VB_0024t_array_0024S2_00241[0])
							{
								_0024VB_0024ResumableLocal_request_00241 = RuntimeHelpers.GetObjectValue(_0024VB_0024ResumableLocal_VB_0024t_array_0024S0_00241[0]);
							}
							objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance3, null, "GetAwaiter", new object[0], null, null, null));
							if (!Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "IsCompleted", new object[0], null, null, null)))
							{
								_0024State = 0;
								_0024awaiter_0 = RuntimeHelpers.GetObjectValue(objectValue);
								ICriticalNotifyCompletion awaiter = objectValue as ICriticalNotifyCompletion;
								if (awaiter != null)
								{
									_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								}
								else
								{
									INotifyCompletion awaiter2 = (INotifyCompletion)objectValue;
									_0024Builder.AwaitOnCompleted(ref awaiter2, ref this);
								}
								flag = false;
								return;
							}
							goto IL_02da;
						}
						case 0:
							_0024State = -1;
							objectValue = RuntimeHelpers.GetObjectValue(_0024awaiter_0);
							goto IL_02da;
						case 1:
							{
								_0024State = -1;
								objectValue = RuntimeHelpers.GetObjectValue(_0024awaiter_0);
								break;
							}
							IL_02da:
							obj = NewLateBinding.LateGet(objectValue, null, "GetResult", new object[0], null, null, null);
							objectValue = null;
							objectValue2 = RuntimeHelpers.GetObjectValue(obj);
							_0024VB_0024ResumableLocal_response_00241 = objectValue2;
							_0024VB_0024ResumableLocal_responseStatus_00241 = NewLateBinding.LateGet(_0024VB_0024ResumableLocal_response_00241, null, "StatusCode", new object[0], null, null, null).ToString();
							_0024VB_0024ResumableLocal_responseText_00241 = _0024VB_0024ResumableLocal_response_00241.ToString();
							objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(_0024VB_0024ResumableLocal_response_00241, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "GetAwaiter", new object[0], null, null, null));
							if (!Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "IsCompleted", new object[0], null, null, null)))
							{
								_0024State = 1;
								_0024awaiter_0 = RuntimeHelpers.GetObjectValue(objectValue);
								ICriticalNotifyCompletion awaiter = objectValue as ICriticalNotifyCompletion;
								if (awaiter != null)
								{
									_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								}
								else
								{
									INotifyCompletion awaiter2 = (INotifyCompletion)objectValue;
									_0024Builder.AwaitOnCompleted(ref awaiter2, ref this);
								}
								flag = false;
								return;
							}
							break;
						}
						object obj2 = NewLateBinding.LateGet(objectValue, null, "GetResult", new object[0], null, null, null);
						objectValue = null;
						string text = Conversions.ToString(obj2);
						_0024VB_0024ResumableLocal_responseBody_00241 = text;
						_0024VB_0024ResumableLocal_conn_00241 = new SqlConnection(SQLHelper.CON_STR);
						_0024VB_0024ResumableLocal_conn_00241.Open();
						_0024VB_0024ResumableLocal_trans_00241 = _0024VB_0024ResumableLocal_conn_00241.BeginTransaction();
						_0024VB_0024ResumableLocal_strSQL_00241 = string.Empty;
						try
						{
							_0024VB_0024ResumableLocal_strSQL_00241 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into [dbo].[tbltestsystemlog]  ([TimeStamp] ,[SKU_Code] ,[Response], [ResponceType] ) VALUES('" + Strings.Format(DateAndTime.Now, "MM/dd/yy H:mm:ss"), "', '"), _0024VB_0024ResumableLocal_s_00241.sku.ToString()), "', '"), _0024VB_0024ResumableLocal_responseStatus_00241), "', '"), _0024VB_0024ResumableLocal_responseBody_00241), "')"));
							SqlTransaction trans = _0024VB_0024ResumableLocal_trans_00241;
							string commandText = _0024VB_0024ResumableLocal_strSQL_00241;
							_0024VB_0024ResumableLocal_VB_0024t_i8_0024S0_00241 = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref _0024VB_0024ResumableLocal_VB_0024t_i8_0024S0_00241);
							_0024VB_0024ResumableLocal_trans_00241.Commit();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
							_0024VB_0024ResumableLocal_trans_00241.Rollback();
							ProjectData.ClearProjectError();
						}
						finally
						{
							if (flag)
							{
								_0024VB_0024ResumableLocal_conn_00241.Close();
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
					break;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception exception = ex5;
				_0024State = 2;
				_0024Builder.SetException(exception);
				ProjectData.ClearProjectError();
				return;
			}
			_0024State = 2;
			string result = default(string);
			_0024Builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine sm)
		{
			_0024Builder.SetStateMachine(sm);
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabProduct")]
	private TabControl _TabProduct;

	[AccessedThroughProperty("TabPgProduct")]
	private TabPage _TabPgProduct;

	[AccessedThroughProperty("grpOwnership")]
	private GroupBox _grpOwnership;

	[AccessedThroughProperty("optDesigned")]
	private RadioButton _optDesigned;

	[AccessedThroughProperty("optBasic")]
	private RadioButton _optBasic;

	[AccessedThroughProperty("grpMisc")]
	private GroupBox _grpMisc;

	[AccessedThroughProperty("chkActiveProduct")]
	private CheckBox _chkActiveProduct;

	[AccessedThroughProperty("grpSizeColor")]
	private GroupBox _grpSizeColor;

	[AccessedThroughProperty("grpInvoiceOptions")]
	private GroupBox _grpInvoiceOptions;

	[AccessedThroughProperty("grpShopDefinition")]
	private GroupBox _grpShopDefinition;

	[AccessedThroughProperty("txtTechDetails")]
	private TextBox _txtTechDetails;

	[AccessedThroughProperty("lblVendorCode")]
	private Label _lblVendorCode;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblProductName")]
	private Label _lblProductName;

	[AccessedThroughProperty("TabPgProductPrice")]
	private TabPage _TabPgProductPrice;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("grdProductPrice")]
	private GridEX _grdProductPrice;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("lblProductInfo1")]
	private Label _lblProductInfo1;

	[AccessedThroughProperty("TabPgBarcodeLabels")]
	private TabPage _TabPgBarcodeLabels;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("lblProductInfo2")]
	private Label _lblProductInfo2;

	[AccessedThroughProperty("TabPgAllProducts")]
	private TabPage _TabPgAllProducts;

	[AccessedThroughProperty("dtOpeningDate")]
	private DateTimePicker _dtOpeningDate;

	[AccessedThroughProperty("txtVendorCode")]
	private TextBox _txtVendorCode;

	[AccessedThroughProperty("lblCalendarSeason")]
	private Label _lblCalendarSeason;

	[AccessedThroughProperty("ddlCalSeason")]
	private ComboBox _ddlCalSeason;

	[AccessedThroughProperty("lblProductVariable3")]
	private Label _lblProductVariable3;

	[AccessedThroughProperty("ddlProductVariable3")]
	private ComboBox _ddlProductVariable3;

	[AccessedThroughProperty("lblProductVariable5")]
	private Label _lblProductVariable5;

	[AccessedThroughProperty("ddlProductVariable5")]
	private ComboBox _ddlProductVariable5;

	[AccessedThroughProperty("lblProductVariable4")]
	private Label _lblProductVariable4;

	[AccessedThroughProperty("ddlProductVariable4")]
	private ComboBox _ddlProductVariable4;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblProductVariable2")]
	private Label _lblProductVariable2;

	[AccessedThroughProperty("ddlProductVariable2")]
	private ComboBox _ddlProductVariable2;

	[AccessedThroughProperty("lblProductVariable1")]
	private Label _lblProductVariable1;

	[AccessedThroughProperty("ddlProductVariable1")]
	private ComboBox _ddlProductVariable1;

	[AccessedThroughProperty("lblProductGroup")]
	private Label _lblProductGroup;

	[AccessedThroughProperty("ddlProductGroup")]
	private ComboBox _ddlProductGroup;

	[AccessedThroughProperty("lblSubCategory")]
	private Label _lblSubCategory;

	[AccessedThroughProperty("ddlSubCategory")]
	private ComboBox _ddlSubCategory;

	[AccessedThroughProperty("lblCategory")]
	private Label _lblCategory;

	[AccessedThroughProperty("ddlCategory")]
	private ComboBox _ddlCategory;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblManufacturer")]
	private Label _lblManufacturer;

	[AccessedThroughProperty("ddlManufacturer")]
	private ComboBox _ddlManufacturer;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("ddlSupplier")]
	private ComboBox _ddlSupplier;

	[AccessedThroughProperty("lblPurchaseType")]
	private Label _lblPurchaseType;

	[AccessedThroughProperty("ddlPurchaseType")]
	private ComboBox _ddlPurchaseType;

	[AccessedThroughProperty("lblAcquireType")]
	private Label _lblAcquireType;

	[AccessedThroughProperty("ddlAcquireType")]
	private ComboBox _ddlAcquireType;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lblPOConversionFactor")]
	private Label _lblPOConversionFactor;

	[AccessedThroughProperty("lblPOConversionUnit")]
	private Label _lblPOConversionUnit;

	[AccessedThroughProperty("ddlPurConUnit")]
	private ComboBox _ddlPurConUnit;

	[AccessedThroughProperty("txtPurConFactor")]
	private TextBox _txtPurConFactor;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtSalesTax")]
	private TextBox _txtSalesTax;

	[AccessedThroughProperty("lblSaleTaxRate")]
	private Label _lblSaleTaxRate;

	[AccessedThroughProperty("optSTatPurchasePrice")]
	private RadioButton _optSTatPurchasePrice;

	[AccessedThroughProperty("optSTatRetailPrice")]
	private RadioButton _optSTatRetailPrice;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("txtPrice")]
	private TextBox _txtPrice;

	[AccessedThroughProperty("lblPrice")]
	private Label _lblPrice;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtVAT")]
	private TextBox _txtVAT;

	[AccessedThroughProperty("lblVAT")]
	private Label _lblVAT;

	[AccessedThroughProperty("optVATValue")]
	private RadioButton _optVATValue;

	[AccessedThroughProperty("optVATPercentage")]
	private RadioButton _optVATPercentage;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtAvgCost")]
	private TextBox _txtAvgCost;

	[AccessedThroughProperty("lblAverageCost")]
	private Label _lblAverageCost;

	[AccessedThroughProperty("optPercentageCost")]
	private RadioButton _optPercentageCost;

	[AccessedThroughProperty("optFixedCost")]
	private RadioButton _optFixedCost;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("lblOpeningQty")]
	private Label _lblOpeningQty;

	[AccessedThroughProperty("lblPriceDate")]
	private Label _lblPriceDate;

	[AccessedThroughProperty("lblTechnicalDetail")]
	private Label _lblTechnicalDetail;

	[AccessedThroughProperty("lblProductCreationDate")]
	private Label _lblProductCreationDate;

	[AccessedThroughProperty("dtCreationDate")]
	private DateTimePicker _dtCreationDate;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("ddlLineItem")]
	private ComboBox _ddlLineItem;

	[AccessedThroughProperty("chkNoBarcodePrint")]
	private CheckBox _chkNoBarcodePrint;

	[AccessedThroughProperty("chkUserPrice")]
	private CheckBox _chkUserPrice;

	[AccessedThroughProperty("chkSetDefaultSizeColor")]
	private CheckBox _chkSetDefaultSizeColor;

	[AccessedThroughProperty("chkSetDefault")]
	private CheckBox _chkSetDefault;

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

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblColorList")]
	private Label _lblColorList;

	[AccessedThroughProperty("lblSizeList")]
	private Label _lblSizeList;

	[AccessedThroughProperty("btntAllCombinations")]
	private Button _btntAllCombinations;

	[AccessedThroughProperty("btnInvertCombinations")]
	private Button _btnInvertCombinations;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("lblNewPriceDate")]
	private Label _lblNewPriceDate;

	[AccessedThroughProperty("txtProductPrice")]
	private TextBox _txtProductPrice;

	[AccessedThroughProperty("lblNewPrice")]
	private Label _lblNewPrice;

	[AccessedThroughProperty("dtPriceStartDate")]
	private DateTimePicker _dtPriceStartDate;

	[AccessedThroughProperty("btnViewPriceList")]
	private Button _btnViewPriceList;

	[AccessedThroughProperty("chkShowHistory")]
	private CheckBox _chkShowHistory;

	[AccessedThroughProperty("btnGenerateBarcode")]
	private Button _btnGenerateBarcode;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grpBarcodePrintOptions")]
	private GroupBox _grpBarcodePrintOptions;

	[AccessedThroughProperty("chkBarcodePrintPreview")]
	private CheckBox _chkBarcodePrintPreview;

	[AccessedThroughProperty("txtNoOfCopies")]
	private TextBox _txtNoOfCopies;

	[AccessedThroughProperty("lblBarcodeNoOfCopies")]
	private Label _lblBarcodeNoOfCopies;

	[AccessedThroughProperty("grdSizes")]
	private GridEX _grdSizes;

	[AccessedThroughProperty("btnAllSizes")]
	private Button _btnAllSizes;

	[AccessedThroughProperty("btnInvertSizes")]
	private Button _btnInvertSizes;

	[AccessedThroughProperty("grdCombinations")]
	private GridEX _grdCombinations;

	[AccessedThroughProperty("btnAllProductSizes")]
	private Button _btnAllProductSizes;

	[AccessedThroughProperty("btnInvertProductSizes")]
	private Button _btnInvertProductSizes;

	[AccessedThroughProperty("lblProductCombinbations")]
	private Label _lblProductCombinbations;

	[AccessedThroughProperty("btnAllProductCombinatons")]
	private Button _btnAllProductCombinatons;

	[AccessedThroughProperty("btnInvertProductCombinations")]
	private Button _btnInvertProductCombinations;

	[AccessedThroughProperty("grdProductCombinations")]
	private GridEX _grdProductCombinations;

	[AccessedThroughProperty("lblProductSizes")]
	private Label _lblProductSizes;

	[AccessedThroughProperty("grdProductSizes")]
	private GridEX _grdProductSizes;

	[AccessedThroughProperty("lblBarcodeSizes")]
	private Label _lblBarcodeSizes;

	[AccessedThroughProperty("grdBarcodeSizes")]
	private GridEX _grdBarcodeSizes;

	[AccessedThroughProperty("lblBarcodeCombinitions")]
	private Label _lblBarcodeCombinitions;

	[AccessedThroughProperty("grdBarcodeCombinitions")]
	private GridEX _grdBarcodeCombinitions;

	[AccessedThroughProperty("pbProductImage")]
	private PictureBox _pbProductImage;

	[AccessedThroughProperty("btnProductPicture")]
	private Button _btnProductPicture;

	[AccessedThroughProperty("browseImage")]
	private OpenFileDialog _browseImage;

	[AccessedThroughProperty("pnlProductCodeOnly")]
	private Panel _pnlProductCodeOnly;

	[AccessedThroughProperty("pnlPriceSizeColor")]
	private Panel _pnlPriceSizeColor;

	[AccessedThroughProperty("pnlBarcodeSizeColor")]
	private Panel _pnlBarcodeSizeColor;

	[AccessedThroughProperty("pbBarcodeImage")]
	private PictureBox _pbBarcodeImage;

	[AccessedThroughProperty("btnAddProdVar2")]
	private Button _btnAddProdVar2;

	[AccessedThroughProperty("btnAddProdVar1")]
	private Button _btnAddProdVar1;

	[AccessedThroughProperty("btnAddProdGroup")]
	private Button _btnAddProdGroup;

	[AccessedThroughProperty("btnAddSubCategory")]
	private Button _btnAddSubCategory;

	[AccessedThroughProperty("btnAddCategory")]
	private Button _btnAddCategory;

	[AccessedThroughProperty("btnAddProdVar3")]
	private Button _btnAddProdVar3;

	[AccessedThroughProperty("btnAddProdVar5")]
	private Button _btnAddProdVar5;

	[AccessedThroughProperty("btnAddProdVar4")]
	private Button _btnAddProdVar4;

	[AccessedThroughProperty("btnAddCalSeason")]
	private Button _btnAddCalSeason;

	[AccessedThroughProperty("TabPgAssembly")]
	private TabPage _TabPgAssembly;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("btnAddAssemblyInGrid")]
	private Button _btnAddAssemblyInGrid;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtAssemblyQty")]
	private TextBox _txtAssemblyQty;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblProductInfoAssembly")]
	private Label _lblProductInfoAssembly;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdAssembly")]
	private GridEX _grdAssembly;

	[AccessedThroughProperty("txtAssemblyProduct")]
	private uiCtrlProductCode _txtAssemblyProduct;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("lblTotalRows")]
	private Label _lblTotalRows;

	[AccessedThroughProperty("txtRowTo")]
	private TextBox _txtRowTo;

	[AccessedThroughProperty("lblRowTo")]
	private Label _lblRowTo;

	[AccessedThroughProperty("txtRowFrom")]
	private TextBox _txtRowFrom;

	[AccessedThroughProperty("lblRowFrom")]
	private Label _lblRowFrom;

	[AccessedThroughProperty("optBarcodeLableRange")]
	private RadioButton _optBarcodeLableRange;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("txtNoOfLabels")]
	private TextBox _txtNoOfLabels;

	[AccessedThroughProperty("lblBarcodeLableQty")]
	private Label _lblBarcodeLableQty;

	[AccessedThroughProperty("optBarcodeLabelQty")]
	private RadioButton _optBarcodeLabelQty;

	[AccessedThroughProperty("lblProductCombinationsCount")]
	private Label _lblProductCombinationsCount;

	[AccessedThroughProperty("lblProductSizesCount")]
	private Label _lblProductSizesCount;

	[AccessedThroughProperty("btnResetDefaultValues")]
	private Button _btnResetDefaultValues;

	[AccessedThroughProperty("btnSetDefaultValue")]
	private Button _btnSetDefaultValue;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("lblCombinationsCount")]
	private Label _lblCombinationsCount;

	[AccessedThroughProperty("lblSizesCount")]
	private Label _lblSizesCount;

	[AccessedThroughProperty("btnAddCombination")]
	private Button _btnAddCombination;

	[AccessedThroughProperty("btnAddSize")]
	private Button _btnAddSize;

	[AccessedThroughProperty("grpBoxInvLevel")]
	private GroupBox _grpBoxInvLevel;

	[AccessedThroughProperty("txtMaximum")]
	private TextBox _txtMaximum;

	[AccessedThroughProperty("lblMax")]
	private Label _lblMax;

	[AccessedThroughProperty("txtOptimal")]
	private TextBox _txtOptimal;

	[AccessedThroughProperty("lblOpt")]
	private Label _lblOpt;

	[AccessedThroughProperty("txtMinimum")]
	private TextBox _txtMinimum;

	[AccessedThroughProperty("lblMin")]
	private Label _lblMin;

	[AccessedThroughProperty("lblProductIndex")]
	private Label _lblProductIndex;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GrdAllRecords")]
	private GridEX _GrdAllRecords;

	[AccessedThroughProperty("lblProductInfo3")]
	private Label _lblProductInfo3;

	[AccessedThroughProperty("btnHelpForKeys")]
	private Button _btnHelpForKeys;

	[AccessedThroughProperty("tabpgOpeningStock")]
	private TabPage _tabpgOpeningStock;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("lblProductInfoOpeningStock")]
	private Label _lblProductInfoOpeningStock;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlProductCode2")]
	private uiCtrlProductCode _UiCtrlProductCode2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("UiCtrlProductCode3")]
	private uiCtrlProductCode _UiCtrlProductCode3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("GroupBox20")]
	private GroupBox _GroupBox20;

	[AccessedThroughProperty("gridbarOpeningStock")]
	private uiCtrlGridBar _gridbarOpeningStock;

	[AccessedThroughProperty("grdOpeningStock")]
	private GridEX _grdOpeningStock;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("cmbOpeningShop")]
	private ComboBox _cmbOpeningShop;

	[AccessedThroughProperty("lblOpeningShop")]
	private Label _lblOpeningShop;

	[AccessedThroughProperty("pnlOpeningShop")]
	private Panel _pnlOpeningShop;

	[AccessedThroughProperty("btnAddLineItem")]
	private Button _btnAddLineItem;

	[AccessedThroughProperty("btnAddTemplate")]
	private Button _btnAddTemplate;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("UiCtrlAddSupplier1")]
	private uiCtrlAddSupplier _UiCtrlAddSupplier1;

	[AccessedThroughProperty("grpSupplier")]
	private GroupBox _grpSupplier;

	[AccessedThroughProperty("txtNoPieces")]
	private TextBox _txtNoPieces;

	[AccessedThroughProperty("lblNoPieces")]
	private Label _lblNoPieces;

	[AccessedThroughProperty("btnDeletePict")]
	private LinkLabel _btnDeletePict;

	[AccessedThroughProperty("btnAddAcquireType")]
	private Button _btnAddAcquireType;

	[AccessedThroughProperty("btnAddPurchaseType")]
	private Button _btnAddPurchaseType;

	[AccessedThroughProperty("btnAddManufacturedBy")]
	private Button _btnAddManufacturedBy;

	[AccessedThroughProperty("chkFloatingPrice")]
	private CheckBox _chkFloatingPrice;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("cmbCurrency")]
	private ComboBox _cmbCurrency;

	[AccessedThroughProperty("TabPgAlternateBarcode")]
	private TabPage _TabPgAlternateBarcode;

	[AccessedThroughProperty("GroupBox21")]
	private GroupBox _GroupBox21;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("dtpStartDateAlternateBarcode")]
	private DateTimePicker _dtpStartDateAlternateBarcode;

	[AccessedThroughProperty("GroupBox22")]
	private GroupBox _GroupBox22;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("grdAlternateBarcode")]
	private GridEX _grdAlternateBarcode;

	[AccessedThroughProperty("lblProductInfo11")]
	private Label _lblProductInfo11;

	[AccessedThroughProperty("txtproductnameAssemblyitem")]
	private TextBox _txtproductnameAssemblyitem;

	[AccessedThroughProperty("btnDsplyAll")]
	private Button _btnDsplyAll;

	[AccessedThroughProperty("lblsaletaxcode")]
	private Label _lblsaletaxcode;

	[AccessedThroughProperty("ddlSaleTaxCode")]
	private ComboBox _ddlSaleTaxCode;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("PrintPreviewDialogCustomTemp")]
	private PrintPreviewDialog _PrintPreviewDialogCustomTemp;

	[AccessedThroughProperty("prntdcmntCustomTemplate")]
	private PrintDocument _prntdcmntCustomTemplate;

	[AccessedThroughProperty("GroupBox23")]
	private GroupBox _GroupBox23;

	[AccessedThroughProperty("txtInternalComments")]
	private TextBox _txtInternalComments;

	[AccessedThroughProperty("lblInternalComments")]
	private Label _lblInternalComments;

	[AccessedThroughProperty("Label56")]
	private Label _Label56;

	[AccessedThroughProperty("cmbConsumptionLevel")]
	private ComboBox _cmbConsumptionLevel;

	[AccessedThroughProperty("grpConsLevel")]
	private GroupBox _grpConsLevel;

	[AccessedThroughProperty("chkAllowBelowCost")]
	private CheckBox _chkAllowBelowCost;

	[AccessedThroughProperty("chkPriceChangeAllow")]
	private CheckBox _chkPriceChangeAllow;

	[AccessedThroughProperty("txtHSCode")]
	private TextBox _txtHSCode;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TabPgPromotion")]
	private TabPage _TabPgPromotion;

	[AccessedThroughProperty("GroupBox24")]
	private GroupBox _GroupBox24;

	[AccessedThroughProperty("lblPromotionProductInfo")]
	private Label _lblPromotionProductInfo;

	[AccessedThroughProperty("UiCtrlPromotionProductCode")]
	private uiCtrlProductCode _UiCtrlPromotionProductCode;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("GroupBox26")]
	private GroupBox _GroupBox26;

	[AccessedThroughProperty("UiCtrlGridBar6")]
	private uiCtrlGridBar _UiCtrlGridBar6;

	[AccessedThroughProperty("grdPromotion")]
	private GridEX _grdPromotion;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblPromoEndDate")]
	private Label _lblPromoEndDate;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblPromoStartDate")]
	private Label _lblPromoStartDate;

	[AccessedThroughProperty("txtPromotionMessage")]
	private TextBox _txtPromotionMessage;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("chkRFID")]
	private CheckBox _chkRFID;

	[AccessedThroughProperty("LinkVendorCost")]
	private LinkLabel _LinkVendorCost;

	[AccessedThroughProperty("lblFOC")]
	private Label _lblFOC;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("grpVendorCost")]
	private GroupBox _grpVendorCost;

	[AccessedThroughProperty("lblDiscountPercentage")]
	private Label _lblDiscountPercentage;

	[AccessedThroughProperty("lblNetCost")]
	private Label _lblNetCost;

	[AccessedThroughProperty("LblVendorCost")]
	private Label _LblVendorCost;

	[AccessedThroughProperty("txtNetCost")]
	private TextBox _txtNetCost;

	[AccessedThroughProperty("txtFOC")]
	private TextBox _txtFOC;

	[AccessedThroughProperty("txtDiscount")]
	private TextBox _txtDiscount;

	[AccessedThroughProperty("txtDiscountPercentage")]
	private TextBox _txtDiscountPercentage;

	[AccessedThroughProperty("txtVendorCost")]
	private TextBox _txtVendorCost;

	[AccessedThroughProperty("BackgroundWork_TesSystem")]
	private BackgroundWorker _BackgroundWork_TesSystem;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnSystemConfig")]
	private ToolStripMenuItem _btnSystemConfig;

	[AccessedThroughProperty("btnSize")]
	private ToolStripMenuItem _btnSize;

	[AccessedThroughProperty("btnColor")]
	private ToolStripMenuItem _btnColor;

	[AccessedThroughProperty("btnLineItem")]
	private ToolStripMenuItem _btnLineItem;

	[AccessedThroughProperty("btnCodeTemplate")]
	private ToolStripMenuItem _btnCodeTemplate;

	[AccessedThroughProperty("btnBarcode")]
	private ToolStripMenuItem _btnBarcode;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

	[AccessedThroughProperty("btnCostPrice")]
	private ToolStripMenuItem _btnCostPrice;

	[AccessedThroughProperty("btnRetailPrice")]
	private ToolStripMenuItem _btnRetailPrice;

	[AccessedThroughProperty("btnUpdateProduct")]
	private ToolStripMenuItem _btnUpdateProduct;

	[AccessedThroughProperty("chkRRP")]
	private CheckBox _chkRRP;

	[AccessedThroughProperty("txtRRP")]
	private TextBox _txtRRP;

	[AccessedThroughProperty("lblRRP")]
	private Label _lblRRP;

	[AccessedThroughProperty("chkWebItem")]
	private CheckBox _chkWebItem;

	[AccessedThroughProperty("ItemNotForDiscount")]
	private CheckBox _ItemNotForDiscount;

	[AccessedThroughProperty("AlternateBarcodesRadioButton")]
	private RadioButton _AlternateBarcodesRadioButton;

	[AccessedThroughProperty("NestedBarcodesRadioButton")]
	private RadioButton _NestedBarcodesRadioButton;

	[AccessedThroughProperty("btnChangePrice")]
	private Button _btnChangePrice;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtWholeSalePrice")]
	private TextBox _txtWholeSalePrice;

	[AccessedThroughProperty("TabAdditionalAttributes")]
	private TabPage _TabAdditionalAttributes;

	[AccessedThroughProperty("FlowLayoutPanel2")]
	private FlowLayoutPanel _FlowLayoutPanel2;

	[AccessedThroughProperty("GroupBox27")]
	private GroupBox _GroupBox27;

	[AccessedThroughProperty("lblProductVariable21")]
	private Label _lblProductVariable21;

	[AccessedThroughProperty("ddlProductVariable21")]
	private ComboBox _ddlProductVariable21;

	[AccessedThroughProperty("lblProductVariable11")]
	private Label _lblProductVariable11;

	[AccessedThroughProperty("ddlProductVariable11")]
	private ComboBox _ddlProductVariable11;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("ddlProductGroup1")]
	private ComboBox _ddlProductGroup1;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("ddlSubCategory1")]
	private ComboBox _ddlSubCategory1;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("ddlCategory1")]
	private ComboBox _ddlCategory1;

	[AccessedThroughProperty("GroupBox28")]
	private GroupBox _GroupBox28;

	[AccessedThroughProperty("lblProductVariable31")]
	private Label _lblProductVariable31;

	[AccessedThroughProperty("ddlProductVariable31")]
	private ComboBox _ddlProductVariable31;

	[AccessedThroughProperty("lblProductVariable51")]
	private Label _lblProductVariable51;

	[AccessedThroughProperty("ddlProductVariable51")]
	private ComboBox _ddlProductVariable51;

	[AccessedThroughProperty("lblProductVariable41")]
	private Label _lblProductVariable41;

	[AccessedThroughProperty("ddlProductVariable41")]
	private ComboBox _ddlProductVariable41;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("ddlCalSeason1")]
	private ComboBox _ddlCalSeason1;

	[AccessedThroughProperty("GroupBox29")]
	private GroupBox _GroupBox29;

	[AccessedThroughProperty("ddlSupplier1")]
	private ComboBox _ddlSupplier1;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("GroupBox30")]
	private GroupBox _GroupBox30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("ddlManufacturer1")]
	private ComboBox _ddlManufacturer1;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("ddlPurchaseType1")]
	private ComboBox _ddlPurchaseType1;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("ddlAcquireType1")]
	private ComboBox _ddlAcquireType1;

	[AccessedThroughProperty("lblAttribute15")]
	private Label _lblAttribute15;

	[AccessedThroughProperty("ddlAttribute15")]
	private ComboBox _ddlAttribute15;

	[AccessedThroughProperty("lblAttribute14")]
	private Label _lblAttribute14;

	[AccessedThroughProperty("ddlAttribute14")]
	private ComboBox _ddlAttribute14;

	[AccessedThroughProperty("lblAttribute13")]
	private Label _lblAttribute13;

	[AccessedThroughProperty("ddlAttribute13")]
	private ComboBox _ddlAttribute13;

	[AccessedThroughProperty("lblAttribute12")]
	private Label _lblAttribute12;

	[AccessedThroughProperty("ddlAttribute12")]
	private ComboBox _ddlAttribute12;

	[AccessedThroughProperty("lblAttribute11")]
	private Label _lblAttribute11;

	[AccessedThroughProperty("ddlAttribute11")]
	private ComboBox _ddlAttribute11;

	[AccessedThroughProperty("lblAttribute10")]
	private Label _lblAttribute10;

	[AccessedThroughProperty("ddlAttribute10")]
	private ComboBox _ddlAttribute10;

	[AccessedThroughProperty("lblAttribute9")]
	private Label _lblAttribute9;

	[AccessedThroughProperty("ddlAttribute9")]
	private ComboBox _ddlAttribute9;

	[AccessedThroughProperty("lblAttribute8")]
	private Label _lblAttribute8;

	[AccessedThroughProperty("ddlAttribute8")]
	private ComboBox _ddlAttribute8;

	[AccessedThroughProperty("lblAttribute7")]
	private Label _lblAttribute7;

	[AccessedThroughProperty("ddlAttribute7")]
	private ComboBox _ddlAttribute7;

	[AccessedThroughProperty("lblAttribute6")]
	private Label _lblAttribute6;

	[AccessedThroughProperty("ddlAttribute6")]
	private ComboBox _ddlAttribute6;

	[AccessedThroughProperty("lblAttribute5")]
	private Label _lblAttribute5;

	[AccessedThroughProperty("ddlAttribute5")]
	private ComboBox _ddlAttribute5;

	[AccessedThroughProperty("lblAttribute4")]
	private Label _lblAttribute4;

	[AccessedThroughProperty("ddlAttribute4")]
	private ComboBox _ddlAttribute4;

	[AccessedThroughProperty("lblAttribute3")]
	private Label _lblAttribute3;

	[AccessedThroughProperty("ddlAttribute3")]
	private ComboBox _ddlAttribute3;

	[AccessedThroughProperty("lblAttribute2")]
	private Label _lblAttribute2;

	[AccessedThroughProperty("ddlAttribute2")]
	private ComboBox _ddlAttribute2;

	[AccessedThroughProperty("lblAttribute1")]
	private Label _lblAttribute1;

	[AccessedThroughProperty("ddlAttribute1")]
	private ComboBox _ddlAttribute1;

	[AccessedThroughProperty("lblAttribute30")]
	private Label _lblAttribute30;

	[AccessedThroughProperty("ddlAttribute30")]
	private ComboBox _ddlAttribute30;

	[AccessedThroughProperty("lblAttribute29")]
	private Label _lblAttribute29;

	[AccessedThroughProperty("ddlAttribute29")]
	private ComboBox _ddlAttribute29;

	[AccessedThroughProperty("lblAttribute28")]
	private Label _lblAttribute28;

	[AccessedThroughProperty("ddlAttribute28")]
	private ComboBox _ddlAttribute28;

	[AccessedThroughProperty("lblAttribute27")]
	private Label _lblAttribute27;

	[AccessedThroughProperty("ddlAttribute27")]
	private ComboBox _ddlAttribute27;

	[AccessedThroughProperty("lblAttribute26")]
	private Label _lblAttribute26;

	[AccessedThroughProperty("ddlAttribute26")]
	private ComboBox _ddlAttribute26;

	[AccessedThroughProperty("lblAttribute25")]
	private Label _lblAttribute25;

	[AccessedThroughProperty("ddlAttribute25")]
	private ComboBox _ddlAttribute25;

	[AccessedThroughProperty("lblAttribute24")]
	private Label _lblAttribute24;

	[AccessedThroughProperty("ddlAttribute24")]
	private ComboBox _ddlAttribute24;

	[AccessedThroughProperty("lblAttribute23")]
	private Label _lblAttribute23;

	[AccessedThroughProperty("ddlAttribute23")]
	private ComboBox _ddlAttribute23;

	[AccessedThroughProperty("lblAttribute22")]
	private Label _lblAttribute22;

	[AccessedThroughProperty("ddlAttribute22")]
	private ComboBox _ddlAttribute22;

	[AccessedThroughProperty("lblAttribute21")]
	private Label _lblAttribute21;

	[AccessedThroughProperty("ddlAttribute21")]
	private ComboBox _ddlAttribute21;

	[AccessedThroughProperty("lblAttribute20")]
	private Label _lblAttribute20;

	[AccessedThroughProperty("ddlAttribute20")]
	private ComboBox _ddlAttribute20;

	[AccessedThroughProperty("lblAttribute19")]
	private Label _lblAttribute19;

	[AccessedThroughProperty("ddlAttribute19")]
	private ComboBox _ddlAttribute19;

	[AccessedThroughProperty("lblAttribute18")]
	private Label _lblAttribute18;

	[AccessedThroughProperty("ddlAttribute18")]
	private ComboBox _ddlAttribute18;

	[AccessedThroughProperty("lblAttribute17")]
	private Label _lblAttribute17;

	[AccessedThroughProperty("ddlAttribute17")]
	private ComboBox _ddlAttribute17;

	[AccessedThroughProperty("lblAttribute16")]
	private Label _lblAttribute16;

	[AccessedThroughProperty("ddlAttribute16")]
	private ComboBox _ddlAttribute16;

	[AccessedThroughProperty("lblProductInfoAttributes")]
	private Label _lblProductInfoAttributes;

	private NameValueCollection mobjControlList;

	private Product objProduct;

	private ProductPrice objProductPrice;

	private int intSelectedCount;

	private DataTable dtSizes;

	private bool blnExistingProductLoaded;

	private ProductBarcode objProductBarcode;

	private int mPKId;

	private string strDeleteSizeIds;

	private string strDeleteCombinationIds;

	private bool mblnClearProductCodeOnNewMode;

	private string ProductType;

	private List<ProductAssembly> objProductAssembly;

	private DataTable dtAssembly;

	private SupplierInvoice mobjModel;

	private bool modeFlag;

	private bool blnManualSelectionFromLineItem;

	private bool blnAssortmentEnabled;

	private string strImageFileName;

	private int DiscRound;

	private bool CheckDelePic;

	private List<AlternateBarcode> lstObjAlternateBarcode;

	private string strAlternateBarcodeIds;

	private string strDeletedAlternateBarcodeIds;

	private string strProductItemIds;

	private List<int> lstQty;

	private DataTable dtTemplates;

	private BarcodeTemplateDesigner mNDBCtemplate;

	private BarcodePrinting objBCPrint;

	private DataTable dtGrid;

	private DataTable dtProductHelp;

	private ProductPromotion ObjPromotion;

	private List<ProductItem> lstProductItems;

	private DataTable dtProductAttributes;

	internal virtual TabControl TabProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabProduct_Selecting;
			TabControlCancelEventHandler value3 = frmDefProduct_Deselecting;
			EventHandler value4 = TabProduct_SelectedIndexChanged;
			if (_TabProduct != null)
			{
				_TabProduct.Selecting -= value2;
				_TabProduct.Deselecting -= value3;
				_TabProduct.SelectedIndexChanged -= value4;
			}
			_TabProduct = value;
			if (_TabProduct != null)
			{
				_TabProduct.Selecting += value2;
				_TabProduct.Deselecting += value3;
				_TabProduct.SelectedIndexChanged += value4;
			}
		}
	}

	internal virtual TabPage TabPgProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = TabPgProduct_MouseClick;
			if (_TabPgProduct != null)
			{
				_TabPgProduct.MouseClick -= value2;
			}
			_TabPgProduct = value;
			if (_TabPgProduct != null)
			{
				_TabPgProduct.MouseClick += value2;
			}
		}
	}

	internal virtual GroupBox grpOwnership
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOwnership;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOwnership = value;
		}
	}

	internal virtual RadioButton optDesigned
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDesigned;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDesigned = value;
		}
	}

	internal virtual RadioButton optBasic
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBasic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optBasic = value;
		}
	}

	internal virtual GroupBox grpMisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMisc = value;
		}
	}

	internal virtual CheckBox chkActiveProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActiveProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActiveProduct = value;
		}
	}

	internal virtual GroupBox grpSizeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSizeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSizeColor = value;
		}
	}

	internal virtual GroupBox grpInvoiceOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoiceOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoiceOptions = value;
		}
	}

	internal virtual GroupBox grpShopDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopDefinition = value;
		}
	}

	internal virtual TextBox txtTechDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTechDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTechDetails = value;
		}
	}

	internal virtual Label lblVendorCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVendorCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVendorCode = value;
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductName = value;
		}
	}

	internal virtual TabPage TabPgProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProductPrice = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual GridEX grdProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductPrice = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual Label lblProductInfo1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfo1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfo1 = value;
		}
	}

	internal virtual TabPage TabPgBarcodeLabels
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBarcodeLabels;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBarcodeLabels = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual Label lblProductInfo2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfo2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfo2 = value;
		}
	}

	internal virtual TabPage TabPgAllProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAllProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAllProducts = value;
		}
	}

	internal virtual DateTimePicker dtOpeningDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtOpeningDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtOpeningDate = value;
		}
	}

	internal virtual TextBox txtVendorCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVendorCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVendorCode = value;
		}
	}

	internal virtual Label lblCalendarSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCalendarSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCalendarSeason = value;
		}
	}

	internal virtual ComboBox ddlCalSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCalSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlCalSeason_Validating;
			KeyEventHandler value3 = ddlCalSeason_KeyDown;
			if (_ddlCalSeason != null)
			{
				_ddlCalSeason.Validating -= value2;
				_ddlCalSeason.KeyDown -= value3;
			}
			_ddlCalSeason = value;
			if (_ddlCalSeason != null)
			{
				_ddlCalSeason.Validating += value2;
				_ddlCalSeason.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblProductVariable3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable3 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlProductVariable3_Validating;
			KeyEventHandler value3 = ddlProductVariable3_KeyDown;
			if (_ddlProductVariable3 != null)
			{
				_ddlProductVariable3.Validating -= value2;
				_ddlProductVariable3.KeyDown -= value3;
			}
			_ddlProductVariable3 = value;
			if (_ddlProductVariable3 != null)
			{
				_ddlProductVariable3.Validating += value2;
				_ddlProductVariable3.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblProductVariable5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable5 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlProductVariable5_Validating;
			KeyEventHandler value3 = ddlProductVariable5_KeyDown;
			if (_ddlProductVariable5 != null)
			{
				_ddlProductVariable5.Validating -= value2;
				_ddlProductVariable5.KeyDown -= value3;
			}
			_ddlProductVariable5 = value;
			if (_ddlProductVariable5 != null)
			{
				_ddlProductVariable5.Validating += value2;
				_ddlProductVariable5.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblProductVariable4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable4 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlProductVariable4_Validating;
			KeyEventHandler value3 = ddlProductVariable4_KeyDown;
			if (_ddlProductVariable4 != null)
			{
				_ddlProductVariable4.Validating -= value2;
				_ddlProductVariable4.KeyDown -= value3;
			}
			_ddlProductVariable4 = value;
			if (_ddlProductVariable4 != null)
			{
				_ddlProductVariable4.Validating += value2;
				_ddlProductVariable4.KeyDown += value3;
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

	internal virtual Label lblProductVariable2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable2 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlProductVariable2_Validating;
			KeyEventHandler value3 = ddlProductVariable2_KeyDown;
			if (_ddlProductVariable2 != null)
			{
				_ddlProductVariable2.Validating -= value2;
				_ddlProductVariable2.KeyDown -= value3;
			}
			_ddlProductVariable2 = value;
			if (_ddlProductVariable2 != null)
			{
				_ddlProductVariable2.Validating += value2;
				_ddlProductVariable2.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblProductVariable1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable1 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlProductVariable1_Validating;
			KeyEventHandler value3 = ddlProductVariable1_KeyDown;
			if (_ddlProductVariable1 != null)
			{
				_ddlProductVariable1.Validating -= value2;
				_ddlProductVariable1.KeyDown -= value3;
			}
			_ddlProductVariable1 = value;
			if (_ddlProductVariable1 != null)
			{
				_ddlProductVariable1.Validating += value2;
				_ddlProductVariable1.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductGroup = value;
		}
	}

	internal virtual ComboBox ddlProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlProductGroup_Validating;
			KeyEventHandler value3 = ddlProductGroup_KeyDown;
			if (_ddlProductGroup != null)
			{
				_ddlProductGroup.Validating -= value2;
				_ddlProductGroup.KeyDown -= value3;
			}
			_ddlProductGroup = value;
			if (_ddlProductGroup != null)
			{
				_ddlProductGroup.Validating += value2;
				_ddlProductGroup.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubCategory = value;
		}
	}

	internal virtual ComboBox ddlSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlSubCategory_Validating;
			KeyEventHandler value3 = ddlSubCategory_KeyDown;
			if (_ddlSubCategory != null)
			{
				_ddlSubCategory.Validating -= value2;
				_ddlSubCategory.KeyDown -= value3;
			}
			_ddlSubCategory = value;
			if (_ddlSubCategory != null)
			{
				_ddlSubCategory.Validating += value2;
				_ddlSubCategory.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCategory = value;
		}
	}

	internal virtual ComboBox ddlCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlCategory_SelectedIndexChanged;
			KeyEventHandler value3 = ddlCategory_KeyDown;
			CancelEventHandler value4 = ddlCategory_Validating;
			if (_ddlCategory != null)
			{
				_ddlCategory.SelectedIndexChanged -= value2;
				_ddlCategory.KeyDown -= value3;
				_ddlCategory.Validating -= value4;
			}
			_ddlCategory = value;
			if (_ddlCategory != null)
			{
				_ddlCategory.SelectedIndexChanged += value2;
				_ddlCategory.KeyDown += value3;
				_ddlCategory.Validating += value4;
			}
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

	internal virtual Label lblManufacturer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblManufacturer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblManufacturer = value;
		}
	}

	internal virtual ComboBox ddlManufacturer
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlManufacturer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = ddlManufacturer_KeyDown;
			CancelEventHandler value3 = ddlManufacturer_Validating;
			if (_ddlManufacturer != null)
			{
				_ddlManufacturer.KeyDown -= value2;
				_ddlManufacturer.Validating -= value3;
			}
			_ddlManufacturer = value;
			if (_ddlManufacturer != null)
			{
				_ddlManufacturer.KeyDown += value2;
				_ddlManufacturer.Validating += value3;
			}
		}
	}

	internal virtual Label lblSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplier = value;
		}
	}

	internal virtual ComboBox ddlSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlSupplier_Validating;
			KeyEventHandler value3 = ddlSupplier_KeyDown;
			if (_ddlSupplier != null)
			{
				_ddlSupplier.Validating -= value2;
				_ddlSupplier.KeyDown -= value3;
			}
			_ddlSupplier = value;
			if (_ddlSupplier != null)
			{
				_ddlSupplier.Validating += value2;
				_ddlSupplier.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblPurchaseType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurchaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurchaseType = value;
		}
	}

	internal virtual ComboBox ddlPurchaseType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlPurchaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = ddlPurchaseType_KeyDown;
			CancelEventHandler value3 = ddlPurchaseType_Validating;
			if (_ddlPurchaseType != null)
			{
				_ddlPurchaseType.KeyDown -= value2;
				_ddlPurchaseType.Validating -= value3;
			}
			_ddlPurchaseType = value;
			if (_ddlPurchaseType != null)
			{
				_ddlPurchaseType.KeyDown += value2;
				_ddlPurchaseType.Validating += value3;
			}
		}
	}

	internal virtual Label lblAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAcquireType = value;
		}
	}

	internal virtual ComboBox ddlAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = ddlAcquireType_KeyDown;
			CancelEventHandler value3 = ddlAcquireType_Validating;
			EventHandler value4 = ddlAcquireType_SelectedIndexChanged;
			if (_ddlAcquireType != null)
			{
				_ddlAcquireType.KeyDown -= value2;
				_ddlAcquireType.Validating -= value3;
				_ddlAcquireType.SelectedIndexChanged -= value4;
			}
			_ddlAcquireType = value;
			if (_ddlAcquireType != null)
			{
				_ddlAcquireType.KeyDown += value2;
				_ddlAcquireType.Validating += value3;
				_ddlAcquireType.SelectedIndexChanged += value4;
			}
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

	internal virtual Label lblPOConversionFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOConversionFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOConversionFactor = value;
		}
	}

	internal virtual Label lblPOConversionUnit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOConversionUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOConversionUnit = value;
		}
	}

	internal virtual ComboBox ddlPurConUnit
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlPurConUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = ddlPurConUnit_Validating;
			if (_ddlPurConUnit != null)
			{
				_ddlPurConUnit.Validating -= value2;
			}
			_ddlPurConUnit = value;
			if (_ddlPurConUnit != null)
			{
				_ddlPurConUnit.Validating += value2;
			}
		}
	}

	internal virtual TextBox txtPurConFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurConFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPurConFactor_KeyPress;
			EventHandler value3 = txtPurConFactor_TextChanged;
			EventHandler value4 = txtSalesTax_GotFocus;
			EventHandler value5 = txtSalesTax_LostFocus;
			if (_txtPurConFactor != null)
			{
				_txtPurConFactor.KeyPress -= value2;
				_txtPurConFactor.TextChanged -= value3;
				_txtPurConFactor.GotFocus -= value4;
				_txtPurConFactor.LostFocus -= value5;
			}
			_txtPurConFactor = value;
			if (_txtPurConFactor != null)
			{
				_txtPurConFactor.KeyPress += value2;
				_txtPurConFactor.TextChanged += value3;
				_txtPurConFactor.GotFocus += value4;
				_txtPurConFactor.LostFocus += value5;
			}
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

	internal virtual TextBox txtSalesTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSalesTax_GotFocus;
			EventHandler value3 = txtSalesTax_LostFocus;
			KeyPressEventHandler value4 = txtSalesTax_KeyPress;
			if (_txtSalesTax != null)
			{
				_txtSalesTax.GotFocus -= value2;
				_txtSalesTax.LostFocus -= value3;
				_txtSalesTax.KeyPress -= value4;
			}
			_txtSalesTax = value;
			if (_txtSalesTax != null)
			{
				_txtSalesTax.GotFocus += value2;
				_txtSalesTax.LostFocus += value3;
				_txtSalesTax.KeyPress += value4;
			}
		}
	}

	internal virtual Label lblSaleTaxRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSaleTaxRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSaleTaxRate = value;
		}
	}

	internal virtual RadioButton optSTatPurchasePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSTatPurchasePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optVATPercentage_CheckedChanged;
			if (_optSTatPurchasePrice != null)
			{
				_optSTatPurchasePrice.CheckedChanged -= value2;
			}
			_optSTatPurchasePrice = value;
			if (_optSTatPurchasePrice != null)
			{
				_optSTatPurchasePrice.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSTatRetailPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSTatRetailPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optVATPercentage_CheckedChanged;
			if (_optSTatRetailPrice != null)
			{
				_optSTatRetailPrice.CheckedChanged -= value2;
			}
			_optSTatRetailPrice = value;
			if (_optSTatRetailPrice != null)
			{
				_optSTatRetailPrice.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual TextBox txtPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtPrice != null)
			{
				_txtPrice.KeyPress -= value2;
				_txtPrice.GotFocus -= value3;
				_txtPrice.LostFocus -= value4;
			}
			_txtPrice = value;
			if (_txtPrice != null)
			{
				_txtPrice.KeyPress += value2;
				_txtPrice.GotFocus += value3;
				_txtPrice.LostFocus += value4;
			}
		}
	}

	internal virtual Label lblPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPrice = value;
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual TextBox txtVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSalesTax_GotFocus;
			EventHandler value3 = txtSalesTax_LostFocus;
			KeyPressEventHandler value4 = txtSalesTax_KeyPress;
			if (_txtVAT != null)
			{
				_txtVAT.GotFocus -= value2;
				_txtVAT.LostFocus -= value3;
				_txtVAT.KeyPress -= value4;
			}
			_txtVAT = value;
			if (_txtVAT != null)
			{
				_txtVAT.GotFocus += value2;
				_txtVAT.LostFocus += value3;
				_txtVAT.KeyPress += value4;
			}
		}
	}

	internal virtual Label lblVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVAT = value;
		}
	}

	internal virtual RadioButton optVATValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _optVATValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optVATPercentage_CheckedChanged;
			if (_optVATValue != null)
			{
				_optVATValue.CheckedChanged -= value2;
			}
			_optVATValue = value;
			if (_optVATValue != null)
			{
				_optVATValue.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optVATPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _optVATPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optVATPercentage_CheckedChanged;
			if (_optVATPercentage != null)
			{
				_optVATPercentage.CheckedChanged -= value2;
			}
			_optVATPercentage = value;
			if (_optVATPercentage != null)
			{
				_optVATPercentage.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual TextBox txtAvgCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAvgCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtAvgCost != null)
			{
				_txtAvgCost.KeyPress -= value2;
				_txtAvgCost.GotFocus -= value3;
				_txtAvgCost.LostFocus -= value4;
			}
			_txtAvgCost = value;
			if (_txtAvgCost != null)
			{
				_txtAvgCost.KeyPress += value2;
				_txtAvgCost.GotFocus += value3;
				_txtAvgCost.LostFocus += value4;
			}
		}
	}

	internal virtual Label lblAverageCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAverageCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAverageCost = value;
		}
	}

	internal virtual RadioButton optPercentageCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optPercentageCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optVATPercentage_CheckedChanged;
			if (_optPercentageCost != null)
			{
				_optPercentageCost.CheckedChanged -= value2;
			}
			_optPercentageCost = value;
			if (_optPercentageCost != null)
			{
				_optPercentageCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optFixedCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optFixedCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optVATPercentage_CheckedChanged;
			if (_optFixedCost != null)
			{
				_optFixedCost.CheckedChanged -= value2;
			}
			_optFixedCost = value;
			if (_optFixedCost != null)
			{
				_optFixedCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtQty != null)
			{
				_txtQty.KeyPress -= value2;
				_txtQty.GotFocus -= value3;
				_txtQty.LostFocus -= value4;
			}
			_txtQty = value;
			if (_txtQty != null)
			{
				_txtQty.KeyPress += value2;
				_txtQty.GotFocus += value3;
				_txtQty.LostFocus += value4;
			}
		}
	}

	internal virtual Label lblOpeningQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningQty = value;
		}
	}

	internal virtual Label lblPriceDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPriceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPriceDate = value;
		}
	}

	internal virtual Label lblTechnicalDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTechnicalDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTechnicalDetail = value;
		}
	}

	internal virtual Label lblProductCreationDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCreationDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCreationDate = value;
		}
	}

	internal virtual DateTimePicker dtCreationDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtCreationDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtCreationDate = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	internal virtual ComboBox ddlLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = ddlLineItem_KeyDown;
			CancelEventHandler value3 = ddlLineItem_Validating;
			EventHandler value4 = ddlLineItem_SelectedIndexChanged;
			if (_ddlLineItem != null)
			{
				_ddlLineItem.KeyDown -= value2;
				_ddlLineItem.Validating -= value3;
				_ddlLineItem.SelectedIndexChanged -= value4;
			}
			_ddlLineItem = value;
			if (_ddlLineItem != null)
			{
				_ddlLineItem.KeyDown += value2;
				_ddlLineItem.Validating += value3;
				_ddlLineItem.SelectedIndexChanged += value4;
			}
		}
	}

	internal virtual CheckBox chkNoBarcodePrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoBarcodePrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoBarcodePrint = value;
		}
	}

	internal virtual CheckBox chkUserPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkUserPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkUserPrice_CheckedChanged;
			if (_chkUserPrice != null)
			{
				_chkUserPrice.CheckedChanged -= value2;
			}
			_chkUserPrice = value;
			if (_chkUserPrice != null)
			{
				_chkUserPrice.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSetDefaultSizeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSetDefaultSizeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSetDefaultSizeColor = value;
		}
	}

	internal virtual CheckBox chkSetDefault
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSetDefault;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSetDefault = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			KeyPressEventHandler value2 = UiCtrlProductCode1_KeyPress;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
				_UiCtrlProductCode1.KeyPress -= value2;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
				_UiCtrlProductCode1.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblColorList
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblColorList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblColorList = value;
		}
	}

	internal virtual Label lblSizeList
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSizeList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSizeList = value;
		}
	}

	internal virtual Button btntAllCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _btntAllCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btntAllCombinations_Click;
			if (_btntAllCombinations != null)
			{
				_btntAllCombinations.Click -= value2;
			}
			_btntAllCombinations = value;
			if (_btntAllCombinations != null)
			{
				_btntAllCombinations.Click += value2;
			}
		}
	}

	internal virtual Button btnInvertCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvertCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvertCombinations_Click;
			if (_btnInvertCombinations != null)
			{
				_btnInvertCombinations.Click -= value2;
			}
			_btnInvertCombinations = value;
			if (_btnInvertCombinations != null)
			{
				_btnInvertCombinations.Click += value2;
			}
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

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual Label lblNewPriceDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewPriceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewPriceDate = value;
		}
	}

	internal virtual TextBox txtProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			if (_txtProductPrice != null)
			{
				_txtProductPrice.KeyPress -= value2;
			}
			_txtProductPrice = value;
			if (_txtProductPrice != null)
			{
				_txtProductPrice.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblNewPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewPrice = value;
		}
	}

	internal virtual DateTimePicker dtPriceStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtPriceStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtPriceStartDate = value;
		}
	}

	internal virtual Button btnViewPriceList
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnViewPriceList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnViewPriceList_Click;
			if (_btnViewPriceList != null)
			{
				_btnViewPriceList.Click -= value2;
			}
			_btnViewPriceList = value;
			if (_btnViewPriceList != null)
			{
				_btnViewPriceList.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkShowHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowHistory_CheckedChanged;
			if (_chkShowHistory != null)
			{
				_chkShowHistory.CheckedChanged -= value2;
			}
			_chkShowHistory = value;
			if (_chkShowHistory != null)
			{
				_chkShowHistory.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnGenerateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateBarcode_Click;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click -= value2;
			}
			_btnGenerateBarcode = value;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual GroupBox grpBarcodePrintOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBarcodePrintOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBarcodePrintOptions = value;
		}
	}

	internal virtual CheckBox chkBarcodePrintPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBarcodePrintPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkBarcodePrintPreview = value;
		}
	}

	internal virtual TextBox txtNoOfCopies
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfCopies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSalesTax_KeyPress;
			if (_txtNoOfCopies != null)
			{
				_txtNoOfCopies.KeyPress -= value2;
			}
			_txtNoOfCopies = value;
			if (_txtNoOfCopies != null)
			{
				_txtNoOfCopies.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblBarcodeNoOfCopies
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarcodeNoOfCopies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBarcodeNoOfCopies = value;
		}
	}

	internal virtual GridEX grdSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EditingCellEventHandler value2 = grdSizes_EditingCell;
			ColumnActionEventHandler value3 = grdSizes_CellValueChanged;
			RowActionEventHandler value4 = grdSizes_RowDoubleClick;
			if (_grdSizes != null)
			{
				_grdSizes.EditingCell -= value2;
				_grdSizes.CellValueChanged -= value3;
				_grdSizes.RowDoubleClick -= value4;
			}
			_grdSizes = value;
			if (_grdSizes != null)
			{
				_grdSizes.EditingCell += value2;
				_grdSizes.CellValueChanged += value3;
				_grdSizes.RowDoubleClick += value4;
			}
		}
	}

	internal virtual Button btnAllSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAllSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAllSizes_Click;
			if (_btnAllSizes != null)
			{
				_btnAllSizes.Click -= value2;
			}
			_btnAllSizes = value;
			if (_btnAllSizes != null)
			{
				_btnAllSizes.Click += value2;
			}
		}
	}

	internal virtual Button btnInvertSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvertSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvertSizes_Click;
			if (_btnInvertSizes != null)
			{
				_btnInvertSizes.Click -= value2;
			}
			_btnInvertSizes = value;
			if (_btnInvertSizes != null)
			{
				_btnInvertSizes.Click += value2;
			}
		}
	}

	internal virtual GridEX grdCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdCombinations_CellValueChanged;
			RowActionEventHandler value3 = grdCombinations_RowDoubleClick;
			if (_grdCombinations != null)
			{
				_grdCombinations.CellValueChanged -= value2;
				_grdCombinations.RowDoubleClick -= value3;
			}
			_grdCombinations = value;
			if (_grdCombinations != null)
			{
				_grdCombinations.CellValueChanged += value2;
				_grdCombinations.RowDoubleClick += value3;
			}
		}
	}

	internal virtual Button btnAllProductSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAllProductSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAllSizes_Click;
			if (_btnAllProductSizes != null)
			{
				_btnAllProductSizes.Click -= value2;
			}
			_btnAllProductSizes = value;
			if (_btnAllProductSizes != null)
			{
				_btnAllProductSizes.Click += value2;
			}
		}
	}

	internal virtual Button btnInvertProductSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvertProductSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvertSizes_Click;
			if (_btnInvertProductSizes != null)
			{
				_btnInvertProductSizes.Click -= value2;
			}
			_btnInvertProductSizes = value;
			if (_btnInvertProductSizes != null)
			{
				_btnInvertProductSizes.Click += value2;
			}
		}
	}

	internal virtual Label lblProductCombinbations
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCombinbations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCombinbations = value;
		}
	}

	internal virtual Button btnAllProductCombinatons
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAllProductCombinatons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btntAllCombinations_Click;
			if (_btnAllProductCombinatons != null)
			{
				_btnAllProductCombinatons.Click -= value2;
			}
			_btnAllProductCombinatons = value;
			if (_btnAllProductCombinatons != null)
			{
				_btnAllProductCombinatons.Click += value2;
			}
		}
	}

	internal virtual Button btnInvertProductCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvertProductCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvertCombinations_Click;
			if (_btnInvertProductCombinations != null)
			{
				_btnInvertProductCombinations.Click -= value2;
			}
			_btnInvertProductCombinations = value;
			if (_btnInvertProductCombinations != null)
			{
				_btnInvertProductCombinations.Click += value2;
			}
		}
	}

	internal virtual GridEX grdProductCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdProductCombinations_CellValueChanged;
			if (_grdProductCombinations != null)
			{
				_grdProductCombinations.CellValueChanged -= value2;
			}
			_grdProductCombinations = value;
			if (_grdProductCombinations != null)
			{
				_grdProductCombinations.CellValueChanged += value2;
			}
		}
	}

	internal virtual Label lblProductSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductSizes = value;
		}
	}

	internal virtual GridEX grdProductSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdProductSizes_CellValueChanged;
			if (_grdProductSizes != null)
			{
				_grdProductSizes.CellValueChanged -= value2;
			}
			_grdProductSizes = value;
			if (_grdProductSizes != null)
			{
				_grdProductSizes.CellValueChanged += value2;
			}
		}
	}

	internal virtual Label lblBarcodeSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarcodeSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBarcodeSizes = value;
		}
	}

	internal virtual GridEX grdBarcodeSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBarcodeSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdBarcodeSizes = value;
		}
	}

	internal virtual Label lblBarcodeCombinitions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarcodeCombinitions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBarcodeCombinitions = value;
		}
	}

	internal virtual GridEX grdBarcodeCombinitions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBarcodeCombinitions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdBarcodeCombinitions = value;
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
			EventHandler value2 = pbProductImage_DoubleClick;
			EventHandler value3 = pbProductImage_MouseHover;
			if (_pbProductImage != null)
			{
				_pbProductImage.DoubleClick -= value2;
				_pbProductImage.MouseHover -= value3;
			}
			_pbProductImage = value;
			if (_pbProductImage != null)
			{
				_pbProductImage.DoubleClick += value2;
				_pbProductImage.MouseHover += value3;
			}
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

	internal virtual Panel pnlProductCodeOnly
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlProductCodeOnly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = pnlProductCodeOnly_Paint;
			if (_pnlProductCodeOnly != null)
			{
				_pnlProductCodeOnly.Paint -= value2;
			}
			_pnlProductCodeOnly = value;
			if (_pnlProductCodeOnly != null)
			{
				_pnlProductCodeOnly.Paint += value2;
			}
		}
	}

	internal virtual Panel pnlPriceSizeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlPriceSizeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlPriceSizeColor = value;
		}
	}

	internal virtual Panel pnlBarcodeSizeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlBarcodeSizeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlBarcodeSizeColor = value;
		}
	}

	internal virtual PictureBox pbBarcodeImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbBarcodeImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbBarcodeImage = value;
		}
	}

	internal virtual Button btnAddProdVar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProdVar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddProdVar2 != null)
			{
				_btnAddProdVar2.Click -= value2;
			}
			_btnAddProdVar2 = value;
			if (_btnAddProdVar2 != null)
			{
				_btnAddProdVar2.Click += value2;
			}
		}
	}

	internal virtual Button btnAddProdVar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProdVar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddProdVar1 != null)
			{
				_btnAddProdVar1.Click -= value2;
			}
			_btnAddProdVar1 = value;
			if (_btnAddProdVar1 != null)
			{
				_btnAddProdVar1.Click += value2;
			}
		}
	}

	internal virtual Button btnAddProdGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProdGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddProdGroup != null)
			{
				_btnAddProdGroup.Click -= value2;
			}
			_btnAddProdGroup = value;
			if (_btnAddProdGroup != null)
			{
				_btnAddProdGroup.Click += value2;
			}
		}
	}

	internal virtual Button btnAddSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddSubCategory != null)
			{
				_btnAddSubCategory.Click -= value2;
			}
			_btnAddSubCategory = value;
			if (_btnAddSubCategory != null)
			{
				_btnAddSubCategory.Click += value2;
			}
		}
	}

	internal virtual Button btnAddCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddCategory != null)
			{
				_btnAddCategory.Click -= value2;
			}
			_btnAddCategory = value;
			if (_btnAddCategory != null)
			{
				_btnAddCategory.Click += value2;
			}
		}
	}

	internal virtual Button btnAddProdVar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProdVar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddProdVar3 != null)
			{
				_btnAddProdVar3.Click -= value2;
			}
			_btnAddProdVar3 = value;
			if (_btnAddProdVar3 != null)
			{
				_btnAddProdVar3.Click += value2;
			}
		}
	}

	internal virtual Button btnAddProdVar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProdVar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddProdVar5 != null)
			{
				_btnAddProdVar5.Click -= value2;
			}
			_btnAddProdVar5 = value;
			if (_btnAddProdVar5 != null)
			{
				_btnAddProdVar5.Click += value2;
			}
		}
	}

	internal virtual Button btnAddProdVar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddProdVar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddProdVar4 != null)
			{
				_btnAddProdVar4.Click -= value2;
			}
			_btnAddProdVar4 = value;
			if (_btnAddProdVar4 != null)
			{
				_btnAddProdVar4.Click += value2;
			}
		}
	}

	internal virtual Button btnAddCalSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddCalSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddCalSeason != null)
			{
				_btnAddCalSeason.Click -= value2;
			}
			_btnAddCalSeason = value;
			if (_btnAddCalSeason != null)
			{
				_btnAddCalSeason.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgAssembly
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAssembly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAssembly = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual Button btnAddAssemblyInGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddAssemblyInGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddAssemblyInGrid_Click;
			if (_btnAddAssemblyInGrid != null)
			{
				_btnAddAssemblyInGrid.Click -= value2;
			}
			_btnAddAssemblyInGrid = value;
			if (_btnAddAssemblyInGrid != null)
			{
				_btnAddAssemblyInGrid.Click += value2;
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

	internal virtual TextBox txtAssemblyQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAssemblyQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtAssemblyQty_KeyPress;
			if (_txtAssemblyQty != null)
			{
				_txtAssemblyQty.KeyPress -= value2;
			}
			_txtAssemblyQty = value;
			if (_txtAssemblyQty != null)
			{
				_txtAssemblyQty.KeyPress += value2;
			}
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

	internal virtual Label lblProductInfoAssembly
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfoAssembly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfoAssembly = value;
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
			KeyPressEventHandler value2 = uiCtrlProductCode_KeyPress;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
				_uiCtrlProductCode.KeyPress -= value2;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
				_uiCtrlProductCode.KeyPress += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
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

	internal virtual GridEX grdAssembly
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAssembly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdAssembly_UpdatingCell;
			EventHandler value3 = grdAssembly_RecordsDeleted;
			ColumnActionEventHandler value4 = grdAssembly_LinkClicked;
			if (_grdAssembly != null)
			{
				_grdAssembly.UpdatingCell -= value2;
				_grdAssembly.RecordsDeleted -= value3;
				_grdAssembly.LinkClicked -= value4;
			}
			_grdAssembly = value;
			if (_grdAssembly != null)
			{
				_grdAssembly.UpdatingCell += value2;
				_grdAssembly.RecordsDeleted += value3;
				_grdAssembly.LinkClicked += value4;
			}
		}
	}

	internal virtual uiCtrlProductCode txtAssemblyProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAssemblyProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtAssemblyProduct_GetProduct;
			if (_txtAssemblyProduct != null)
			{
				_txtAssemblyProduct.GetProduct -= obj;
			}
			_txtAssemblyProduct = value;
			if (_txtAssemblyProduct != null)
			{
				_txtAssemblyProduct.GetProduct += obj;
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

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual Label lblTotalRows
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalRows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalRows = value;
		}
	}

	internal virtual TextBox txtRowTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRowTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRowTo = value;
		}
	}

	internal virtual Label lblRowTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRowTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRowTo = value;
		}
	}

	internal virtual TextBox txtRowFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRowFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRowFrom = value;
		}
	}

	internal virtual Label lblRowFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRowFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRowFrom = value;
		}
	}

	internal virtual RadioButton optBarcodeLableRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBarcodeLableRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBarcodeLabelQty_CheckedChanged;
			if (_optBarcodeLableRange != null)
			{
				_optBarcodeLableRange.CheckedChanged -= value2;
			}
			_optBarcodeLableRange = value;
			if (_optBarcodeLableRange != null)
			{
				_optBarcodeLableRange.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual TextBox txtNoOfLabels
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfLabels;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			if (_txtNoOfLabels != null)
			{
				_txtNoOfLabels.KeyPress -= value2;
			}
			_txtNoOfLabels = value;
			if (_txtNoOfLabels != null)
			{
				_txtNoOfLabels.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblBarcodeLableQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarcodeLableQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBarcodeLableQty = value;
		}
	}

	internal virtual RadioButton optBarcodeLabelQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBarcodeLabelQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBarcodeLabelQty_CheckedChanged;
			if (_optBarcodeLabelQty != null)
			{
				_optBarcodeLabelQty.CheckedChanged -= value2;
			}
			_optBarcodeLabelQty = value;
			if (_optBarcodeLabelQty != null)
			{
				_optBarcodeLabelQty.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProductCombinationsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCombinationsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCombinationsCount = value;
		}
	}

	internal virtual Label lblProductSizesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductSizesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductSizesCount = value;
		}
	}

	internal virtual Button btnResetDefaultValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetDefaultValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResetDefaultValues_Click;
			if (_btnResetDefaultValues != null)
			{
				_btnResetDefaultValues.Click -= value2;
			}
			_btnResetDefaultValues = value;
			if (_btnResetDefaultValues != null)
			{
				_btnResetDefaultValues.Click += value2;
			}
		}
	}

	internal virtual Button btnSetDefaultValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSetDefaultValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSetDefaultValue_Click;
			if (_btnSetDefaultValue != null)
			{
				_btnSetDefaultValue.Click -= value2;
			}
			_btnSetDefaultValue = value;
			if (_btnSetDefaultValue != null)
			{
				_btnSetDefaultValue.Click += value2;
			}
		}
	}

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual Label lblCombinationsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCombinationsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCombinationsCount = value;
		}
	}

	internal virtual Label lblSizesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSizesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSizesCount = value;
		}
	}

	internal virtual Button btnAddCombination
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddCombination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddCombination != null)
			{
				_btnAddCombination.Click -= value2;
			}
			_btnAddCombination = value;
			if (_btnAddCombination != null)
			{
				_btnAddCombination.Click += value2;
			}
		}
	}

	internal virtual Button btnAddSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddSize != null)
			{
				_btnAddSize.Click -= value2;
			}
			_btnAddSize = value;
			if (_btnAddSize != null)
			{
				_btnAddSize.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxInvLevel = value;
		}
	}

	internal virtual TextBox txtMaximum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaximum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtMaximum != null)
			{
				_txtMaximum.KeyPress -= value2;
				_txtMaximum.GotFocus -= value3;
				_txtMaximum.LostFocus -= value4;
			}
			_txtMaximum = value;
			if (_txtMaximum != null)
			{
				_txtMaximum.KeyPress += value2;
				_txtMaximum.GotFocus += value3;
				_txtMaximum.LostFocus += value4;
			}
		}
	}

	internal virtual Label lblMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMax = value;
		}
	}

	internal virtual TextBox txtOptimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOptimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtOptimal != null)
			{
				_txtOptimal.KeyPress -= value2;
				_txtOptimal.GotFocus -= value3;
				_txtOptimal.LostFocus -= value4;
			}
			_txtOptimal = value;
			if (_txtOptimal != null)
			{
				_txtOptimal.KeyPress += value2;
				_txtOptimal.GotFocus += value3;
				_txtOptimal.LostFocus += value4;
			}
		}
	}

	internal virtual Label lblOpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpt = value;
		}
	}

	internal virtual TextBox txtMinimum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMinimum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtMinimum != null)
			{
				_txtMinimum.KeyPress -= value2;
				_txtMinimum.GotFocus -= value3;
				_txtMinimum.LostFocus -= value4;
			}
			_txtMinimum = value;
			if (_txtMinimum != null)
			{
				_txtMinimum.KeyPress += value2;
				_txtMinimum.GotFocus += value3;
				_txtMinimum.LostFocus += value4;
			}
		}
	}

	internal virtual Label lblMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMin = value;
		}
	}

	internal virtual Label lblProductIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductIndex = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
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

	internal virtual GridEX GrdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = GrdAllRecords_RowDoubleClick;
			if (_GrdAllRecords != null)
			{
				_GrdAllRecords.RowDoubleClick -= value2;
			}
			_GrdAllRecords = value;
			if (_GrdAllRecords != null)
			{
				_GrdAllRecords.RowDoubleClick += value2;
			}
		}
	}

	internal virtual Label lblProductInfo3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfo3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfo3 = value;
		}
	}

	internal virtual Button btnHelpForKeys
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpForKeys;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpForKeys_Click;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click -= value2;
			}
			_btnHelpForKeys = value;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click += value2;
			}
		}
	}

	internal virtual TabPage tabpgOpeningStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgOpeningStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgOpeningStock = value;
		}
	}

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual Label lblProductInfoOpeningStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfoOpeningStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfoOpeningStock = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlProductCode2 = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlProductCode3 = value;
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
			_Button1 = value;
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

	internal virtual GroupBox GroupBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox20 = value;
		}
	}

	internal virtual uiCtrlGridBar gridbarOpeningStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridbarOpeningStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridbarOpeningStock = value;
		}
	}

	internal virtual GridEX grdOpeningStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOpeningStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdOpeningStock_GotFocus;
			if (_grdOpeningStock != null)
			{
				_grdOpeningStock.GotFocus -= value2;
			}
			_grdOpeningStock = value;
			if (_grdOpeningStock != null)
			{
				_grdOpeningStock.GotFocus += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
		}
	}

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
		}
	}

	internal virtual ComboBox cmbOpeningShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbOpeningShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = cmbOpeningShop_Validating;
			if (_cmbOpeningShop != null)
			{
				_cmbOpeningShop.Validating -= value2;
			}
			_cmbOpeningShop = value;
			if (_cmbOpeningShop != null)
			{
				_cmbOpeningShop.Validating += value2;
			}
		}
	}

	internal virtual Label lblOpeningShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningShop = value;
		}
	}

	internal virtual Panel pnlOpeningShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlOpeningShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlOpeningShop = value;
		}
	}

	internal virtual Button btnAddLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddLineItem != null)
			{
				_btnAddLineItem.Click -= value2;
			}
			_btnAddLineItem = value;
			if (_btnAddLineItem != null)
			{
				_btnAddLineItem.Click += value2;
			}
		}
	}

	internal virtual Button btnAddTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddTemplate != null)
			{
				_btnAddTemplate.Click -= value2;
			}
			_btnAddTemplate = value;
			if (_btnAddTemplate != null)
			{
				_btnAddTemplate.Click += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual uiCtrlAddSupplier UiCtrlAddSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlAddSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlAddSupplier1 = value;
		}
	}

	internal virtual GroupBox grpSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSupplier = value;
		}
	}

	internal virtual TextBox txtNoPieces
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoPieces;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtNoPieces_KeyPress;
			if (_txtNoPieces != null)
			{
				_txtNoPieces.KeyPress -= value2;
			}
			_txtNoPieces = value;
			if (_txtNoPieces != null)
			{
				_txtNoPieces.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblNoPieces
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNoPieces;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNoPieces = value;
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
			EventHandler value2 = btnDeletePict_MouseLeave;
			EventHandler value3 = btnDeletePict_MouseHover;
			LinkLabelLinkClickedEventHandler value4 = btnDeletePict_LinkClicked;
			if (_btnDeletePict != null)
			{
				_btnDeletePict.MouseLeave -= value2;
				_btnDeletePict.MouseHover -= value3;
				_btnDeletePict.LinkClicked -= value4;
			}
			_btnDeletePict = value;
			if (_btnDeletePict != null)
			{
				_btnDeletePict.MouseLeave += value2;
				_btnDeletePict.MouseHover += value3;
				_btnDeletePict.LinkClicked += value4;
			}
		}
	}

	internal virtual Button btnAddAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddAcquireType != null)
			{
				_btnAddAcquireType.Click -= value2;
			}
			_btnAddAcquireType = value;
			if (_btnAddAcquireType != null)
			{
				_btnAddAcquireType.Click += value2;
			}
		}
	}

	internal virtual Button btnAddPurchaseType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddPurchaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddPurchaseType != null)
			{
				_btnAddPurchaseType.Click -= value2;
			}
			_btnAddPurchaseType = value;
			if (_btnAddPurchaseType != null)
			{
				_btnAddPurchaseType.Click += value2;
			}
		}
	}

	internal virtual Button btnAddManufacturedBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddManufacturedBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = AddConfigValue;
			if (_btnAddManufacturedBy != null)
			{
				_btnAddManufacturedBy.Click -= value2;
			}
			_btnAddManufacturedBy = value;
			if (_btnAddManufacturedBy != null)
			{
				_btnAddManufacturedBy.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkFloatingPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFloatingPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkFloatingPrice_CheckedChanged;
			if (_chkFloatingPrice != null)
			{
				_chkFloatingPrice.CheckedChanged -= value2;
			}
			_chkFloatingPrice = value;
			if (_chkFloatingPrice != null)
			{
				_chkFloatingPrice.CheckedChanged += value2;
			}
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

	internal virtual ComboBox cmbCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCurrency = value;
		}
	}

	internal virtual TabPage TabPgAlternateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAlternateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAlternateBarcode = value;
		}
	}

	internal virtual GroupBox GroupBox21
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox21 = value;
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

	internal virtual DateTimePicker dtpStartDateAlternateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDateAlternateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDateAlternateBarcode = value;
		}
	}

	internal virtual GroupBox GroupBox22
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox22 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
		}
	}

	internal virtual GridEX grdAlternateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAlternateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowDragEventHandler value2 = grdAlternateBarcode_RowDrag;
			ColumnActionEventHandler value3 = grdAlternateBarcode_ColumnHeaderClick;
			UpdatingCellEventHandler value4 = grdAlternateBarcode_UpdatingCell;
			ColumnActionEventHandler value5 = grdAlternateBarcode_ColumnButtonClick;
			RowActionCancelEventHandler value6 = grdAlternateBarcode_DeletingRecord;
			CancelEventHandler value7 = grdAlternateBarcode_AddingRecord;
			ColumnActionEventHandler value8 = grdAlternateBarcode_CellUpdated;
			if (_grdAlternateBarcode != null)
			{
				_grdAlternateBarcode.RowDrag -= value2;
				_grdAlternateBarcode.ColumnHeaderClick -= value3;
				_grdAlternateBarcode.UpdatingCell -= value4;
				_grdAlternateBarcode.ColumnButtonClick -= value5;
				_grdAlternateBarcode.DeletingRecord -= value6;
				_grdAlternateBarcode.AddingRecord -= value7;
				_grdAlternateBarcode.CellUpdated -= value8;
			}
			_grdAlternateBarcode = value;
			if (_grdAlternateBarcode != null)
			{
				_grdAlternateBarcode.RowDrag += value2;
				_grdAlternateBarcode.ColumnHeaderClick += value3;
				_grdAlternateBarcode.UpdatingCell += value4;
				_grdAlternateBarcode.ColumnButtonClick += value5;
				_grdAlternateBarcode.DeletingRecord += value6;
				_grdAlternateBarcode.AddingRecord += value7;
				_grdAlternateBarcode.CellUpdated += value8;
			}
		}
	}

	internal virtual Label lblProductInfo11
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfo11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfo11 = value;
		}
	}

	internal virtual TextBox txtproductnameAssemblyitem
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtproductnameAssemblyitem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtproductnameAssemblyitem = value;
		}
	}

	internal virtual Button btnDsplyAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDsplyAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDsplyAll_Click;
			if (_btnDsplyAll != null)
			{
				_btnDsplyAll.Click -= value2;
			}
			_btnDsplyAll = value;
			if (_btnDsplyAll != null)
			{
				_btnDsplyAll.Click += value2;
			}
		}
	}

	internal virtual Label lblsaletaxcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblsaletaxcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblsaletaxcode = value;
		}
	}

	internal virtual ComboBox ddlSaleTaxCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSaleTaxCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSaleTaxCode_SelectedIndexChanged;
			if (_ddlSaleTaxCode != null)
			{
				_ddlSaleTaxCode.SelectedIndexChanged -= value2;
			}
			_ddlSaleTaxCode = value;
			if (_ddlSaleTaxCode != null)
			{
				_ddlSaleTaxCode.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialogCustomTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialogCustomTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialogCustomTemp = value;
		}
	}

	internal virtual PrintDocument prntdcmntCustomTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _prntdcmntCustomTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PrintPageEventHandler value2 = prntdcmntCustomTemplate_PrintPage;
			if (_prntdcmntCustomTemplate != null)
			{
				_prntdcmntCustomTemplate.PrintPage -= value2;
			}
			_prntdcmntCustomTemplate = value;
			if (_prntdcmntCustomTemplate != null)
			{
				_prntdcmntCustomTemplate.PrintPage += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox23
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox23 = value;
		}
	}

	internal virtual TextBox txtInternalComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInternalComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInternalComments = value;
		}
	}

	internal virtual Label lblInternalComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInternalComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInternalComments = value;
		}
	}

	internal virtual Label Label56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label56 = value;
		}
	}

	internal virtual ComboBox cmbConsumptionLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbConsumptionLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbConsumptionLevel = value;
		}
	}

	internal virtual GroupBox grpConsLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpConsLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpConsLevel = value;
		}
	}

	internal virtual CheckBox chkAllowBelowCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowBelowCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowBelowCost = value;
		}
	}

	internal virtual CheckBox chkPriceChangeAllow
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPriceChangeAllow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPriceChangeAllow = value;
		}
	}

	internal virtual TextBox txtHSCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHSCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHSCode = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual TabPage TabPgPromotion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPromotion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPromotion = value;
		}
	}

	internal virtual GroupBox GroupBox24
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox24 = value;
		}
	}

	internal virtual Label lblPromotionProductInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPromotionProductInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPromotionProductInfo = value;
		}
	}

	internal virtual uiCtrlProductCode UiCtrlPromotionProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlPromotionProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlPromotionProductCode_GetProduct;
			if (_UiCtrlPromotionProductCode != null)
			{
				_UiCtrlPromotionProductCode.GetProduct -= obj;
			}
			_UiCtrlPromotionProductCode = value;
			if (_UiCtrlPromotionProductCode != null)
			{
				_UiCtrlPromotionProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual GroupBox GroupBox26
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox26 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar6
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar6 = value;
		}
	}

	internal virtual GridEX grdPromotion
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPromotion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdPromotion_ColumnButtonClick;
			if (_grdPromotion != null)
			{
				_grdPromotion.ColumnButtonClick -= value2;
			}
			_grdPromotion = value;
			if (_grdPromotion != null)
			{
				_grdPromotion.ColumnButtonClick += value2;
			}
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDate = value;
		}
	}

	internal virtual Label lblPromoEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPromoEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPromoEndDate = value;
		}
	}

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndDate = value;
		}
	}

	internal virtual Label lblPromoStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPromoStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPromoStartDate = value;
		}
	}

	internal virtual TextBox txtPromotionMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPromotionMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPromotionMessage = value;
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

	internal virtual CheckBox chkRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRFID = value;
		}
	}

	internal virtual LinkLabel LinkVendorCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkVendorCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkVendorCost_LinkClicked;
			if (_LinkVendorCost != null)
			{
				_LinkVendorCost.LinkClicked -= value2;
			}
			_LinkVendorCost = value;
			if (_LinkVendorCost != null)
			{
				_LinkVendorCost.LinkClicked += value2;
			}
		}
	}

	internal virtual Label lblFOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFOC = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual GroupBox grpVendorCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpVendorCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpVendorCost = value;
		}
	}

	internal virtual Label lblDiscountPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscountPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscountPercentage = value;
		}
	}

	internal virtual Label lblNetCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNetCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNetCost = value;
		}
	}

	internal virtual Label LblVendorCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblVendorCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblVendorCost = value;
		}
	}

	internal virtual TextBox txtNetCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetCost = value;
		}
	}

	internal virtual TextBox txtFOC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFOC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFOC = value;
		}
	}

	internal virtual TextBox txtDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscount = value;
		}
	}

	internal virtual TextBox txtDiscountPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscountPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscountPercentage = value;
		}
	}

	internal virtual TextBox txtVendorCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVendorCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVendorCost = value;
		}
	}

	internal virtual BackgroundWorker BackgroundWork_TesSystem
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWork_TesSystem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = BackgroundWork_TesSystem_DoWork;
			if (_BackgroundWork_TesSystem != null)
			{
				_BackgroundWork_TesSystem.DoWork -= value2;
			}
			_BackgroundWork_TesSystem = value;
			if (_BackgroundWork_TesSystem != null)
			{
				_BackgroundWork_TesSystem.DoWork += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnSystemConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSystemConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSystemConfig_Click;
			if (_btnSystemConfig != null)
			{
				_btnSystemConfig.Click -= value2;
			}
			_btnSystemConfig = value;
			if (_btnSystemConfig != null)
			{
				_btnSystemConfig.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSize_Click;
			if (_btnSize != null)
			{
				_btnSize.Click -= value2;
			}
			_btnSize = value;
			if (_btnSize != null)
			{
				_btnSize.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnColor_Click;
			if (_btnColor != null)
			{
				_btnColor.Click -= value2;
			}
			_btnColor = value;
			if (_btnColor != null)
			{
				_btnColor.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLineItem_Click;
			if (_btnLineItem != null)
			{
				_btnLineItem.Click -= value2;
			}
			_btnLineItem = value;
			if (_btnLineItem != null)
			{
				_btnLineItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCodeTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCodeTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCodeTemplate_Click;
			if (_btnCodeTemplate != null)
			{
				_btnCodeTemplate.Click -= value2;
			}
			_btnCodeTemplate = value;
			if (_btnCodeTemplate != null)
			{
				_btnCodeTemplate.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBarcode_Click;
			if (_btnBarcode != null)
			{
				_btnBarcode.Click -= value2;
			}
			_btnBarcode = value;
			if (_btnBarcode != null)
			{
				_btnBarcode.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSupplier_Click;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click -= value2;
			}
			_btnSupplier = value;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCostPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCostPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCostPrice_Click;
			if (_btnCostPrice != null)
			{
				_btnCostPrice.Click -= value2;
			}
			_btnCostPrice = value;
			if (_btnCostPrice != null)
			{
				_btnCostPrice.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnRetailPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRetailPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRetailPrice_Click;
			if (_btnRetailPrice != null)
			{
				_btnRetailPrice.Click -= value2;
			}
			_btnRetailPrice = value;
			if (_btnRetailPrice != null)
			{
				_btnRetailPrice.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnUpdateProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateProduct_Click;
			if (_btnUpdateProduct != null)
			{
				_btnUpdateProduct.Click -= value2;
			}
			_btnUpdateProduct = value;
			if (_btnUpdateProduct != null)
			{
				_btnUpdateProduct.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkRRP
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRRP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRRP_CheckedChanged;
			if (_chkRRP != null)
			{
				_chkRRP.CheckedChanged -= value2;
			}
			_chkRRP = value;
			if (_chkRRP != null)
			{
				_chkRRP.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtRRP
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRRP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			if (_txtRRP != null)
			{
				_txtRRP.KeyPress -= value2;
			}
			_txtRRP = value;
			if (_txtRRP != null)
			{
				_txtRRP.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblRRP
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRRP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRRP = value;
		}
	}

	internal virtual CheckBox chkWebItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWebItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkWebItem = value;
		}
	}

	internal virtual CheckBox ItemNotForDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _ItemNotForDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ItemNotForDiscount = value;
		}
	}

	internal virtual RadioButton AlternateBarcodesRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _AlternateBarcodesRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Barcodes_SelectedIndexChanged;
			if (_AlternateBarcodesRadioButton != null)
			{
				_AlternateBarcodesRadioButton.Click -= value2;
			}
			_AlternateBarcodesRadioButton = value;
			if (_AlternateBarcodesRadioButton != null)
			{
				_AlternateBarcodesRadioButton.Click += value2;
			}
		}
	}

	internal virtual RadioButton NestedBarcodesRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _NestedBarcodesRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Barcodes_SelectedIndexChanged;
			if (_NestedBarcodesRadioButton != null)
			{
				_NestedBarcodesRadioButton.Click -= value2;
			}
			_NestedBarcodesRadioButton = value;
			if (_NestedBarcodesRadioButton != null)
			{
				_NestedBarcodesRadioButton.Click += value2;
			}
		}
	}

	internal virtual Button btnChangePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChangePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChangePrice_Click;
			if (_btnChangePrice != null)
			{
				_btnChangePrice.Click -= value2;
			}
			_btnChangePrice = value;
			if (_btnChangePrice != null)
			{
				_btnChangePrice.Click += value2;
			}
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual TextBox txtWholeSalePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWholeSalePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty_KeyPress;
			EventHandler value3 = txtSalesTax_GotFocus;
			EventHandler value4 = txtSalesTax_LostFocus;
			if (_txtWholeSalePrice != null)
			{
				_txtWholeSalePrice.KeyPress -= value2;
				_txtWholeSalePrice.GotFocus -= value3;
				_txtWholeSalePrice.LostFocus -= value4;
			}
			_txtWholeSalePrice = value;
			if (_txtWholeSalePrice != null)
			{
				_txtWholeSalePrice.KeyPress += value2;
				_txtWholeSalePrice.GotFocus += value3;
				_txtWholeSalePrice.LostFocus += value4;
			}
		}
	}

	internal virtual TabPage TabAdditionalAttributes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAdditionalAttributes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAdditionalAttributes = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel2 = value;
		}
	}

	internal virtual GroupBox GroupBox27
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox27 = value;
		}
	}

	internal virtual Label lblProductVariable21
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable21 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable21
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlProductVariable21 = value;
		}
	}

	internal virtual Label lblProductVariable11
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable11 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlProductVariable11 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual ComboBox ddlProductGroup1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductGroup1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlProductGroup1 = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual ComboBox ddlSubCategory1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSubCategory1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlSubCategory1 = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual ComboBox ddlCategory1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCategory1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCategory1 = value;
		}
	}

	internal virtual GroupBox GroupBox28
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox28 = value;
		}
	}

	internal virtual Label lblProductVariable31
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable31 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable31
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlProductVariable31 = value;
		}
	}

	internal virtual Label lblProductVariable51
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable51 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable51
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlProductVariable51 = value;
		}
	}

	internal virtual Label lblProductVariable41
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable41 = value;
		}
	}

	internal virtual ComboBox ddlProductVariable41
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlProductVariable41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlProductVariable41 = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual ComboBox ddlCalSeason1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCalSeason1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCalSeason1 = value;
		}
	}

	internal virtual GroupBox GroupBox29
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox29 = value;
		}
	}

	internal virtual ComboBox ddlSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlSupplier1 = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual GroupBox GroupBox30
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox30 = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual ComboBox ddlManufacturer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlManufacturer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlManufacturer1 = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual ComboBox ddlPurchaseType1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlPurchaseType1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlPurchaseType1 = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual ComboBox ddlAcquireType1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAcquireType1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAcquireType1 = value;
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

	internal virtual ComboBox ddlAttribute15
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute15 = value;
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

	internal virtual ComboBox ddlAttribute14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute14 = value;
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

	internal virtual ComboBox ddlAttribute13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute13 = value;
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

	internal virtual ComboBox ddlAttribute12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute12 = value;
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

	internal virtual ComboBox ddlAttribute11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute11 = value;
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

	internal virtual ComboBox ddlAttribute10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute10 = value;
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

	internal virtual ComboBox ddlAttribute9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute9 = value;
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

	internal virtual ComboBox ddlAttribute8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute8 = value;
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

	internal virtual ComboBox ddlAttribute7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute7 = value;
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

	internal virtual ComboBox ddlAttribute6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute6 = value;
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

	internal virtual ComboBox ddlAttribute5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute5 = value;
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

	internal virtual ComboBox ddlAttribute4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute4 = value;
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

	internal virtual ComboBox ddlAttribute3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute3 = value;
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

	internal virtual ComboBox ddlAttribute2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute2 = value;
		}
	}

	internal virtual Label lblAttribute1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAttribute1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAttribute1 = value;
		}
	}

	internal virtual ComboBox ddlAttribute1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute1 = value;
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

	internal virtual ComboBox ddlAttribute30
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute30 = value;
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

	internal virtual ComboBox ddlAttribute29
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute29 = value;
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

	internal virtual ComboBox ddlAttribute28
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute28 = value;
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

	internal virtual ComboBox ddlAttribute27
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute27 = value;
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

	internal virtual ComboBox ddlAttribute26
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute26 = value;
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

	internal virtual ComboBox ddlAttribute25
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute25 = value;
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

	internal virtual ComboBox ddlAttribute24
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute24 = value;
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

	internal virtual ComboBox ddlAttribute23
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute23 = value;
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

	internal virtual ComboBox ddlAttribute22
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute22 = value;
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

	internal virtual ComboBox ddlAttribute21
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute21 = value;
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

	internal virtual ComboBox ddlAttribute20
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute20 = value;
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

	internal virtual ComboBox ddlAttribute19
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute19 = value;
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

	internal virtual ComboBox ddlAttribute18
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute18 = value;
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

	internal virtual ComboBox ddlAttribute17
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute17 = value;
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

	internal virtual ComboBox ddlAttribute16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAttribute16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAttribute16 = value;
		}
	}

	internal virtual Label lblProductInfoAttributes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductInfoAttributes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductInfoAttributes = value;
		}
	}

	public frmDefProduct()
	{
		base.FormClosing += frmDefProduct_FormClosing;
		base.Shown += frmDefProduct_Shown;
		base.Activated += frmDefProduct_Activated;
		base.Resize += frmDefProduct_Resize;
		base.Load += frmDefProduct_Load;
		base.KeyDown += frmDefProduct_KeyDown;
		__ENCAddToList(this);
		blnExistingProductLoaded = false;
		objProductBarcode = new ProductBarcode();
		strDeleteSizeIds = "";
		strDeleteCombinationIds = "";
		mblnClearProductCodeOnNewMode = true;
		dtAssembly = new DataTable();
		modeFlag = false;
		blnManualSelectionFromLineItem = true;
		strImageFileName = "";
		DiscRound = 2;
		CheckDelePic = false;
		strAlternateBarcodeIds = "";
		strDeletedAlternateBarcodeIds = "";
		strProductItemIds = "";
		lstQty = new List<int>();
		objBCPrint = new BarcodePrinting();
		dtProductHelp = new DataTable();
		ObjPromotion = new ProductPromotion();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDefProduct));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout6 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabProduct = new System.Windows.Forms.TabControl();
		this.TabPgProduct = new System.Windows.Forms.TabPage();
		this.grpVendorCost = new System.Windows.Forms.GroupBox();
		this.txtNetCost = new System.Windows.Forms.TextBox();
		this.txtFOC = new System.Windows.Forms.TextBox();
		this.txtDiscount = new System.Windows.Forms.TextBox();
		this.txtDiscountPercentage = new System.Windows.Forms.TextBox();
		this.txtVendorCost = new System.Windows.Forms.TextBox();
		this.lblDiscountPercentage = new System.Windows.Forms.Label();
		this.lblFOC = new System.Windows.Forms.Label();
		this.lblNetCost = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.LblVendorCost = new System.Windows.Forms.Label();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnAddProdVar2 = new System.Windows.Forms.Button();
		this.btnAddProdVar1 = new System.Windows.Forms.Button();
		this.btnAddProdGroup = new System.Windows.Forms.Button();
		this.btnAddSubCategory = new System.Windows.Forms.Button();
		this.btnAddCategory = new System.Windows.Forms.Button();
		this.lblProductVariable2 = new System.Windows.Forms.Label();
		this.ddlProductVariable2 = new System.Windows.Forms.ComboBox();
		this.lblProductVariable1 = new System.Windows.Forms.Label();
		this.ddlProductVariable1 = new System.Windows.Forms.ComboBox();
		this.lblProductGroup = new System.Windows.Forms.Label();
		this.ddlProductGroup = new System.Windows.Forms.ComboBox();
		this.lblSubCategory = new System.Windows.Forms.Label();
		this.ddlSubCategory = new System.Windows.Forms.ComboBox();
		this.lblCategory = new System.Windows.Forms.Label();
		this.ddlCategory = new System.Windows.Forms.ComboBox();
		this.grpInvoiceOptions = new System.Windows.Forms.GroupBox();
		this.btnAddProdVar3 = new System.Windows.Forms.Button();
		this.btnAddProdVar5 = new System.Windows.Forms.Button();
		this.btnAddProdVar4 = new System.Windows.Forms.Button();
		this.btnAddCalSeason = new System.Windows.Forms.Button();
		this.lblProductVariable3 = new System.Windows.Forms.Label();
		this.ddlProductVariable3 = new System.Windows.Forms.ComboBox();
		this.lblProductVariable5 = new System.Windows.Forms.Label();
		this.ddlProductVariable5 = new System.Windows.Forms.ComboBox();
		this.lblProductVariable4 = new System.Windows.Forms.Label();
		this.ddlProductVariable4 = new System.Windows.Forms.ComboBox();
		this.lblCalendarSeason = new System.Windows.Forms.Label();
		this.ddlCalSeason = new System.Windows.Forms.ComboBox();
		this.grpSupplier = new System.Windows.Forms.GroupBox();
		this.UiCtrlAddSupplier1 = new Candela.uiCtrlAddSupplier();
		this.ddlSupplier = new System.Windows.Forms.ComboBox();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnAddManufacturedBy = new System.Windows.Forms.Button();
		this.btnAddPurchaseType = new System.Windows.Forms.Button();
		this.btnAddAcquireType = new System.Windows.Forms.Button();
		this.lblManufacturer = new System.Windows.Forms.Label();
		this.ddlManufacturer = new System.Windows.Forms.ComboBox();
		this.lblPurchaseType = new System.Windows.Forms.Label();
		this.ddlPurchaseType = new System.Windows.Forms.ComboBox();
		this.lblAcquireType = new System.Windows.Forms.Label();
		this.ddlAcquireType = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtPurConFactor = new System.Windows.Forms.TextBox();
		this.lblPOConversionFactor = new System.Windows.Forms.Label();
		this.lblPOConversionUnit = new System.Windows.Forms.Label();
		this.ddlPurConUnit = new System.Windows.Forms.ComboBox();
		this.GroupBox23 = new System.Windows.Forms.GroupBox();
		this.lblsaletaxcode = new System.Windows.Forms.Label();
		this.ddlSaleTaxCode = new System.Windows.Forms.ComboBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtSalesTax = new System.Windows.Forms.TextBox();
		this.lblSaleTaxRate = new System.Windows.Forms.Label();
		this.optSTatPurchasePrice = new System.Windows.Forms.RadioButton();
		this.optSTatRetailPrice = new System.Windows.Forms.RadioButton();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtVAT = new System.Windows.Forms.TextBox();
		this.lblVAT = new System.Windows.Forms.Label();
		this.optVATValue = new System.Windows.Forms.RadioButton();
		this.optVATPercentage = new System.Windows.Forms.RadioButton();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtAvgCost = new System.Windows.Forms.TextBox();
		this.lblAverageCost = new System.Windows.Forms.Label();
		this.optPercentageCost = new System.Windows.Forms.RadioButton();
		this.optFixedCost = new System.Windows.Forms.RadioButton();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtWholeSalePrice = new System.Windows.Forms.TextBox();
		this.btnChangePrice = new System.Windows.Forms.Button();
		this.txtNoPieces = new System.Windows.Forms.TextBox();
		this.lblNoPieces = new System.Windows.Forms.Label();
		this.lblPriceDate = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.lblOpeningQty = new System.Windows.Forms.Label();
		this.txtPrice = new System.Windows.Forms.TextBox();
		this.lblPrice = new System.Windows.Forms.Label();
		this.dtOpeningDate = new System.Windows.Forms.DateTimePicker();
		this.grpOwnership = new System.Windows.Forms.GroupBox();
		this.LinkVendorCost = new System.Windows.Forms.LinkLabel();
		this.Label11 = new System.Windows.Forms.Label();
		this.optDesigned = new System.Windows.Forms.RadioButton();
		this.optBasic = new System.Windows.Forms.RadioButton();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.ItemNotForDiscount = new System.Windows.Forms.CheckBox();
		this.chkWebItem = new System.Windows.Forms.CheckBox();
		this.chkPriceChangeAllow = new System.Windows.Forms.CheckBox();
		this.chkAllowBelowCost = new System.Windows.Forms.CheckBox();
		this.chkSetDefault = new System.Windows.Forms.CheckBox();
		this.cmbCurrency = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.chkFloatingPrice = new System.Windows.Forms.CheckBox();
		this.chkNoBarcodePrint = new System.Windows.Forms.CheckBox();
		this.chkUserPrice = new System.Windows.Forms.CheckBox();
		this.chkSetDefaultSizeColor = new System.Windows.Forms.CheckBox();
		this.grpMisc = new System.Windows.Forms.GroupBox();
		this.chkRFID = new System.Windows.Forms.CheckBox();
		this.txtInternalComments = new System.Windows.Forms.TextBox();
		this.lblInternalComments = new System.Windows.Forms.Label();
		this.lblProductIndex = new System.Windows.Forms.Label();
		this.lblTechnicalDetail = new System.Windows.Forms.Label();
		this.lblProductCreationDate = new System.Windows.Forms.Label();
		this.dtCreationDate = new System.Windows.Forms.DateTimePicker();
		this.chkActiveProduct = new System.Windows.Forms.CheckBox();
		this.txtTechDetails = new System.Windows.Forms.TextBox();
		this.grpSizeColor = new System.Windows.Forms.GroupBox();
		this.pnlProductCodeOnly = new System.Windows.Forms.Panel();
		this.grpBoxInvLevel = new System.Windows.Forms.GroupBox();
		this.txtMaximum = new System.Windows.Forms.TextBox();
		this.lblMax = new System.Windows.Forms.Label();
		this.txtOptimal = new System.Windows.Forms.TextBox();
		this.lblOpt = new System.Windows.Forms.Label();
		this.txtMinimum = new System.Windows.Forms.TextBox();
		this.lblMin = new System.Windows.Forms.Label();
		this.lblCombinationsCount = new System.Windows.Forms.Label();
		this.lblSizesCount = new System.Windows.Forms.Label();
		this.btnAddCombination = new System.Windows.Forms.Button();
		this.grdCombinations = new Janus.Windows.GridEX.GridEX();
		this.btnAllSizes = new System.Windows.Forms.Button();
		this.btnAddSize = new System.Windows.Forms.Button();
		this.btnInvertSizes = new System.Windows.Forms.Button();
		this.grdSizes = new Janus.Windows.GridEX.GridEX();
		this.btntAllCombinations = new System.Windows.Forms.Button();
		this.btnInvertCombinations = new System.Windows.Forms.Button();
		this.lblColorList = new System.Windows.Forms.Label();
		this.lblSizeList = new System.Windows.Forms.Label();
		this.grpShopDefinition = new System.Windows.Forms.GroupBox();
		this.txtHSCode = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnDeletePict = new System.Windows.Forms.LinkLabel();
		this.btnAddTemplate = new System.Windows.Forms.Button();
		this.btnAddLineItem = new System.Windows.Forms.Button();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.btnSetDefaultValue = new System.Windows.Forms.Button();
		this.btnResetDefaultValues = new System.Windows.Forms.Button();
		this.btnProductPicture = new System.Windows.Forms.Button();
		this.pbProductImage = new System.Windows.Forms.PictureBox();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.ddlLineItem = new System.Windows.Forms.ComboBox();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.txtVendorCode = new System.Windows.Forms.TextBox();
		this.lblVendorCode = new System.Windows.Forms.Label();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblProductName = new System.Windows.Forms.Label();
		this.TabPgProductPrice = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdProductPrice = new Janus.Windows.GridEX.GridEX();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.lblProductCombinationsCount = new System.Windows.Forms.Label();
		this.lblProductSizesCount = new System.Windows.Forms.Label();
		this.lblProductCombinbations = new System.Windows.Forms.Label();
		this.btnAllProductCombinatons = new System.Windows.Forms.Button();
		this.btnInvertProductCombinations = new System.Windows.Forms.Button();
		this.grdProductCombinations = new Janus.Windows.GridEX.GridEX();
		this.lblProductSizes = new System.Windows.Forms.Label();
		this.btnAllProductSizes = new System.Windows.Forms.Button();
		this.btnInvertProductSizes = new System.Windows.Forms.Button();
		this.grdProductSizes = new Janus.Windows.GridEX.GridEX();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtRRP = new System.Windows.Forms.TextBox();
		this.lblRRP = new System.Windows.Forms.Label();
		this.chkRRP = new System.Windows.Forms.CheckBox();
		this.chkShowHistory = new System.Windows.Forms.CheckBox();
		this.btnViewPriceList = new System.Windows.Forms.Button();
		this.lblNewPriceDate = new System.Windows.Forms.Label();
		this.txtProductPrice = new System.Windows.Forms.TextBox();
		this.lblNewPrice = new System.Windows.Forms.Label();
		this.dtPriceStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblProductInfo1 = new System.Windows.Forms.Label();
		this.pnlPriceSizeColor = new System.Windows.Forms.Panel();
		this.TabPgBarcodeLabels = new System.Windows.Forms.TabPage();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.lblBarcodeCombinitions = new System.Windows.Forms.Label();
		this.grpBarcodePrintOptions = new System.Windows.Forms.GroupBox();
		this.btnGenerateBarcode = new System.Windows.Forms.Button();
		this.chkBarcodePrintPreview = new System.Windows.Forms.CheckBox();
		this.txtNoOfCopies = new System.Windows.Forms.TextBox();
		this.lblBarcodeNoOfCopies = new System.Windows.Forms.Label();
		this.grdBarcodeCombinitions = new Janus.Windows.GridEX.GridEX();
		this.lblBarcodeSizes = new System.Windows.Forms.Label();
		this.grdBarcodeSizes = new Janus.Windows.GridEX.GridEX();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.optBarcodeLableRange = new System.Windows.Forms.RadioButton();
		this.pbBarcodeImage = new System.Windows.Forms.PictureBox();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.txtNoOfLabels = new System.Windows.Forms.TextBox();
		this.optBarcodeLabelQty = new System.Windows.Forms.RadioButton();
		this.lblBarcodeLableQty = new System.Windows.Forms.Label();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.lblTotalRows = new System.Windows.Forms.Label();
		this.txtRowTo = new System.Windows.Forms.TextBox();
		this.lblRowTo = new System.Windows.Forms.Label();
		this.txtRowFrom = new System.Windows.Forms.TextBox();
		this.lblRowFrom = new System.Windows.Forms.Label();
		this.lblProductInfo2 = new System.Windows.Forms.Label();
		this.pnlBarcodeSizeColor = new System.Windows.Forms.Panel();
		this.TabPgAssembly = new System.Windows.Forms.TabPage();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdAssembly = new Janus.Windows.GridEX.GridEX();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grpConsLevel = new System.Windows.Forms.GroupBox();
		this.Label56 = new System.Windows.Forms.Label();
		this.cmbConsumptionLevel = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtAssemblyProduct = new Candela.uiCtrlProductCode();
		this.lblProductInfoAssembly = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.txtproductnameAssemblyitem = new System.Windows.Forms.TextBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.btnAddAssemblyInGrid = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAssemblyQty = new System.Windows.Forms.TextBox();
		this.tabpgOpeningStock = new System.Windows.Forms.TabPage();
		this.GroupBox20 = new System.Windows.Forms.GroupBox();
		this.gridbarOpeningStock = new Candela.uiCtrlGridBar();
		this.grdOpeningStock = new Janus.Windows.GridEX.GridEX();
		this.pnlOpeningShop = new System.Windows.Forms.Panel();
		this.cmbOpeningShop = new System.Windows.Forms.ComboBox();
		this.lblOpeningShop = new System.Windows.Forms.Label();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.lblProductInfoOpeningStock = new System.Windows.Forms.Label();
		this.TabPgAllProducts = new System.Windows.Forms.TabPage();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GrdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.lblProductInfo3 = new System.Windows.Forms.Label();
		this.TabPgPromotion = new System.Windows.Forms.TabPage();
		this.GroupBox26 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar6 = new Candela.uiCtrlGridBar();
		this.grdPromotion = new Janus.Windows.GridEX.GridEX();
		this.GroupBox24 = new System.Windows.Forms.GroupBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.txtPromotionMessage = new System.Windows.Forms.TextBox();
		this.UiCtrlPromotionProductCode = new Candela.uiCtrlProductCode();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblPromoEndDate = new System.Windows.Forms.Label();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblPromoStartDate = new System.Windows.Forms.Label();
		this.lblPromotionProductInfo = new System.Windows.Forms.Label();
		this.TabPgAlternateBarcode = new System.Windows.Forms.TabPage();
		this.AlternateBarcodesRadioButton = new System.Windows.Forms.RadioButton();
		this.NestedBarcodesRadioButton = new System.Windows.Forms.RadioButton();
		this.GroupBox21 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.dtpStartDateAlternateBarcode = new System.Windows.Forms.DateTimePicker();
		this.GroupBox22 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.grdAlternateBarcode = new Janus.Windows.GridEX.GridEX();
		this.lblProductInfo11 = new System.Windows.Forms.Label();
		this.TabAdditionalAttributes = new System.Windows.Forms.TabPage();
		this.lblProductInfoAttributes = new System.Windows.Forms.Label();
		this.lblAttribute30 = new System.Windows.Forms.Label();
		this.ddlAttribute30 = new System.Windows.Forms.ComboBox();
		this.lblAttribute29 = new System.Windows.Forms.Label();
		this.ddlAttribute29 = new System.Windows.Forms.ComboBox();
		this.lblAttribute28 = new System.Windows.Forms.Label();
		this.ddlAttribute28 = new System.Windows.Forms.ComboBox();
		this.lblAttribute27 = new System.Windows.Forms.Label();
		this.ddlAttribute27 = new System.Windows.Forms.ComboBox();
		this.lblAttribute26 = new System.Windows.Forms.Label();
		this.ddlAttribute26 = new System.Windows.Forms.ComboBox();
		this.lblAttribute25 = new System.Windows.Forms.Label();
		this.ddlAttribute25 = new System.Windows.Forms.ComboBox();
		this.lblAttribute24 = new System.Windows.Forms.Label();
		this.ddlAttribute24 = new System.Windows.Forms.ComboBox();
		this.lblAttribute23 = new System.Windows.Forms.Label();
		this.ddlAttribute23 = new System.Windows.Forms.ComboBox();
		this.lblAttribute22 = new System.Windows.Forms.Label();
		this.ddlAttribute22 = new System.Windows.Forms.ComboBox();
		this.lblAttribute21 = new System.Windows.Forms.Label();
		this.ddlAttribute21 = new System.Windows.Forms.ComboBox();
		this.lblAttribute20 = new System.Windows.Forms.Label();
		this.ddlAttribute20 = new System.Windows.Forms.ComboBox();
		this.lblAttribute19 = new System.Windows.Forms.Label();
		this.ddlAttribute19 = new System.Windows.Forms.ComboBox();
		this.lblAttribute18 = new System.Windows.Forms.Label();
		this.ddlAttribute18 = new System.Windows.Forms.ComboBox();
		this.lblAttribute17 = new System.Windows.Forms.Label();
		this.ddlAttribute17 = new System.Windows.Forms.ComboBox();
		this.lblAttribute16 = new System.Windows.Forms.Label();
		this.ddlAttribute16 = new System.Windows.Forms.ComboBox();
		this.lblAttribute15 = new System.Windows.Forms.Label();
		this.ddlAttribute15 = new System.Windows.Forms.ComboBox();
		this.lblAttribute14 = new System.Windows.Forms.Label();
		this.ddlAttribute14 = new System.Windows.Forms.ComboBox();
		this.lblAttribute13 = new System.Windows.Forms.Label();
		this.ddlAttribute13 = new System.Windows.Forms.ComboBox();
		this.lblAttribute12 = new System.Windows.Forms.Label();
		this.ddlAttribute12 = new System.Windows.Forms.ComboBox();
		this.lblAttribute11 = new System.Windows.Forms.Label();
		this.ddlAttribute11 = new System.Windows.Forms.ComboBox();
		this.lblAttribute10 = new System.Windows.Forms.Label();
		this.ddlAttribute10 = new System.Windows.Forms.ComboBox();
		this.lblAttribute9 = new System.Windows.Forms.Label();
		this.ddlAttribute9 = new System.Windows.Forms.ComboBox();
		this.lblAttribute8 = new System.Windows.Forms.Label();
		this.ddlAttribute8 = new System.Windows.Forms.ComboBox();
		this.lblAttribute7 = new System.Windows.Forms.Label();
		this.ddlAttribute7 = new System.Windows.Forms.ComboBox();
		this.lblAttribute6 = new System.Windows.Forms.Label();
		this.ddlAttribute6 = new System.Windows.Forms.ComboBox();
		this.lblAttribute5 = new System.Windows.Forms.Label();
		this.ddlAttribute5 = new System.Windows.Forms.ComboBox();
		this.lblAttribute4 = new System.Windows.Forms.Label();
		this.ddlAttribute4 = new System.Windows.Forms.ComboBox();
		this.lblAttribute3 = new System.Windows.Forms.Label();
		this.ddlAttribute3 = new System.Windows.Forms.ComboBox();
		this.lblAttribute2 = new System.Windows.Forms.Label();
		this.ddlAttribute2 = new System.Windows.Forms.ComboBox();
		this.lblAttribute1 = new System.Windows.Forms.Label();
		this.ddlAttribute1 = new System.Windows.Forms.ComboBox();
		this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
		this.GroupBox27 = new System.Windows.Forms.GroupBox();
		this.lblProductVariable21 = new System.Windows.Forms.Label();
		this.ddlProductVariable21 = new System.Windows.Forms.ComboBox();
		this.lblProductVariable11 = new System.Windows.Forms.Label();
		this.ddlProductVariable11 = new System.Windows.Forms.ComboBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.ddlProductGroup1 = new System.Windows.Forms.ComboBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.ddlSubCategory1 = new System.Windows.Forms.ComboBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.ddlCategory1 = new System.Windows.Forms.ComboBox();
		this.GroupBox28 = new System.Windows.Forms.GroupBox();
		this.lblProductVariable31 = new System.Windows.Forms.Label();
		this.ddlProductVariable31 = new System.Windows.Forms.ComboBox();
		this.lblProductVariable51 = new System.Windows.Forms.Label();
		this.ddlProductVariable51 = new System.Windows.Forms.ComboBox();
		this.lblProductVariable41 = new System.Windows.Forms.Label();
		this.ddlProductVariable41 = new System.Windows.Forms.ComboBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.ddlCalSeason1 = new System.Windows.Forms.ComboBox();
		this.GroupBox29 = new System.Windows.Forms.GroupBox();
		this.ddlSupplier1 = new System.Windows.Forms.ComboBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.GroupBox30 = new System.Windows.Forms.GroupBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.ddlManufacturer1 = new System.Windows.Forms.ComboBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.ddlPurchaseType1 = new System.Windows.Forms.ComboBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.ddlAcquireType1 = new System.Windows.Forms.ComboBox();
		this.btnHelpForKeys = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSystemConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.btnLineItem = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSize = new System.Windows.Forms.ToolStripMenuItem();
		this.btnColor = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCodeTemplate = new System.Windows.Forms.ToolStripMenuItem();
		this.btnBarcode = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCostPrice = new System.Windows.Forms.ToolStripMenuItem();
		this.btnRetailPrice = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUpdateProduct = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDsplyAll = new System.Windows.Forms.Button();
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
		this.browseImage = new System.Windows.Forms.OpenFileDialog();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.UiCtrlProductCode3 = new Candela.uiCtrlProductCode();
		this.Button1 = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.PrintPreviewDialogCustomTemp = new System.Windows.Forms.PrintPreviewDialog();
		this.prntdcmntCustomTemplate = new System.Drawing.Printing.PrintDocument();
		this.BackgroundWork_TesSystem = new System.ComponentModel.BackgroundWorker();
		this.UiCtrlProductCode2 = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.TabProduct.SuspendLayout();
		this.TabPgProduct.SuspendLayout();
		this.grpVendorCost.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpInvoiceOptions.SuspendLayout();
		this.grpSupplier.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox23.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.grpOwnership.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.grpMisc.SuspendLayout();
		this.grpSizeColor.SuspendLayout();
		this.pnlProductCodeOnly.SuspendLayout();
		this.grpBoxInvLevel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCombinations).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdSizes).BeginInit();
		this.grpShopDefinition.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbProductImage).BeginInit();
		this.TabPgProductPrice.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductPrice).BeginInit();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductCombinations).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdProductSizes).BeginInit();
		this.GroupBox9.SuspendLayout();
		this.TabPgBarcodeLabels.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.grpBarcodePrintOptions.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdBarcodeCombinitions).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdBarcodeSizes).BeginInit();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbBarcodeImage).BeginInit();
		this.GroupBox16.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.TabPgAssembly.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAssembly).BeginInit();
		this.GroupBox17.SuspendLayout();
		this.grpConsLevel.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.tabpgOpeningStock.SuspendLayout();
		this.GroupBox20.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOpeningStock).BeginInit();
		this.pnlOpeningShop.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.TabPgAllProducts.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdAllRecords).BeginInit();
		this.TabPgPromotion.SuspendLayout();
		this.GroupBox26.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPromotion).BeginInit();
		this.GroupBox24.SuspendLayout();
		this.TabPgAlternateBarcode.SuspendLayout();
		this.GroupBox21.SuspendLayout();
		this.GroupBox22.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAlternateBarcode).BeginInit();
		this.TabAdditionalAttributes.SuspendLayout();
		this.FlowLayoutPanel2.SuspendLayout();
		this.GroupBox27.SuspendLayout();
		this.GroupBox28.SuspendLayout();
		this.GroupBox29.SuspendLayout();
		this.GroupBox30.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.Panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.SuspendLayout();
		this.TabProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabProduct.Controls.Add(this.TabPgProduct);
		this.TabProduct.Controls.Add(this.TabPgProductPrice);
		this.TabProduct.Controls.Add(this.TabPgBarcodeLabels);
		this.TabProduct.Controls.Add(this.TabPgAssembly);
		this.TabProduct.Controls.Add(this.tabpgOpeningStock);
		this.TabProduct.Controls.Add(this.TabPgAllProducts);
		this.TabProduct.Controls.Add(this.TabPgPromotion);
		this.TabProduct.Controls.Add(this.TabPgAlternateBarcode);
		this.TabProduct.Controls.Add(this.TabAdditionalAttributes);
		System.Windows.Forms.TabControl tabProduct = this.TabProduct;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabProduct.Location = location;
		System.Windows.Forms.TabControl tabProduct2 = this.TabProduct;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabProduct2.Margin = margin;
		this.TabProduct.Name = "TabProduct";
		System.Windows.Forms.TabControl tabProduct3 = this.TabProduct;
		location = new System.Drawing.Point(0, 0);
		tabProduct3.Padding = location;
		this.TabProduct.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProduct4 = this.TabProduct;
		System.Drawing.Size size = new System.Drawing.Size(1028, 557);
		tabProduct4.Size = size;
		this.TabProduct.TabIndex = 0;
		this.TabPgProduct.Controls.Add(this.grpVendorCost);
		this.TabPgProduct.Controls.Add(this.FlowLayoutPanel1);
		this.TabPgProduct.Controls.Add(this.grpOwnership);
		this.TabPgProduct.Controls.Add(this.GroupBox14);
		this.TabPgProduct.Controls.Add(this.grpMisc);
		this.TabPgProduct.Controls.Add(this.grpSizeColor);
		this.TabPgProduct.Controls.Add(this.grpShopDefinition);
		System.Windows.Forms.TabPage tabPgProduct = this.TabPgProduct;
		location = new System.Drawing.Point(4, 22);
		tabPgProduct.Location = location;
		this.TabPgProduct.Name = "TabPgProduct";
		System.Windows.Forms.TabPage tabPgProduct2 = this.TabPgProduct;
		margin = new System.Windows.Forms.Padding(3);
		tabPgProduct2.Padding = margin;
		System.Windows.Forms.TabPage tabPgProduct3 = this.TabPgProduct;
		size = new System.Drawing.Size(1020, 531);
		tabPgProduct3.Size = size;
		this.TabPgProduct.TabIndex = 0;
		this.TabPgProduct.Text = "Product Definition";
		this.TabPgProduct.UseVisualStyleBackColor = true;
		this.grpVendorCost.Controls.Add(this.txtNetCost);
		this.grpVendorCost.Controls.Add(this.txtFOC);
		this.grpVendorCost.Controls.Add(this.txtDiscount);
		this.grpVendorCost.Controls.Add(this.txtDiscountPercentage);
		this.grpVendorCost.Controls.Add(this.txtVendorCost);
		this.grpVendorCost.Controls.Add(this.lblDiscountPercentage);
		this.grpVendorCost.Controls.Add(this.lblFOC);
		this.grpVendorCost.Controls.Add(this.lblNetCost);
		this.grpVendorCost.Controls.Add(this.Label17);
		this.grpVendorCost.Controls.Add(this.LblVendorCost);
		System.Windows.Forms.GroupBox groupBox = this.grpVendorCost;
		location = new System.Drawing.Point(577, 159);
		groupBox.Location = location;
		this.grpVendorCost.Name = "grpVendorCost";
		System.Windows.Forms.GroupBox groupBox2 = this.grpVendorCost;
		size = new System.Drawing.Size(433, 266);
		groupBox2.Size = size;
		this.grpVendorCost.TabIndex = 2;
		this.grpVendorCost.TabStop = false;
		this.grpVendorCost.Text = "Vendor Cost Information";
		this.txtNetCost.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtNetCost;
		location = new System.Drawing.Point(118, 156);
		textBox.Location = location;
		this.txtNetCost.MaxLength = 10;
		this.txtNetCost.Name = "txtNetCost";
		System.Windows.Forms.TextBox textBox2 = this.txtNetCost;
		size = new System.Drawing.Size(120, 20);
		textBox2.Size = size;
		this.txtNetCost.TabIndex = 15;
		this.txtNetCost.Tag = "";
		this.txtNetCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtFOC.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtFOC;
		location = new System.Drawing.Point(118, 123);
		textBox3.Location = location;
		this.txtFOC.MaxLength = 10;
		this.txtFOC.Name = "txtFOC";
		System.Windows.Forms.TextBox textBox4 = this.txtFOC;
		size = new System.Drawing.Size(120, 20);
		textBox4.Size = size;
		this.txtFOC.TabIndex = 14;
		this.txtFOC.Tag = "";
		this.txtFOC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDiscount.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtDiscount;
		location = new System.Drawing.Point(118, 88);
		textBox5.Location = location;
		this.txtDiscount.MaxLength = 10;
		this.txtDiscount.Name = "txtDiscount";
		System.Windows.Forms.TextBox textBox6 = this.txtDiscount;
		size = new System.Drawing.Size(120, 20);
		textBox6.Size = size;
		this.txtDiscount.TabIndex = 13;
		this.txtDiscount.Tag = "";
		this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDiscountPercentage.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtDiscountPercentage;
		location = new System.Drawing.Point(118, 54);
		textBox7.Location = location;
		this.txtDiscountPercentage.MaxLength = 10;
		this.txtDiscountPercentage.Name = "txtDiscountPercentage";
		System.Windows.Forms.TextBox textBox8 = this.txtDiscountPercentage;
		size = new System.Drawing.Size(120, 20);
		textBox8.Size = size;
		this.txtDiscountPercentage.TabIndex = 12;
		this.txtDiscountPercentage.Tag = "";
		this.txtDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtVendorCost.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtVendorCost;
		location = new System.Drawing.Point(118, 21);
		textBox9.Location = location;
		this.txtVendorCost.MaxLength = 10;
		this.txtVendorCost.Name = "txtVendorCost";
		System.Windows.Forms.TextBox textBox10 = this.txtVendorCost;
		size = new System.Drawing.Size(120, 20);
		textBox10.Size = size;
		this.txtVendorCost.TabIndex = 11;
		this.txtVendorCost.Tag = "";
		this.txtVendorCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label = this.lblDiscountPercentage;
		location = new System.Drawing.Point(6, 58);
		label.Location = location;
		this.lblDiscountPercentage.Name = "lblDiscountPercentage";
		System.Windows.Forms.Label label2 = this.lblDiscountPercentage;
		size = new System.Drawing.Size(89, 15);
		label2.Size = size;
		this.lblDiscountPercentage.TabIndex = 8;
		this.lblDiscountPercentage.Text = "Discount %";
		System.Windows.Forms.Label label3 = this.lblFOC;
		location = new System.Drawing.Point(6, 123);
		label3.Location = location;
		this.lblFOC.Name = "lblFOC";
		System.Windows.Forms.Label label4 = this.lblFOC;
		size = new System.Drawing.Size(89, 15);
		label4.Size = size;
		this.lblFOC.TabIndex = 10;
		this.lblFOC.Text = "FOC";
		System.Windows.Forms.Label label5 = this.lblNetCost;
		location = new System.Drawing.Point(7, 159);
		label5.Location = location;
		this.lblNetCost.Name = "lblNetCost";
		System.Windows.Forms.Label label6 = this.lblNetCost;
		size = new System.Drawing.Size(89, 15);
		label6.Size = size;
		this.lblNetCost.TabIndex = 7;
		this.lblNetCost.Text = "Net Cost";
		System.Windows.Forms.Label label7 = this.Label17;
		location = new System.Drawing.Point(6, 92);
		label7.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label8 = this.Label17;
		size = new System.Drawing.Size(89, 15);
		label8.Size = size;
		this.Label17.TabIndex = 9;
		this.Label17.Text = "Discount Value";
		System.Windows.Forms.Label lblVendorCost = this.LblVendorCost;
		location = new System.Drawing.Point(6, 26);
		lblVendorCost.Location = location;
		this.LblVendorCost.Name = "LblVendorCost";
		System.Windows.Forms.Label lblVendorCost2 = this.LblVendorCost;
		size = new System.Drawing.Size(89, 15);
		lblVendorCost2.Size = size;
		this.LblVendorCost.TabIndex = 6;
		this.LblVendorCost.Text = "Vendor Cost";
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox1);
		this.FlowLayoutPanel1.Controls.Add(this.grpInvoiceOptions);
		this.FlowLayoutPanel1.Controls.Add(this.grpSupplier);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox2);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox3);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox23);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox4);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox5);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox6);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox13);
		this.FlowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(9, 120);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(565, 399);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 1;
		this.GroupBox1.Controls.Add(this.btnAddProdVar2);
		this.GroupBox1.Controls.Add(this.btnAddProdVar1);
		this.GroupBox1.Controls.Add(this.btnAddProdGroup);
		this.GroupBox1.Controls.Add(this.btnAddSubCategory);
		this.GroupBox1.Controls.Add(this.btnAddCategory);
		this.GroupBox1.Controls.Add(this.lblProductVariable2);
		this.GroupBox1.Controls.Add(this.ddlProductVariable2);
		this.GroupBox1.Controls.Add(this.lblProductVariable1);
		this.GroupBox1.Controls.Add(this.ddlProductVariable1);
		this.GroupBox1.Controls.Add(this.lblProductGroup);
		this.GroupBox1.Controls.Add(this.ddlProductGroup);
		this.GroupBox1.Controls.Add(this.lblSubCategory);
		this.GroupBox1.Controls.Add(this.ddlSubCategory);
		this.GroupBox1.Controls.Add(this.lblCategory);
		this.GroupBox1.Controls.Add(this.ddlCategory);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(276, 133);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Line Item Based";
		this.btnAddProdVar2.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProdVar2.BackgroundImage");
		this.btnAddProdVar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProdVar2.ImageKey = "Help.ico";
		System.Windows.Forms.Button button = this.btnAddProdVar2;
		location = new System.Drawing.Point(252, 107);
		button.Location = location;
		this.btnAddProdVar2.Name = "btnAddProdVar2";
		System.Windows.Forms.Button button2 = this.btnAddProdVar2;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnAddProdVar2.TabIndex = 10;
		this.btnAddProdVar2.TabStop = false;
		this.btnAddProdVar2.Tag = "HideText";
		this.btnAddProdVar2.Text = " F";
		this.btnAddProdVar2.UseVisualStyleBackColor = true;
		this.btnAddProdVar1.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProdVar1.BackgroundImage");
		this.btnAddProdVar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProdVar1.ImageKey = "Help.ico";
		System.Windows.Forms.Button button3 = this.btnAddProdVar1;
		location = new System.Drawing.Point(252, 83);
		button3.Location = location;
		this.btnAddProdVar1.Name = "btnAddProdVar1";
		System.Windows.Forms.Button button4 = this.btnAddProdVar1;
		size = new System.Drawing.Size(20, 20);
		button4.Size = size;
		this.btnAddProdVar1.TabIndex = 8;
		this.btnAddProdVar1.TabStop = false;
		this.btnAddProdVar1.Tag = "HideText";
		this.btnAddProdVar1.Text = " F";
		this.btnAddProdVar1.UseVisualStyleBackColor = true;
		this.btnAddProdGroup.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProdGroup.BackgroundImage");
		this.btnAddProdGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProdGroup.ImageKey = "Help.ico";
		System.Windows.Forms.Button button5 = this.btnAddProdGroup;
		location = new System.Drawing.Point(252, 60);
		button5.Location = location;
		this.btnAddProdGroup.Name = "btnAddProdGroup";
		System.Windows.Forms.Button button6 = this.btnAddProdGroup;
		size = new System.Drawing.Size(20, 20);
		button6.Size = size;
		this.btnAddProdGroup.TabIndex = 6;
		this.btnAddProdGroup.TabStop = false;
		this.btnAddProdGroup.Tag = "HideText";
		this.btnAddProdGroup.Text = " F";
		this.btnAddProdGroup.UseVisualStyleBackColor = true;
		this.btnAddSubCategory.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddSubCategory.BackgroundImage");
		this.btnAddSubCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddSubCategory.ImageKey = "Help.ico";
		System.Windows.Forms.Button button7 = this.btnAddSubCategory;
		location = new System.Drawing.Point(252, 37);
		button7.Location = location;
		this.btnAddSubCategory.Name = "btnAddSubCategory";
		System.Windows.Forms.Button button8 = this.btnAddSubCategory;
		size = new System.Drawing.Size(20, 20);
		button8.Size = size;
		this.btnAddSubCategory.TabIndex = 4;
		this.btnAddSubCategory.TabStop = false;
		this.btnAddSubCategory.Tag = "HideText";
		this.btnAddSubCategory.Text = " F";
		this.btnAddSubCategory.UseVisualStyleBackColor = true;
		this.btnAddCategory.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddCategory.BackgroundImage");
		this.btnAddCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddCategory.ImageKey = "Help.ico";
		System.Windows.Forms.Button button9 = this.btnAddCategory;
		location = new System.Drawing.Point(252, 14);
		button9.Location = location;
		this.btnAddCategory.Name = "btnAddCategory";
		System.Windows.Forms.Button button10 = this.btnAddCategory;
		size = new System.Drawing.Size(20, 20);
		button10.Size = size;
		this.btnAddCategory.TabIndex = 2;
		this.btnAddCategory.TabStop = false;
		this.btnAddCategory.Tag = "HideText";
		this.btnAddCategory.Text = " F";
		this.btnAddCategory.UseVisualStyleBackColor = true;
		this.lblProductVariable2.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label9 = this.lblProductVariable2;
		location = new System.Drawing.Point(7, 110);
		label9.Location = location;
		this.lblProductVariable2.Name = "lblProductVariable2";
		System.Windows.Forms.Label label10 = this.lblProductVariable2;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblProductVariable2.TabIndex = 12;
		this.lblProductVariable2.Text = "Product Variable 2";
		this.ddlProductVariable2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlProductVariable2;
		location = new System.Drawing.Point(113, 107);
		comboBox.Location = location;
		this.ddlProductVariable2.Name = "ddlProductVariable2";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlProductVariable2;
		size = new System.Drawing.Size(139, 21);
		comboBox2.Size = size;
		this.ddlProductVariable2.TabIndex = 9;
		this.lblProductVariable1.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label11 = this.lblProductVariable1;
		location = new System.Drawing.Point(7, 86);
		label11.Location = location;
		this.lblProductVariable1.Name = "lblProductVariable1";
		System.Windows.Forms.Label label12 = this.lblProductVariable1;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblProductVariable1.TabIndex = 9;
		this.lblProductVariable1.Text = "Product Variable 1";
		this.ddlProductVariable1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlProductVariable1;
		location = new System.Drawing.Point(113, 83);
		comboBox3.Location = location;
		this.ddlProductVariable1.Name = "ddlProductVariable1";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlProductVariable1;
		size = new System.Drawing.Size(139, 21);
		comboBox4.Size = size;
		this.ddlProductVariable1.TabIndex = 7;
		System.Windows.Forms.Label label13 = this.lblProductGroup;
		location = new System.Drawing.Point(7, 63);
		label13.Location = location;
		this.lblProductGroup.Name = "lblProductGroup";
		System.Windows.Forms.Label label14 = this.lblProductGroup;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblProductGroup.TabIndex = 6;
		this.lblProductGroup.Text = "Product Group";
		this.ddlProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlProductGroup;
		location = new System.Drawing.Point(113, 60);
		comboBox5.Location = location;
		this.ddlProductGroup.Name = "ddlProductGroup";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlProductGroup;
		size = new System.Drawing.Size(139, 21);
		comboBox6.Size = size;
		this.ddlProductGroup.TabIndex = 5;
		System.Windows.Forms.Label label15 = this.lblSubCategory;
		location = new System.Drawing.Point(7, 40);
		label15.Location = location;
		this.lblSubCategory.Name = "lblSubCategory";
		System.Windows.Forms.Label label16 = this.lblSubCategory;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblSubCategory.TabIndex = 3;
		this.lblSubCategory.Text = "Sub Category";
		this.ddlSubCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlSubCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlSubCategory.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ddlSubCategory;
		location = new System.Drawing.Point(113, 37);
		comboBox7.Location = location;
		this.ddlSubCategory.Name = "ddlSubCategory";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlSubCategory;
		size = new System.Drawing.Size(139, 21);
		comboBox8.Size = size;
		this.ddlSubCategory.TabIndex = 3;
		System.Windows.Forms.Label label17 = this.lblCategory;
		location = new System.Drawing.Point(7, 17);
		label17.Location = location;
		this.lblCategory.Name = "lblCategory";
		System.Windows.Forms.Label label18 = this.lblCategory;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblCategory.TabIndex = 0;
		this.lblCategory.Text = "Category";
		this.ddlCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlCategory.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.ddlCategory;
		location = new System.Drawing.Point(113, 14);
		comboBox9.Location = location;
		this.ddlCategory.Name = "ddlCategory";
		System.Windows.Forms.ComboBox comboBox10 = this.ddlCategory;
		size = new System.Drawing.Size(139, 21);
		comboBox10.Size = size;
		this.ddlCategory.TabIndex = 1;
		this.grpInvoiceOptions.BackColor = System.Drawing.SystemColors.Control;
		this.grpInvoiceOptions.Controls.Add(this.btnAddProdVar3);
		this.grpInvoiceOptions.Controls.Add(this.btnAddProdVar5);
		this.grpInvoiceOptions.Controls.Add(this.btnAddProdVar4);
		this.grpInvoiceOptions.Controls.Add(this.btnAddCalSeason);
		this.grpInvoiceOptions.Controls.Add(this.lblProductVariable3);
		this.grpInvoiceOptions.Controls.Add(this.ddlProductVariable3);
		this.grpInvoiceOptions.Controls.Add(this.lblProductVariable5);
		this.grpInvoiceOptions.Controls.Add(this.ddlProductVariable5);
		this.grpInvoiceOptions.Controls.Add(this.lblProductVariable4);
		this.grpInvoiceOptions.Controls.Add(this.ddlProductVariable4);
		this.grpInvoiceOptions.Controls.Add(this.lblCalendarSeason);
		this.grpInvoiceOptions.Controls.Add(this.ddlCalSeason);
		this.grpInvoiceOptions.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpInvoiceOptions;
		location = new System.Drawing.Point(3, 142);
		groupBox5.Location = location;
		this.grpInvoiceOptions.Name = "grpInvoiceOptions";
		System.Windows.Forms.GroupBox groupBox6 = this.grpInvoiceOptions;
		size = new System.Drawing.Size(276, 118);
		groupBox6.Size = size;
		this.grpInvoiceOptions.TabIndex = 2;
		this.grpInvoiceOptions.TabStop = false;
		this.grpInvoiceOptions.Text = "Product Based";
		this.btnAddProdVar3.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProdVar3.BackgroundImage");
		this.btnAddProdVar3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProdVar3.ImageKey = "Help.ico";
		System.Windows.Forms.Button button11 = this.btnAddProdVar3;
		location = new System.Drawing.Point(252, 92);
		button11.Location = location;
		this.btnAddProdVar3.Name = "btnAddProdVar3";
		System.Windows.Forms.Button button12 = this.btnAddProdVar3;
		size = new System.Drawing.Size(20, 20);
		button12.Size = size;
		this.btnAddProdVar3.TabIndex = 8;
		this.btnAddProdVar3.TabStop = false;
		this.btnAddProdVar3.Tag = "HideText";
		this.btnAddProdVar3.Text = " F";
		this.btnAddProdVar3.UseVisualStyleBackColor = true;
		this.btnAddProdVar5.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProdVar5.BackgroundImage");
		this.btnAddProdVar5.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProdVar5.ImageKey = "Help.ico";
		System.Windows.Forms.Button button13 = this.btnAddProdVar5;
		location = new System.Drawing.Point(252, 67);
		button13.Location = location;
		this.btnAddProdVar5.Name = "btnAddProdVar5";
		System.Windows.Forms.Button button14 = this.btnAddProdVar5;
		size = new System.Drawing.Size(20, 20);
		button14.Size = size;
		this.btnAddProdVar5.TabIndex = 6;
		this.btnAddProdVar5.TabStop = false;
		this.btnAddProdVar5.Tag = "HideText";
		this.btnAddProdVar5.Text = " F";
		this.btnAddProdVar5.UseVisualStyleBackColor = true;
		this.btnAddProdVar4.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddProdVar4.BackgroundImage");
		this.btnAddProdVar4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddProdVar4.ImageKey = "Help.ico";
		System.Windows.Forms.Button button15 = this.btnAddProdVar4;
		location = new System.Drawing.Point(252, 42);
		button15.Location = location;
		this.btnAddProdVar4.Name = "btnAddProdVar4";
		System.Windows.Forms.Button button16 = this.btnAddProdVar4;
		size = new System.Drawing.Size(20, 20);
		button16.Size = size;
		this.btnAddProdVar4.TabIndex = 4;
		this.btnAddProdVar4.TabStop = false;
		this.btnAddProdVar4.Tag = "HideText";
		this.btnAddProdVar4.Text = " F";
		this.btnAddProdVar4.UseVisualStyleBackColor = true;
		this.btnAddCalSeason.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddCalSeason.BackgroundImage");
		this.btnAddCalSeason.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddCalSeason.ImageKey = "Help.ico";
		System.Windows.Forms.Button button17 = this.btnAddCalSeason;
		location = new System.Drawing.Point(252, 17);
		button17.Location = location;
		this.btnAddCalSeason.Name = "btnAddCalSeason";
		System.Windows.Forms.Button button18 = this.btnAddCalSeason;
		size = new System.Drawing.Size(20, 20);
		button18.Size = size;
		this.btnAddCalSeason.TabIndex = 2;
		this.btnAddCalSeason.TabStop = false;
		this.btnAddCalSeason.Tag = "HideText";
		this.btnAddCalSeason.Text = " F";
		this.btnAddCalSeason.UseVisualStyleBackColor = true;
		this.lblProductVariable3.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label19 = this.lblProductVariable3;
		location = new System.Drawing.Point(7, 95);
		label19.Location = location;
		this.lblProductVariable3.Name = "lblProductVariable3";
		System.Windows.Forms.Label label20 = this.lblProductVariable3;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblProductVariable3.TabIndex = 9;
		this.lblProductVariable3.Text = "Product Variable 3";
		this.ddlProductVariable3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.ddlProductVariable3;
		location = new System.Drawing.Point(113, 92);
		comboBox11.Location = location;
		this.ddlProductVariable3.Name = "ddlProductVariable3";
		System.Windows.Forms.ComboBox comboBox12 = this.ddlProductVariable3;
		size = new System.Drawing.Size(139, 21);
		comboBox12.Size = size;
		this.ddlProductVariable3.TabIndex = 7;
		this.lblProductVariable5.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label21 = this.lblProductVariable5;
		location = new System.Drawing.Point(7, 70);
		label21.Location = location;
		this.lblProductVariable5.Name = "lblProductVariable5";
		System.Windows.Forms.Label label22 = this.lblProductVariable5;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.lblProductVariable5.TabIndex = 6;
		this.lblProductVariable5.Text = "Product Variable 5";
		this.ddlProductVariable5.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable5.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable5.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.ddlProductVariable5;
		location = new System.Drawing.Point(113, 67);
		comboBox13.Location = location;
		this.ddlProductVariable5.Name = "ddlProductVariable5";
		System.Windows.Forms.ComboBox comboBox14 = this.ddlProductVariable5;
		size = new System.Drawing.Size(139, 21);
		comboBox14.Size = size;
		this.ddlProductVariable5.TabIndex = 5;
		this.lblProductVariable4.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label23 = this.lblProductVariable4;
		location = new System.Drawing.Point(7, 45);
		label23.Location = location;
		this.lblProductVariable4.Name = "lblProductVariable4";
		System.Windows.Forms.Label label24 = this.lblProductVariable4;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.lblProductVariable4.TabIndex = 3;
		this.lblProductVariable4.Text = "Product Variable 4";
		this.ddlProductVariable4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable4.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.ddlProductVariable4;
		location = new System.Drawing.Point(113, 42);
		comboBox15.Location = location;
		this.ddlProductVariable4.Name = "ddlProductVariable4";
		System.Windows.Forms.ComboBox comboBox16 = this.ddlProductVariable4;
		size = new System.Drawing.Size(139, 21);
		comboBox16.Size = size;
		this.ddlProductVariable4.TabIndex = 3;
		System.Windows.Forms.Label label25 = this.lblCalendarSeason;
		location = new System.Drawing.Point(7, 20);
		label25.Location = location;
		this.lblCalendarSeason.Name = "lblCalendarSeason";
		System.Windows.Forms.Label label26 = this.lblCalendarSeason;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblCalendarSeason.TabIndex = 0;
		this.lblCalendarSeason.Text = "Cal. Season";
		this.ddlCalSeason.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlCalSeason.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlCalSeason.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.ddlCalSeason;
		location = new System.Drawing.Point(113, 17);
		comboBox17.Location = location;
		this.ddlCalSeason.Name = "ddlCalSeason";
		System.Windows.Forms.ComboBox comboBox18 = this.ddlCalSeason;
		size = new System.Drawing.Size(139, 21);
		comboBox18.Size = size;
		this.ddlCalSeason.TabIndex = 1;
		this.grpSupplier.Controls.Add(this.UiCtrlAddSupplier1);
		this.grpSupplier.Controls.Add(this.lblSupplier);
		this.grpSupplier.Controls.Add(this.ddlSupplier);
		System.Windows.Forms.GroupBox groupBox7 = this.grpSupplier;
		location = new System.Drawing.Point(3, 266);
		groupBox7.Location = location;
		this.grpSupplier.Name = "grpSupplier";
		System.Windows.Forms.GroupBox groupBox8 = this.grpSupplier;
		size = new System.Drawing.Size(276, 35);
		groupBox8.Size = size;
		this.grpSupplier.TabIndex = 3;
		this.grpSupplier.TabStop = false;
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier2 = this.UiCtrlAddSupplier1;
		location = new System.Drawing.Point(252, 12);
		uiCtrlAddSupplier2.Location = location;
		this.UiCtrlAddSupplier1.Name = "UiCtrlAddSupplier1";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier3 = this.UiCtrlAddSupplier1;
		size = new System.Drawing.Size(20, 20);
		uiCtrlAddSupplier3.Size = size;
		this.UiCtrlAddSupplier1.SupplierCombo = this.ddlSupplier;
		this.UiCtrlAddSupplier1.TabIndex = 2;
		this.ddlSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox19 = this.ddlSupplier;
		location = new System.Drawing.Point(113, 12);
		comboBox19.Location = location;
		this.ddlSupplier.Name = "ddlSupplier";
		System.Windows.Forms.ComboBox comboBox20 = this.ddlSupplier;
		size = new System.Drawing.Size(138, 21);
		comboBox20.Size = size;
		this.ddlSupplier.TabIndex = 1;
		System.Windows.Forms.Label label27 = this.lblSupplier;
		location = new System.Drawing.Point(7, 10);
		label27.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label28 = this.lblSupplier;
		size = new System.Drawing.Size(100, 22);
		label28.Size = size;
		this.lblSupplier.TabIndex = 4;
		this.lblSupplier.Text = "Supplier";
		this.lblSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.GroupBox2.Controls.Add(this.btnAddManufacturedBy);
		this.GroupBox2.Controls.Add(this.btnAddPurchaseType);
		this.GroupBox2.Controls.Add(this.btnAddAcquireType);
		this.GroupBox2.Controls.Add(this.lblManufacturer);
		this.GroupBox2.Controls.Add(this.ddlManufacturer);
		this.GroupBox2.Controls.Add(this.lblPurchaseType);
		this.GroupBox2.Controls.Add(this.ddlPurchaseType);
		this.GroupBox2.Controls.Add(this.lblAcquireType);
		this.GroupBox2.Controls.Add(this.ddlAcquireType);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 307);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(276, 89);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.btnAddManufacturedBy.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddManufacturedBy.BackgroundImage");
		this.btnAddManufacturedBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddManufacturedBy.ImageKey = "Help.ico";
		System.Windows.Forms.Button button19 = this.btnAddManufacturedBy;
		location = new System.Drawing.Point(252, 63);
		button19.Location = location;
		this.btnAddManufacturedBy.Name = "btnAddManufacturedBy";
		System.Windows.Forms.Button button20 = this.btnAddManufacturedBy;
		size = new System.Drawing.Size(20, 20);
		button20.Size = size;
		this.btnAddManufacturedBy.TabIndex = 8;
		this.btnAddManufacturedBy.TabStop = false;
		this.btnAddManufacturedBy.Tag = "HideText";
		this.btnAddManufacturedBy.Text = " F";
		this.btnAddManufacturedBy.UseVisualStyleBackColor = true;
		this.btnAddPurchaseType.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddPurchaseType.BackgroundImage");
		this.btnAddPurchaseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddPurchaseType.ImageKey = "Help.ico";
		System.Windows.Forms.Button button21 = this.btnAddPurchaseType;
		location = new System.Drawing.Point(252, 38);
		button21.Location = location;
		this.btnAddPurchaseType.Name = "btnAddPurchaseType";
		System.Windows.Forms.Button button22 = this.btnAddPurchaseType;
		size = new System.Drawing.Size(20, 20);
		button22.Size = size;
		this.btnAddPurchaseType.TabIndex = 7;
		this.btnAddPurchaseType.TabStop = false;
		this.btnAddPurchaseType.Tag = "HideText";
		this.btnAddPurchaseType.Text = " F";
		this.btnAddPurchaseType.UseVisualStyleBackColor = true;
		this.btnAddAcquireType.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddAcquireType.BackgroundImage");
		this.btnAddAcquireType.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddAcquireType.ImageKey = "Help.ico";
		System.Windows.Forms.Button button23 = this.btnAddAcquireType;
		location = new System.Drawing.Point(252, 13);
		button23.Location = location;
		this.btnAddAcquireType.Name = "btnAddAcquireType";
		System.Windows.Forms.Button button24 = this.btnAddAcquireType;
		size = new System.Drawing.Size(20, 20);
		button24.Size = size;
		this.btnAddAcquireType.TabIndex = 1;
		this.btnAddAcquireType.TabStop = false;
		this.btnAddAcquireType.Tag = "HideText";
		this.btnAddAcquireType.Text = " F";
		this.btnAddAcquireType.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label29 = this.lblManufacturer;
		location = new System.Drawing.Point(7, 66);
		label29.Location = location;
		this.lblManufacturer.Name = "lblManufacturer";
		System.Windows.Forms.Label label30 = this.lblManufacturer;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.lblManufacturer.TabIndex = 6;
		this.lblManufacturer.Text = "Manufacturing";
		this.ddlManufacturer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlManufacturer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlManufacturer.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox21 = this.ddlManufacturer;
		location = new System.Drawing.Point(113, 63);
		comboBox21.Location = location;
		this.ddlManufacturer.Name = "ddlManufacturer";
		System.Windows.Forms.ComboBox comboBox22 = this.ddlManufacturer;
		size = new System.Drawing.Size(139, 21);
		comboBox22.Size = size;
		this.ddlManufacturer.TabIndex = 3;
		System.Windows.Forms.Label label31 = this.lblPurchaseType;
		location = new System.Drawing.Point(7, 41);
		label31.Location = location;
		this.lblPurchaseType.Name = "lblPurchaseType";
		System.Windows.Forms.Label label32 = this.lblPurchaseType;
		size = new System.Drawing.Size(100, 15);
		label32.Size = size;
		this.lblPurchaseType.TabIndex = 2;
		this.lblPurchaseType.Text = "Purchase Type";
		this.ddlPurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlPurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlPurchaseType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox23 = this.ddlPurchaseType;
		location = new System.Drawing.Point(113, 38);
		comboBox23.Location = location;
		this.ddlPurchaseType.Name = "ddlPurchaseType";
		System.Windows.Forms.ComboBox comboBox24 = this.ddlPurchaseType;
		size = new System.Drawing.Size(139, 21);
		comboBox24.Size = size;
		this.ddlPurchaseType.TabIndex = 2;
		System.Windows.Forms.Label label33 = this.lblAcquireType;
		location = new System.Drawing.Point(7, 16);
		label33.Location = location;
		this.lblAcquireType.Name = "lblAcquireType";
		System.Windows.Forms.Label label34 = this.lblAcquireType;
		size = new System.Drawing.Size(100, 15);
		label34.Size = size;
		this.lblAcquireType.TabIndex = 0;
		this.lblAcquireType.Text = "Acquire Type";
		this.ddlAcquireType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAcquireType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAcquireType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox25 = this.ddlAcquireType;
		location = new System.Drawing.Point(113, 13);
		comboBox25.Location = location;
		this.ddlAcquireType.Name = "ddlAcquireType";
		System.Windows.Forms.ComboBox comboBox26 = this.ddlAcquireType;
		size = new System.Drawing.Size(139, 21);
		comboBox26.Size = size;
		this.ddlAcquireType.TabIndex = 1;
		this.GroupBox3.Controls.Add(this.txtPurConFactor);
		this.GroupBox3.Controls.Add(this.lblPOConversionFactor);
		this.GroupBox3.Controls.Add(this.lblPOConversionUnit);
		this.GroupBox3.Controls.Add(this.ddlPurConUnit);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(285, 3);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(276, 55);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 6;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.TextBox textBox11 = this.txtPurConFactor;
		location = new System.Drawing.Point(147, 33);
		textBox11.Location = location;
		this.txtPurConFactor.MaxLength = 8;
		this.txtPurConFactor.Name = "txtPurConFactor";
		System.Windows.Forms.TextBox textBox12 = this.txtPurConFactor;
		size = new System.Drawing.Size(120, 20);
		textBox12.Size = size;
		this.txtPurConFactor.TabIndex = 2;
		this.txtPurConFactor.Tag = "";
		this.txtPurConFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label35 = this.lblPOConversionFactor;
		location = new System.Drawing.Point(6, 33);
		label35.Location = location;
		this.lblPOConversionFactor.Name = "lblPOConversionFactor";
		System.Windows.Forms.Label label36 = this.lblPOConversionFactor;
		size = new System.Drawing.Size(137, 15);
		label36.Size = size;
		this.lblPOConversionFactor.TabIndex = 2;
		this.lblPOConversionFactor.Text = "Purchase Conv. Factor";
		System.Windows.Forms.Label label37 = this.lblPOConversionUnit;
		location = new System.Drawing.Point(7, 13);
		label37.Location = location;
		this.lblPOConversionUnit.Name = "lblPOConversionUnit";
		System.Windows.Forms.Label label38 = this.lblPOConversionUnit;
		size = new System.Drawing.Size(136, 15);
		label38.Size = size;
		this.lblPOConversionUnit.TabIndex = 0;
		this.lblPOConversionUnit.Text = "Purchase Conv. Unit";
		this.ddlPurConUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlPurConUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlPurConUnit.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox27 = this.ddlPurConUnit;
		location = new System.Drawing.Point(147, 10);
		comboBox27.Location = location;
		this.ddlPurConUnit.Name = "ddlPurConUnit";
		System.Windows.Forms.ComboBox comboBox28 = this.ddlPurConUnit;
		size = new System.Drawing.Size(120, 21);
		comboBox28.Size = size;
		this.ddlPurConUnit.TabIndex = 1;
		this.GroupBox23.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox23.Controls.Add(this.lblsaletaxcode);
		this.GroupBox23.Controls.Add(this.ddlSaleTaxCode);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox23;
		location = new System.Drawing.Point(285, 64);
		groupBox13.Location = location;
		this.GroupBox23.Name = "GroupBox23";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox23;
		size = new System.Drawing.Size(276, 32);
		groupBox14.Size = size;
		this.GroupBox23.TabIndex = 7;
		this.GroupBox23.TabStop = false;
		System.Windows.Forms.Label label39 = this.lblsaletaxcode;
		location = new System.Drawing.Point(10, 12);
		label39.Location = location;
		this.lblsaletaxcode.Name = "lblsaletaxcode";
		System.Windows.Forms.Label label40 = this.lblsaletaxcode;
		size = new System.Drawing.Size(133, 15);
		label40.Size = size;
		this.lblsaletaxcode.TabIndex = 4;
		this.lblsaletaxcode.Text = "Tax Code";
		this.ddlSaleTaxCode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox29 = this.ddlSaleTaxCode;
		location = new System.Drawing.Point(147, 10);
		comboBox29.Location = location;
		this.ddlSaleTaxCode.Name = "ddlSaleTaxCode";
		System.Windows.Forms.ComboBox comboBox30 = this.ddlSaleTaxCode;
		size = new System.Drawing.Size(120, 21);
		comboBox30.Size = size;
		this.ddlSaleTaxCode.TabIndex = 1;
		this.GroupBox4.Controls.Add(this.txtSalesTax);
		this.GroupBox4.Controls.Add(this.lblSaleTaxRate);
		this.GroupBox4.Controls.Add(this.optSTatPurchasePrice);
		this.GroupBox4.Controls.Add(this.optSTatRetailPrice);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(285, 102);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(276, 48);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 7;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.TextBox textBox13 = this.txtSalesTax;
		location = new System.Drawing.Point(147, 6);
		textBox13.Location = location;
		this.txtSalesTax.MaxLength = 10;
		this.txtSalesTax.Name = "txtSalesTax";
		System.Windows.Forms.TextBox textBox14 = this.txtSalesTax;
		size = new System.Drawing.Size(120, 20);
		textBox14.Size = size;
		this.txtSalesTax.TabIndex = 1;
		this.txtSalesTax.Tag = "";
		this.txtSalesTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label41 = this.lblSaleTaxRate;
		location = new System.Drawing.Point(6, 9);
		label41.Location = location;
		this.lblSaleTaxRate.Name = "lblSaleTaxRate";
		System.Windows.Forms.Label label42 = this.lblSaleTaxRate;
		size = new System.Drawing.Size(133, 15);
		label42.Size = size;
		this.lblSaleTaxRate.TabIndex = 0;
		this.lblSaleTaxRate.Text = "Sale Tax (%)";
		this.optSTatPurchasePrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton = this.optSTatPurchasePrice;
		location = new System.Drawing.Point(147, 29);
		radioButton.Location = location;
		System.Windows.Forms.RadioButton radioButton2 = this.optSTatPurchasePrice;
		margin = new System.Windows.Forms.Padding(0);
		radioButton2.Margin = margin;
		this.optSTatPurchasePrice.Name = "optSTatPurchasePrice";
		System.Windows.Forms.RadioButton radioButton3 = this.optSTatPurchasePrice;
		size = new System.Drawing.Size(121, 17);
		radioButton3.Size = size;
		this.optSTatPurchasePrice.TabIndex = 3;
		this.optSTatPurchasePrice.Text = "At Purchase Price";
		this.optSTatPurchasePrice.UseVisualStyleBackColor = true;
		this.optSTatRetailPrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSTatRetailPrice.Checked = true;
		System.Windows.Forms.RadioButton radioButton4 = this.optSTatRetailPrice;
		location = new System.Drawing.Point(5, 29);
		radioButton4.Location = location;
		System.Windows.Forms.RadioButton radioButton5 = this.optSTatRetailPrice;
		margin = new System.Windows.Forms.Padding(0);
		radioButton5.Margin = margin;
		this.optSTatRetailPrice.Name = "optSTatRetailPrice";
		System.Windows.Forms.RadioButton radioButton6 = this.optSTatRetailPrice;
		size = new System.Drawing.Size(121, 17);
		radioButton6.Size = size;
		this.optSTatRetailPrice.TabIndex = 2;
		this.optSTatRetailPrice.TabStop = true;
		this.optSTatRetailPrice.Text = "At Retail Price";
		this.optSTatRetailPrice.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.txtVAT);
		this.GroupBox5.Controls.Add(this.lblVAT);
		this.GroupBox5.Controls.Add(this.optVATValue);
		this.GroupBox5.Controls.Add(this.optVATPercentage);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(285, 156);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(276, 46);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 8;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.TextBox textBox15 = this.txtVAT;
		location = new System.Drawing.Point(147, 7);
		textBox15.Location = location;
		this.txtVAT.MaxLength = 10;
		this.txtVAT.Name = "txtVAT";
		System.Windows.Forms.TextBox textBox16 = this.txtVAT;
		size = new System.Drawing.Size(120, 20);
		textBox16.Size = size;
		this.txtVAT.TabIndex = 1;
		this.txtVAT.Tag = "";
		this.txtVAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label43 = this.lblVAT;
		location = new System.Drawing.Point(6, 10);
		label43.Location = location;
		this.lblVAT.Name = "lblVAT";
		System.Windows.Forms.Label label44 = this.lblVAT;
		size = new System.Drawing.Size(133, 15);
		label44.Size = size;
		this.lblVAT.TabIndex = 0;
		this.lblVAT.Text = "VAT";
		this.optVATValue.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton7 = this.optVATValue;
		location = new System.Drawing.Point(146, 28);
		radioButton7.Location = location;
		System.Windows.Forms.RadioButton radioButton8 = this.optVATValue;
		margin = new System.Windows.Forms.Padding(0);
		radioButton8.Margin = margin;
		this.optVATValue.Name = "optVATValue";
		System.Windows.Forms.RadioButton radioButton9 = this.optVATValue;
		size = new System.Drawing.Size(121, 17);
		radioButton9.Size = size;
		this.optVATValue.TabIndex = 3;
		this.optVATValue.Text = "Value";
		this.optVATValue.UseVisualStyleBackColor = true;
		this.optVATPercentage.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optVATPercentage.Checked = true;
		System.Windows.Forms.RadioButton radioButton10 = this.optVATPercentage;
		location = new System.Drawing.Point(4, 28);
		radioButton10.Location = location;
		System.Windows.Forms.RadioButton radioButton11 = this.optVATPercentage;
		margin = new System.Windows.Forms.Padding(0);
		radioButton11.Margin = margin;
		this.optVATPercentage.Name = "optVATPercentage";
		System.Windows.Forms.RadioButton radioButton12 = this.optVATPercentage;
		size = new System.Drawing.Size(121, 17);
		radioButton12.Size = size;
		this.optVATPercentage.TabIndex = 2;
		this.optVATPercentage.TabStop = true;
		this.optVATPercentage.Text = "Percentage";
		this.optVATPercentage.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.txtAvgCost);
		this.GroupBox6.Controls.Add(this.lblAverageCost);
		this.GroupBox6.Controls.Add(this.optPercentageCost);
		this.GroupBox6.Controls.Add(this.optFixedCost);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox6;
		location = new System.Drawing.Point(285, 208);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(276, 36);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 9;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.TextBox textBox17 = this.txtAvgCost;
		location = new System.Drawing.Point(147, 11);
		textBox17.Location = location;
		this.txtAvgCost.MaxLength = 10;
		this.txtAvgCost.Name = "txtAvgCost";
		System.Windows.Forms.TextBox textBox18 = this.txtAvgCost;
		size = new System.Drawing.Size(120, 20);
		textBox18.Size = size;
		this.txtAvgCost.TabIndex = 1;
		this.txtAvgCost.Tag = "IsRequired";
		this.txtAvgCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label45 = this.lblAverageCost;
		location = new System.Drawing.Point(6, 14);
		label45.Location = location;
		this.lblAverageCost.Name = "lblAverageCost";
		System.Windows.Forms.Label label46 = this.lblAverageCost;
		size = new System.Drawing.Size(100, 15);
		label46.Size = size;
		this.lblAverageCost.TabIndex = 0;
		this.lblAverageCost.Text = "Average Cost";
		this.optPercentageCost.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton13 = this.optPercentageCost;
		location = new System.Drawing.Point(-3, 39);
		radioButton13.Location = location;
		System.Windows.Forms.RadioButton radioButton14 = this.optPercentageCost;
		margin = new System.Windows.Forms.Padding(0);
		radioButton14.Margin = margin;
		this.optPercentageCost.Name = "optPercentageCost";
		System.Windows.Forms.RadioButton radioButton15 = this.optPercentageCost;
		size = new System.Drawing.Size(121, 17);
		radioButton15.Size = size;
		this.optPercentageCost.TabIndex = 3;
		this.optPercentageCost.Text = "Percentage";
		this.optPercentageCost.UseVisualStyleBackColor = true;
		this.optPercentageCost.Visible = false;
		this.optFixedCost.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optFixedCost.Checked = true;
		System.Windows.Forms.RadioButton radioButton16 = this.optFixedCost;
		location = new System.Drawing.Point(4, 39);
		radioButton16.Location = location;
		System.Windows.Forms.RadioButton radioButton17 = this.optFixedCost;
		margin = new System.Windows.Forms.Padding(0);
		radioButton17.Margin = margin;
		this.optFixedCost.Name = "optFixedCost";
		System.Windows.Forms.RadioButton radioButton18 = this.optFixedCost;
		size = new System.Drawing.Size(121, 17);
		radioButton18.Size = size;
		this.optFixedCost.TabIndex = 2;
		this.optFixedCost.TabStop = true;
		this.optFixedCost.Text = "Fixed";
		this.optFixedCost.UseVisualStyleBackColor = true;
		this.optFixedCost.Visible = false;
		this.GroupBox13.Controls.Add(this.Label13);
		this.GroupBox13.Controls.Add(this.txtWholeSalePrice);
		this.GroupBox13.Controls.Add(this.btnChangePrice);
		this.GroupBox13.Controls.Add(this.txtNoPieces);
		this.GroupBox13.Controls.Add(this.lblNoPieces);
		this.GroupBox13.Controls.Add(this.lblPriceDate);
		this.GroupBox13.Controls.Add(this.txtQty);
		this.GroupBox13.Controls.Add(this.lblOpeningQty);
		this.GroupBox13.Controls.Add(this.txtPrice);
		this.GroupBox13.Controls.Add(this.lblPrice);
		this.GroupBox13.Controls.Add(this.dtOpeningDate);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox13;
		location = new System.Drawing.Point(285, 250);
		groupBox21.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox13;
		size = new System.Drawing.Size(276, 146);
		groupBox22.Size = size;
		this.GroupBox13.TabIndex = 10;
		this.GroupBox13.TabStop = false;
		System.Windows.Forms.Label label47 = this.Label13;
		location = new System.Drawing.Point(9, 82);
		label47.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label48 = this.Label13;
		size = new System.Drawing.Size(100, 15);
		label48.Size = size;
		this.Label13.TabIndex = 11;
		this.Label13.Text = "Wholesale Price";
		System.Windows.Forms.TextBox textBox19 = this.txtWholeSalePrice;
		location = new System.Drawing.Point(148, 79);
		textBox19.Location = location;
		this.txtWholeSalePrice.MaxLength = 10;
		this.txtWholeSalePrice.Name = "txtWholeSalePrice";
		System.Windows.Forms.TextBox textBox20 = this.txtWholeSalePrice;
		size = new System.Drawing.Size(120, 20);
		textBox20.Size = size;
		this.txtWholeSalePrice.TabIndex = 10;
		this.txtWholeSalePrice.Tag = "";
		this.txtWholeSalePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button25 = this.btnChangePrice;
		location = new System.Drawing.Point(155, 117);
		button25.Location = location;
		this.btnChangePrice.Name = "btnChangePrice";
		System.Windows.Forms.Button button26 = this.btnChangePrice;
		size = new System.Drawing.Size(112, 21);
		button26.Size = size;
		this.btnChangePrice.TabIndex = 9;
		this.btnChangePrice.Text = "Change Price";
		this.btnChangePrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox21 = this.txtNoPieces;
		location = new System.Drawing.Point(148, 54);
		textBox21.Location = location;
		this.txtNoPieces.MaxLength = 250;
		this.txtNoPieces.Name = "txtNoPieces";
		System.Windows.Forms.TextBox textBox22 = this.txtNoPieces;
		size = new System.Drawing.Size(120, 20);
		textBox22.Size = size;
		this.txtNoPieces.TabIndex = 3;
		this.txtNoPieces.Tag = "";
		this.txtNoPieces.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label49 = this.lblNoPieces;
		location = new System.Drawing.Point(7, 53);
		label49.Location = location;
		this.lblNoPieces.Name = "lblNoPieces";
		System.Windows.Forms.Label label50 = this.lblNoPieces;
		size = new System.Drawing.Size(100, 15);
		label50.Size = size;
		this.lblNoPieces.TabIndex = 8;
		this.lblNoPieces.Text = "No of Pieces ";
		System.Windows.Forms.Label label51 = this.lblPriceDate;
		location = new System.Drawing.Point(7, 12);
		label51.Location = location;
		this.lblPriceDate.Name = "lblPriceDate";
		System.Windows.Forms.Label label52 = this.lblPriceDate;
		size = new System.Drawing.Size(100, 15);
		label52.Size = size;
		this.lblPriceDate.TabIndex = 0;
		this.lblPriceDate.Text = "Date";
		System.Windows.Forms.TextBox textBox23 = this.txtQty;
		location = new System.Drawing.Point(23, 79);
		textBox23.Location = location;
		this.txtQty.MaxLength = 9;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox24 = this.txtQty;
		size = new System.Drawing.Size(120, 20);
		textBox24.Size = size;
		this.txtQty.TabIndex = 4;
		this.txtQty.Tag = "";
		this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtQty.Visible = false;
		System.Windows.Forms.Label label53 = this.lblOpeningQty;
		location = new System.Drawing.Point(7, 84);
		label53.Location = location;
		this.lblOpeningQty.Name = "lblOpeningQty";
		System.Windows.Forms.Label label54 = this.lblOpeningQty;
		size = new System.Drawing.Size(100, 15);
		label54.Size = size;
		this.lblOpeningQty.TabIndex = 4;
		this.lblOpeningQty.Text = "Qty";
		this.lblOpeningQty.Visible = false;
		System.Windows.Forms.TextBox textBox25 = this.txtPrice;
		location = new System.Drawing.Point(148, 31);
		textBox25.Location = location;
		this.txtPrice.MaxLength = 10;
		this.txtPrice.Name = "txtPrice";
		System.Windows.Forms.TextBox textBox26 = this.txtPrice;
		size = new System.Drawing.Size(120, 20);
		textBox26.Size = size;
		this.txtPrice.TabIndex = 2;
		this.txtPrice.Tag = "IsRequired";
		this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label55 = this.lblPrice;
		location = new System.Drawing.Point(6, 34);
		label55.Location = location;
		this.lblPrice.Name = "lblPrice";
		System.Windows.Forms.Label label56 = this.lblPrice;
		size = new System.Drawing.Size(100, 15);
		label56.Size = size;
		this.lblPrice.TabIndex = 2;
		this.lblPrice.Text = "Price";
		this.dtOpeningDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtOpeningDate;
		location = new System.Drawing.Point(147, 9);
		dateTimePicker.Location = location;
		this.dtOpeningDate.Name = "dtOpeningDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtOpeningDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker2.Size = size;
		this.dtOpeningDate.TabIndex = 1;
		this.grpOwnership.Controls.Add(this.LinkVendorCost);
		this.grpOwnership.Controls.Add(this.Label11);
		this.grpOwnership.Controls.Add(this.optDesigned);
		this.grpOwnership.Controls.Add(this.optBasic);
		this.grpOwnership.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.grpOwnership;
		location = new System.Drawing.Point(577, 121);
		groupBox23.Location = location;
		this.grpOwnership.Name = "grpOwnership";
		System.Windows.Forms.GroupBox groupBox24 = this.grpOwnership;
		size = new System.Drawing.Size(433, 36);
		groupBox24.Size = size;
		this.grpOwnership.TabIndex = 5;
		this.grpOwnership.TabStop = false;
		this.LinkVendorCost.AutoSize = true;
		System.Windows.Forms.LinkLabel linkVendorCost = this.LinkVendorCost;
		location = new System.Drawing.Point(311, 16);
		linkVendorCost.Location = location;
		this.LinkVendorCost.Name = "LinkVendorCost";
		System.Windows.Forms.LinkLabel linkVendorCost2 = this.LinkVendorCost;
		size = new System.Drawing.Size(116, 13);
		linkVendorCost2.Size = size;
		this.LinkVendorCost.TabIndex = 2;
		this.LinkVendorCost.TabStop = true;
		this.LinkVendorCost.Text = "Show Vendor Cost Info";
		System.Windows.Forms.Label label57 = this.Label11;
		location = new System.Drawing.Point(10, 16);
		label57.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label58 = this.Label11;
		size = new System.Drawing.Size(89, 15);
		label58.Size = size;
		this.Label11.TabIndex = 5;
		this.Label11.Text = "Product Type";
		this.optDesigned.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton19 = this.optDesigned;
		location = new System.Drawing.Point(207, 14);
		radioButton19.Location = location;
		System.Windows.Forms.RadioButton radioButton20 = this.optDesigned;
		margin = new System.Windows.Forms.Padding(0);
		radioButton20.Margin = margin;
		this.optDesigned.Name = "optDesigned";
		System.Windows.Forms.RadioButton radioButton21 = this.optDesigned;
		size = new System.Drawing.Size(93, 17);
		radioButton21.Size = size;
		this.optDesigned.TabIndex = 1;
		this.optDesigned.Text = "Assembly";
		this.optDesigned.UseVisualStyleBackColor = true;
		this.optBasic.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optBasic.Checked = true;
		System.Windows.Forms.RadioButton radioButton22 = this.optBasic;
		location = new System.Drawing.Point(96, 14);
		radioButton22.Location = location;
		System.Windows.Forms.RadioButton radioButton23 = this.optBasic;
		margin = new System.Windows.Forms.Padding(0);
		radioButton23.Margin = margin;
		this.optBasic.Name = "optBasic";
		System.Windows.Forms.RadioButton radioButton24 = this.optBasic;
		size = new System.Drawing.Size(82, 17);
		radioButton24.Size = size;
		this.optBasic.TabIndex = 0;
		this.optBasic.TabStop = true;
		this.optBasic.Text = "Basic";
		this.optBasic.UseVisualStyleBackColor = true;
		this.GroupBox14.Controls.Add(this.ItemNotForDiscount);
		this.GroupBox14.Controls.Add(this.chkWebItem);
		this.GroupBox14.Controls.Add(this.chkPriceChangeAllow);
		this.GroupBox14.Controls.Add(this.chkAllowBelowCost);
		this.GroupBox14.Controls.Add(this.chkSetDefault);
		this.GroupBox14.Controls.Add(this.cmbCurrency);
		this.GroupBox14.Controls.Add(this.Label8);
		this.GroupBox14.Controls.Add(this.chkFloatingPrice);
		this.GroupBox14.Controls.Add(this.chkNoBarcodePrint);
		this.GroupBox14.Controls.Add(this.chkUserPrice);
		this.GroupBox14.Controls.Add(this.chkSetDefaultSizeColor);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox14;
		location = new System.Drawing.Point(577, 427);
		groupBox25.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox14;
		size = new System.Drawing.Size(433, 80);
		groupBox26.Size = size;
		this.GroupBox14.TabIndex = 12;
		this.GroupBox14.TabStop = false;
		this.ItemNotForDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox itemNotForDiscount = this.ItemNotForDiscount;
		location = new System.Drawing.Point(306, 33);
		itemNotForDiscount.Location = location;
		this.ItemNotForDiscount.Name = "ItemNotForDiscount";
		System.Windows.Forms.CheckBox itemNotForDiscount2 = this.ItemNotForDiscount;
		size = new System.Drawing.Size(114, 24);
		itemNotForDiscount2.Size = size;
		this.ItemNotForDiscount.TabIndex = 17;
		this.ItemNotForDiscount.Text = "Not For Discount";
		this.ItemNotForDiscount.UseVisualStyleBackColor = true;
		this.chkWebItem.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkWebItem;
		location = new System.Drawing.Point(306, 60);
		checkBox.Location = location;
		this.chkWebItem.Name = "chkWebItem";
		System.Windows.Forms.CheckBox checkBox2 = this.chkWebItem;
		size = new System.Drawing.Size(114, 17);
		checkBox2.Size = size;
		this.chkWebItem.TabIndex = 16;
		this.chkWebItem.Text = "Web Item";
		this.chkWebItem.UseVisualStyleBackColor = true;
		this.chkPriceChangeAllow.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPriceChangeAllow;
		location = new System.Drawing.Point(144, 60);
		checkBox3.Location = location;
		this.chkPriceChangeAllow.Name = "chkPriceChangeAllow";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPriceChangeAllow;
		size = new System.Drawing.Size(116, 17);
		checkBox4.Size = size;
		this.chkPriceChangeAllow.TabIndex = 15;
		this.chkPriceChangeAllow.Text = "Allow price change";
		this.chkPriceChangeAllow.UseVisualStyleBackColor = true;
		this.chkAllowBelowCost.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAllowBelowCost;
		location = new System.Drawing.Point(9, 61);
		checkBox5.Location = location;
		this.chkAllowBelowCost.Name = "chkAllowBelowCost";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAllowBelowCost;
		size = new System.Drawing.Size(129, 17);
		checkBox6.Size = size;
		this.chkAllowBelowCost.TabIndex = 14;
		this.chkAllowBelowCost.Text = "Allow below cost sale";
		this.chkAllowBelowCost.UseVisualStyleBackColor = true;
		this.chkSetDefault.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSetDefault;
		location = new System.Drawing.Point(306, 60);
		checkBox7.Location = location;
		this.chkSetDefault.Name = "chkSetDefault";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSetDefault;
		size = new System.Drawing.Size(114, 17);
		checkBox8.Size = size;
		this.chkSetDefault.TabIndex = 0;
		this.chkSetDefault.Text = "Set Default";
		this.chkSetDefault.UseVisualStyleBackColor = true;
		this.chkSetDefault.Visible = false;
		this.cmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbCurrency.Enabled = false;
		this.cmbCurrency.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox31 = this.cmbCurrency;
		location = new System.Drawing.Point(227, 35);
		comboBox31.Location = location;
		this.cmbCurrency.Name = "cmbCurrency";
		System.Windows.Forms.ComboBox comboBox32 = this.cmbCurrency;
		size = new System.Drawing.Size(78, 21);
		comboBox32.Size = size;
		this.cmbCurrency.TabIndex = 13;
		System.Windows.Forms.Label label59 = this.Label8;
		location = new System.Drawing.Point(144, 38);
		label59.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label60 = this.Label8;
		size = new System.Drawing.Size(82, 13);
		label60.Size = size;
		this.Label8.TabIndex = 5;
		this.Label8.Text = "Select Currency";
		this.chkFloatingPrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox9 = this.chkFloatingPrice;
		location = new System.Drawing.Point(144, 11);
		checkBox9.Location = location;
		this.chkFloatingPrice.Name = "chkFloatingPrice";
		System.Windows.Forms.CheckBox checkBox10 = this.chkFloatingPrice;
		size = new System.Drawing.Size(116, 17);
		checkBox10.Size = size;
		this.chkFloatingPrice.TabIndex = 4;
		this.chkFloatingPrice.Text = "Floating Price";
		this.chkFloatingPrice.UseVisualStyleBackColor = true;
		this.chkNoBarcodePrint.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox11 = this.chkNoBarcodePrint;
		location = new System.Drawing.Point(306, 11);
		checkBox11.Location = location;
		this.chkNoBarcodePrint.Name = "chkNoBarcodePrint";
		System.Windows.Forms.CheckBox checkBox12 = this.chkNoBarcodePrint;
		size = new System.Drawing.Size(114, 17);
		checkBox12.Size = size;
		this.chkNoBarcodePrint.TabIndex = 3;
		this.chkNoBarcodePrint.Text = "No Barcode Print";
		this.chkNoBarcodePrint.UseVisualStyleBackColor = true;
		this.chkUserPrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox13 = this.chkUserPrice;
		location = new System.Drawing.Point(9, 11);
		checkBox13.Location = location;
		this.chkUserPrice.Name = "chkUserPrice";
		System.Windows.Forms.CheckBox checkBox14 = this.chkUserPrice;
		size = new System.Drawing.Size(129, 17);
		checkBox14.Size = size;
		this.chkUserPrice.TabIndex = 1;
		this.chkUserPrice.Text = "User Price";
		this.chkUserPrice.UseVisualStyleBackColor = true;
		this.chkSetDefaultSizeColor.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox15 = this.chkSetDefaultSizeColor;
		location = new System.Drawing.Point(9, 37);
		checkBox15.Location = location;
		this.chkSetDefaultSizeColor.Name = "chkSetDefaultSizeColor";
		System.Windows.Forms.CheckBox checkBox16 = this.chkSetDefaultSizeColor;
		size = new System.Drawing.Size(129, 17);
		checkBox16.Size = size;
		this.chkSetDefaultSizeColor.TabIndex = 2;
		this.chkSetDefaultSizeColor.Text = "Default Size && Color";
		this.chkSetDefaultSizeColor.UseVisualStyleBackColor = true;
		this.grpMisc.Controls.Add(this.chkRFID);
		this.grpMisc.Controls.Add(this.txtInternalComments);
		this.grpMisc.Controls.Add(this.lblInternalComments);
		this.grpMisc.Controls.Add(this.lblProductIndex);
		this.grpMisc.Controls.Add(this.lblTechnicalDetail);
		this.grpMisc.Controls.Add(this.lblProductCreationDate);
		this.grpMisc.Controls.Add(this.dtCreationDate);
		this.grpMisc.Controls.Add(this.chkActiveProduct);
		this.grpMisc.Controls.Add(this.txtTechDetails);
		this.grpMisc.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.grpMisc;
		location = new System.Drawing.Point(577, 1);
		groupBox27.Location = location;
		this.grpMisc.Name = "grpMisc";
		System.Windows.Forms.GroupBox groupBox28 = this.grpMisc;
		size = new System.Drawing.Size(433, 118);
		groupBox28.Size = size;
		this.grpMisc.TabIndex = 10;
		this.grpMisc.TabStop = false;
		this.chkRFID.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox17 = this.chkRFID;
		location = new System.Drawing.Point(121, 18);
		checkBox17.Location = location;
		this.chkRFID.Name = "chkRFID";
		System.Windows.Forms.CheckBox checkBox18 = this.chkRFID;
		size = new System.Drawing.Size(75, 18);
		checkBox18.Size = size;
		this.chkRFID.TabIndex = 10;
		this.chkRFID.Text = "RFID";
		this.chkRFID.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox27 = this.txtInternalComments;
		location = new System.Drawing.Point(121, 79);
		textBox27.Location = location;
		this.txtInternalComments.MaxLength = 999;
		this.txtInternalComments.Multiline = true;
		this.txtInternalComments.Name = "txtInternalComments";
		System.Windows.Forms.TextBox textBox28 = this.txtInternalComments;
		size = new System.Drawing.Size(299, 34);
		textBox28.Size = size;
		this.txtInternalComments.TabIndex = 9;
		System.Windows.Forms.Label label61 = this.lblInternalComments;
		location = new System.Drawing.Point(10, 89);
		label61.Location = location;
		this.lblInternalComments.Name = "lblInternalComments";
		System.Windows.Forms.Label label62 = this.lblInternalComments;
		size = new System.Drawing.Size(100, 15);
		label62.Size = size;
		this.lblInternalComments.TabIndex = 8;
		this.lblInternalComments.Text = "Internal Comments";
		System.Windows.Forms.Label label63 = this.lblProductIndex;
		location = new System.Drawing.Point(8, 0);
		label63.Location = location;
		this.lblProductIndex.Name = "lblProductIndex";
		this.lblProductIndex.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.Label label64 = this.lblProductIndex;
		size = new System.Drawing.Size(414, 18);
		label64.Size = size;
		this.lblProductIndex.TabIndex = 7;
		this.lblProductIndex.Text = "Product N of M";
		this.lblProductIndex.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		System.Windows.Forms.Label label65 = this.lblTechnicalDetail;
		location = new System.Drawing.Point(10, 50);
		label65.Location = location;
		this.lblTechnicalDetail.Name = "lblTechnicalDetail";
		System.Windows.Forms.Label label66 = this.lblTechnicalDetail;
		size = new System.Drawing.Size(100, 15);
		label66.Size = size;
		this.lblTechnicalDetail.TabIndex = 2;
		this.lblTechnicalDetail.Text = "Technical Detail";
		System.Windows.Forms.Label label67 = this.lblProductCreationDate;
		location = new System.Drawing.Point(224, 21);
		label67.Location = location;
		this.lblProductCreationDate.Name = "lblProductCreationDate";
		System.Windows.Forms.Label label68 = this.lblProductCreationDate;
		size = new System.Drawing.Size(80, 15);
		label68.Size = size;
		this.lblProductCreationDate.TabIndex = 1;
		this.lblProductCreationDate.Text = "Creation Date";
		this.dtCreationDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtCreationDate;
		location = new System.Drawing.Point(309, 18);
		dateTimePicker3.Location = location;
		this.dtCreationDate.Name = "dtCreationDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtCreationDate;
		size = new System.Drawing.Size(111, 20);
		dateTimePicker4.Size = size;
		this.dtCreationDate.TabIndex = 2;
		this.chkActiveProduct.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkActiveProduct.Checked = true;
		this.chkActiveProduct.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkActiveProduct.Enabled = false;
		System.Windows.Forms.CheckBox checkBox19 = this.chkActiveProduct;
		location = new System.Drawing.Point(6, 17);
		checkBox19.Location = location;
		this.chkActiveProduct.Name = "chkActiveProduct";
		System.Windows.Forms.CheckBox checkBox20 = this.chkActiveProduct;
		size = new System.Drawing.Size(75, 18);
		checkBox20.Size = size;
		this.chkActiveProduct.TabIndex = 0;
		this.chkActiveProduct.Text = "Active";
		this.chkActiveProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox29 = this.txtTechDetails;
		location = new System.Drawing.Point(121, 41);
		textBox29.Location = location;
		this.txtTechDetails.MaxLength = 999;
		this.txtTechDetails.Multiline = true;
		this.txtTechDetails.Name = "txtTechDetails";
		System.Windows.Forms.TextBox textBox30 = this.txtTechDetails;
		size = new System.Drawing.Size(299, 34);
		textBox30.Size = size;
		this.txtTechDetails.TabIndex = 3;
		this.grpSizeColor.Controls.Add(this.pnlProductCodeOnly);
		this.grpSizeColor.Controls.Add(this.lblCombinationsCount);
		this.grpSizeColor.Controls.Add(this.lblSizesCount);
		this.grpSizeColor.Controls.Add(this.btnAddCombination);
		this.grpSizeColor.Controls.Add(this.grdCombinations);
		this.grpSizeColor.Controls.Add(this.btnAllSizes);
		this.grpSizeColor.Controls.Add(this.btnAddSize);
		this.grpSizeColor.Controls.Add(this.btnInvertSizes);
		this.grpSizeColor.Controls.Add(this.grdSizes);
		this.grpSizeColor.Controls.Add(this.btntAllCombinations);
		this.grpSizeColor.Controls.Add(this.btnInvertCombinations);
		this.grpSizeColor.Controls.Add(this.lblColorList);
		this.grpSizeColor.Controls.Add(this.lblSizeList);
		this.grpSizeColor.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox29 = this.grpSizeColor;
		location = new System.Drawing.Point(577, 160);
		groupBox29.Location = location;
		this.grpSizeColor.Name = "grpSizeColor";
		System.Windows.Forms.GroupBox groupBox30 = this.grpSizeColor;
		size = new System.Drawing.Size(433, 265);
		groupBox30.Size = size;
		this.grpSizeColor.TabIndex = 11;
		this.grpSizeColor.TabStop = false;
		this.pnlProductCodeOnly.Controls.Add(this.grpBoxInvLevel);
		System.Windows.Forms.Panel panel = this.pnlProductCodeOnly;
		location = new System.Drawing.Point(9, 17);
		panel.Location = location;
		this.pnlProductCodeOnly.Name = "pnlProductCodeOnly";
		System.Windows.Forms.Panel panel2 = this.pnlProductCodeOnly;
		size = new System.Drawing.Size(418, 248);
		panel2.Size = size;
		this.pnlProductCodeOnly.TabIndex = 1;
		this.grpBoxInvLevel.Controls.Add(this.txtMaximum);
		this.grpBoxInvLevel.Controls.Add(this.lblMax);
		this.grpBoxInvLevel.Controls.Add(this.txtOptimal);
		this.grpBoxInvLevel.Controls.Add(this.lblOpt);
		this.grpBoxInvLevel.Controls.Add(this.txtMinimum);
		this.grpBoxInvLevel.Controls.Add(this.lblMin);
		System.Windows.Forms.GroupBox groupBox31 = this.grpBoxInvLevel;
		location = new System.Drawing.Point(6, 8);
		groupBox31.Location = location;
		this.grpBoxInvLevel.Name = "grpBoxInvLevel";
		System.Windows.Forms.GroupBox groupBox32 = this.grpBoxInvLevel;
		size = new System.Drawing.Size(405, 87);
		groupBox32.Size = size;
		this.grpBoxInvLevel.TabIndex = 1;
		this.grpBoxInvLevel.TabStop = false;
		this.grpBoxInvLevel.Text = "Inventory Level";
		System.Windows.Forms.TextBox textBox31 = this.txtMaximum;
		location = new System.Drawing.Point(269, 44);
		textBox31.Location = location;
		this.txtMaximum.MaxLength = 7;
		this.txtMaximum.Name = "txtMaximum";
		System.Windows.Forms.TextBox textBox32 = this.txtMaximum;
		size = new System.Drawing.Size(107, 20);
		textBox32.Size = size;
		this.txtMaximum.TabIndex = 3;
		this.txtMaximum.Tag = "";
		this.txtMaximum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label69 = this.lblMax;
		location = new System.Drawing.Point(266, 22);
		label69.Location = location;
		this.lblMax.Name = "lblMax";
		System.Windows.Forms.Label label70 = this.lblMax;
		size = new System.Drawing.Size(107, 15);
		label70.Size = size;
		this.lblMax.TabIndex = 42;
		this.lblMax.Text = "Maximum";
		System.Windows.Forms.TextBox textBox33 = this.txtOptimal;
		location = new System.Drawing.Point(139, 44);
		textBox33.Location = location;
		this.txtOptimal.MaxLength = 7;
		this.txtOptimal.Name = "txtOptimal";
		System.Windows.Forms.TextBox textBox34 = this.txtOptimal;
		size = new System.Drawing.Size(107, 20);
		textBox34.Size = size;
		this.txtOptimal.TabIndex = 2;
		this.txtOptimal.Tag = "";
		this.txtOptimal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label71 = this.lblOpt;
		location = new System.Drawing.Point(136, 22);
		label71.Location = location;
		this.lblOpt.Name = "lblOpt";
		System.Windows.Forms.Label label72 = this.lblOpt;
		size = new System.Drawing.Size(107, 15);
		label72.Size = size;
		this.lblOpt.TabIndex = 40;
		this.lblOpt.Text = "Optimal";
		System.Windows.Forms.TextBox textBox35 = this.txtMinimum;
		location = new System.Drawing.Point(12, 44);
		textBox35.Location = location;
		this.txtMinimum.MaxLength = 7;
		this.txtMinimum.Name = "txtMinimum";
		System.Windows.Forms.TextBox textBox36 = this.txtMinimum;
		size = new System.Drawing.Size(107, 20);
		textBox36.Size = size;
		this.txtMinimum.TabIndex = 1;
		this.txtMinimum.Tag = "";
		this.txtMinimum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label73 = this.lblMin;
		location = new System.Drawing.Point(9, 22);
		label73.Location = location;
		this.lblMin.Name = "lblMin";
		System.Windows.Forms.Label label74 = this.lblMin;
		size = new System.Drawing.Size(107, 15);
		label74.Size = size;
		this.lblMin.TabIndex = 38;
		this.lblMin.Text = "Minimum";
		System.Windows.Forms.Label label75 = this.lblCombinationsCount;
		location = new System.Drawing.Point(205, 323);
		label75.Location = location;
		this.lblCombinationsCount.Name = "lblCombinationsCount";
		System.Windows.Forms.Label label76 = this.lblCombinationsCount;
		size = new System.Drawing.Size(100, 15);
		label76.Size = size;
		this.lblCombinationsCount.TabIndex = 85;
		this.lblCombinationsCount.Text = "[0/0]";
		System.Windows.Forms.Label label77 = this.lblSizesCount;
		location = new System.Drawing.Point(12, 323);
		label77.Location = location;
		this.lblSizesCount.Name = "lblSizesCount";
		System.Windows.Forms.Label label78 = this.lblSizesCount;
		size = new System.Drawing.Size(100, 15);
		label78.Size = size;
		this.lblSizesCount.TabIndex = 84;
		this.lblSizesCount.Text = "[0/0]";
		this.btnAddCombination.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddCombination.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddCombination.BackgroundImage");
		this.btnAddCombination.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddCombination.ImageKey = "(none)";
		System.Windows.Forms.Button button27 = this.btnAddCombination;
		location = new System.Drawing.Point(401, 91);
		button27.Location = location;
		this.btnAddCombination.Name = "btnAddCombination";
		System.Windows.Forms.Button button28 = this.btnAddCombination;
		size = new System.Drawing.Size(20, 21);
		button28.Size = size;
		this.btnAddCombination.TabIndex = 82;
		this.btnAddCombination.TabStop = false;
		this.btnAddCombination.Tag = "HideText";
		this.btnAddCombination.Text = " F";
		this.btnAddCombination.UseVisualStyleBackColor = true;
		this.grdCombinations.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdCombinations_DesignTimeLayout.LayoutString");
		this.grdCombinations.DesignTimeLayout = gridEXLayout;
		this.grdCombinations.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCombinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdCombinations.GroupByBoxVisible = false;
		this.grdCombinations.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdCombinations;
		location = new System.Drawing.Point(207, 43);
		gridEX.Location = location;
		this.grdCombinations.Name = "grdCombinations";
		this.grdCombinations.ScrollBars = Janus.Windows.GridEX.ScrollBars.Vertical;
		this.grdCombinations.SelectionMode = Janus.Windows.GridEX.SelectionMode.MultipleSelection;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdCombinations;
		size = new System.Drawing.Size(190, 218);
		gridEX2.Size = size;
		this.grdCombinations.TabIndex = 6;
		this.grdCombinations.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCombinations.Tag = "NotSearchScreen";
		this.btnAllSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this.btnAllSizes;
		location = new System.Drawing.Point(167, 41);
		button29.Location = location;
		System.Windows.Forms.Button button30 = this.btnAllSizes;
		margin = new System.Windows.Forms.Padding(0);
		button30.Margin = margin;
		this.btnAllSizes.Name = "btnAllSizes";
		System.Windows.Forms.Button button31 = this.btnAllSizes;
		size = new System.Drawing.Size(20, 22);
		button31.Size = size;
		this.btnAllSizes.TabIndex = 2;
		this.btnAllSizes.Tag = "HideText";
		this.btnAllSizes.Text = "A";
		this.btnAllSizes.UseVisualStyleBackColor = true;
		this.btnAddSize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddSize.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddSize.BackgroundImage");
		this.btnAddSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddSize.ImageKey = "(none)";
		System.Windows.Forms.Button button32 = this.btnAddSize;
		location = new System.Drawing.Point(167, 91);
		button32.Location = location;
		this.btnAddSize.Name = "btnAddSize";
		System.Windows.Forms.Button button33 = this.btnAddSize;
		size = new System.Drawing.Size(20, 21);
		button33.Size = size;
		this.btnAddSize.TabIndex = 83;
		this.btnAddSize.TabStop = false;
		this.btnAddSize.Tag = "HideText";
		this.btnAddSize.Text = " F";
		this.btnAddSize.UseVisualStyleBackColor = true;
		this.btnInvertSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button34 = this.btnInvertSizes;
		location = new System.Drawing.Point(167, 66);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnInvertSizes;
		margin = new System.Windows.Forms.Padding(0);
		button35.Margin = margin;
		this.btnInvertSizes.Name = "btnInvertSizes";
		System.Windows.Forms.Button button36 = this.btnInvertSizes;
		size = new System.Drawing.Size(20, 22);
		button36.Size = size;
		this.btnInvertSizes.TabIndex = 3;
		this.btnInvertSizes.Tag = "HideText";
		this.btnInvertSizes.Text = "I";
		this.btnInvertSizes.UseVisualStyleBackColor = true;
		this.grdSizes.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = resources.GetString("grdSizes_DesignTimeLayout.LayoutString");
		this.grdSizes.DesignTimeLayout = gridEXLayout2;
		this.grdSizes.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSizes.GroupByBoxVisible = false;
		this.grdSizes.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSizes;
		location = new System.Drawing.Point(9, 41);
		gridEX3.Location = location;
		this.grdSizes.Name = "grdSizes";
		this.grdSizes.ScrollBars = Janus.Windows.GridEX.ScrollBars.Vertical;
		this.grdSizes.SelectionMode = Janus.Windows.GridEX.SelectionMode.MultipleSelection;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSizes;
		size = new System.Drawing.Size(154, 217);
		gridEX4.Size = size;
		this.grdSizes.TabIndex = 1;
		this.grdSizes.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSizes.Tag = "NotSearchScreen";
		this.btntAllCombinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this.btntAllCombinations;
		location = new System.Drawing.Point(401, 43);
		button37.Location = location;
		System.Windows.Forms.Button button38 = this.btntAllCombinations;
		margin = new System.Windows.Forms.Padding(0);
		button38.Margin = margin;
		this.btntAllCombinations.Name = "btntAllCombinations";
		System.Windows.Forms.Button button39 = this.btntAllCombinations;
		size = new System.Drawing.Size(20, 22);
		button39.Size = size;
		this.btntAllCombinations.TabIndex = 7;
		this.btntAllCombinations.Tag = "HideText";
		this.btntAllCombinations.Text = "A";
		this.btntAllCombinations.UseVisualStyleBackColor = true;
		this.btnInvertCombinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button40 = this.btnInvertCombinations;
		location = new System.Drawing.Point(401, 66);
		button40.Location = location;
		System.Windows.Forms.Button button41 = this.btnInvertCombinations;
		margin = new System.Windows.Forms.Padding(0);
		button41.Margin = margin;
		this.btnInvertCombinations.Name = "btnInvertCombinations";
		System.Windows.Forms.Button button42 = this.btnInvertCombinations;
		size = new System.Drawing.Size(20, 22);
		button42.Size = size;
		this.btnInvertCombinations.TabIndex = 8;
		this.btnInvertCombinations.Tag = "HideText";
		this.btnInvertCombinations.Text = "I";
		this.btnInvertCombinations.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label79 = this.lblColorList;
		location = new System.Drawing.Point(203, 20);
		label79.Location = location;
		this.lblColorList.Name = "lblColorList";
		System.Windows.Forms.Label label80 = this.lblColorList;
		size = new System.Drawing.Size(175, 15);
		label80.Size = size;
		this.lblColorList.TabIndex = 5;
		this.lblColorList.Text = "Product Combinations";
		System.Windows.Forms.Label label81 = this.lblSizeList;
		location = new System.Drawing.Point(8, 17);
		label81.Location = location;
		this.lblSizeList.Name = "lblSizeList";
		System.Windows.Forms.Label label82 = this.lblSizeList;
		size = new System.Drawing.Size(175, 15);
		label82.Size = size;
		this.lblSizeList.TabIndex = 0;
		this.lblSizeList.Text = "Product Sizes";
		this.grpShopDefinition.Controls.Add(this.txtHSCode);
		this.grpShopDefinition.Controls.Add(this.Label10);
		this.grpShopDefinition.Controls.Add(this.btnDeletePict);
		this.grpShopDefinition.Controls.Add(this.btnAddTemplate);
		this.grpShopDefinition.Controls.Add(this.btnAddLineItem);
		this.grpShopDefinition.Controls.Add(this.btnRefresh);
		this.grpShopDefinition.Controls.Add(this.btnSetDefaultValue);
		this.grpShopDefinition.Controls.Add(this.btnResetDefaultValues);
		this.grpShopDefinition.Controls.Add(this.btnProductPicture);
		this.grpShopDefinition.Controls.Add(this.pbProductImage);
		this.grpShopDefinition.Controls.Add(this.UiCtrlProductCode1);
		this.grpShopDefinition.Controls.Add(this.lblLineItem);
		this.grpShopDefinition.Controls.Add(this.ddlLineItem);
		this.grpShopDefinition.Controls.Add(this.txtVendorCode);
		this.grpShopDefinition.Controls.Add(this.lblVendorCode);
		this.grpShopDefinition.Controls.Add(this.lblProductCode);
		this.grpShopDefinition.Controls.Add(this.txtName);
		this.grpShopDefinition.Controls.Add(this.lblProductName);
		this.grpShopDefinition.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.grpShopDefinition;
		location = new System.Drawing.Point(9, 1);
		groupBox33.Location = location;
		this.grpShopDefinition.Name = "grpShopDefinition";
		System.Windows.Forms.GroupBox groupBox34 = this.grpShopDefinition;
		size = new System.Drawing.Size(559, 116);
		groupBox34.Size = size;
		this.grpShopDefinition.TabIndex = 0;
		this.grpShopDefinition.TabStop = false;
		System.Windows.Forms.TextBox textBox37 = this.txtHSCode;
		location = new System.Drawing.Point(113, 86);
		textBox37.Location = location;
		this.txtHSCode.MaxLength = 8;
		this.txtHSCode.Name = "txtHSCode";
		System.Windows.Forms.TextBox textBox38 = this.txtHSCode;
		size = new System.Drawing.Size(133, 20);
		textBox38.Size = size;
		this.txtHSCode.TabIndex = 3;
		this.txtHSCode.Tag = "";
		System.Windows.Forms.Label label83 = this.Label10;
		location = new System.Drawing.Point(8, 89);
		label83.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label84 = this.Label10;
		size = new System.Drawing.Size(63, 15);
		label84.Size = size;
		this.Label10.TabIndex = 55;
		this.Label10.Text = "HS Code";
		this.btnDeletePict.AutoSize = true;
		this.btnDeletePict.LinkColor = System.Drawing.Color.Red;
		System.Windows.Forms.LinkLabel linkLabel = this.btnDeletePict;
		location = new System.Drawing.Point(496, 14);
		linkLabel.Location = location;
		this.btnDeletePict.Name = "btnDeletePict";
		System.Windows.Forms.LinkLabel linkLabel2 = this.btnDeletePict;
		size = new System.Drawing.Size(14, 13);
		linkLabel2.Size = size;
		this.btnDeletePict.TabIndex = 54;
		this.btnDeletePict.TabStop = true;
		this.btnDeletePict.Text = "X";
		this.btnAddTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddTemplate.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddTemplate.BackgroundImage");
		this.btnAddTemplate.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddTemplate.ImageKey = "Help.ico";
		System.Windows.Forms.Button button43 = this.btnAddTemplate;
		location = new System.Drawing.Point(272, 39);
		button43.Location = location;
		this.btnAddTemplate.Name = "btnAddTemplate";
		System.Windows.Forms.Button button44 = this.btnAddTemplate;
		size = new System.Drawing.Size(20, 21);
		button44.Size = size;
		this.btnAddTemplate.TabIndex = 6;
		this.btnAddTemplate.TabStop = false;
		this.btnAddTemplate.Tag = "HideText";
		this.btnAddTemplate.Text = " F";
		this.btnAddTemplate.UseVisualStyleBackColor = true;
		this.btnAddLineItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAddLineItem.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddLineItem.BackgroundImage");
		this.btnAddLineItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddLineItem.ImageKey = "Help.ico";
		System.Windows.Forms.Button button45 = this.btnAddLineItem;
		location = new System.Drawing.Point(246, 14);
		button45.Location = location;
		this.btnAddLineItem.Name = "btnAddLineItem";
		System.Windows.Forms.Button button46 = this.btnAddLineItem;
		size = new System.Drawing.Size(20, 21);
		button46.Size = size;
		this.btnAddLineItem.TabIndex = 2;
		this.btnAddLineItem.TabStop = false;
		this.btnAddLineItem.Tag = "HideText";
		this.btnAddLineItem.Text = " F";
		this.btnAddLineItem.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button47 = this.btnRefresh;
		location = new System.Drawing.Point(271, 14);
		button47.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button48 = this.btnRefresh;
		size = new System.Drawing.Size(60, 21);
		button48.Size = size;
		this.btnRefresh.TabIndex = 5;
		this.btnRefresh.Text = "Refresh";
		this.btnRefresh.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button49 = this.btnSetDefaultValue;
		location = new System.Drawing.Point(337, 39);
		button49.Location = location;
		this.btnSetDefaultValue.Name = "btnSetDefaultValue";
		System.Windows.Forms.Button button50 = this.btnSetDefaultValue;
		size = new System.Drawing.Size(89, 21);
		button50.Size = size;
		this.btnSetDefaultValue.TabIndex = 8;
		this.btnSetDefaultValue.Text = "Set Default";
		this.btnSetDefaultValue.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button51 = this.btnResetDefaultValues;
		location = new System.Drawing.Point(337, 14);
		button51.Location = location;
		this.btnResetDefaultValues.Name = "btnResetDefaultValues";
		System.Windows.Forms.Button button52 = this.btnResetDefaultValues;
		size = new System.Drawing.Size(89, 21);
		button52.Size = size;
		this.btnResetDefaultValues.TabIndex = 7;
		this.btnResetDefaultValues.Text = "Reset Default";
		this.btnResetDefaultValues.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button53 = this.btnProductPicture;
		location = new System.Drawing.Point(431, 94);
		button53.Location = location;
		this.btnProductPicture.Name = "btnProductPicture";
		System.Windows.Forms.Button button54 = this.btnProductPicture;
		size = new System.Drawing.Size(82, 21);
		button54.Size = size;
		this.btnProductPicture.TabIndex = 10;
		this.btnProductPicture.Text = "Select Image";
		this.btnProductPicture.UseVisualStyleBackColor = true;
		this.pbProductImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.pbProductImage.Image = (System.Drawing.Image)resources.GetObject("pbProductImage.Image");
		System.Windows.Forms.PictureBox pictureBox = this.pbProductImage;
		location = new System.Drawing.Point(432, 9);
		pictureBox.Location = location;
		this.pbProductImage.Name = "pbProductImage";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbProductImage;
		size = new System.Drawing.Size(81, 81);
		pictureBox2.Size = size;
		this.pbProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pbProductImage.TabIndex = 28;
		this.pbProductImage.TabStop = false;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = true;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = this.ddlLineItem;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(113, 39);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.F3;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.F4;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.F2;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(153, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 1;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.ddlLineItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlLineItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox33 = this.ddlLineItem;
		location = new System.Drawing.Point(113, 14);
		comboBox33.Location = location;
		this.ddlLineItem.Name = "ddlLineItem";
		System.Windows.Forms.ComboBox comboBox34 = this.ddlLineItem;
		size = new System.Drawing.Size(133, 21);
		comboBox34.Size = size;
		this.ddlLineItem.TabIndex = 0;
		System.Windows.Forms.Label label85 = this.lblLineItem;
		location = new System.Drawing.Point(7, 17);
		label85.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label86 = this.lblLineItem;
		size = new System.Drawing.Size(100, 15);
		label86.Size = size;
		this.lblLineItem.TabIndex = 0;
		this.lblLineItem.Text = "Line Item";
		System.Windows.Forms.TextBox textBox39 = this.txtVendorCode;
		location = new System.Drawing.Point(336, 85);
		textBox39.Location = location;
		this.txtVendorCode.MaxLength = 50;
		this.txtVendorCode.Name = "txtVendorCode";
		System.Windows.Forms.TextBox textBox40 = this.txtVendorCode;
		size = new System.Drawing.Size(88, 20);
		textBox40.Size = size;
		this.txtVendorCode.TabIndex = 4;
		this.txtVendorCode.Tag = "";
		System.Windows.Forms.Label label87 = this.lblVendorCode;
		location = new System.Drawing.Point(255, 89);
		label87.Location = location;
		this.lblVendorCode.Name = "lblVendorCode";
		System.Windows.Forms.Label label88 = this.lblVendorCode;
		size = new System.Drawing.Size(75, 15);
		label88.Size = size;
		this.lblVendorCode.TabIndex = 6;
		this.lblVendorCode.Text = "Vendor Code";
		System.Windows.Forms.Label label89 = this.lblProductCode;
		location = new System.Drawing.Point(7, 42);
		label89.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label90 = this.lblProductCode;
		size = new System.Drawing.Size(100, 15);
		label90.Size = size;
		this.lblProductCode.TabIndex = 2;
		this.lblProductCode.Text = "Product Code";
		System.Windows.Forms.TextBox textBox41 = this.txtName;
		location = new System.Drawing.Point(113, 63);
		textBox41.Location = location;
		this.txtName.MaxLength = 250;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox42 = this.txtName;
		size = new System.Drawing.Size(311, 20);
		textBox42.Size = size;
		this.txtName.TabIndex = 2;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label91 = this.lblProductName;
		location = new System.Drawing.Point(7, 66);
		label91.Location = location;
		this.lblProductName.Name = "lblProductName";
		System.Windows.Forms.Label label92 = this.lblProductName;
		size = new System.Drawing.Size(100, 15);
		label92.Size = size;
		this.lblProductName.TabIndex = 4;
		this.lblProductName.Text = "Product Name";
		this.TabPgProductPrice.Controls.Add(this.GroupBox12);
		this.TabPgProductPrice.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabPgProductPrice = this.TabPgProductPrice;
		location = new System.Drawing.Point(4, 22);
		tabPgProductPrice.Location = location;
		this.TabPgProductPrice.Name = "TabPgProductPrice";
		System.Windows.Forms.TabPage tabPgProductPrice2 = this.TabPgProductPrice;
		margin = new System.Windows.Forms.Padding(3);
		tabPgProductPrice2.Padding = margin;
		System.Windows.Forms.TabPage tabPgProductPrice3 = this.TabPgProductPrice;
		size = new System.Drawing.Size(1020, 531);
		tabPgProductPrice3.Size = size;
		this.TabPgProductPrice.TabIndex = 1;
		this.TabPgProductPrice.Text = "Product Price";
		this.TabPgProductPrice.UseVisualStyleBackColor = true;
		this.GroupBox12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox12.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox12.Controls.Add(this.grdProductPrice);
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox12;
		location = new System.Drawing.Point(8, 246);
		groupBox35.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox12;
		size = new System.Drawing.Size(1003, 274);
		groupBox36.Size = size;
		this.GroupBox12.TabIndex = 1;
		this.GroupBox12.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdProductPrice;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.grdProductPrice.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProductPrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdProductPrice.ColumnAutoResize = true;
		this.grdProductPrice.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductPrice.EmptyRows = true;
		this.grdProductPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdProductPrice.GroupByBoxVisible = false;
		this.grdProductPrice.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdProductPrice;
		location = new System.Drawing.Point(4, 40);
		gridEX5.Location = location;
		this.grdProductPrice.Name = "grdProductPrice";
		this.grdProductPrice.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdProductPrice;
		size = new System.Drawing.Size(996, 223);
		gridEX6.Size = size;
		this.grdProductPrice.TabIndex = 1;
		this.grdProductPrice.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductPrice.Tag = "NotSearchScreen";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.lblProductCombinationsCount);
		this.GroupBox7.Controls.Add(this.lblProductSizesCount);
		this.GroupBox7.Controls.Add(this.lblProductCombinbations);
		this.GroupBox7.Controls.Add(this.btnAllProductCombinatons);
		this.GroupBox7.Controls.Add(this.btnInvertProductCombinations);
		this.GroupBox7.Controls.Add(this.grdProductCombinations);
		this.GroupBox7.Controls.Add(this.lblProductSizes);
		this.GroupBox7.Controls.Add(this.btnAllProductSizes);
		this.GroupBox7.Controls.Add(this.btnInvertProductSizes);
		this.GroupBox7.Controls.Add(this.grdProductSizes);
		this.GroupBox7.Controls.Add(this.GroupBox9);
		this.GroupBox7.Controls.Add(this.lblProductInfo1);
		this.GroupBox7.Controls.Add(this.pnlPriceSizeColor);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox7;
		location = new System.Drawing.Point(8, 6);
		groupBox37.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox7;
		size = new System.Drawing.Size(1003, 234);
		groupBox38.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.Label label93 = this.lblProductCombinationsCount;
		location = new System.Drawing.Point(240, 201);
		label93.Location = location;
		this.lblProductCombinationsCount.Name = "lblProductCombinationsCount";
		System.Windows.Forms.Label label94 = this.lblProductCombinationsCount;
		size = new System.Drawing.Size(100, 15);
		label94.Size = size;
		this.lblProductCombinationsCount.TabIndex = 12;
		this.lblProductCombinationsCount.Text = "[0/0]";
		System.Windows.Forms.Label label95 = this.lblProductSizesCount;
		location = new System.Drawing.Point(13, 201);
		label95.Location = location;
		this.lblProductSizesCount.Name = "lblProductSizesCount";
		System.Windows.Forms.Label label96 = this.lblProductSizesCount;
		size = new System.Drawing.Size(100, 15);
		label96.Size = size;
		this.lblProductSizesCount.TabIndex = 11;
		this.lblProductSizesCount.Text = "[0/0]";
		System.Windows.Forms.Label label97 = this.lblProductCombinbations;
		location = new System.Drawing.Point(245, 62);
		label97.Location = location;
		this.lblProductCombinbations.Name = "lblProductCombinbations";
		System.Windows.Forms.Label label98 = this.lblProductCombinbations;
		size = new System.Drawing.Size(152, 15);
		label98.Size = size;
		this.lblProductCombinbations.TabIndex = 6;
		this.lblProductCombinbations.Text = "Product Combinations";
		this.btnAllProductCombinatons.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this.btnAllProductCombinatons;
		location = new System.Drawing.Point(429, 80);
		button55.Location = location;
		System.Windows.Forms.Button button56 = this.btnAllProductCombinatons;
		margin = new System.Windows.Forms.Padding(0);
		button56.Margin = margin;
		this.btnAllProductCombinatons.Name = "btnAllProductCombinatons";
		System.Windows.Forms.Button button57 = this.btnAllProductCombinatons;
		size = new System.Drawing.Size(20, 21);
		button57.Size = size;
		this.btnAllProductCombinatons.TabIndex = 8;
		this.btnAllProductCombinatons.Tag = "HideText";
		this.btnAllProductCombinatons.Text = "A";
		this.btnAllProductCombinatons.UseVisualStyleBackColor = true;
		this.btnInvertProductCombinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button58 = this.btnInvertProductCombinations;
		location = new System.Drawing.Point(429, 102);
		button58.Location = location;
		System.Windows.Forms.Button button59 = this.btnInvertProductCombinations;
		margin = new System.Windows.Forms.Padding(0);
		button59.Margin = margin;
		this.btnInvertProductCombinations.Name = "btnInvertProductCombinations";
		System.Windows.Forms.Button button60 = this.btnInvertProductCombinations;
		size = new System.Drawing.Size(20, 21);
		button60.Size = size;
		this.btnInvertProductCombinations.TabIndex = 9;
		this.btnInvertProductCombinations.Tag = "HideText";
		this.btnInvertProductCombinations.Text = "I";
		this.btnInvertProductCombinations.UseVisualStyleBackColor = true;
		this.grdProductCombinations.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout3.LayoutString = resources.GetString("grdProductCombinations_DesignTimeLayout.LayoutString");
		this.grdProductCombinations.DesignTimeLayout = gridEXLayout3;
		this.grdProductCombinations.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductCombinations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdProductCombinations.GroupByBoxVisible = false;
		this.grdProductCombinations.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdProductCombinations;
		location = new System.Drawing.Point(243, 80);
		gridEX7.Location = location;
		this.grdProductCombinations.Name = "grdProductCombinations";
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdProductCombinations;
		size = new System.Drawing.Size(183, 116);
		gridEX8.Size = size;
		this.grdProductCombinations.TabIndex = 7;
		this.grdProductCombinations.Tag = "NotSearchScreen";
		System.Windows.Forms.Label label99 = this.lblProductSizes;
		location = new System.Drawing.Point(16, 62);
		label99.Location = location;
		this.lblProductSizes.Name = "lblProductSizes";
		System.Windows.Forms.Label label100 = this.lblProductSizes;
		size = new System.Drawing.Size(152, 15);
		label100.Size = size;
		this.lblProductSizes.TabIndex = 2;
		this.lblProductSizes.Text = "Product Sizes";
		this.btnAllProductSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this.btnAllProductSizes;
		location = new System.Drawing.Point(171, 80);
		button61.Location = location;
		System.Windows.Forms.Button button62 = this.btnAllProductSizes;
		margin = new System.Windows.Forms.Padding(0);
		button62.Margin = margin;
		this.btnAllProductSizes.Name = "btnAllProductSizes";
		System.Windows.Forms.Button button63 = this.btnAllProductSizes;
		size = new System.Drawing.Size(20, 21);
		button63.Size = size;
		this.btnAllProductSizes.TabIndex = 4;
		this.btnAllProductSizes.Tag = "HideText";
		this.btnAllProductSizes.Text = "A";
		this.btnAllProductSizes.UseVisualStyleBackColor = true;
		this.btnInvertProductSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button64 = this.btnInvertProductSizes;
		location = new System.Drawing.Point(171, 102);
		button64.Location = location;
		System.Windows.Forms.Button button65 = this.btnInvertProductSizes;
		margin = new System.Windows.Forms.Padding(0);
		button65.Margin = margin;
		this.btnInvertProductSizes.Name = "btnInvertProductSizes";
		System.Windows.Forms.Button button66 = this.btnInvertProductSizes;
		size = new System.Drawing.Size(20, 21);
		button66.Size = size;
		this.btnInvertProductSizes.TabIndex = 5;
		this.btnInvertProductSizes.Tag = "HideText";
		this.btnInvertProductSizes.Text = "I";
		this.btnInvertProductSizes.UseVisualStyleBackColor = true;
		this.grdProductSizes.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout4.LayoutString = resources.GetString("grdProductSizes_DesignTimeLayout.LayoutString");
		this.grdProductSizes.DesignTimeLayout = gridEXLayout4;
		this.grdProductSizes.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdProductSizes.GroupByBoxVisible = false;
		this.grdProductSizes.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdProductSizes;
		location = new System.Drawing.Point(14, 80);
		gridEX9.Location = location;
		this.grdProductSizes.Name = "grdProductSizes";
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdProductSizes;
		size = new System.Drawing.Size(154, 116);
		gridEX10.Size = size;
		this.grdProductSizes.TabIndex = 3;
		this.grdProductSizes.Tag = "NotSearchScreen";
		this.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox9.Controls.Add(this.txtRRP);
		this.GroupBox9.Controls.Add(this.lblRRP);
		this.GroupBox9.Controls.Add(this.chkRRP);
		this.GroupBox9.Controls.Add(this.chkShowHistory);
		this.GroupBox9.Controls.Add(this.btnViewPriceList);
		this.GroupBox9.Controls.Add(this.lblNewPriceDate);
		this.GroupBox9.Controls.Add(this.txtProductPrice);
		this.GroupBox9.Controls.Add(this.lblNewPrice);
		this.GroupBox9.Controls.Add(this.dtPriceStartDate);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox9;
		location = new System.Drawing.Point(717, 51);
		groupBox39.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox9;
		size = new System.Drawing.Size(276, 177);
		groupBox40.Size = size;
		this.GroupBox9.TabIndex = 10;
		this.GroupBox9.TabStop = false;
		System.Windows.Forms.TextBox textBox43 = this.txtRRP;
		location = new System.Drawing.Point(145, 66);
		textBox43.Location = location;
		this.txtRRP.MaxLength = 9;
		this.txtRRP.Name = "txtRRP";
		System.Windows.Forms.TextBox textBox44 = this.txtRRP;
		size = new System.Drawing.Size(122, 20);
		textBox44.Size = size;
		this.txtRRP.TabIndex = 8;
		this.txtRRP.Tag = "IsRequired";
		this.txtRRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtRRP.Visible = false;
		System.Windows.Forms.Label label101 = this.lblRRP;
		location = new System.Drawing.Point(7, 68);
		label101.Location = location;
		this.lblRRP.Name = "lblRRP";
		System.Windows.Forms.Label label102 = this.lblRRP;
		size = new System.Drawing.Size(100, 15);
		label102.Size = size;
		this.lblRRP.TabIndex = 7;
		this.lblRRP.Text = "RRP";
		this.lblRRP.Visible = false;
		this.chkRRP.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox21 = this.chkRRP;
		location = new System.Drawing.Point(10, 139);
		checkBox21.Location = location;
		this.chkRRP.Name = "chkRRP";
		System.Windows.Forms.CheckBox checkBox22 = this.chkRRP;
		size = new System.Drawing.Size(129, 17);
		checkBox22.Size = size;
		this.chkRRP.TabIndex = 6;
		this.chkRRP.Text = "Change RRP";
		this.chkRRP.UseVisualStyleBackColor = true;
		this.chkRRP.Visible = false;
		this.chkShowHistory.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox23 = this.chkShowHistory;
		location = new System.Drawing.Point(141, 139);
		checkBox23.Location = location;
		this.chkShowHistory.Name = "chkShowHistory";
		System.Windows.Forms.CheckBox checkBox24 = this.chkShowHistory;
		size = new System.Drawing.Size(129, 17);
		checkBox24.Size = size;
		this.chkShowHistory.TabIndex = 5;
		this.chkShowHistory.Text = "Show &History";
		this.chkShowHistory.UseVisualStyleBackColor = true;
		this.btnViewPriceList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button67 = this.btnViewPriceList;
		location = new System.Drawing.Point(6, 90);
		button67.Location = location;
		this.btnViewPriceList.Name = "btnViewPriceList";
		System.Windows.Forms.Button button68 = this.btnViewPriceList;
		size = new System.Drawing.Size(264, 41);
		button68.Size = size;
		this.btnViewPriceList.TabIndex = 4;
		this.btnViewPriceList.Tag = "";
		this.btnViewPriceList.Text = "View Price List";
		this.btnViewPriceList.UseVisualStyleBackColor = true;
		this.btnViewPriceList.Visible = false;
		System.Windows.Forms.Label label103 = this.lblNewPriceDate;
		location = new System.Drawing.Point(7, 19);
		label103.Location = location;
		this.lblNewPriceDate.Name = "lblNewPriceDate";
		System.Windows.Forms.Label label104 = this.lblNewPriceDate;
		size = new System.Drawing.Size(100, 15);
		label104.Size = size;
		this.lblNewPriceDate.TabIndex = 0;
		this.lblNewPriceDate.Text = "Start &Date";
		System.Windows.Forms.TextBox textBox45 = this.txtProductPrice;
		location = new System.Drawing.Point(145, 40);
		textBox45.Location = location;
		this.txtProductPrice.MaxLength = 9;
		this.txtProductPrice.Name = "txtProductPrice";
		System.Windows.Forms.TextBox textBox46 = this.txtProductPrice;
		size = new System.Drawing.Size(122, 20);
		textBox46.Size = size;
		this.txtProductPrice.TabIndex = 3;
		this.txtProductPrice.Tag = "IsRequired";
		this.txtProductPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label105 = this.lblNewPrice;
		location = new System.Drawing.Point(6, 43);
		label105.Location = location;
		this.lblNewPrice.Name = "lblNewPrice";
		System.Windows.Forms.Label label106 = this.lblNewPrice;
		size = new System.Drawing.Size(100, 15);
		label106.Size = size;
		this.lblNewPrice.TabIndex = 2;
		this.lblNewPrice.Text = "P&rice";
		this.dtPriceStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtPriceStartDate;
		location = new System.Drawing.Point(145, 15);
		dateTimePicker5.Location = location;
		this.dtPriceStartDate.Name = "dtPriceStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtPriceStartDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker6.Size = size;
		this.dtPriceStartDate.TabIndex = 1;
		this.lblProductInfo1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfo1.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label107 = this.lblProductInfo1;
		location = new System.Drawing.Point(2, 8);
		label107.Location = location;
		this.lblProductInfo1.Name = "lblProductInfo1";
		System.Windows.Forms.Label label108 = this.lblProductInfo1;
		size = new System.Drawing.Size(991, 40);
		label108.Size = size;
		this.lblProductInfo1.TabIndex = 0;
		this.lblProductInfo1.Text = "Selected Product Info";
		this.lblProductInfo1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.pnlPriceSizeColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Panel panel3 = this.pnlPriceSizeColor;
		location = new System.Drawing.Point(7, 60);
		panel3.Location = location;
		this.pnlPriceSizeColor.Name = "pnlPriceSizeColor";
		System.Windows.Forms.Panel panel4 = this.pnlPriceSizeColor;
		size = new System.Drawing.Size(452, 164);
		panel4.Size = size;
		this.pnlPriceSizeColor.TabIndex = 1;
		this.pnlPriceSizeColor.Visible = false;
		this.TabPgBarcodeLabels.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPgBarcodeLabels = this.TabPgBarcodeLabels;
		location = new System.Drawing.Point(4, 22);
		tabPgBarcodeLabels.Location = location;
		this.TabPgBarcodeLabels.Name = "TabPgBarcodeLabels";
		System.Windows.Forms.TabPage tabPgBarcodeLabels2 = this.TabPgBarcodeLabels;
		margin = new System.Windows.Forms.Padding(3);
		tabPgBarcodeLabels2.Padding = margin;
		System.Windows.Forms.TabPage tabPgBarcodeLabels3 = this.TabPgBarcodeLabels;
		size = new System.Drawing.Size(1020, 531);
		tabPgBarcodeLabels3.Size = size;
		this.TabPgBarcodeLabels.TabIndex = 2;
		this.TabPgBarcodeLabels.Text = "Barcode Labels";
		this.TabPgBarcodeLabels.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.lblBarcodeCombinitions);
		this.GroupBox8.Controls.Add(this.grpBarcodePrintOptions);
		this.GroupBox8.Controls.Add(this.grdBarcodeCombinitions);
		this.GroupBox8.Controls.Add(this.lblBarcodeSizes);
		this.GroupBox8.Controls.Add(this.grdBarcodeSizes);
		this.GroupBox8.Controls.Add(this.GroupBox10);
		this.GroupBox8.Controls.Add(this.lblProductInfo2);
		this.GroupBox8.Controls.Add(this.pnlBarcodeSizeColor);
		this.GroupBox8.Dock = System.Windows.Forms.DockStyle.Fill;
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox8;
		location = new System.Drawing.Point(3, 3);
		groupBox41.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox8;
		size = new System.Drawing.Size(1014, 525);
		groupBox42.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		System.Windows.Forms.Label label109 = this.lblBarcodeCombinitions;
		location = new System.Drawing.Point(257, 59);
		label109.Location = location;
		this.lblBarcodeCombinitions.Name = "lblBarcodeCombinitions";
		System.Windows.Forms.Label label110 = this.lblBarcodeCombinitions;
		size = new System.Drawing.Size(152, 15);
		label110.Size = size;
		this.lblBarcodeCombinitions.TabIndex = 5;
		this.lblBarcodeCombinitions.Text = "Product Combinations";
		this.grpBarcodePrintOptions.Controls.Add(this.btnGenerateBarcode);
		this.grpBarcodePrintOptions.Controls.Add(this.chkBarcodePrintPreview);
		this.grpBarcodePrintOptions.Controls.Add(this.txtNoOfCopies);
		this.grpBarcodePrintOptions.Controls.Add(this.lblBarcodeNoOfCopies);
		this.grpBarcodePrintOptions.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox43 = this.grpBarcodePrintOptions;
		location = new System.Drawing.Point(15, 443);
		groupBox43.Location = location;
		this.grpBarcodePrintOptions.Name = "grpBarcodePrintOptions";
		System.Windows.Forms.GroupBox groupBox44 = this.grpBarcodePrintOptions;
		size = new System.Drawing.Size(585, 64);
		groupBox44.Size = size;
		this.grpBarcodePrintOptions.TabIndex = 3;
		this.grpBarcodePrintOptions.TabStop = false;
		this.grpBarcodePrintOptions.Text = "Printing Options";
		System.Windows.Forms.Button button69 = this.btnGenerateBarcode;
		location = new System.Drawing.Point(381, 16);
		button69.Location = location;
		this.btnGenerateBarcode.Name = "btnGenerateBarcode";
		System.Windows.Forms.Button button70 = this.btnGenerateBarcode;
		size = new System.Drawing.Size(187, 41);
		button70.Size = size;
		this.btnGenerateBarcode.TabIndex = 3;
		this.btnGenerateBarcode.Tag = "";
		this.btnGenerateBarcode.Text = "Generate Barcode >>>";
		this.btnGenerateBarcode.UseVisualStyleBackColor = true;
		this.chkBarcodePrintPreview.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkBarcodePrintPreview.Checked = true;
		this.chkBarcodePrintPreview.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox25 = this.chkBarcodePrintPreview;
		location = new System.Drawing.Point(6, 41);
		checkBox25.Location = location;
		this.chkBarcodePrintPreview.Name = "chkBarcodePrintPreview";
		System.Windows.Forms.CheckBox checkBox26 = this.chkBarcodePrintPreview;
		size = new System.Drawing.Size(120, 17);
		checkBox26.Size = size;
		this.chkBarcodePrintPreview.TabIndex = 3;
		this.chkBarcodePrintPreview.Text = "Print Preview";
		this.chkBarcodePrintPreview.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox47 = this.txtNoOfCopies;
		location = new System.Drawing.Point(112, 15);
		textBox47.Location = location;
		this.txtNoOfCopies.MaxLength = 3;
		this.txtNoOfCopies.Name = "txtNoOfCopies";
		System.Windows.Forms.TextBox textBox48 = this.txtNoOfCopies;
		size = new System.Drawing.Size(69, 20);
		textBox48.Size = size;
		this.txtNoOfCopies.TabIndex = 1;
		this.txtNoOfCopies.Tag = "IsRequired";
		this.txtNoOfCopies.Text = "1";
		this.txtNoOfCopies.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label111 = this.lblBarcodeNoOfCopies;
		location = new System.Drawing.Point(6, 18);
		label111.Location = location;
		this.lblBarcodeNoOfCopies.Name = "lblBarcodeNoOfCopies";
		System.Windows.Forms.Label label112 = this.lblBarcodeNoOfCopies;
		size = new System.Drawing.Size(100, 15);
		label112.Size = size;
		this.lblBarcodeNoOfCopies.TabIndex = 0;
		this.lblBarcodeNoOfCopies.Text = "No of Copies";
		this.grdBarcodeCombinitions.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout5.LayoutString = resources.GetString("grdBarcodeCombinitions_DesignTimeLayout.LayoutString");
		this.grdBarcodeCombinitions.DesignTimeLayout = gridEXLayout5;
		this.grdBarcodeCombinitions.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdBarcodeCombinitions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdBarcodeCombinitions.GroupByBoxVisible = false;
		this.grdBarcodeCombinitions.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdBarcodeCombinitions;
		location = new System.Drawing.Point(255, 77);
		gridEX11.Location = location;
		this.grdBarcodeCombinitions.Name = "grdBarcodeCombinitions";
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdBarcodeCombinitions;
		size = new System.Drawing.Size(183, 133);
		gridEX12.Size = size;
		this.grdBarcodeCombinitions.TabIndex = 6;
		this.grdBarcodeCombinitions.Tag = "NotSearchScreen";
		System.Windows.Forms.Label label113 = this.lblBarcodeSizes;
		location = new System.Drawing.Point(18, 59);
		label113.Location = location;
		this.lblBarcodeSizes.Name = "lblBarcodeSizes";
		System.Windows.Forms.Label label114 = this.lblBarcodeSizes;
		size = new System.Drawing.Size(152, 15);
		label114.Size = size;
		this.lblBarcodeSizes.TabIndex = 3;
		this.lblBarcodeSizes.Text = "Product Sizes";
		this.grdBarcodeSizes.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout6.LayoutString = resources.GetString("grdBarcodeSizes_DesignTimeLayout.LayoutString");
		this.grdBarcodeSizes.DesignTimeLayout = gridEXLayout6;
		this.grdBarcodeSizes.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdBarcodeSizes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdBarcodeSizes.GroupByBoxVisible = false;
		this.grdBarcodeSizes.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX13 = this.grdBarcodeSizes;
		location = new System.Drawing.Point(16, 77);
		gridEX13.Location = location;
		this.grdBarcodeSizes.Name = "grdBarcodeSizes";
		Janus.Windows.GridEX.GridEX gridEX14 = this.grdBarcodeSizes;
		size = new System.Drawing.Size(154, 133);
		gridEX14.Size = size;
		this.grdBarcodeSizes.TabIndex = 4;
		this.grdBarcodeSizes.Tag = "NotSearchScreen";
		this.GroupBox10.Controls.Add(this.optBarcodeLableRange);
		this.GroupBox10.Controls.Add(this.pbBarcodeImage);
		this.GroupBox10.Controls.Add(this.GroupBox16);
		this.GroupBox10.Controls.Add(this.GroupBox15);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox10;
		location = new System.Drawing.Point(15, 236);
		groupBox45.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox10;
		size = new System.Drawing.Size(585, 204);
		groupBox46.Size = size;
		this.GroupBox10.TabIndex = 2;
		this.GroupBox10.TabStop = false;
		this.optBarcodeLableRange.Checked = true;
		System.Windows.Forms.RadioButton radioButton25 = this.optBarcodeLableRange;
		location = new System.Drawing.Point(310, 17);
		radioButton25.Location = location;
		System.Windows.Forms.RadioButton radioButton26 = this.optBarcodeLableRange;
		margin = new System.Windows.Forms.Padding(0);
		radioButton26.Margin = margin;
		this.optBarcodeLableRange.Name = "optBarcodeLableRange";
		System.Windows.Forms.RadioButton radioButton27 = this.optBarcodeLableRange;
		size = new System.Drawing.Size(121, 17);
		radioButton27.Size = size;
		this.optBarcodeLableRange.TabIndex = 0;
		this.optBarcodeLableRange.TabStop = true;
		this.optBarcodeLableRange.Text = "Label's Range";
		this.optBarcodeLableRange.UseVisualStyleBackColor = true;
		System.Windows.Forms.PictureBox pictureBox3 = this.pbBarcodeImage;
		location = new System.Drawing.Point(6, 16);
		pictureBox3.Location = location;
		this.pbBarcodeImage.Name = "pbBarcodeImage";
		System.Windows.Forms.PictureBox pictureBox4 = this.pbBarcodeImage;
		size = new System.Drawing.Size(287, 180);
		pictureBox4.Size = size;
		this.pbBarcodeImage.TabIndex = 33;
		this.pbBarcodeImage.TabStop = false;
		this.GroupBox16.Controls.Add(this.txtNoOfLabels);
		this.GroupBox16.Controls.Add(this.optBarcodeLabelQty);
		this.GroupBox16.Controls.Add(this.lblBarcodeLableQty);
		this.GroupBox16.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox47 = this.GroupBox16;
		location = new System.Drawing.Point(299, 145);
		groupBox47.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox48 = this.GroupBox16;
		size = new System.Drawing.Size(276, 51);
		groupBox48.Size = size;
		this.GroupBox16.TabIndex = 1;
		this.GroupBox16.TabStop = false;
		System.Windows.Forms.TextBox textBox49 = this.txtNoOfLabels;
		location = new System.Drawing.Point(147, 25);
		textBox49.Location = location;
		this.txtNoOfLabels.MaxLength = 3;
		this.txtNoOfLabels.Name = "txtNoOfLabels";
		System.Windows.Forms.TextBox textBox50 = this.txtNoOfLabels;
		size = new System.Drawing.Size(122, 20);
		textBox50.Size = size;
		this.txtNoOfLabels.TabIndex = 2;
		this.txtNoOfLabels.Tag = "IsRequired";
		this.txtNoOfLabels.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.RadioButton radioButton28 = this.optBarcodeLabelQty;
		location = new System.Drawing.Point(13, 0);
		radioButton28.Location = location;
		System.Windows.Forms.RadioButton radioButton29 = this.optBarcodeLabelQty;
		margin = new System.Windows.Forms.Padding(0);
		radioButton29.Margin = margin;
		this.optBarcodeLabelQty.Name = "optBarcodeLabelQty";
		System.Windows.Forms.RadioButton radioButton30 = this.optBarcodeLabelQty;
		size = new System.Drawing.Size(121, 17);
		radioButton30.Size = size;
		this.optBarcodeLabelQty.TabIndex = 0;
		this.optBarcodeLabelQty.Text = "No of Labels";
		this.optBarcodeLabelQty.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label115 = this.lblBarcodeLableQty;
		location = new System.Drawing.Point(8, 28);
		label115.Location = location;
		this.lblBarcodeLableQty.Name = "lblBarcodeLableQty";
		System.Windows.Forms.Label label116 = this.lblBarcodeLableQty;
		size = new System.Drawing.Size(100, 15);
		label116.Size = size;
		this.lblBarcodeLableQty.TabIndex = 1;
		this.lblBarcodeLableQty.Text = "No of Labels";
		this.GroupBox15.Controls.Add(this.lblTotalRows);
		this.GroupBox15.Controls.Add(this.txtRowTo);
		this.GroupBox15.Controls.Add(this.lblRowTo);
		this.GroupBox15.Controls.Add(this.txtRowFrom);
		this.GroupBox15.Controls.Add(this.lblRowFrom);
		this.GroupBox15.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox49 = this.GroupBox15;
		location = new System.Drawing.Point(299, 19);
		groupBox49.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox50 = this.GroupBox15;
		size = new System.Drawing.Size(276, 117);
		groupBox50.Size = size;
		this.GroupBox15.TabIndex = 2;
		this.GroupBox15.TabStop = false;
		System.Windows.Forms.Label label117 = this.lblTotalRows;
		location = new System.Drawing.Point(8, 89);
		label117.Location = location;
		this.lblTotalRows.Name = "lblTotalRows";
		System.Windows.Forms.Label label118 = this.lblTotalRows;
		size = new System.Drawing.Size(261, 15);
		label118.Size = size;
		this.lblTotalRows.TabIndex = 4;
		this.lblTotalRows.Text = "Total Rows:";
		System.Windows.Forms.TextBox textBox51 = this.txtRowTo;
		location = new System.Drawing.Point(147, 57);
		textBox51.Location = location;
		this.txtRowTo.MaxLength = 3;
		this.txtRowTo.Name = "txtRowTo";
		System.Windows.Forms.TextBox textBox52 = this.txtRowTo;
		size = new System.Drawing.Size(122, 20);
		textBox52.Size = size;
		this.txtRowTo.TabIndex = 4;
		this.txtRowTo.Tag = "ReadOnly";
		this.txtRowTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label119 = this.lblRowTo;
		location = new System.Drawing.Point(8, 60);
		label119.Location = location;
		this.lblRowTo.Name = "lblRowTo";
		System.Windows.Forms.Label label120 = this.lblRowTo;
		size = new System.Drawing.Size(100, 15);
		label120.Size = size;
		this.lblRowTo.TabIndex = 3;
		this.lblRowTo.Text = "Row To";
		System.Windows.Forms.TextBox textBox53 = this.txtRowFrom;
		location = new System.Drawing.Point(147, 31);
		textBox53.Location = location;
		this.txtRowFrom.MaxLength = 3;
		this.txtRowFrom.Name = "txtRowFrom";
		System.Windows.Forms.TextBox textBox54 = this.txtRowFrom;
		size = new System.Drawing.Size(122, 20);
		textBox54.Size = size;
		this.txtRowFrom.TabIndex = 2;
		this.txtRowFrom.Tag = "ReadOnly";
		this.txtRowFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label121 = this.lblRowFrom;
		location = new System.Drawing.Point(8, 34);
		label121.Location = location;
		this.lblRowFrom.Name = "lblRowFrom";
		System.Windows.Forms.Label label122 = this.lblRowFrom;
		size = new System.Drawing.Size(100, 15);
		label122.Size = size;
		this.lblRowFrom.TabIndex = 1;
		this.lblRowFrom.Text = "Row From";
		this.lblProductInfo2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfo2.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label123 = this.lblProductInfo2;
		location = new System.Drawing.Point(2, 8);
		label123.Location = location;
		this.lblProductInfo2.Name = "lblProductInfo2";
		System.Windows.Forms.Label label124 = this.lblProductInfo2;
		size = new System.Drawing.Size(1004, 40);
		label124.Size = size;
		this.lblProductInfo2.TabIndex = 1;
		this.lblProductInfo2.Text = "Selected Product Info";
		this.lblProductInfo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Panel panel5 = this.pnlBarcodeSizeColor;
		location = new System.Drawing.Point(9, 51);
		panel5.Location = location;
		this.pnlBarcodeSizeColor.Name = "pnlBarcodeSizeColor";
		System.Windows.Forms.Panel panel6 = this.pnlBarcodeSizeColor;
		size = new System.Drawing.Size(459, 164);
		panel6.Size = size;
		this.pnlBarcodeSizeColor.TabIndex = 2;
		this.pnlBarcodeSizeColor.Visible = false;
		this.TabPgAssembly.Controls.Add(this.GroupBox18);
		this.TabPgAssembly.Controls.Add(this.GroupBox17);
		System.Windows.Forms.TabPage tabPgAssembly = this.TabPgAssembly;
		location = new System.Drawing.Point(4, 22);
		tabPgAssembly.Location = location;
		this.TabPgAssembly.Name = "TabPgAssembly";
		System.Windows.Forms.TabPage tabPgAssembly2 = this.TabPgAssembly;
		size = new System.Drawing.Size(1020, 531);
		tabPgAssembly2.Size = size;
		this.TabPgAssembly.TabIndex = 6;
		this.TabPgAssembly.Text = "Product Assembly";
		this.TabPgAssembly.UseVisualStyleBackColor = true;
		this.GroupBox18.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox18.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox18.Controls.Add(this.grdAssembly);
		this.GroupBox18.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox51 = this.GroupBox18;
		location = new System.Drawing.Point(9, 189);
		groupBox51.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox52 = this.GroupBox18;
		size = new System.Drawing.Size(1003, 335);
		groupBox52.Size = size;
		this.GroupBox18.TabIndex = 22;
		this.GroupBox18.TabStop = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 12);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAssembly;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(996, 30);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.grdAssembly.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAssembly.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAssembly.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAssembly.ColumnAutoResize = true;
		this.grdAssembly.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAssembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAssembly.GroupByBoxVisible = false;
		this.grdAssembly.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX15 = this.grdAssembly;
		location = new System.Drawing.Point(4, 48);
		gridEX15.Location = location;
		this.grdAssembly.Name = "grdAssembly";
		this.grdAssembly.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX16 = this.grdAssembly;
		size = new System.Drawing.Size(996, 281);
		gridEX16.Size = size;
		this.grdAssembly.TabIndex = 7;
		this.grdAssembly.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAssembly.Tag = "NotSearchScreen";
		this.grdAssembly.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.grpConsLevel);
		this.GroupBox17.Controls.Add(this.Label1);
		this.GroupBox17.Controls.Add(this.txtAssemblyProduct);
		this.GroupBox17.Controls.Add(this.lblProductInfoAssembly);
		this.GroupBox17.Controls.Add(this.Panel2);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox53 = this.GroupBox17;
		location = new System.Drawing.Point(9, 6);
		groupBox53.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox54 = this.GroupBox17;
		size = new System.Drawing.Size(1003, 178);
		groupBox54.Size = size;
		this.GroupBox17.TabIndex = 6;
		this.GroupBox17.TabStop = false;
		this.grpConsLevel.Controls.Add(this.Label56);
		this.grpConsLevel.Controls.Add(this.cmbConsumptionLevel);
		System.Windows.Forms.GroupBox groupBox55 = this.grpConsLevel;
		location = new System.Drawing.Point(628, 51);
		groupBox55.Location = location;
		this.grpConsLevel.Name = "grpConsLevel";
		System.Windows.Forms.GroupBox groupBox56 = this.grpConsLevel;
		size = new System.Drawing.Size(252, 46);
		groupBox56.Size = size;
		this.grpConsLevel.TabIndex = 89;
		this.grpConsLevel.TabStop = false;
		this.Label56.AutoSize = true;
		System.Windows.Forms.Label label125 = this.Label56;
		location = new System.Drawing.Point(15, 20);
		label125.Location = location;
		this.Label56.Name = "Label56";
		System.Windows.Forms.Label label126 = this.Label56;
		size = new System.Drawing.Size(144, 13);
		label126.Size = size;
		this.Label56.TabIndex = 40;
		this.Label56.Text = "Assembly Consumption Level";
		this.cmbConsumptionLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbConsumptionLevel.FormattingEnabled = true;
		this.cmbConsumptionLevel.Items.AddRange(new object[2] { "1", "2" });
		System.Windows.Forms.ComboBox comboBox35 = this.cmbConsumptionLevel;
		location = new System.Drawing.Point(179, 14);
		comboBox35.Location = location;
		this.cmbConsumptionLevel.Name = "cmbConsumptionLevel";
		System.Windows.Forms.ComboBox comboBox36 = this.cmbConsumptionLevel;
		size = new System.Drawing.Size(60, 21);
		comboBox36.Size = size;
		this.cmbConsumptionLevel.TabIndex = 39;
		System.Windows.Forms.Label label127 = this.Label1;
		location = new System.Drawing.Point(17, 72);
		label127.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label128 = this.Label1;
		size = new System.Drawing.Size(98, 17);
		label128.Size = size;
		this.Label1.TabIndex = 34;
		this.Label1.Text = "Product Assembly";
		this.txtAssemblyProduct.AllowHold = false;
		this.txtAssemblyProduct.AllowiWeightBarCodeScanning = false;
		this.txtAssemblyProduct.ApplyLineItemFilter = false;
		this.txtAssemblyProduct.BackColor = System.Drawing.Color.White;
		this.txtAssemblyProduct.BarcodeType = "";
		this.txtAssemblyProduct.batchNo = "";
		this.txtAssemblyProduct.ClearAfterSelection = false;
		this.txtAssemblyProduct.CombinitionCode = "";
		this.txtAssemblyProduct.CombinitionID = 0;
		this.txtAssemblyProduct.CombinitionName = "";
		this.txtAssemblyProduct.CompleteLengthWhenEmpty = true;
		this.txtAssemblyProduct.ConFactor = 1.0;
		this.txtAssemblyProduct.CostPrice = 0.0;
		this.txtAssemblyProduct.CustomerBarCodeEnabled = false;
		this.txtAssemblyProduct.EditMask = null;
		this.txtAssemblyProduct.EnableMissedSale = false;
		this.txtAssemblyProduct.EnableProductCodeSecurity = false;
		this.txtAssemblyProduct.FilterByLineItemCombo = null;
		this.txtAssemblyProduct.HSCode = "";
		this.txtAssemblyProduct.IsLoyaltyClubItem = false;
		this.txtAssemblyProduct.IsNestedBarcode = false;
		this.txtAssemblyProduct.IsNewRecord = true;
		this.txtAssemblyProduct.IsOneLoadLineItem = false;
		this.txtAssemblyProduct.IsWeightedBarcode = false;
		this.txtAssemblyProduct.KeepFocus = true;
		this.txtAssemblyProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.LastSelectedLineItem = null;
		this.txtAssemblyProduct.LineItemID = 0;
		this.txtAssemblyProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtAssemblyProduct;
		location = new System.Drawing.Point(121, 69);
		obj.Location = location;
		this.txtAssemblyProduct.Name = "txtAssemblyProduct";
		this.txtAssemblyProduct.NestedBarcodeID = 0L;
		this.txtAssemblyProduct.NestedBarcodePackQty = 0.0;
		this.txtAssemblyProduct.NewMode = false;
		this.txtAssemblyProduct.NotForDiscount = false;
		this.txtAssemblyProduct.Price = 0.0;
		this.txtAssemblyProduct.ProdControl = null;
		this.txtAssemblyProduct.ProductCode = "";
		this.txtAssemblyProduct.ProductCombinitionID = 0;
		this.txtAssemblyProduct.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.ProductID = 0;
		this.txtAssemblyProduct.ProductItemID = 0;
		this.txtAssemblyProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.Remarks = "";
		this.txtAssemblyProduct.RFIDProduct = false;
		this.txtAssemblyProduct.RFIDScanned = true;
		this.txtAssemblyProduct.RFIDWhere = false;
		this.txtAssemblyProduct.RRP = 0.0;
		this.txtAssemblyProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtAssemblyProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtAssemblyProduct;
		size = new System.Drawing.Size(223, 20);
		obj2.Size = size;
		this.txtAssemblyProduct.SizeCode = "";
		this.txtAssemblyProduct.SizeID = 0;
		this.txtAssemblyProduct.SizeName = "";
		this.txtAssemblyProduct.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtAssemblyProduct.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtAssemblyProduct.Stock = 0.0;
		this.txtAssemblyProduct.SupplierID = "";
		this.txtAssemblyProduct.TabIndex = 34;
		this.txtAssemblyProduct.Tag = null;
		this.txtAssemblyProduct.Tax_at_Retail_Price = false;
		this.txtAssemblyProduct.Unit = "";
		this.txtAssemblyProduct.UsingForSessions = false;
		this.txtAssemblyProduct.VAT = 0.0;
		this.txtAssemblyProduct.VatType = "";
		this.txtAssemblyProduct.VatValue = 0.0;
		this.txtAssemblyProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lblProductInfoAssembly.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfoAssembly.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfoAssembly.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfoAssembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label129 = this.lblProductInfoAssembly;
		location = new System.Drawing.Point(2, 8);
		label129.Location = location;
		this.lblProductInfoAssembly.Name = "lblProductInfoAssembly";
		System.Windows.Forms.Label label130 = this.lblProductInfoAssembly;
		size = new System.Drawing.Size(991, 40);
		label130.Size = size;
		this.lblProductInfoAssembly.TabIndex = 9;
		this.lblProductInfoAssembly.Text = "Selected Product Info";
		this.lblProductInfoAssembly.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.txtproductnameAssemblyitem);
		this.Panel2.Controls.Add(this.uiCtrlProductCode);
		this.Panel2.Controls.Add(this.btnAddAssemblyInGrid);
		this.Panel2.Controls.Add(this.Label3);
		this.Panel2.Controls.Add(this.Label4);
		this.Panel2.Controls.Add(this.txtAssemblyQty);
		System.Windows.Forms.Panel panel7 = this.Panel2;
		location = new System.Drawing.Point(4, 116);
		panel7.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel8 = this.Panel2;
		size = new System.Drawing.Size(989, 47);
		panel8.Size = size;
		this.Panel2.TabIndex = 88;
		System.Windows.Forms.TextBox textBox55 = this.txtproductnameAssemblyitem;
		location = new System.Drawing.Point(376, 11);
		textBox55.Location = location;
		this.txtproductnameAssemblyitem.Name = "txtproductnameAssemblyitem";
		this.txtproductnameAssemblyitem.ReadOnly = true;
		System.Windows.Forms.TextBox textBox56 = this.txtproductnameAssemblyitem;
		size = new System.Drawing.Size(208, 20);
		textBox56.Size = size;
		this.txtproductnameAssemblyitem.TabIndex = 38;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BackColor = System.Drawing.Color.White;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = false;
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
		Candela.uiCtrlProductCode obj3 = this.uiCtrlProductCode;
		location = new System.Drawing.Point(117, 11);
		obj3.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = true;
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
		Candela.uiCtrlProductCode obj4 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(223, 20);
		obj4.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 35;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Button button71 = this.btnAddAssemblyInGrid;
		location = new System.Drawing.Point(819, 7);
		button71.Location = location;
		this.btnAddAssemblyInGrid.Name = "btnAddAssemblyInGrid";
		System.Windows.Forms.Button button72 = this.btnAddAssemblyInGrid;
		size = new System.Drawing.Size(57, 26);
		button72.Size = size;
		this.btnAddAssemblyInGrid.TabIndex = 37;
		this.btnAddAssemblyInGrid.Tag = "";
		this.btnAddAssemblyInGrid.Text = "Add";
		this.btnAddAssemblyInGrid.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label131 = this.Label3;
		location = new System.Drawing.Point(13, 14);
		label131.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label132 = this.Label3;
		size = new System.Drawing.Size(66, 15);
		label132.Size = size;
		this.Label3.TabIndex = 32;
		this.Label3.Text = "Product";
		System.Windows.Forms.Label label133 = this.Label4;
		location = new System.Drawing.Point(601, 14);
		label133.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label134 = this.Label4;
		size = new System.Drawing.Size(29, 15);
		label134.Size = size;
		this.Label4.TabIndex = 28;
		this.Label4.Text = "Qty";
		System.Windows.Forms.TextBox textBox57 = this.txtAssemblyQty;
		location = new System.Drawing.Point(648, 11);
		textBox57.Location = location;
		this.txtAssemblyQty.MaxLength = 7;
		this.txtAssemblyQty.Name = "txtAssemblyQty";
		System.Windows.Forms.TextBox textBox58 = this.txtAssemblyQty;
		size = new System.Drawing.Size(152, 20);
		textBox58.Size = size;
		this.txtAssemblyQty.TabIndex = 36;
		this.txtAssemblyQty.Tag = "IsRequired";
		this.tabpgOpeningStock.Controls.Add(this.GroupBox20);
		this.tabpgOpeningStock.Controls.Add(this.GroupBox19);
		System.Windows.Forms.TabPage tabPage = this.tabpgOpeningStock;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgOpeningStock.Name = "tabpgOpeningStock";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgOpeningStock;
		size = new System.Drawing.Size(1020, 531);
		tabPage2.Size = size;
		this.tabpgOpeningStock.TabIndex = 7;
		this.tabpgOpeningStock.Text = "Opening Stock";
		this.tabpgOpeningStock.UseVisualStyleBackColor = true;
		this.GroupBox20.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox20.Controls.Add(this.gridbarOpeningStock);
		this.GroupBox20.Controls.Add(this.grdOpeningStock);
		this.GroupBox20.Controls.Add(this.pnlOpeningShop);
		this.GroupBox20.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox57 = this.GroupBox20;
		location = new System.Drawing.Point(10, 69);
		groupBox57.Location = location;
		this.GroupBox20.Name = "GroupBox20";
		System.Windows.Forms.GroupBox groupBox58 = this.GroupBox20;
		size = new System.Drawing.Size(1003, 446);
		groupBox58.Size = size;
		this.GroupBox20.TabIndex = 23;
		this.GroupBox20.TabStop = false;
		this.gridbarOpeningStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj5 = this.gridbarOpeningStock;
		location = new System.Drawing.Point(336, 10);
		obj5.Location = location;
		this.gridbarOpeningStock.MyGrid = this.grdOpeningStock;
		this.gridbarOpeningStock.Name = "gridbarOpeningStock";
		Candela.uiCtrlGridBar obj6 = this.gridbarOpeningStock;
		size = new System.Drawing.Size(662, 25);
		obj6.Size = size;
		this.gridbarOpeningStock.TabIndex = 6;
		this.grdOpeningStock.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdOpeningStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdOpeningStock.ColumnAutoResize = true;
		this.grdOpeningStock.EmptyRows = true;
		this.grdOpeningStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdOpeningStock.GroupByBoxVisible = false;
		this.grdOpeningStock.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX17 = this.grdOpeningStock;
		location = new System.Drawing.Point(4, 40);
		gridEX17.Location = location;
		this.grdOpeningStock.Name = "grdOpeningStock";
		this.grdOpeningStock.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX18 = this.grdOpeningStock;
		size = new System.Drawing.Size(996, 400);
		gridEX18.Size = size;
		this.grdOpeningStock.TabIndex = 7;
		this.grdOpeningStock.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdOpeningStock.Tag = "NotSearchScreen";
		this.pnlOpeningShop.Controls.Add(this.cmbOpeningShop);
		this.pnlOpeningShop.Controls.Add(this.lblOpeningShop);
		System.Windows.Forms.Panel panel9 = this.pnlOpeningShop;
		location = new System.Drawing.Point(6, 10);
		panel9.Location = location;
		this.pnlOpeningShop.Name = "pnlOpeningShop";
		System.Windows.Forms.Panel panel10 = this.pnlOpeningShop;
		size = new System.Drawing.Size(324, 29);
		panel10.Size = size;
		this.pnlOpeningShop.TabIndex = 10;
		this.cmbOpeningShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox37 = this.cmbOpeningShop;
		location = new System.Drawing.Point(98, 4);
		comboBox37.Location = location;
		this.cmbOpeningShop.Name = "cmbOpeningShop";
		System.Windows.Forms.ComboBox comboBox38 = this.cmbOpeningShop;
		size = new System.Drawing.Size(217, 21);
		comboBox38.Size = size;
		this.cmbOpeningShop.TabIndex = 9;
		this.lblOpeningShop.AutoSize = true;
		System.Windows.Forms.Label label135 = this.lblOpeningShop;
		location = new System.Drawing.Point(6, 7);
		label135.Location = location;
		this.lblOpeningShop.Name = "lblOpeningShop";
		System.Windows.Forms.Label label136 = this.lblOpeningShop;
		size = new System.Drawing.Size(65, 13);
		label136.Size = size;
		this.lblOpeningShop.TabIndex = 8;
		this.lblOpeningShop.Text = "Select Shop";
		this.GroupBox19.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox19.Controls.Add(this.lblProductInfoOpeningStock);
		this.GroupBox19.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox59 = this.GroupBox19;
		location = new System.Drawing.Point(9, 6);
		groupBox59.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox60 = this.GroupBox19;
		size = new System.Drawing.Size(1003, 57);
		groupBox60.Size = size;
		this.GroupBox19.TabIndex = 7;
		this.GroupBox19.TabStop = false;
		this.lblProductInfoOpeningStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfoOpeningStock.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfoOpeningStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfoOpeningStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label137 = this.lblProductInfoOpeningStock;
		location = new System.Drawing.Point(2, 8);
		label137.Location = location;
		this.lblProductInfoOpeningStock.Name = "lblProductInfoOpeningStock";
		System.Windows.Forms.Label label138 = this.lblProductInfoOpeningStock;
		size = new System.Drawing.Size(991, 40);
		label138.Size = size;
		this.lblProductInfoOpeningStock.TabIndex = 9;
		this.lblProductInfoOpeningStock.Text = "Selected Product Info";
		this.lblProductInfoOpeningStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgAllProducts.Controls.Add(this.GroupBox11);
		System.Windows.Forms.TabPage tabPgAllProducts = this.TabPgAllProducts;
		location = new System.Drawing.Point(4, 22);
		tabPgAllProducts.Location = location;
		this.TabPgAllProducts.Name = "TabPgAllProducts";
		System.Windows.Forms.TabPage tabPgAllProducts2 = this.TabPgAllProducts;
		margin = new System.Windows.Forms.Padding(3);
		tabPgAllProducts2.Padding = margin;
		System.Windows.Forms.TabPage tabPgAllProducts3 = this.TabPgAllProducts;
		size = new System.Drawing.Size(1020, 531);
		tabPgAllProducts3.Size = size;
		this.TabPgAllProducts.TabIndex = 5;
		this.TabPgAllProducts.Text = "All Product List";
		this.TabPgAllProducts.UseVisualStyleBackColor = true;
		this.GroupBox11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox11.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox11.Controls.Add(this.lblProductInfo3);
		this.GroupBox11.Controls.Add(this.GrdAllRecords);
		this.GroupBox11.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox61 = this.GroupBox11;
		location = new System.Drawing.Point(8, 6);
		groupBox61.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox62 = this.GroupBox11;
		size = new System.Drawing.Size(1003, 512);
		groupBox62.Size = size;
		this.GroupBox11.TabIndex = 8;
		this.GroupBox11.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GrdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar1.TabIndex = 10;
		this.GrdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GrdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GrdAllRecords.EmptyRows = true;
		this.GrdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.GrdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GrdAllRecords.GroupByBoxVisible = false;
		this.GrdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdAllRecords = this.GrdAllRecords;
		location = new System.Drawing.Point(6, 85);
		grdAllRecords.Location = location;
		this.GrdAllRecords.Name = "GrdAllRecords";
		this.GrdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX grdAllRecords2 = this.GrdAllRecords;
		size = new System.Drawing.Size(991, 421);
		grdAllRecords2.Size = size;
		this.GrdAllRecords.TabIndex = 11;
		this.GrdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.lblProductInfo3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfo3.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfo3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label139 = this.lblProductInfo3;
		location = new System.Drawing.Point(2, 8);
		label139.Location = location;
		this.lblProductInfo3.Name = "lblProductInfo3";
		System.Windows.Forms.Label label140 = this.lblProductInfo3;
		size = new System.Drawing.Size(994, 40);
		label140.Size = size;
		this.lblProductInfo3.TabIndex = 9;
		this.lblProductInfo3.Text = "Selected Product Info";
		this.lblProductInfo3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgPromotion.Controls.Add(this.GroupBox26);
		this.TabPgPromotion.Controls.Add(this.GroupBox24);
		System.Windows.Forms.TabPage tabPgPromotion = this.TabPgPromotion;
		location = new System.Drawing.Point(4, 22);
		tabPgPromotion.Location = location;
		this.TabPgPromotion.Name = "TabPgPromotion";
		System.Windows.Forms.TabPage tabPgPromotion2 = this.TabPgPromotion;
		margin = new System.Windows.Forms.Padding(3);
		tabPgPromotion2.Padding = margin;
		System.Windows.Forms.TabPage tabPgPromotion3 = this.TabPgPromotion;
		size = new System.Drawing.Size(1020, 531);
		tabPgPromotion3.Size = size;
		this.TabPgPromotion.TabIndex = 9;
		this.TabPgPromotion.Text = "Promotion";
		this.TabPgPromotion.UseVisualStyleBackColor = true;
		this.GroupBox26.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox26.Controls.Add(this.UiCtrlGridBar6);
		this.GroupBox26.Controls.Add(this.grdPromotion);
		this.GroupBox26.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox63 = this.GroupBox26;
		location = new System.Drawing.Point(9, 176);
		groupBox63.Location = location;
		this.GroupBox26.Name = "GroupBox26";
		System.Windows.Forms.GroupBox groupBox64 = this.GroupBox26;
		size = new System.Drawing.Size(1003, 348);
		groupBox64.Size = size;
		this.GroupBox26.TabIndex = 23;
		this.GroupBox26.TabStop = false;
		this.UiCtrlGridBar6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar6;
		location = new System.Drawing.Point(4, 12);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar6.MyGrid = this.grdPromotion;
		this.UiCtrlGridBar6.Name = "UiCtrlGridBar6";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar6;
		size = new System.Drawing.Size(996, 30);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar6.TabIndex = 6;
		this.grdPromotion.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdPromotion.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPromotion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdPromotion.ColumnAutoResize = true;
		this.grdPromotion.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPromotion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdPromotion.GroupByBoxVisible = false;
		this.grdPromotion.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX19 = this.grdPromotion;
		location = new System.Drawing.Point(4, 48);
		gridEX19.Location = location;
		this.grdPromotion.Name = "grdPromotion";
		this.grdPromotion.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX20 = this.grdPromotion;
		size = new System.Drawing.Size(996, 294);
		gridEX20.Size = size;
		this.grdPromotion.TabIndex = 7;
		this.grdPromotion.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPromotion.Tag = "NotSearchScreen";
		this.grdPromotion.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox24.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox24.Controls.Add(this.chkHoldProduct);
		this.GroupBox24.Controls.Add(this.txtPromotionMessage);
		this.GroupBox24.Controls.Add(this.UiCtrlPromotionProductCode);
		this.GroupBox24.Controls.Add(this.Label12);
		this.GroupBox24.Controls.Add(this.Label15);
		this.GroupBox24.Controls.Add(this.dtpStartDate);
		this.GroupBox24.Controls.Add(this.lblPromoEndDate);
		this.GroupBox24.Controls.Add(this.dtpEndDate);
		this.GroupBox24.Controls.Add(this.lblPromoStartDate);
		this.GroupBox24.Controls.Add(this.lblPromotionProductInfo);
		this.GroupBox24.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox65 = this.GroupBox24;
		location = new System.Drawing.Point(9, 6);
		groupBox65.Location = location;
		this.GroupBox24.Name = "GroupBox24";
		System.Windows.Forms.GroupBox groupBox66 = this.GroupBox24;
		size = new System.Drawing.Size(1003, 164);
		groupBox66.Size = size;
		this.GroupBox24.TabIndex = 7;
		this.GroupBox24.TabStop = false;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkHoldProduct;
		location = new System.Drawing.Point(352, 123);
		checkBox27.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox28 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox28.Size = size;
		this.chkHoldProduct.TabIndex = 36;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.txtPromotionMessage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox59 = this.txtPromotionMessage;
		location = new System.Drawing.Point(498, 65);
		textBox59.Location = location;
		this.txtPromotionMessage.MaxLength = 1000;
		this.txtPromotionMessage.Multiline = true;
		this.txtPromotionMessage.Name = "txtPromotionMessage";
		System.Windows.Forms.TextBox textBox60 = this.txtPromotionMessage;
		size = new System.Drawing.Size(499, 75);
		textBox60.Size = size;
		this.txtPromotionMessage.TabIndex = 15;
		this.UiCtrlPromotionProductCode.AllowHold = false;
		this.UiCtrlPromotionProductCode.AllowiWeightBarCodeScanning = false;
		this.UiCtrlPromotionProductCode.ApplyLineItemFilter = false;
		this.UiCtrlPromotionProductCode.BackColor = System.Drawing.Color.White;
		this.UiCtrlPromotionProductCode.BarcodeType = "";
		this.UiCtrlPromotionProductCode.batchNo = "";
		this.UiCtrlPromotionProductCode.ClearAfterSelection = false;
		this.UiCtrlPromotionProductCode.CombinitionCode = "";
		this.UiCtrlPromotionProductCode.CombinitionID = 0;
		this.UiCtrlPromotionProductCode.CombinitionName = "";
		this.UiCtrlPromotionProductCode.CompleteLengthWhenEmpty = true;
		this.UiCtrlPromotionProductCode.ConFactor = 1.0;
		this.UiCtrlPromotionProductCode.CostPrice = 0.0;
		this.UiCtrlPromotionProductCode.CustomerBarCodeEnabled = false;
		this.UiCtrlPromotionProductCode.EditMask = null;
		this.UiCtrlPromotionProductCode.EnableMissedSale = false;
		this.UiCtrlPromotionProductCode.EnableProductCodeSecurity = false;
		this.UiCtrlPromotionProductCode.FilterByLineItemCombo = null;
		this.UiCtrlPromotionProductCode.HSCode = "";
		this.UiCtrlPromotionProductCode.IsLoyaltyClubItem = false;
		this.UiCtrlPromotionProductCode.IsNestedBarcode = false;
		this.UiCtrlPromotionProductCode.IsNewRecord = false;
		this.UiCtrlPromotionProductCode.IsOneLoadLineItem = false;
		this.UiCtrlPromotionProductCode.IsWeightedBarcode = false;
		this.UiCtrlPromotionProductCode.KeepFocus = false;
		this.UiCtrlPromotionProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.LastSelectedLineItem = null;
		this.UiCtrlPromotionProductCode.LineItemID = 0;
		this.UiCtrlPromotionProductCode.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlPromotionProductCode = this.UiCtrlPromotionProductCode;
		location = new System.Drawing.Point(123, 120);
		uiCtrlPromotionProductCode.Location = location;
		this.UiCtrlPromotionProductCode.Name = "UiCtrlPromotionProductCode";
		this.UiCtrlPromotionProductCode.NestedBarcodeID = 0L;
		this.UiCtrlPromotionProductCode.NestedBarcodePackQty = 0.0;
		this.UiCtrlPromotionProductCode.NewMode = true;
		this.UiCtrlPromotionProductCode.NotForDiscount = false;
		this.UiCtrlPromotionProductCode.Price = 0.0;
		this.UiCtrlPromotionProductCode.ProdControl = null;
		this.UiCtrlPromotionProductCode.ProductCode = "";
		this.UiCtrlPromotionProductCode.ProductCombinitionID = 0;
		this.UiCtrlPromotionProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.ProductID = 0;
		this.UiCtrlPromotionProductCode.ProductItemID = 0;
		this.UiCtrlPromotionProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.Remarks = "";
		this.UiCtrlPromotionProductCode.RFIDProduct = false;
		this.UiCtrlPromotionProductCode.RFIDScanned = true;
		this.UiCtrlPromotionProductCode.RFIDWhere = false;
		this.UiCtrlPromotionProductCode.RRP = 0.0;
		this.UiCtrlPromotionProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlPromotionProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlPromotionProductCode2 = this.UiCtrlPromotionProductCode;
		size = new System.Drawing.Size(223, 20);
		uiCtrlPromotionProductCode2.Size = size;
		this.UiCtrlPromotionProductCode.SizeCode = "";
		this.UiCtrlPromotionProductCode.SizeID = 0;
		this.UiCtrlPromotionProductCode.SizeName = "";
		this.UiCtrlPromotionProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlPromotionProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlPromotionProductCode.Stock = 0.0;
		this.UiCtrlPromotionProductCode.SupplierID = "";
		this.UiCtrlPromotionProductCode.TabIndex = 35;
		this.UiCtrlPromotionProductCode.Tag = null;
		this.UiCtrlPromotionProductCode.Tax_at_Retail_Price = false;
		this.UiCtrlPromotionProductCode.Unit = "";
		this.UiCtrlPromotionProductCode.UsingForSessions = false;
		this.UiCtrlPromotionProductCode.VAT = 0.0;
		this.UiCtrlPromotionProductCode.VatType = "";
		this.UiCtrlPromotionProductCode.VatValue = 0.0;
		this.UiCtrlPromotionProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.Label12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label label141 = this.Label12;
		location = new System.Drawing.Point(377, 72);
		label141.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label142 = this.Label12;
		size = new System.Drawing.Size(107, 17);
		label142.Size = size;
		this.Label12.TabIndex = 14;
		this.Label12.Text = "Promotion Message";
		System.Windows.Forms.Label label143 = this.Label15;
		location = new System.Drawing.Point(7, 121);
		label143.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label144 = this.Label15;
		size = new System.Drawing.Size(94, 15);
		label144.Size = size;
		this.Label15.TabIndex = 32;
		this.Label15.Text = "Related Product";
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpStartDate;
		location = new System.Drawing.Point(123, 66);
		dateTimePicker7.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpStartDate;
		size = new System.Drawing.Size(126, 20);
		dateTimePicker8.Size = size;
		this.dtpStartDate.TabIndex = 11;
		System.Windows.Forms.Label label145 = this.lblPromoEndDate;
		location = new System.Drawing.Point(7, 94);
		label145.Location = location;
		this.lblPromoEndDate.Name = "lblPromoEndDate";
		System.Windows.Forms.Label label146 = this.lblPromoEndDate;
		size = new System.Drawing.Size(116, 17);
		label146.Size = size;
		this.lblPromoEndDate.TabIndex = 12;
		this.lblPromoEndDate.Text = "End Date";
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpEndDate;
		location = new System.Drawing.Point(123, 92);
		dateTimePicker9.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpEndDate;
		size = new System.Drawing.Size(126, 20);
		dateTimePicker10.Size = size;
		this.dtpEndDate.TabIndex = 13;
		System.Windows.Forms.Label label147 = this.lblPromoStartDate;
		location = new System.Drawing.Point(7, 68);
		label147.Location = location;
		this.lblPromoStartDate.Name = "lblPromoStartDate";
		System.Windows.Forms.Label label148 = this.lblPromoStartDate;
		size = new System.Drawing.Size(116, 17);
		label148.Size = size;
		this.lblPromoStartDate.TabIndex = 10;
		this.lblPromoStartDate.Text = "Start Date";
		this.lblPromotionProductInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblPromotionProductInfo.BackColor = System.Drawing.SystemColors.Control;
		this.lblPromotionProductInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblPromotionProductInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label149 = this.lblPromotionProductInfo;
		location = new System.Drawing.Point(6, 8);
		label149.Location = location;
		this.lblPromotionProductInfo.Name = "lblPromotionProductInfo";
		System.Windows.Forms.Label label150 = this.lblPromotionProductInfo;
		size = new System.Drawing.Size(991, 40);
		label150.Size = size;
		this.lblPromotionProductInfo.TabIndex = 9;
		this.lblPromotionProductInfo.Text = "Selected Product Info";
		this.lblPromotionProductInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgAlternateBarcode.Controls.Add(this.AlternateBarcodesRadioButton);
		this.TabPgAlternateBarcode.Controls.Add(this.NestedBarcodesRadioButton);
		this.TabPgAlternateBarcode.Controls.Add(this.GroupBox21);
		this.TabPgAlternateBarcode.Controls.Add(this.GroupBox22);
		this.TabPgAlternateBarcode.Controls.Add(this.lblProductInfo11);
		System.Windows.Forms.TabPage tabPgAlternateBarcode = this.TabPgAlternateBarcode;
		location = new System.Drawing.Point(4, 22);
		tabPgAlternateBarcode.Location = location;
		this.TabPgAlternateBarcode.Name = "TabPgAlternateBarcode";
		System.Windows.Forms.TabPage tabPgAlternateBarcode2 = this.TabPgAlternateBarcode;
		margin = new System.Windows.Forms.Padding(3);
		tabPgAlternateBarcode2.Padding = margin;
		System.Windows.Forms.TabPage tabPgAlternateBarcode3 = this.TabPgAlternateBarcode;
		size = new System.Drawing.Size(1020, 531);
		tabPgAlternateBarcode3.Size = size;
		this.TabPgAlternateBarcode.TabIndex = 8;
		this.TabPgAlternateBarcode.Text = "Nested / Alternate Barcodes";
		this.TabPgAlternateBarcode.UseVisualStyleBackColor = true;
		this.AlternateBarcodesRadioButton.AutoSize = true;
		System.Windows.Forms.RadioButton alternateBarcodesRadioButton = this.AlternateBarcodesRadioButton;
		location = new System.Drawing.Point(151, 68);
		alternateBarcodesRadioButton.Location = location;
		this.AlternateBarcodesRadioButton.Name = "AlternateBarcodesRadioButton";
		System.Windows.Forms.RadioButton alternateBarcodesRadioButton2 = this.AlternateBarcodesRadioButton;
		size = new System.Drawing.Size(115, 17);
		alternateBarcodesRadioButton2.Size = size;
		this.AlternateBarcodesRadioButton.TabIndex = 15;
		this.AlternateBarcodesRadioButton.Text = "Alternate Barcodes";
		this.AlternateBarcodesRadioButton.UseVisualStyleBackColor = true;
		this.NestedBarcodesRadioButton.AutoSize = true;
		this.NestedBarcodesRadioButton.Checked = true;
		System.Windows.Forms.RadioButton nestedBarcodesRadioButton = this.NestedBarcodesRadioButton;
		location = new System.Drawing.Point(21, 69);
		nestedBarcodesRadioButton.Location = location;
		this.NestedBarcodesRadioButton.Name = "NestedBarcodesRadioButton";
		System.Windows.Forms.RadioButton nestedBarcodesRadioButton2 = this.NestedBarcodesRadioButton;
		size = new System.Drawing.Size(107, 17);
		nestedBarcodesRadioButton2.Size = size;
		this.NestedBarcodesRadioButton.TabIndex = 14;
		this.NestedBarcodesRadioButton.TabStop = true;
		this.NestedBarcodesRadioButton.Text = "Nested Barcodes";
		this.NestedBarcodesRadioButton.UseVisualStyleBackColor = true;
		this.GroupBox21.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox21.Controls.Add(this.Label9);
		this.GroupBox21.Controls.Add(this.dtpStartDateAlternateBarcode);
		this.GroupBox21.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox67 = this.GroupBox21;
		location = new System.Drawing.Point(723, 50);
		groupBox67.Location = location;
		this.GroupBox21.Name = "GroupBox21";
		System.Windows.Forms.GroupBox groupBox68 = this.GroupBox21;
		size = new System.Drawing.Size(288, 47);
		groupBox68.Size = size;
		this.GroupBox21.TabIndex = 13;
		this.GroupBox21.TabStop = false;
		System.Windows.Forms.Label label151 = this.Label9;
		location = new System.Drawing.Point(7, 19);
		label151.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label152 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label152.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Start &Date";
		this.dtpStartDateAlternateBarcode.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpStartDateAlternateBarcode;
		location = new System.Drawing.Point(145, 15);
		dateTimePicker11.Location = location;
		this.dtpStartDateAlternateBarcode.Name = "dtpStartDateAlternateBarcode";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpStartDateAlternateBarcode;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker12.Size = size;
		this.dtpStartDateAlternateBarcode.TabIndex = 1;
		this.GroupBox22.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox22.Controls.Add(this.UiCtrlGridBar5);
		this.GroupBox22.Controls.Add(this.grdAlternateBarcode);
		this.GroupBox22.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox69 = this.GroupBox22;
		location = new System.Drawing.Point(4, 100);
		groupBox69.Location = location;
		this.GroupBox22.Name = "GroupBox22";
		System.Windows.Forms.GroupBox groupBox70 = this.GroupBox22;
		size = new System.Drawing.Size(1010, 421);
		groupBox70.Size = size;
		this.GroupBox22.TabIndex = 12;
		this.GroupBox22.TabStop = false;
		this.UiCtrlGridBar5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar10.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdAlternateBarcode;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar11.Size = size;
		this.UiCtrlGridBar5.TabIndex = 1;
		this.grdAlternateBarcode.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAlternateBarcode.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAlternateBarcode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAlternateBarcode.ColumnAutoResize = true;
		this.grdAlternateBarcode.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAlternateBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAlternateBarcode.GroupByBoxVisible = false;
		this.grdAlternateBarcode.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX21 = this.grdAlternateBarcode;
		location = new System.Drawing.Point(4, 40);
		gridEX21.Location = location;
		this.grdAlternateBarcode.Name = "grdAlternateBarcode";
		this.grdAlternateBarcode.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX22 = this.grdAlternateBarcode;
		size = new System.Drawing.Size(996, 373);
		gridEX22.Size = size;
		this.grdAlternateBarcode.TabIndex = 0;
		this.grdAlternateBarcode.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAlternateBarcode.Tag = "NotSearchScreen";
		this.grdAlternateBarcode.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lblProductInfo11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfo11.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfo11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfo11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label153 = this.lblProductInfo11;
		location = new System.Drawing.Point(6, 7);
		label153.Location = location;
		this.lblProductInfo11.Name = "lblProductInfo11";
		System.Windows.Forms.Label label154 = this.lblProductInfo11;
		size = new System.Drawing.Size(1005, 40);
		label154.Size = size;
		this.lblProductInfo11.TabIndex = 11;
		this.lblProductInfo11.Text = "Selected Product Info";
		this.lblProductInfo11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabAdditionalAttributes.Controls.Add(this.lblProductInfoAttributes);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute30);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute30);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute29);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute29);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute28);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute28);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute27);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute27);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute26);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute26);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute25);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute25);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute24);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute24);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute23);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute23);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute22);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute22);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute21);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute21);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute20);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute20);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute19);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute19);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute18);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute18);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute17);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute17);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute16);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute16);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute15);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute15);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute14);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute14);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute13);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute13);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute12);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute12);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute11);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute11);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute10);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute10);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute9);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute9);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute8);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute8);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute7);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute7);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute6);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute6);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute5);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute5);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute4);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute4);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute3);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute3);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute2);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute2);
		this.TabAdditionalAttributes.Controls.Add(this.lblAttribute1);
		this.TabAdditionalAttributes.Controls.Add(this.ddlAttribute1);
		this.TabAdditionalAttributes.Controls.Add(this.FlowLayoutPanel2);
		System.Windows.Forms.TabPage tabAdditionalAttributes = this.TabAdditionalAttributes;
		location = new System.Drawing.Point(4, 22);
		tabAdditionalAttributes.Location = location;
		this.TabAdditionalAttributes.Name = "TabAdditionalAttributes";
		System.Windows.Forms.TabPage tabAdditionalAttributes2 = this.TabAdditionalAttributes;
		size = new System.Drawing.Size(1020, 531);
		tabAdditionalAttributes2.Size = size;
		this.TabAdditionalAttributes.TabIndex = 10;
		this.TabAdditionalAttributes.Text = "Additional Attributes";
		this.TabAdditionalAttributes.UseVisualStyleBackColor = true;
		this.lblProductInfoAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblProductInfoAttributes.BackColor = System.Drawing.SystemColors.Control;
		this.lblProductInfoAttributes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblProductInfoAttributes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label155 = this.lblProductInfoAttributes;
		location = new System.Drawing.Point(15, 18);
		label155.Location = location;
		this.lblProductInfoAttributes.Name = "lblProductInfoAttributes";
		System.Windows.Forms.Label label156 = this.lblProductInfoAttributes;
		size = new System.Drawing.Size(991, 40);
		label156.Size = size;
		this.lblProductInfoAttributes.TabIndex = 108;
		this.lblProductInfoAttributes.Text = "Selected Product Info";
		this.lblProductInfoAttributes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label157 = this.lblAttribute30;
		location = new System.Drawing.Point(680, 444);
		label157.Location = location;
		this.lblAttribute30.Name = "lblAttribute30";
		System.Windows.Forms.Label label158 = this.lblAttribute30;
		size = new System.Drawing.Size(100, 15);
		label158.Size = size;
		this.lblAttribute30.TabIndex = 105;
		this.lblAttribute30.Text = "Attribute 30";
		this.ddlAttribute30.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute30.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute30.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox39 = this.ddlAttribute30;
		location = new System.Drawing.Point(837, 441);
		comboBox39.Location = location;
		this.ddlAttribute30.Name = "ddlAttribute30";
		System.Windows.Forms.ComboBox comboBox40 = this.ddlAttribute30;
		size = new System.Drawing.Size(139, 21);
		comboBox40.Size = size;
		this.ddlAttribute30.TabIndex = 106;
		System.Windows.Forms.Label label159 = this.lblAttribute29;
		location = new System.Drawing.Point(680, 414);
		label159.Location = location;
		this.lblAttribute29.Name = "lblAttribute29";
		System.Windows.Forms.Label label160 = this.lblAttribute29;
		size = new System.Drawing.Size(100, 15);
		label160.Size = size;
		this.lblAttribute29.TabIndex = 102;
		this.lblAttribute29.Text = "Attribute 29";
		this.ddlAttribute29.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute29.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute29.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox41 = this.ddlAttribute29;
		location = new System.Drawing.Point(837, 411);
		comboBox41.Location = location;
		this.ddlAttribute29.Name = "ddlAttribute29";
		System.Windows.Forms.ComboBox comboBox42 = this.ddlAttribute29;
		size = new System.Drawing.Size(139, 21);
		comboBox42.Size = size;
		this.ddlAttribute29.TabIndex = 103;
		System.Windows.Forms.Label label161 = this.lblAttribute28;
		location = new System.Drawing.Point(680, 387);
		label161.Location = location;
		this.lblAttribute28.Name = "lblAttribute28";
		System.Windows.Forms.Label label162 = this.lblAttribute28;
		size = new System.Drawing.Size(100, 15);
		label162.Size = size;
		this.lblAttribute28.TabIndex = 99;
		this.lblAttribute28.Text = "Attribute 28";
		this.ddlAttribute28.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute28.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute28.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox43 = this.ddlAttribute28;
		location = new System.Drawing.Point(837, 384);
		comboBox43.Location = location;
		this.ddlAttribute28.Name = "ddlAttribute28";
		System.Windows.Forms.ComboBox comboBox44 = this.ddlAttribute28;
		size = new System.Drawing.Size(139, 21);
		comboBox44.Size = size;
		this.ddlAttribute28.TabIndex = 100;
		System.Windows.Forms.Label label163 = this.lblAttribute27;
		location = new System.Drawing.Point(680, 361);
		label163.Location = location;
		this.lblAttribute27.Name = "lblAttribute27";
		System.Windows.Forms.Label label164 = this.lblAttribute27;
		size = new System.Drawing.Size(100, 15);
		label164.Size = size;
		this.lblAttribute27.TabIndex = 96;
		this.lblAttribute27.Text = "Attribute 27";
		this.ddlAttribute27.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute27.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute27.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox45 = this.ddlAttribute27;
		location = new System.Drawing.Point(837, 358);
		comboBox45.Location = location;
		this.ddlAttribute27.Name = "ddlAttribute27";
		System.Windows.Forms.ComboBox comboBox46 = this.ddlAttribute27;
		size = new System.Drawing.Size(139, 21);
		comboBox46.Size = size;
		this.ddlAttribute27.TabIndex = 97;
		System.Windows.Forms.Label label165 = this.lblAttribute26;
		location = new System.Drawing.Point(680, 334);
		label165.Location = location;
		this.lblAttribute26.Name = "lblAttribute26";
		System.Windows.Forms.Label label166 = this.lblAttribute26;
		size = new System.Drawing.Size(100, 15);
		label166.Size = size;
		this.lblAttribute26.TabIndex = 93;
		this.lblAttribute26.Text = "Attribute 26";
		this.ddlAttribute26.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute26.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute26.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox47 = this.ddlAttribute26;
		location = new System.Drawing.Point(837, 331);
		comboBox47.Location = location;
		this.ddlAttribute26.Name = "ddlAttribute26";
		System.Windows.Forms.ComboBox comboBox48 = this.ddlAttribute26;
		size = new System.Drawing.Size(139, 21);
		comboBox48.Size = size;
		this.ddlAttribute26.TabIndex = 94;
		System.Windows.Forms.Label label167 = this.lblAttribute25;
		location = new System.Drawing.Point(680, 307);
		label167.Location = location;
		this.lblAttribute25.Name = "lblAttribute25";
		System.Windows.Forms.Label label168 = this.lblAttribute25;
		size = new System.Drawing.Size(100, 15);
		label168.Size = size;
		this.lblAttribute25.TabIndex = 90;
		this.lblAttribute25.Text = "Attribute 25";
		this.ddlAttribute25.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute25.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute25.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox49 = this.ddlAttribute25;
		location = new System.Drawing.Point(837, 304);
		comboBox49.Location = location;
		this.ddlAttribute25.Name = "ddlAttribute25";
		System.Windows.Forms.ComboBox comboBox50 = this.ddlAttribute25;
		size = new System.Drawing.Size(139, 21);
		comboBox50.Size = size;
		this.ddlAttribute25.TabIndex = 91;
		System.Windows.Forms.Label label169 = this.lblAttribute24;
		location = new System.Drawing.Point(680, 283);
		label169.Location = location;
		this.lblAttribute24.Name = "lblAttribute24";
		System.Windows.Forms.Label label170 = this.lblAttribute24;
		size = new System.Drawing.Size(100, 15);
		label170.Size = size;
		this.lblAttribute24.TabIndex = 87;
		this.lblAttribute24.Text = "Attribute 24";
		this.ddlAttribute24.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute24.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute24.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox51 = this.ddlAttribute24;
		location = new System.Drawing.Point(837, 280);
		comboBox51.Location = location;
		this.ddlAttribute24.Name = "ddlAttribute24";
		System.Windows.Forms.ComboBox comboBox52 = this.ddlAttribute24;
		size = new System.Drawing.Size(139, 21);
		comboBox52.Size = size;
		this.ddlAttribute24.TabIndex = 88;
		System.Windows.Forms.Label label171 = this.lblAttribute23;
		location = new System.Drawing.Point(680, 260);
		label171.Location = location;
		this.lblAttribute23.Name = "lblAttribute23";
		System.Windows.Forms.Label label172 = this.lblAttribute23;
		size = new System.Drawing.Size(100, 15);
		label172.Size = size;
		this.lblAttribute23.TabIndex = 84;
		this.lblAttribute23.Text = "Attribute 23";
		this.ddlAttribute23.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute23.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute23.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox53 = this.ddlAttribute23;
		location = new System.Drawing.Point(837, 257);
		comboBox53.Location = location;
		this.ddlAttribute23.Name = "ddlAttribute23";
		System.Windows.Forms.ComboBox comboBox54 = this.ddlAttribute23;
		size = new System.Drawing.Size(139, 21);
		comboBox54.Size = size;
		this.ddlAttribute23.TabIndex = 85;
		System.Windows.Forms.Label label173 = this.lblAttribute22;
		location = new System.Drawing.Point(680, 238);
		label173.Location = location;
		this.lblAttribute22.Name = "lblAttribute22";
		System.Windows.Forms.Label label174 = this.lblAttribute22;
		size = new System.Drawing.Size(100, 15);
		label174.Size = size;
		this.lblAttribute22.TabIndex = 81;
		this.lblAttribute22.Text = "Attribute 22";
		this.ddlAttribute22.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute22.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute22.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox55 = this.ddlAttribute22;
		location = new System.Drawing.Point(837, 235);
		comboBox55.Location = location;
		this.ddlAttribute22.Name = "ddlAttribute22";
		System.Windows.Forms.ComboBox comboBox56 = this.ddlAttribute22;
		size = new System.Drawing.Size(139, 21);
		comboBox56.Size = size;
		this.ddlAttribute22.TabIndex = 82;
		System.Windows.Forms.Label label175 = this.lblAttribute21;
		location = new System.Drawing.Point(680, 215);
		label175.Location = location;
		this.lblAttribute21.Name = "lblAttribute21";
		System.Windows.Forms.Label label176 = this.lblAttribute21;
		size = new System.Drawing.Size(100, 15);
		label176.Size = size;
		this.lblAttribute21.TabIndex = 78;
		this.lblAttribute21.Text = "Attribute 21";
		this.ddlAttribute21.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute21.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute21.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox57 = this.ddlAttribute21;
		location = new System.Drawing.Point(837, 212);
		comboBox57.Location = location;
		this.ddlAttribute21.Name = "ddlAttribute21";
		System.Windows.Forms.ComboBox comboBox58 = this.ddlAttribute21;
		size = new System.Drawing.Size(139, 21);
		comboBox58.Size = size;
		this.ddlAttribute21.TabIndex = 79;
		System.Windows.Forms.Label label177 = this.lblAttribute20;
		location = new System.Drawing.Point(680, 186);
		label177.Location = location;
		this.lblAttribute20.Name = "lblAttribute20";
		System.Windows.Forms.Label label178 = this.lblAttribute20;
		size = new System.Drawing.Size(100, 15);
		label178.Size = size;
		this.lblAttribute20.TabIndex = 75;
		this.lblAttribute20.Text = "Attribute 20";
		this.ddlAttribute20.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute20.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute20.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox59 = this.ddlAttribute20;
		location = new System.Drawing.Point(837, 183);
		comboBox59.Location = location;
		this.ddlAttribute20.Name = "ddlAttribute20";
		System.Windows.Forms.ComboBox comboBox60 = this.ddlAttribute20;
		size = new System.Drawing.Size(139, 21);
		comboBox60.Size = size;
		this.ddlAttribute20.TabIndex = 76;
		System.Windows.Forms.Label label179 = this.lblAttribute19;
		location = new System.Drawing.Point(680, 162);
		label179.Location = location;
		this.lblAttribute19.Name = "lblAttribute19";
		System.Windows.Forms.Label label180 = this.lblAttribute19;
		size = new System.Drawing.Size(100, 15);
		label180.Size = size;
		this.lblAttribute19.TabIndex = 72;
		this.lblAttribute19.Text = "Attribute 19";
		this.ddlAttribute19.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute19.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute19.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox61 = this.ddlAttribute19;
		location = new System.Drawing.Point(837, 159);
		comboBox61.Location = location;
		this.ddlAttribute19.Name = "ddlAttribute19";
		System.Windows.Forms.ComboBox comboBox62 = this.ddlAttribute19;
		size = new System.Drawing.Size(139, 21);
		comboBox62.Size = size;
		this.ddlAttribute19.TabIndex = 73;
		System.Windows.Forms.Label label181 = this.lblAttribute18;
		location = new System.Drawing.Point(680, 139);
		label181.Location = location;
		this.lblAttribute18.Name = "lblAttribute18";
		System.Windows.Forms.Label label182 = this.lblAttribute18;
		size = new System.Drawing.Size(100, 15);
		label182.Size = size;
		this.lblAttribute18.TabIndex = 69;
		this.lblAttribute18.Text = "Attribute 18";
		this.ddlAttribute18.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute18.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute18.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox63 = this.ddlAttribute18;
		location = new System.Drawing.Point(837, 136);
		comboBox63.Location = location;
		this.ddlAttribute18.Name = "ddlAttribute18";
		System.Windows.Forms.ComboBox comboBox64 = this.ddlAttribute18;
		size = new System.Drawing.Size(139, 21);
		comboBox64.Size = size;
		this.ddlAttribute18.TabIndex = 70;
		System.Windows.Forms.Label label183 = this.lblAttribute17;
		location = new System.Drawing.Point(680, 117);
		label183.Location = location;
		this.lblAttribute17.Name = "lblAttribute17";
		System.Windows.Forms.Label label184 = this.lblAttribute17;
		size = new System.Drawing.Size(100, 15);
		label184.Size = size;
		this.lblAttribute17.TabIndex = 66;
		this.lblAttribute17.Text = "Attribute 17";
		this.ddlAttribute17.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute17.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute17.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox65 = this.ddlAttribute17;
		location = new System.Drawing.Point(837, 114);
		comboBox65.Location = location;
		this.ddlAttribute17.Name = "ddlAttribute17";
		System.Windows.Forms.ComboBox comboBox66 = this.ddlAttribute17;
		size = new System.Drawing.Size(139, 21);
		comboBox66.Size = size;
		this.ddlAttribute17.TabIndex = 67;
		System.Windows.Forms.Label label185 = this.lblAttribute16;
		location = new System.Drawing.Point(680, 94);
		label185.Location = location;
		this.lblAttribute16.Name = "lblAttribute16";
		System.Windows.Forms.Label label186 = this.lblAttribute16;
		size = new System.Drawing.Size(100, 15);
		label186.Size = size;
		this.lblAttribute16.TabIndex = 63;
		this.lblAttribute16.Text = "Attribute 16";
		this.ddlAttribute16.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute16.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute16.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox67 = this.ddlAttribute16;
		location = new System.Drawing.Point(837, 90);
		comboBox67.Location = location;
		this.ddlAttribute16.Name = "ddlAttribute16";
		System.Windows.Forms.ComboBox comboBox68 = this.ddlAttribute16;
		size = new System.Drawing.Size(139, 21);
		comboBox68.Size = size;
		this.ddlAttribute16.TabIndex = 64;
		System.Windows.Forms.Label label187 = this.lblAttribute15;
		location = new System.Drawing.Point(347, 445);
		label187.Location = location;
		this.lblAttribute15.Name = "lblAttribute15";
		System.Windows.Forms.Label label188 = this.lblAttribute15;
		size = new System.Drawing.Size(100, 15);
		label188.Size = size;
		this.lblAttribute15.TabIndex = 60;
		this.lblAttribute15.Text = "Attribute 15";
		this.ddlAttribute15.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute15.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute15.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox69 = this.ddlAttribute15;
		location = new System.Drawing.Point(489, 442);
		comboBox69.Location = location;
		this.ddlAttribute15.Name = "ddlAttribute15";
		System.Windows.Forms.ComboBox comboBox70 = this.ddlAttribute15;
		size = new System.Drawing.Size(139, 21);
		comboBox70.Size = size;
		this.ddlAttribute15.TabIndex = 61;
		System.Windows.Forms.Label label189 = this.lblAttribute14;
		location = new System.Drawing.Point(347, 415);
		label189.Location = location;
		this.lblAttribute14.Name = "lblAttribute14";
		System.Windows.Forms.Label label190 = this.lblAttribute14;
		size = new System.Drawing.Size(100, 15);
		label190.Size = size;
		this.lblAttribute14.TabIndex = 57;
		this.lblAttribute14.Text = "Attribute 14";
		this.ddlAttribute14.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute14.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute14.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox71 = this.ddlAttribute14;
		location = new System.Drawing.Point(489, 412);
		comboBox71.Location = location;
		this.ddlAttribute14.Name = "ddlAttribute14";
		System.Windows.Forms.ComboBox comboBox72 = this.ddlAttribute14;
		size = new System.Drawing.Size(139, 21);
		comboBox72.Size = size;
		this.ddlAttribute14.TabIndex = 58;
		System.Windows.Forms.Label label191 = this.lblAttribute13;
		location = new System.Drawing.Point(347, 388);
		label191.Location = location;
		this.lblAttribute13.Name = "lblAttribute13";
		System.Windows.Forms.Label label192 = this.lblAttribute13;
		size = new System.Drawing.Size(100, 15);
		label192.Size = size;
		this.lblAttribute13.TabIndex = 54;
		this.lblAttribute13.Text = "Attribute 13";
		this.ddlAttribute13.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute13.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute13.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox73 = this.ddlAttribute13;
		location = new System.Drawing.Point(489, 385);
		comboBox73.Location = location;
		this.ddlAttribute13.Name = "ddlAttribute13";
		System.Windows.Forms.ComboBox comboBox74 = this.ddlAttribute13;
		size = new System.Drawing.Size(139, 21);
		comboBox74.Size = size;
		this.ddlAttribute13.TabIndex = 55;
		System.Windows.Forms.Label label193 = this.lblAttribute12;
		location = new System.Drawing.Point(347, 362);
		label193.Location = location;
		this.lblAttribute12.Name = "lblAttribute12";
		System.Windows.Forms.Label label194 = this.lblAttribute12;
		size = new System.Drawing.Size(100, 15);
		label194.Size = size;
		this.lblAttribute12.TabIndex = 51;
		this.lblAttribute12.Text = "Attribute 12";
		this.ddlAttribute12.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute12.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute12.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox75 = this.ddlAttribute12;
		location = new System.Drawing.Point(489, 359);
		comboBox75.Location = location;
		this.ddlAttribute12.Name = "ddlAttribute12";
		System.Windows.Forms.ComboBox comboBox76 = this.ddlAttribute12;
		size = new System.Drawing.Size(139, 21);
		comboBox76.Size = size;
		this.ddlAttribute12.TabIndex = 52;
		System.Windows.Forms.Label label195 = this.lblAttribute11;
		location = new System.Drawing.Point(347, 335);
		label195.Location = location;
		this.lblAttribute11.Name = "lblAttribute11";
		System.Windows.Forms.Label label196 = this.lblAttribute11;
		size = new System.Drawing.Size(100, 15);
		label196.Size = size;
		this.lblAttribute11.TabIndex = 48;
		this.lblAttribute11.Text = "Attribute 11";
		this.ddlAttribute11.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute11.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute11.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox77 = this.ddlAttribute11;
		location = new System.Drawing.Point(489, 332);
		comboBox77.Location = location;
		this.ddlAttribute11.Name = "ddlAttribute11";
		System.Windows.Forms.ComboBox comboBox78 = this.ddlAttribute11;
		size = new System.Drawing.Size(139, 21);
		comboBox78.Size = size;
		this.ddlAttribute11.TabIndex = 49;
		System.Windows.Forms.Label label197 = this.lblAttribute10;
		location = new System.Drawing.Point(347, 309);
		label197.Location = location;
		this.lblAttribute10.Name = "lblAttribute10";
		System.Windows.Forms.Label label198 = this.lblAttribute10;
		size = new System.Drawing.Size(100, 15);
		label198.Size = size;
		this.lblAttribute10.TabIndex = 45;
		this.lblAttribute10.Text = "Attribute 10";
		this.ddlAttribute10.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute10.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute10.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox79 = this.ddlAttribute10;
		location = new System.Drawing.Point(489, 306);
		comboBox79.Location = location;
		this.ddlAttribute10.Name = "ddlAttribute10";
		System.Windows.Forms.ComboBox comboBox80 = this.ddlAttribute10;
		size = new System.Drawing.Size(139, 21);
		comboBox80.Size = size;
		this.ddlAttribute10.TabIndex = 46;
		System.Windows.Forms.Label label199 = this.lblAttribute9;
		location = new System.Drawing.Point(347, 284);
		label199.Location = location;
		this.lblAttribute9.Name = "lblAttribute9";
		System.Windows.Forms.Label label200 = this.lblAttribute9;
		size = new System.Drawing.Size(100, 15);
		label200.Size = size;
		this.lblAttribute9.TabIndex = 42;
		this.lblAttribute9.Text = "Attribute 9";
		this.ddlAttribute9.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute9.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute9.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox81 = this.ddlAttribute9;
		location = new System.Drawing.Point(489, 281);
		comboBox81.Location = location;
		this.ddlAttribute9.Name = "ddlAttribute9";
		System.Windows.Forms.ComboBox comboBox82 = this.ddlAttribute9;
		size = new System.Drawing.Size(139, 21);
		comboBox82.Size = size;
		this.ddlAttribute9.TabIndex = 43;
		System.Windows.Forms.Label label201 = this.lblAttribute8;
		location = new System.Drawing.Point(347, 259);
		label201.Location = location;
		this.lblAttribute8.Name = "lblAttribute8";
		System.Windows.Forms.Label label202 = this.lblAttribute8;
		size = new System.Drawing.Size(100, 15);
		label202.Size = size;
		this.lblAttribute8.TabIndex = 39;
		this.lblAttribute8.Text = "Attribute 8";
		this.ddlAttribute8.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute8.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute8.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox83 = this.ddlAttribute8;
		location = new System.Drawing.Point(489, 256);
		comboBox83.Location = location;
		this.ddlAttribute8.Name = "ddlAttribute8";
		System.Windows.Forms.ComboBox comboBox84 = this.ddlAttribute8;
		size = new System.Drawing.Size(139, 21);
		comboBox84.Size = size;
		this.ddlAttribute8.TabIndex = 40;
		System.Windows.Forms.Label label203 = this.lblAttribute7;
		location = new System.Drawing.Point(347, 235);
		label203.Location = location;
		this.lblAttribute7.Name = "lblAttribute7";
		System.Windows.Forms.Label label204 = this.lblAttribute7;
		size = new System.Drawing.Size(100, 15);
		label204.Size = size;
		this.lblAttribute7.TabIndex = 36;
		this.lblAttribute7.Text = "Attribute 7";
		this.ddlAttribute7.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute7.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute7.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox85 = this.ddlAttribute7;
		location = new System.Drawing.Point(489, 232);
		comboBox85.Location = location;
		this.ddlAttribute7.Name = "ddlAttribute7";
		System.Windows.Forms.ComboBox comboBox86 = this.ddlAttribute7;
		size = new System.Drawing.Size(139, 21);
		comboBox86.Size = size;
		this.ddlAttribute7.TabIndex = 37;
		System.Windows.Forms.Label label205 = this.lblAttribute6;
		location = new System.Drawing.Point(347, 211);
		label205.Location = location;
		this.lblAttribute6.Name = "lblAttribute6";
		System.Windows.Forms.Label label206 = this.lblAttribute6;
		size = new System.Drawing.Size(100, 15);
		label206.Size = size;
		this.lblAttribute6.TabIndex = 33;
		this.lblAttribute6.Text = "Attribute 6";
		this.ddlAttribute6.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute6.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute6.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox87 = this.ddlAttribute6;
		location = new System.Drawing.Point(489, 208);
		comboBox87.Location = location;
		this.ddlAttribute6.Name = "ddlAttribute6";
		System.Windows.Forms.ComboBox comboBox88 = this.ddlAttribute6;
		size = new System.Drawing.Size(139, 21);
		comboBox88.Size = size;
		this.ddlAttribute6.TabIndex = 34;
		System.Windows.Forms.Label label207 = this.lblAttribute5;
		location = new System.Drawing.Point(347, 185);
		label207.Location = location;
		this.lblAttribute5.Name = "lblAttribute5";
		System.Windows.Forms.Label label208 = this.lblAttribute5;
		size = new System.Drawing.Size(100, 15);
		label208.Size = size;
		this.lblAttribute5.TabIndex = 30;
		this.lblAttribute5.Text = "Attribute 5";
		this.ddlAttribute5.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute5.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute5.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox89 = this.ddlAttribute5;
		location = new System.Drawing.Point(489, 182);
		comboBox89.Location = location;
		this.ddlAttribute5.Name = "ddlAttribute5";
		System.Windows.Forms.ComboBox comboBox90 = this.ddlAttribute5;
		size = new System.Drawing.Size(139, 21);
		comboBox90.Size = size;
		this.ddlAttribute5.TabIndex = 31;
		System.Windows.Forms.Label label209 = this.lblAttribute4;
		location = new System.Drawing.Point(347, 161);
		label209.Location = location;
		this.lblAttribute4.Name = "lblAttribute4";
		System.Windows.Forms.Label label210 = this.lblAttribute4;
		size = new System.Drawing.Size(100, 15);
		label210.Size = size;
		this.lblAttribute4.TabIndex = 27;
		this.lblAttribute4.Text = "Attribute 4";
		this.ddlAttribute4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute4.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox91 = this.ddlAttribute4;
		location = new System.Drawing.Point(489, 158);
		comboBox91.Location = location;
		this.ddlAttribute4.Name = "ddlAttribute4";
		System.Windows.Forms.ComboBox comboBox92 = this.ddlAttribute4;
		size = new System.Drawing.Size(139, 21);
		comboBox92.Size = size;
		this.ddlAttribute4.TabIndex = 28;
		System.Windows.Forms.Label label211 = this.lblAttribute3;
		location = new System.Drawing.Point(347, 138);
		label211.Location = location;
		this.lblAttribute3.Name = "lblAttribute3";
		System.Windows.Forms.Label label212 = this.lblAttribute3;
		size = new System.Drawing.Size(100, 15);
		label212.Size = size;
		this.lblAttribute3.TabIndex = 24;
		this.lblAttribute3.Text = "Attribute 3";
		this.ddlAttribute3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox93 = this.ddlAttribute3;
		location = new System.Drawing.Point(489, 135);
		comboBox93.Location = location;
		this.ddlAttribute3.Name = "ddlAttribute3";
		System.Windows.Forms.ComboBox comboBox94 = this.ddlAttribute3;
		size = new System.Drawing.Size(139, 21);
		comboBox94.Size = size;
		this.ddlAttribute3.TabIndex = 25;
		System.Windows.Forms.Label label213 = this.lblAttribute2;
		location = new System.Drawing.Point(347, 116);
		label213.Location = location;
		this.lblAttribute2.Name = "lblAttribute2";
		System.Windows.Forms.Label label214 = this.lblAttribute2;
		size = new System.Drawing.Size(100, 15);
		label214.Size = size;
		this.lblAttribute2.TabIndex = 21;
		this.lblAttribute2.Text = "Attribute 2";
		this.ddlAttribute2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox95 = this.ddlAttribute2;
		location = new System.Drawing.Point(489, 113);
		comboBox95.Location = location;
		this.ddlAttribute2.Name = "ddlAttribute2";
		System.Windows.Forms.ComboBox comboBox96 = this.ddlAttribute2;
		size = new System.Drawing.Size(139, 21);
		comboBox96.Size = size;
		this.ddlAttribute2.TabIndex = 22;
		System.Windows.Forms.Label label215 = this.lblAttribute1;
		location = new System.Drawing.Point(347, 93);
		label215.Location = location;
		this.lblAttribute1.Name = "lblAttribute1";
		System.Windows.Forms.Label label216 = this.lblAttribute1;
		size = new System.Drawing.Size(100, 15);
		label216.Size = size;
		this.lblAttribute1.TabIndex = 18;
		this.lblAttribute1.Text = "Attribute 1";
		this.ddlAttribute1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAttribute1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAttribute1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox97 = this.ddlAttribute1;
		location = new System.Drawing.Point(489, 89);
		comboBox97.Location = location;
		this.ddlAttribute1.Name = "ddlAttribute1";
		System.Windows.Forms.ComboBox comboBox98 = this.ddlAttribute1;
		size = new System.Drawing.Size(139, 21);
		comboBox98.Size = size;
		this.ddlAttribute1.TabIndex = 19;
		this.FlowLayoutPanel2.Controls.Add(this.GroupBox27);
		this.FlowLayoutPanel2.Controls.Add(this.GroupBox28);
		this.FlowLayoutPanel2.Controls.Add(this.GroupBox29);
		this.FlowLayoutPanel2.Controls.Add(this.GroupBox30);
		this.FlowLayoutPanel2.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3 = this.FlowLayoutPanel2;
		location = new System.Drawing.Point(30, 73);
		flowLayoutPanel3.Location = location;
		this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4 = this.FlowLayoutPanel2;
		size = new System.Drawing.Size(288, 399);
		flowLayoutPanel4.Size = size;
		this.FlowLayoutPanel2.TabIndex = 17;
		this.GroupBox27.Controls.Add(this.lblProductVariable21);
		this.GroupBox27.Controls.Add(this.ddlProductVariable21);
		this.GroupBox27.Controls.Add(this.lblProductVariable11);
		this.GroupBox27.Controls.Add(this.ddlProductVariable11);
		this.GroupBox27.Controls.Add(this.Label23);
		this.GroupBox27.Controls.Add(this.ddlProductGroup1);
		this.GroupBox27.Controls.Add(this.Label24);
		this.GroupBox27.Controls.Add(this.ddlSubCategory1);
		this.GroupBox27.Controls.Add(this.Label25);
		this.GroupBox27.Controls.Add(this.ddlCategory1);
		this.GroupBox27.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox71 = this.GroupBox27;
		location = new System.Drawing.Point(3, 3);
		groupBox71.Location = location;
		this.GroupBox27.Name = "GroupBox27";
		System.Windows.Forms.GroupBox groupBox72 = this.GroupBox27;
		size = new System.Drawing.Size(276, 133);
		groupBox72.Size = size;
		this.GroupBox27.TabIndex = 1;
		this.GroupBox27.TabStop = false;
		this.GroupBox27.Text = "Line Item Based";
		this.lblProductVariable21.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label217 = this.lblProductVariable21;
		location = new System.Drawing.Point(7, 110);
		label217.Location = location;
		this.lblProductVariable21.Name = "lblProductVariable21";
		System.Windows.Forms.Label label218 = this.lblProductVariable21;
		size = new System.Drawing.Size(100, 15);
		label218.Size = size;
		this.lblProductVariable21.TabIndex = 12;
		this.lblProductVariable21.Text = "Product Variable 2";
		this.ddlProductVariable21.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable21.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable21.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox99 = this.ddlProductVariable21;
		location = new System.Drawing.Point(113, 107);
		comboBox99.Location = location;
		this.ddlProductVariable21.Name = "ddlProductVariable21";
		System.Windows.Forms.ComboBox comboBox100 = this.ddlProductVariable21;
		size = new System.Drawing.Size(139, 21);
		comboBox100.Size = size;
		this.ddlProductVariable21.TabIndex = 9;
		this.lblProductVariable11.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label219 = this.lblProductVariable11;
		location = new System.Drawing.Point(7, 86);
		label219.Location = location;
		this.lblProductVariable11.Name = "lblProductVariable11";
		System.Windows.Forms.Label label220 = this.lblProductVariable11;
		size = new System.Drawing.Size(100, 15);
		label220.Size = size;
		this.lblProductVariable11.TabIndex = 9;
		this.lblProductVariable11.Text = "Product Variable 1";
		this.ddlProductVariable11.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable11.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable11.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox101 = this.ddlProductVariable11;
		location = new System.Drawing.Point(113, 83);
		comboBox101.Location = location;
		this.ddlProductVariable11.Name = "ddlProductVariable11";
		System.Windows.Forms.ComboBox comboBox102 = this.ddlProductVariable11;
		size = new System.Drawing.Size(139, 21);
		comboBox102.Size = size;
		this.ddlProductVariable11.TabIndex = 7;
		System.Windows.Forms.Label label221 = this.Label23;
		location = new System.Drawing.Point(7, 63);
		label221.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label222 = this.Label23;
		size = new System.Drawing.Size(100, 15);
		label222.Size = size;
		this.Label23.TabIndex = 6;
		this.Label23.Text = "Product Group";
		this.ddlProductGroup1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductGroup1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductGroup1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox103 = this.ddlProductGroup1;
		location = new System.Drawing.Point(113, 60);
		comboBox103.Location = location;
		this.ddlProductGroup1.Name = "ddlProductGroup1";
		System.Windows.Forms.ComboBox comboBox104 = this.ddlProductGroup1;
		size = new System.Drawing.Size(139, 21);
		comboBox104.Size = size;
		this.ddlProductGroup1.TabIndex = 5;
		System.Windows.Forms.Label label223 = this.Label24;
		location = new System.Drawing.Point(7, 40);
		label223.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label224 = this.Label24;
		size = new System.Drawing.Size(100, 15);
		label224.Size = size;
		this.Label24.TabIndex = 3;
		this.Label24.Text = "Sub Category";
		this.ddlSubCategory1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlSubCategory1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlSubCategory1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox105 = this.ddlSubCategory1;
		location = new System.Drawing.Point(113, 37);
		comboBox105.Location = location;
		this.ddlSubCategory1.Name = "ddlSubCategory1";
		System.Windows.Forms.ComboBox comboBox106 = this.ddlSubCategory1;
		size = new System.Drawing.Size(139, 21);
		comboBox106.Size = size;
		this.ddlSubCategory1.TabIndex = 3;
		System.Windows.Forms.Label label225 = this.Label25;
		location = new System.Drawing.Point(7, 17);
		label225.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label226 = this.Label25;
		size = new System.Drawing.Size(100, 15);
		label226.Size = size;
		this.Label25.TabIndex = 0;
		this.Label25.Text = "Category";
		this.ddlCategory1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlCategory1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlCategory1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox107 = this.ddlCategory1;
		location = new System.Drawing.Point(113, 14);
		comboBox107.Location = location;
		this.ddlCategory1.Name = "ddlCategory1";
		System.Windows.Forms.ComboBox comboBox108 = this.ddlCategory1;
		size = new System.Drawing.Size(139, 21);
		comboBox108.Size = size;
		this.ddlCategory1.TabIndex = 1;
		this.GroupBox28.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox28.Controls.Add(this.lblProductVariable31);
		this.GroupBox28.Controls.Add(this.ddlProductVariable31);
		this.GroupBox28.Controls.Add(this.lblProductVariable51);
		this.GroupBox28.Controls.Add(this.ddlProductVariable51);
		this.GroupBox28.Controls.Add(this.lblProductVariable41);
		this.GroupBox28.Controls.Add(this.ddlProductVariable41);
		this.GroupBox28.Controls.Add(this.Label29);
		this.GroupBox28.Controls.Add(this.ddlCalSeason1);
		this.GroupBox28.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox73 = this.GroupBox28;
		location = new System.Drawing.Point(3, 142);
		groupBox73.Location = location;
		this.GroupBox28.Name = "GroupBox28";
		System.Windows.Forms.GroupBox groupBox74 = this.GroupBox28;
		size = new System.Drawing.Size(276, 118);
		groupBox74.Size = size;
		this.GroupBox28.TabIndex = 2;
		this.GroupBox28.TabStop = false;
		this.GroupBox28.Text = "Product Based";
		this.lblProductVariable31.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label227 = this.lblProductVariable31;
		location = new System.Drawing.Point(7, 95);
		label227.Location = location;
		this.lblProductVariable31.Name = "lblProductVariable31";
		System.Windows.Forms.Label label228 = this.lblProductVariable31;
		size = new System.Drawing.Size(100, 15);
		label228.Size = size;
		this.lblProductVariable31.TabIndex = 9;
		this.lblProductVariable31.Text = "Product Variable 3";
		this.ddlProductVariable31.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable31.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable31.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox109 = this.ddlProductVariable31;
		location = new System.Drawing.Point(113, 92);
		comboBox109.Location = location;
		this.ddlProductVariable31.Name = "ddlProductVariable31";
		System.Windows.Forms.ComboBox comboBox110 = this.ddlProductVariable31;
		size = new System.Drawing.Size(139, 21);
		comboBox110.Size = size;
		this.ddlProductVariable31.TabIndex = 7;
		this.lblProductVariable51.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label229 = this.lblProductVariable51;
		location = new System.Drawing.Point(7, 70);
		label229.Location = location;
		this.lblProductVariable51.Name = "lblProductVariable51";
		System.Windows.Forms.Label label230 = this.lblProductVariable51;
		size = new System.Drawing.Size(100, 15);
		label230.Size = size;
		this.lblProductVariable51.TabIndex = 6;
		this.lblProductVariable51.Text = "Product Variable 5";
		this.ddlProductVariable51.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable51.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable51.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox111 = this.ddlProductVariable51;
		location = new System.Drawing.Point(113, 67);
		comboBox111.Location = location;
		this.ddlProductVariable51.Name = "ddlProductVariable51";
		System.Windows.Forms.ComboBox comboBox112 = this.ddlProductVariable51;
		size = new System.Drawing.Size(139, 21);
		comboBox112.Size = size;
		this.ddlProductVariable51.TabIndex = 5;
		this.lblProductVariable41.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label231 = this.lblProductVariable41;
		location = new System.Drawing.Point(7, 45);
		label231.Location = location;
		this.lblProductVariable41.Name = "lblProductVariable41";
		System.Windows.Forms.Label label232 = this.lblProductVariable41;
		size = new System.Drawing.Size(100, 15);
		label232.Size = size;
		this.lblProductVariable41.TabIndex = 3;
		this.lblProductVariable41.Text = "Product Variable 4";
		this.ddlProductVariable41.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlProductVariable41.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlProductVariable41.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox113 = this.ddlProductVariable41;
		location = new System.Drawing.Point(113, 42);
		comboBox113.Location = location;
		this.ddlProductVariable41.Name = "ddlProductVariable41";
		System.Windows.Forms.ComboBox comboBox114 = this.ddlProductVariable41;
		size = new System.Drawing.Size(139, 21);
		comboBox114.Size = size;
		this.ddlProductVariable41.TabIndex = 3;
		System.Windows.Forms.Label label233 = this.Label29;
		location = new System.Drawing.Point(7, 20);
		label233.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label234 = this.Label29;
		size = new System.Drawing.Size(100, 15);
		label234.Size = size;
		this.Label29.TabIndex = 0;
		this.Label29.Text = "Cal. Season";
		this.ddlCalSeason1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlCalSeason1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlCalSeason1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox115 = this.ddlCalSeason1;
		location = new System.Drawing.Point(113, 17);
		comboBox115.Location = location;
		this.ddlCalSeason1.Name = "ddlCalSeason1";
		System.Windows.Forms.ComboBox comboBox116 = this.ddlCalSeason1;
		size = new System.Drawing.Size(139, 21);
		comboBox116.Size = size;
		this.ddlCalSeason1.TabIndex = 1;
		this.GroupBox29.Controls.Add(this.Label30);
		this.GroupBox29.Controls.Add(this.ddlSupplier1);
		System.Windows.Forms.GroupBox groupBox75 = this.GroupBox29;
		location = new System.Drawing.Point(3, 266);
		groupBox75.Location = location;
		this.GroupBox29.Name = "GroupBox29";
		System.Windows.Forms.GroupBox groupBox76 = this.GroupBox29;
		size = new System.Drawing.Size(276, 35);
		groupBox76.Size = size;
		this.GroupBox29.TabIndex = 3;
		this.GroupBox29.TabStop = false;
		this.ddlSupplier1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlSupplier1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlSupplier1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox117 = this.ddlSupplier1;
		location = new System.Drawing.Point(113, 12);
		comboBox117.Location = location;
		this.ddlSupplier1.Name = "ddlSupplier1";
		System.Windows.Forms.ComboBox comboBox118 = this.ddlSupplier1;
		size = new System.Drawing.Size(138, 21);
		comboBox118.Size = size;
		this.ddlSupplier1.TabIndex = 1;
		System.Windows.Forms.Label label235 = this.Label30;
		location = new System.Drawing.Point(7, 10);
		label235.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label236 = this.Label30;
		size = new System.Drawing.Size(100, 22);
		label236.Size = size;
		this.Label30.TabIndex = 4;
		this.Label30.Text = "Supplier";
		this.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.GroupBox30.Controls.Add(this.Label31);
		this.GroupBox30.Controls.Add(this.ddlManufacturer1);
		this.GroupBox30.Controls.Add(this.Label32);
		this.GroupBox30.Controls.Add(this.ddlPurchaseType1);
		this.GroupBox30.Controls.Add(this.Label33);
		this.GroupBox30.Controls.Add(this.ddlAcquireType1);
		this.GroupBox30.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox77 = this.GroupBox30;
		location = new System.Drawing.Point(3, 307);
		groupBox77.Location = location;
		this.GroupBox30.Name = "GroupBox30";
		System.Windows.Forms.GroupBox groupBox78 = this.GroupBox30;
		size = new System.Drawing.Size(276, 89);
		groupBox78.Size = size;
		this.GroupBox30.TabIndex = 4;
		this.GroupBox30.TabStop = false;
		System.Windows.Forms.Label label237 = this.Label31;
		location = new System.Drawing.Point(7, 66);
		label237.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label238 = this.Label31;
		size = new System.Drawing.Size(100, 15);
		label238.Size = size;
		this.Label31.TabIndex = 6;
		this.Label31.Text = "Manufacturing";
		this.ddlManufacturer1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlManufacturer1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlManufacturer1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox119 = this.ddlManufacturer1;
		location = new System.Drawing.Point(113, 63);
		comboBox119.Location = location;
		this.ddlManufacturer1.Name = "ddlManufacturer1";
		System.Windows.Forms.ComboBox comboBox120 = this.ddlManufacturer1;
		size = new System.Drawing.Size(139, 21);
		comboBox120.Size = size;
		this.ddlManufacturer1.TabIndex = 3;
		System.Windows.Forms.Label label239 = this.Label32;
		location = new System.Drawing.Point(7, 41);
		label239.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label240 = this.Label32;
		size = new System.Drawing.Size(100, 15);
		label240.Size = size;
		this.Label32.TabIndex = 2;
		this.Label32.Text = "Purchase Type";
		this.ddlPurchaseType1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlPurchaseType1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlPurchaseType1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox121 = this.ddlPurchaseType1;
		location = new System.Drawing.Point(113, 38);
		comboBox121.Location = location;
		this.ddlPurchaseType1.Name = "ddlPurchaseType1";
		System.Windows.Forms.ComboBox comboBox122 = this.ddlPurchaseType1;
		size = new System.Drawing.Size(139, 21);
		comboBox122.Size = size;
		this.ddlPurchaseType1.TabIndex = 2;
		System.Windows.Forms.Label label241 = this.Label33;
		location = new System.Drawing.Point(7, 16);
		label241.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label242 = this.Label33;
		size = new System.Drawing.Size(100, 15);
		label242.Size = size;
		this.Label33.TabIndex = 0;
		this.Label33.Text = "Acquire Type";
		this.ddlAcquireType1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlAcquireType1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlAcquireType1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox123 = this.ddlAcquireType1;
		location = new System.Drawing.Point(113, 13);
		comboBox123.Location = location;
		this.ddlAcquireType1.Name = "ddlAcquireType1";
		System.Windows.Forms.ComboBox comboBox124 = this.ddlAcquireType1;
		size = new System.Drawing.Size(139, 21);
		comboBox124.Size = size;
		this.ddlAcquireType1.TabIndex = 1;
		this.btnHelpForKeys.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelpForKeys.Image = (System.Drawing.Image)resources.GetObject("btnHelpForKeys.Image");
		System.Windows.Forms.Button button73 = this.btnHelpForKeys;
		location = new System.Drawing.Point(987, 3);
		button73.Location = location;
		this.btnHelpForKeys.Name = "btnHelpForKeys";
		System.Windows.Forms.Button button74 = this.btnHelpForKeys;
		size = new System.Drawing.Size(21, 22);
		button74.Size = size;
		this.btnHelpForKeys.TabIndex = 51;
		this.btnHelpForKeys.Tag = "HideText";
		this.btnHelpForKeys.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.ToolStrip1);
		this.Panel1.Controls.Add(this.btnDsplyAll);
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
		System.Windows.Forms.Panel panel11 = this.Panel1;
		location = new System.Drawing.Point(0, 555);
		panel11.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel12 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel12.Size = size;
		this.Panel1.TabIndex = 6;
		this.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(637, 6);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.btnSystemConfig, this.btnLineItem, this.btnSize, this.btnColor, this.btnCodeTemplate, this.btnBarcode, this.btnSupplier, this.btnCostPrice, this.btnRetailPrice, this.btnUpdateProduct });
		this.btnReports.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Red;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Related Operations";
		this.btnSystemConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSystemConfig.Name = "btnSystemConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnSystemConfig;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem.Size = size;
		this.btnSystemConfig.Text = "System Configuration";
		this.btnLineItem.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnLineItem.Name = "btnLineItem";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnLineItem;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem2.Size = size;
		this.btnLineItem.Text = "Line Item";
		this.btnSize.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSize.Name = "btnSize";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnSize;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem3.Size = size;
		this.btnSize.Text = "Size Definition";
		this.btnColor.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnColor.Name = "btnColor";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnColor;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem4.Size = size;
		this.btnColor.Text = "Color Definition";
		this.btnCodeTemplate.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCodeTemplate.Name = "btnCodeTemplate";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnCodeTemplate;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem5.Size = size;
		this.btnCodeTemplate.Text = "Product Code Template";
		this.btnBarcode.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnBarcode.Name = "btnBarcode";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnBarcode;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem6.Size = size;
		this.btnBarcode.Text = "Item Barcode Printing";
		this.btnSupplier.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSupplier.Name = "btnSupplier";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnSupplier;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem7.Size = size;
		this.btnSupplier.Text = "Supplier";
		this.btnCostPrice.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCostPrice.Name = "btnCostPrice";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnCostPrice;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem8.Size = size;
		this.btnCostPrice.Text = "Change Product Cost Price";
		this.btnRetailPrice.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnRetailPrice.Name = "btnRetailPrice";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.btnRetailPrice;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem9.Size = size;
		this.btnRetailPrice.Text = "Change Product Retail Price";
		this.btnUpdateProduct.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUpdateProduct.Name = "btnUpdateProduct";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10 = this.btnUpdateProduct;
		size = new System.Drawing.Size(223, 22);
		toolStripMenuItem10.Size = size;
		this.btnUpdateProduct.Text = "Update Product Information";
		this.btnDsplyAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button75 = this.btnDsplyAll;
		location = new System.Drawing.Point(887, 1);
		button75.Location = location;
		this.btnDsplyAll.Name = "btnDsplyAll";
		System.Windows.Forms.Button button76 = this.btnDsplyAll;
		size = new System.Drawing.Size(69, 48);
		button76.Size = size;
		this.btnDsplyAll.TabIndex = 10;
		this.btnDsplyAll.Tag = "";
		this.btnDsplyAll.Text = " Display All";
		this.btnDsplyAll.UseVisualStyleBackColor = true;
		this.btnDsplyAll.Visible = false;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button77 = this.btnExit;
		location = new System.Drawing.Point(965, 1);
		button77.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button78 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button78.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button79 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
		button79.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button80 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button80.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button81 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
		button81.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button82 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button82.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button83 = this.btnPrevious;
		location = new System.Drawing.Point(66, 1);
		button83.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button84 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button84.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button85 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
		button85.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button86 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button86.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button87 = this.btnNext;
		location = new System.Drawing.Point(120, 1);
		button87.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button88 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button88.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button89 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
		button89.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button90 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button90.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button91 = this.btnLast;
		location = new System.Drawing.Point(174, 1);
		button91.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button92 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button92.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button93 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
		button93.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button94 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button94.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button95 = this.btnNew;
		location = new System.Drawing.Point(349, 1);
		button95.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button96 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button96.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.browseImage.Filter = "BMP Files|*.bmp|GIF Files|*.gif|JPEG Files|*.jpg";
		this.browseImage.Title = "Select Product Image";
		System.Windows.Forms.Label label243 = this.Label2;
		location = new System.Drawing.Point(40, 72);
		label243.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label244 = this.Label2;
		size = new System.Drawing.Size(98, 17);
		label244.Size = size;
		this.Label2.TabIndex = 34;
		this.Label2.Text = "Product Assembly";
		this.Label5.BackColor = System.Drawing.SystemColors.Control;
		this.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label245 = this.Label5;
		location = new System.Drawing.Point(2, 8);
		label245.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label246 = this.Label5;
		size = new System.Drawing.Size(991, 40);
		label246.Size = size;
		this.Label5.TabIndex = 9;
		this.Label5.Text = "Selected Product Info";
		this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Panel3.Controls.Add(this.UiCtrlProductCode3);
		this.Panel3.Controls.Add(this.Button1);
		this.Panel3.Controls.Add(this.Label6);
		this.Panel3.Controls.Add(this.Label7);
		this.Panel3.Controls.Add(this.TextBox1);
		System.Windows.Forms.Panel panel13 = this.Panel3;
		location = new System.Drawing.Point(4, 97);
		panel13.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel14 = this.Panel3;
		size = new System.Drawing.Size(989, 44);
		panel14.Size = size;
		this.Panel3.TabIndex = 88;
		this.UiCtrlProductCode3.AllowHold = false;
		this.UiCtrlProductCode3.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode3.ApplyLineItemFilter = false;
		this.UiCtrlProductCode3.BackColor = System.Drawing.Color.White;
		this.UiCtrlProductCode3.BarcodeType = "";
		this.UiCtrlProductCode3.batchNo = "";
		this.UiCtrlProductCode3.ClearAfterSelection = false;
		this.UiCtrlProductCode3.CombinitionCode = "";
		this.UiCtrlProductCode3.CombinitionID = 0;
		this.UiCtrlProductCode3.CombinitionName = "";
		this.UiCtrlProductCode3.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode3.ConFactor = 1.0;
		this.UiCtrlProductCode3.CostPrice = 0.0;
		this.UiCtrlProductCode3.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode3.EditMask = null;
		this.UiCtrlProductCode3.EnableMissedSale = false;
		this.UiCtrlProductCode3.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode3.FilterByLineItemCombo = null;
		this.UiCtrlProductCode3.HSCode = "";
		this.UiCtrlProductCode3.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode3.IsNestedBarcode = false;
		this.UiCtrlProductCode3.IsNewRecord = false;
		this.UiCtrlProductCode3.IsOneLoadLineItem = false;
		this.UiCtrlProductCode3.IsWeightedBarcode = false;
		this.UiCtrlProductCode3.KeepFocus = true;
		this.UiCtrlProductCode3.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.LastSelectedLineItem = null;
		this.UiCtrlProductCode3.LineItemID = 0;
		this.UiCtrlProductCode3.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode4 = this.UiCtrlProductCode3;
		location = new System.Drawing.Point(184, 10);
		uiCtrlProductCode4.Location = location;
		this.UiCtrlProductCode3.Name = "UiCtrlProductCode3";
		this.UiCtrlProductCode3.NestedBarcodeID = 0L;
		this.UiCtrlProductCode3.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode3.NewMode = false;
		this.UiCtrlProductCode3.NotForDiscount = false;
		this.UiCtrlProductCode3.Price = 0.0;
		this.UiCtrlProductCode3.ProdControl = null;
		this.UiCtrlProductCode3.ProductCode = "";
		this.UiCtrlProductCode3.ProductCombinitionID = 0;
		this.UiCtrlProductCode3.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.ProductID = 0;
		this.UiCtrlProductCode3.ProductItemID = 0;
		this.UiCtrlProductCode3.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.Remarks = "";
		this.UiCtrlProductCode3.RFIDProduct = false;
		this.UiCtrlProductCode3.RFIDScanned = true;
		this.UiCtrlProductCode3.RFIDWhere = false;
		this.UiCtrlProductCode3.RRP = 0.0;
		this.UiCtrlProductCode3.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode3.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode5 = this.UiCtrlProductCode3;
		size = new System.Drawing.Size(223, 20);
		uiCtrlProductCode5.Size = size;
		this.UiCtrlProductCode3.SizeCode = "";
		this.UiCtrlProductCode3.SizeID = 0;
		this.UiCtrlProductCode3.SizeName = "";
		this.UiCtrlProductCode3.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode3.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.Stock = 0.0;
		this.UiCtrlProductCode3.SupplierID = "";
		this.UiCtrlProductCode3.TabIndex = 3;
		this.UiCtrlProductCode3.Tag = null;
		this.UiCtrlProductCode3.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode3.Unit = "";
		this.UiCtrlProductCode3.UsingForSessions = false;
		this.UiCtrlProductCode3.VAT = 0.0;
		this.UiCtrlProductCode3.VatType = "";
		this.UiCtrlProductCode3.VatValue = 0.0;
		this.UiCtrlProductCode3.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Button button97 = this.Button1;
		location = new System.Drawing.Point(645, 10);
		button97.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button98 = this.Button1;
		size = new System.Drawing.Size(60, 26);
		button98.Size = size;
		this.Button1.TabIndex = 33;
		this.Button1.Tag = "";
		this.Button1.Text = "Add";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label247 = this.Label6;
		location = new System.Drawing.Point(37, 10);
		label247.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label248 = this.Label6;
		size = new System.Drawing.Size(66, 15);
		label248.Size = size;
		this.Label6.TabIndex = 32;
		this.Label6.Text = "Product";
		System.Windows.Forms.Label label249 = this.Label7;
		location = new System.Drawing.Point(454, 15);
		label249.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label250 = this.Label7;
		size = new System.Drawing.Size(40, 15);
		label250.Size = size;
		this.Label7.TabIndex = 28;
		this.Label7.Text = "Qty";
		System.Windows.Forms.TextBox textBox61 = this.TextBox1;
		location = new System.Drawing.Point(500, 12);
		textBox61.Location = location;
		this.TextBox1.MaxLength = 6;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox62 = this.TextBox1;
		size = new System.Drawing.Size(122, 20);
		textBox62.Size = size;
		this.TextBox1.TabIndex = 29;
		this.TextBox1.Tag = "IsRequired";
		this.GridEX1.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX23 = this.GridEX1;
		location = new System.Drawing.Point(4, 40);
		gridEX23.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX24 = this.GridEX1;
		size = new System.Drawing.Size(996, 308);
		gridEX24.Size = size;
		this.GridEX1.TabIndex = 7;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialogCustomTemp.AutoScrollMargin = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp2 = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialogCustomTemp2.AutoScrollMinSize = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp3 = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(400, 300);
		printPreviewDialogCustomTemp3.ClientSize = size;
		this.PrintPreviewDialogCustomTemp.Enabled = true;
		this.PrintPreviewDialogCustomTemp.Icon = (System.Drawing.Icon)resources.GetObject("PrintPreviewDialogCustomTemp.Icon");
		this.PrintPreviewDialogCustomTemp.Name = "PrintPreviewDialogCustomTemp";
		this.PrintPreviewDialogCustomTemp.Visible = false;
		this.UiCtrlProductCode2.AllowHold = false;
		this.UiCtrlProductCode2.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode2.ApplyLineItemFilter = false;
		this.UiCtrlProductCode2.BackColor = System.Drawing.Color.White;
		this.UiCtrlProductCode2.BarcodeType = "";
		this.UiCtrlProductCode2.batchNo = "";
		this.UiCtrlProductCode2.ClearAfterSelection = false;
		this.UiCtrlProductCode2.CombinitionCode = "";
		this.UiCtrlProductCode2.CombinitionID = 0;
		this.UiCtrlProductCode2.CombinitionName = "";
		this.UiCtrlProductCode2.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode2.ConFactor = 1.0;
		this.UiCtrlProductCode2.CostPrice = 0.0;
		this.UiCtrlProductCode2.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode2.EditMask = null;
		this.UiCtrlProductCode2.EnableMissedSale = false;
		this.UiCtrlProductCode2.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode2.FilterByLineItemCombo = null;
		this.UiCtrlProductCode2.HSCode = "";
		this.UiCtrlProductCode2.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode2.IsNestedBarcode = false;
		this.UiCtrlProductCode2.IsNewRecord = false;
		this.UiCtrlProductCode2.IsOneLoadLineItem = false;
		this.UiCtrlProductCode2.IsWeightedBarcode = false;
		this.UiCtrlProductCode2.KeepFocus = true;
		this.UiCtrlProductCode2.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.LastSelectedLineItem = null;
		this.UiCtrlProductCode2.LineItemID = 0;
		this.UiCtrlProductCode2.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode6 = this.UiCtrlProductCode2;
		location = new System.Drawing.Point(188, 70);
		uiCtrlProductCode6.Location = location;
		this.UiCtrlProductCode2.Name = "UiCtrlProductCode2";
		this.UiCtrlProductCode2.NestedBarcodeID = 0L;
		this.UiCtrlProductCode2.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode2.NewMode = false;
		this.UiCtrlProductCode2.NotForDiscount = false;
		this.UiCtrlProductCode2.Price = 0.0;
		this.UiCtrlProductCode2.ProdControl = null;
		this.UiCtrlProductCode2.ProductCode = "";
		this.UiCtrlProductCode2.ProductCombinitionID = 0;
		this.UiCtrlProductCode2.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductID = 0;
		this.UiCtrlProductCode2.ProductItemID = 0;
		this.UiCtrlProductCode2.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.Remarks = "";
		this.UiCtrlProductCode2.RFIDProduct = false;
		this.UiCtrlProductCode2.RFIDScanned = true;
		this.UiCtrlProductCode2.RFIDWhere = false;
		this.UiCtrlProductCode2.RRP = 0.0;
		this.UiCtrlProductCode2.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode2.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode7 = this.UiCtrlProductCode2;
		size = new System.Drawing.Size(223, 20);
		uiCtrlProductCode7.Size = size;
		this.UiCtrlProductCode2.SizeCode = "";
		this.UiCtrlProductCode2.SizeID = 0;
		this.UiCtrlProductCode2.SizeName = "";
		this.UiCtrlProductCode2.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode2.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.Stock = 0.0;
		this.UiCtrlProductCode2.SupplierID = "";
		this.UiCtrlProductCode2.TabIndex = 89;
		this.UiCtrlProductCode2.Tag = null;
		this.UiCtrlProductCode2.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode2.Unit = "";
		this.UiCtrlProductCode2.UsingForSessions = false;
		this.UiCtrlProductCode2.VAT = 0.0;
		this.UiCtrlProductCode2.VatType = "";
		this.UiCtrlProductCode2.VatValue = 0.0;
		this.UiCtrlProductCode2.WhichKeyPressed = System.Windows.Forms.Keys.None;
		Candela.uiCtrlGridBar uiCtrlGridBar12 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar12.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.GridEX1;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar13 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar13.Size = size;
		this.UiCtrlGridBar4.TabIndex = 6;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.btnHelpForKeys);
		this.Controls.Add(this.TabProduct);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmDefProduct";
		this.Text = "Product Definition";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabProduct.ResumeLayout(false);
		this.TabPgProduct.ResumeLayout(false);
		this.grpVendorCost.ResumeLayout(false);
		this.grpVendorCost.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpInvoiceOptions.ResumeLayout(false);
		this.grpSupplier.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox23.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.grpOwnership.ResumeLayout(false);
		this.grpOwnership.PerformLayout();
		this.GroupBox14.ResumeLayout(false);
		this.grpMisc.ResumeLayout(false);
		this.grpMisc.PerformLayout();
		this.grpSizeColor.ResumeLayout(false);
		this.pnlProductCodeOnly.ResumeLayout(false);
		this.grpBoxInvLevel.ResumeLayout(false);
		this.grpBoxInvLevel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCombinations).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdSizes).EndInit();
		this.grpShopDefinition.ResumeLayout(false);
		this.grpShopDefinition.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbProductImage).EndInit();
		this.TabPgProductPrice.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProductPrice).EndInit();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProductCombinations).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdProductSizes).EndInit();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.TabPgBarcodeLabels.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.grpBarcodePrintOptions.ResumeLayout(false);
		this.grpBarcodePrintOptions.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdBarcodeCombinitions).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdBarcodeSizes).EndInit();
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.pbBarcodeImage).EndInit();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.TabPgAssembly.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAssembly).EndInit();
		this.GroupBox17.ResumeLayout(false);
		this.grpConsLevel.ResumeLayout(false);
		this.grpConsLevel.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.tabpgOpeningStock.ResumeLayout(false);
		this.GroupBox20.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdOpeningStock).EndInit();
		this.pnlOpeningShop.ResumeLayout(false);
		this.pnlOpeningShop.PerformLayout();
		this.GroupBox19.ResumeLayout(false);
		this.TabPgAllProducts.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdAllRecords).EndInit();
		this.TabPgPromotion.ResumeLayout(false);
		this.GroupBox26.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPromotion).EndInit();
		this.GroupBox24.ResumeLayout(false);
		this.GroupBox24.PerformLayout();
		this.TabPgAlternateBarcode.ResumeLayout(false);
		this.TabPgAlternateBarcode.PerformLayout();
		this.GroupBox21.ResumeLayout(false);
		this.GroupBox22.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAlternateBarcode).EndInit();
		this.TabAdditionalAttributes.ResumeLayout(false);
		this.FlowLayoutPanel2.ResumeLayout(false);
		this.GroupBox27.ResumeLayout(false);
		this.GroupBox28.ResumeLayout(false);
		this.GroupBox29.ResumeLayout(false);
		this.GroupBox30.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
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
		try
		{
			if (Condition.Trim().Length > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Line Item", TextCompare: false) == 0)
				{
					DataRow dataRow = null;
					DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Category ID] = 0 OR [Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlCategory.DisplayMember = "Category Name";
					ddlCategory.ValueMember = "Category ID";
					ddlCategory.DataSource = filterDataFromDataTable;
					ddlCategory1.DisplayMember = "Category Name";
					ddlCategory1.ValueMember = "Category ID";
					ddlCategory1.DataSource = filterDataFromDataTable;
					objDataTable = null;
					ddlCategory.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlCategory.AutoCompleteSource = AutoCompleteSource.ListItems;
					ddlCategory1.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlCategory1.AutoCompleteSource = AutoCompleteSource.ListItems;
					TaxCodesDAL taxCodesDAL = new TaxCodesDAL();
					objDataTable = taxCodesDAL.GetAllSaleTaxCode("'Both', 'Sale'");
					ddlSaleTaxCode.DisplayMember = "Code";
					ddlSaleTaxCode.ValueMember = "ID";
					ddlSaleTaxCode.DataSource = objDataTable;
					DataRow dataRow2 = objDataTable.NewRow();
					dataRow2["Code"] = ModUtlVariables.gstrComboZeroIndexString;
					dataRow2["ID"] = 0;
					objDataTable.Rows.InsertAt(dataRow2, 0);
					objDataTable = null;
					objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Group ID] = 0 OR [Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlProductGroup.DisplayMember = "Product Group Name";
					ddlProductGroup.ValueMember = "Product Group ID";
					ddlProductGroup.DataSource = filterDataFromDataTable;
					ddlProductGroup1.DisplayMember = "Product Group Name";
					ddlProductGroup1.ValueMember = "Product Group ID";
					ddlProductGroup1.DataSource = filterDataFromDataTable;
					objDataTable = null;
					ddlProductGroup.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlProductGroup.AutoCompleteSource = AutoCompleteSource.ListItems;
					ddlProductGroup1.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlProductGroup1.AutoCompleteSource = AutoCompleteSource.ListItems;
					filterDataFromDataTable = null;
					objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()]).Copy();
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[ProductVariable2 ID] = 0 OR [Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlProductVariable2.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name";
					ddlProductVariable2.ValueMember = "ProductVariable2 ID";
					ddlProductVariable2.DataSource = filterDataFromDataTable;
					ddlProductVariable21.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name";
					ddlProductVariable21.ValueMember = "ProductVariable2 ID";
					ddlProductVariable21.DataSource = filterDataFromDataTable;
					objDataTable = null;
					ddlProductVariable2.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlProductVariable2.AutoCompleteSource = AutoCompleteSource.ListItems;
					ddlProductVariable21.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlProductVariable21.AutoCompleteSource = AutoCompleteSource.ListItems;
					filterDataFromDataTable = null;
					objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()]).Copy();
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[ProductVariable1 ID] = 0 OR [Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlProductVariable1.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name";
					ddlProductVariable1.ValueMember = "ProductVariable1 ID";
					ddlProductVariable1.DataSource = filterDataFromDataTable;
					ddlProductVariable11.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name";
					ddlProductVariable11.ValueMember = "ProductVariable1 ID";
					ddlProductVariable11.DataSource = filterDataFromDataTable;
					objDataTable = null;
					ddlProductVariable1.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlProductVariable1.AutoCompleteSource = AutoCompleteSource.ListItems;
					ddlProductVariable11.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlProductVariable11.AutoCompleteSource = AutoCompleteSource.ListItems;
					filterDataFromDataTable = null;
					objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " And InActive = 'No' ")));
					filterDataFromDataTable.Sort = "[Sort Order]";
					DataTable dataTable = new DataTable("dtSizes");
					dataTable.Columns.Add("Selector", Type.GetType("System.Boolean"));
					dataTable.Columns.Add("Size ID", Type.GetType("System.Int32"));
					dataTable.Columns.Add("Size Name", Type.GetType("System.String"));
					objDataTable.Rows.RemoveAt(0);
					foreach (DataRow row in filterDataFromDataTable.ToTable().Rows)
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4[0] = false;
						dataRow4[1] = Conversion.Val(row["Size ID"].ToString());
						dataRow4[2] = "[" + row["Size Code"].ToString() + "] " + row["Size Name"].ToString();
						dataTable.Rows.Add(dataRow4);
					}
					grdSizes.ClearStructure();
					grdSizes.DataSource = dataTable;
					grdSizes.RetrieveStructure();
					ApplyGridSettings("Sizes");
					dataTable = null;
					filterDataFromDataTable = null;
					objDataTable = null;
					objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " And InActive = 'No' ")));
					filterDataFromDataTable.Sort = "[Sort Order]";
					DataTable dataTable2 = new DataTable("dtComb");
					dataTable2.Columns.Add("Selector", Type.GetType("System.Boolean"));
					dataTable2.Columns.Add("Combinition ID", Type.GetType("System.Int32"));
					dataTable2.Columns.Add("Combinition Name", Type.GetType("System.String"));
					objDataTable.Rows.RemoveAt(0);
					foreach (DataRow row2 in filterDataFromDataTable.ToTable().Rows)
					{
						DataRow dataRow6 = dataTable2.NewRow();
						dataRow6[0] = false;
						dataRow6[1] = Conversion.Val(row2["Combinition ID"].ToString());
						dataRow6[2] = "[" + row2["Combinition Code"].ToString() + "] " + row2["Combinition Name"].ToString();
						dataTable2.Rows.Add(dataRow6);
					}
					grdCombinations.ClearStructure();
					grdCombinations.DataSource = dataTable2;
					grdCombinations.RetrieveStructure();
					ApplyGridSettings("Combination");
					dataTable2 = null;
					filterDataFromDataTable = null;
					objDataTable = null;
					string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
					string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: false) != 0)
					{
						return;
					}
					string strSql = "Select * from tblProductAttributeValue";
					DataTable dataTable3 = new DALReports().GetDataTable(strSql);
					int num = 1;
					int num2;
					int num3;
					do
					{
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[AttributeID] = " + Conversions.ToString(num));
						ComboBox comboBox = (ComboBox)Controls.Find("ddlAttribute" + Conversions.ToString(num), searchAllChildren: true).FirstOrDefault();
						if (comboBox != null)
						{
							DataTable dataTable4 = filterDataFromDataTable.ToTable();
							DataRow dataRow7 = dataTable4.NewRow();
							dataRow7["AttributeValueID"] = 0;
							dataRow7["AttributeValue"] = "---Select---";
							dataTable4.Rows.InsertAt(dataRow7, 0);
							comboBox.DisplayMember = "AttributeValue";
							comboBox.ValueMember = "AttributeValueID";
							comboBox.DataSource = dataTable4;
						}
						num = checked(num + 1);
						num2 = num;
						num3 = 30;
					}
					while (num2 <= num3);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, cmbOpeningShop.Name, TextCompare: false) == 0)
				{
					string text = "";
					cmbOpeningShop.DisplayMember = "Shop";
					cmbOpeningShop.ValueMember = "Shop ID";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
					{
						text = "SELECT  '['+ shop_code +']   '+ shop_name  as Shop , shop_id as [Shop ID] FROM tblDefShops order by  sort_order, shop_Name";
						DataTable dataTable5 = new DAL.DALReports().GetDataTable(text);
						DataRow dataRow8 = dataTable5.NewRow();
						dataRow8[0] = ModUtlVariables.gstrComboZeroIndexString;
						dataRow8[1] = 0;
						dataTable5.Rows.InsertAt(dataRow8, 0);
						cmbOpeningShop.DataSource = dataTable5;
						cmbOpeningShop.SelectedIndex = 1;
						pnlOpeningShop.Visible = false;
					}
					else
					{
						text = "SELECT  '['+ shop_code +']   '+ shop_name  as Shop , shop_id as [Shop ID]  FROM tblDefShops  where isreplecatedshop = 0  order by  sort_order, shop_Name  ";
						DataTable dataTable6 = new DAL.DALReports().GetDataTable(text);
						DataRow dataRow9 = dataTable6.NewRow();
						dataRow9[0] = ModUtlVariables.gstrComboZeroIndexString;
						dataRow9[1] = 0;
						dataTable6.Rows.InsertAt(dataRow9, 0);
						cmbOpeningShop.DataSource = dataTable6;
					}
					return;
				}
				switch (Condition)
				{
				case "Category":
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Category ID] = ", ddlCategory.SelectedValue), " Or [SubCategory ID] =  0")));
					ddlSubCategory.DisplayMember = "SubCategory Name";
					ddlSubCategory.ValueMember = "SubCategory ID";
					ddlSubCategory.DataSource = filterDataFromDataTable;
					ddlSubCategory1.DisplayMember = "SubCategory Name";
					ddlSubCategory1.ValueMember = "SubCategory ID";
					ddlSubCategory1.DataSource = filterDataFromDataTable;
					ddlSubCategory.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlSubCategory.AutoCompleteSource = AutoCompleteSource.ListItems;
					ddlSubCategory1.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlSubCategory1.AutoCompleteSource = AutoCompleteSource.ListItems;
					filterDataFromDataTable = null;
					break;
				}
				case "Acquire Type":
					break;
				case "Size":
				{
					DataTable dataTable10 = new DataTable();
					dataTable10 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable10, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " And InActive = 'No' ")));
					filterDataFromDataTable.Sort = "[Sort Order]";
					DataTable dataTable11 = new DataTable("dtSizes");
					dataTable11.Columns.Add("Selector", Type.GetType("System.Boolean"));
					dataTable11.Columns.Add("Size ID", Type.GetType("System.Int32"));
					dataTable11.Columns.Add("Size Name", Type.GetType("System.String"));
					dataTable10.Rows.RemoveAt(0);
					foreach (DataRow row3 in filterDataFromDataTable.ToTable().Rows)
					{
						DataRow dataRow16 = dataTable11.NewRow();
						dataRow16[0] = false;
						dataRow16[1] = Conversion.Val(row3["Size ID"].ToString());
						dataRow16[2] = "[" + row3["Size Code"].ToString() + "] " + row3["Size Name"].ToString();
						dataTable11.Rows.Add(dataRow16);
					}
					grdSizes.ClearStructure();
					grdSizes.DataSource = dataTable11;
					grdSizes.RetrieveStructure();
					ApplyGridSettings("Sizes");
					dataTable11 = null;
					filterDataFromDataTable = null;
					dataTable10 = null;
					if (!btnUpdate.Enabled)
					{
						break;
					}
					DataTable dataTable12 = (DataTable)grdSizes.DataSource;
					DataTable productSizes = new ProductDAL().GetProductSizes(Conversions.ToInteger(GrdAllRecords.GetRow().Cells[0].Value));
					foreach (DataRow row4 in dataTable12.Rows)
					{
						row4["Selector"] = false;
					}
					foreach (DataRow row5 in productSizes.Rows)
					{
						foreach (DataRow row6 in dataTable12.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row6[1], row5["Size ID"], TextCompare: false))
							{
								row6["Selector"] = true;
							}
						}
					}
					dataTable12.DefaultView.Sort = "Selector desc";
					dataTable12.AcceptChanges();
					UpdateTotals(grdSizes.Name);
					break;
				}
				case "Combination":
				{
					DataTable dataTable7 = new DataTable();
					dataTable7 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable7, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " And InActive = 'No' ")));
					filterDataFromDataTable.Sort = "[Sort Order]";
					DataTable dataTable8 = new DataTable("dtComb");
					dataTable8.Columns.Add("Selector", Type.GetType("System.Boolean"));
					dataTable8.Columns.Add("Combinition ID", Type.GetType("System.Int32"));
					dataTable8.Columns.Add("Combinition Name", Type.GetType("System.String"));
					dataTable7.Rows.RemoveAt(0);
					foreach (DataRow row7 in filterDataFromDataTable.ToTable().Rows)
					{
						DataRow dataRow11 = dataTable8.NewRow();
						dataRow11[0] = false;
						dataRow11[1] = Conversion.Val(row7["Combinition ID"].ToString());
						dataRow11[2] = "[" + row7["Combinition Code"].ToString() + "] " + row7["Combinition Name"].ToString();
						dataTable8.Rows.Add(dataRow11);
					}
					grdCombinations.ClearStructure();
					grdCombinations.DataSource = dataTable8;
					grdCombinations.RetrieveStructure();
					ApplyGridSettings("Combination");
					dataTable8 = null;
					filterDataFromDataTable = null;
					dataTable7 = null;
					if (!btnUpdate.Enabled)
					{
						break;
					}
					DataTable dataTable9 = (DataTable)grdCombinations.DataSource;
					DataTable productCombinations = new ProductDAL().GetProductCombinations(Conversions.ToInteger(GrdAllRecords.GetRow().Cells[0].Value));
					foreach (DataRow row8 in dataTable9.Rows)
					{
						row8["Selector"] = false;
					}
					foreach (DataRow row9 in productCombinations.Rows)
					{
						foreach (DataRow row10 in dataTable9.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row10[1], row9["Combination ID"], TextCompare: false))
							{
								row10["Selector"] = true;
							}
						}
					}
					dataTable9.DefaultView.Sort = "Selector desc";
					dataTable9.AcceptChanges();
					UpdateTotals(grdCombinations.Name);
					break;
				}
				}
			}
			else
			{
				DataRow dataRow20 = null;
				DataTable dataTable13 = new DataTable();
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable13, "[Line Item ID] <> '0'");
				ddlLineItem.DisplayMember = "Line Item Name";
				ddlLineItem.ValueMember = "Line Item ID";
				ddlLineItem.DataSource = filterDataFromDataTable;
				ddlLineItem.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlLineItem.AutoCompleteSource = AutoCompleteSource.ListItems;
				filterDataFromDataTable = null;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()]).Copy();
				ddlCalSeason.DisplayMember = "Calendar Season Name";
				ddlCalSeason.ValueMember = "Calendar Season ID";
				ddlCalSeason.DataSource = dataTable13;
				ddlCalSeason1.DisplayMember = "Calendar Season Name";
				ddlCalSeason1.ValueMember = "Calendar Season ID";
				ddlCalSeason1.DataSource = dataTable13;
				ddlCalSeason.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlCalSeason.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlCalSeason1.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlCalSeason1.AutoCompleteSource = AutoCompleteSource.ListItems;
				filterDataFromDataTable = null;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()]).Copy();
				ddlProductVariable4.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name";
				ddlProductVariable4.ValueMember = "ProductVariable4 ID";
				ddlProductVariable4.DataSource = dataTable13;
				ddlProductVariable41.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name";
				ddlProductVariable41.ValueMember = "ProductVariable4 ID";
				ddlProductVariable41.DataSource = dataTable13;
				ddlProductVariable4.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlProductVariable4.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlProductVariable41.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlProductVariable41.AutoCompleteSource = AutoCompleteSource.ListItems;
				filterDataFromDataTable = null;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()]).Copy();
				ddlProductVariable5.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name";
				ddlProductVariable5.ValueMember = "ProductVariable5 ID";
				ddlProductVariable5.DataSource = null;
				ddlProductVariable5.DataSource = dataTable13;
				ddlProductVariable51.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name";
				ddlProductVariable51.ValueMember = "ProductVariable5 ID";
				ddlProductVariable51.DataSource = null;
				ddlProductVariable51.DataSource = dataTable13;
				ddlProductVariable5.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlProductVariable5.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlProductVariable51.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlProductVariable51.AutoCompleteSource = AutoCompleteSource.ListItems;
				filterDataFromDataTable = null;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()]).Copy();
				ddlProductVariable3.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name";
				ddlProductVariable3.ValueMember = "ProductVariable3 ID";
				ddlProductVariable3.DataSource = dataTable13;
				ddlProductVariable31.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name";
				ddlProductVariable31.ValueMember = "ProductVariable3 ID";
				ddlProductVariable31.DataSource = dataTable13;
				ddlProductVariable3.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlProductVariable3.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlProductVariable31.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlProductVariable31.AutoCompleteSource = AutoCompleteSource.ListItems;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()]).Copy();
				ddlAcquireType.DisplayMember = "Acquire Type Name";
				ddlAcquireType.ValueMember = "Code";
				ddlAcquireType.DataSource = dataTable13;
				ddlAcquireType1.DisplayMember = "Acquire Type Name";
				ddlAcquireType1.ValueMember = "Code";
				ddlAcquireType1.DataSource = dataTable13;
				ddlAcquireType.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlAcquireType.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlAcquireType1.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlAcquireType1.AutoCompleteSource = AutoCompleteSource.ListItems;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()]).Copy();
				ddlPurchaseType.DisplayMember = "Purchase Type Name";
				ddlPurchaseType.ValueMember = "Code";
				ddlPurchaseType.DataSource = dataTable13;
				ddlPurchaseType1.DisplayMember = "Purchase Type Name";
				ddlPurchaseType1.ValueMember = "Code";
				ddlPurchaseType1.DataSource = dataTable13;
				ddlPurchaseType.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlPurchaseType.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlPurchaseType1.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlPurchaseType1.AutoCompleteSource = AutoCompleteSource.ListItems;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
				ddlSupplier.DisplayMember = "Supplier Name";
				ddlSupplier.ValueMember = "Supplier ID";
				ddlSupplier.DataSource = dataTable13;
				ddlSupplier1.DisplayMember = "Supplier Name";
				ddlSupplier1.ValueMember = "Supplier ID";
				ddlSupplier1.DataSource = dataTable13;
				ddlSupplier.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlSupplier1.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlSupplier1.AutoCompleteSource = AutoCompleteSource.ListItems;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()]).Copy();
				ddlManufacturer.DisplayMember = "Manufacturer Name";
				ddlManufacturer.ValueMember = "Code";
				ddlManufacturer.DataSource = dataTable13;
				ddlManufacturer1.DisplayMember = "Manufacturer Name";
				ddlManufacturer1.ValueMember = "Code";
				ddlManufacturer1.DataSource = dataTable13;
				ddlManufacturer.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlManufacturer.AutoCompleteSource = AutoCompleteSource.ListItems;
				ddlManufacturer1.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlManufacturer1.AutoCompleteSource = AutoCompleteSource.ListItems;
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUnitList.ToString()]).Copy();
				ddlPurConUnit.DisplayMember = "Unit Name";
				ddlPurConUnit.ValueMember = "Unit ID";
				ddlPurConUnit.DataSource = dataTable13;
				ddlPurConUnit.AutoCompleteMode = AutoCompleteMode.Suggest;
				ddlPurConUnit.AutoCompleteSource = AutoCompleteSource.ListItems;
				cmbCurrency.DisplayMember = "Currency Name";
				cmbCurrency.ValueMember = "Currency ID";
				dataTable13 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString()]).Copy();
				cmbCurrency.DataSource = dataTable13;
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

	public void GetAllRecords(string Condition = "")
	{
		checked
		{
			try
			{
				switch (Condition)
				{
				case null:
				case "":
					try
					{
						ProductDAL productDAL = new ProductDAL();
						DataTable dataTable3 = new DataTable();
						DataTable dataTable4 = new DataTable();
						DataTable dataTable5 = new DataTable();
						DataTable dataTable6 = new DataTable();
						string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: false) == 0)
						{
							dataTable4 = productDAL.GetAll(ddlLineItem.SelectedValue.ToString(), Onload: true);
							dataTable5 = productDAL.GetAllAttributes(ddlLineItem.SelectedValue.ToString(), blnAssortmentEnabled: true);
							dataTable6 = productDAL.GetAllAttributes(ddlLineItem.SelectedValue.ToString(), blnAssortmentEnabled: true, "", FirstFifteen: false);
							int num = 1;
							int num2;
							int num3;
							do
							{
								dataTable4.Columns.Add("Attribute" + Conversions.ToString(num) + "Value", typeof(string));
								num++;
								num2 = num;
								num3 = 30;
							}
							while (num2 <= num3);
							foreach (DataRow row in dataTable5.Rows)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["product_id"])) || !int.TryParse(row["product_id"].ToString(), out var result) || 1 == 0)
								{
									continue;
								}
								object obj = dataTable4.Select("product_id = " + Conversions.ToString(result)).FirstOrDefault();
								if (obj == null)
								{
									continue;
								}
								int num4 = 1;
								int num5;
								do
								{
									string text = "Attribute" + Conversions.ToString(num4) + "Value";
									string text2 = "Attribute" + Conversions.ToString(num4) + "Value";
									if ((dataTable5.Columns.Contains(text2) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[text2]))) ? true : false)
									{
										NewLateBinding.LateIndexSet(obj, new object[2]
										{
											text,
											row[text2].ToString()
										}, null);
									}
									num4++;
									num5 = num4;
									num3 = 15;
								}
								while (num5 <= num3);
							}
							foreach (DataRow row2 in dataTable6.Rows)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["product_id"])) || !int.TryParse(row2["product_id"].ToString(), out var result2) || 1 == 0)
								{
									continue;
								}
								object obj2 = dataTable4.Select("product_id = " + Conversions.ToString(result2)).FirstOrDefault();
								if (obj2 == null)
								{
									continue;
								}
								int num6 = 16;
								int num7;
								do
								{
									string text3 = "Attribute" + Conversions.ToString(num6) + "Value";
									string text4 = "Attribute" + Conversions.ToString(num6) + "Value";
									if ((dataTable6.Columns.Contains(text4) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[text4]))) ? true : false)
									{
										NewLateBinding.LateIndexSet(obj2, new object[2]
										{
											text3,
											row2[text4].ToString()
										}, null);
									}
									num6++;
									num7 = num6;
									num3 = 30;
								}
								while (num7 <= num3);
							}
							dataTable3 = dataTable4;
						}
						else
						{
							dataTable3 = productDAL.GetAll(ddlLineItem.SelectedValue.ToString(), Onload: true);
						}
						GrdAllRecords.DataSource = dataTable3;
						GrdAllRecords.RetrieveStructure();
						ApplyGridSettings("AllProducts");
						break;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						throw ex2;
					}
				case "ProductPrice":
				{
					DataTable dataTable2 = new DataTable();
					dataTable2 = new ProductDAL().GetProductPrices(Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(0).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(0).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(0).ToString())));
					grdProductPrice.DataSource = dataTable2;
					grdProductPrice.RetrieveStructure();
					ApplyGridSettings("ProductPrice");
					break;
				}
				case "AlternateBarcode":
					if (!AlternateBarcodesRadioButton.Checked)
					{
						DataTable dataTable = new DataTable();
						dataTable = new ProductDAL().GetProductAlternateBarcode(Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(0).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(0).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(0).ToString())));
						if (!dataTable.Constraints.Contains("PK_ProductID"))
						{
							UniqueConstraint constraint = new UniqueConstraint("PK_ProductID", dataTable.Columns[0], isPrimaryKey: true);
							dataTable.Constraints.Add(constraint);
						}
						grdAlternateBarcode.DataSource = dataTable;
						grdAlternateBarcode.RetrieveStructure();
					}
					ApplyGridSettings("AlternateBarcode");
					break;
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ProductPrice", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdProductPrice", grdProductPrice);
					grdProductPrice.RootTable.Columns[0].FormatString = "";
					grdProductPrice.RootTable.Columns[0].Visible = false;
					grdProductPrice.RootTable.Columns[1].FormatString = "";
					grdProductPrice.RootTable.Columns[1].Visible = false;
					grdProductPrice.RootTable.Columns[2].FormatString = "";
					grdProductPrice.RootTable.Columns[2].Visible = false;
					grdProductPrice.RootTable.Columns[4].FormatString = "";
					grdProductPrice.RootTable.Columns[4].Visible = false;
					grdProductPrice.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdProductPrice.RootTable.Columns[9].Visible = false;
					if (!blnAssortmentEnabled)
					{
						grdProductPrice.RootTable.Columns[3].Visible = false;
						grdProductPrice.RootTable.Columns[5].Visible = false;
					}
					else
					{
						grdProductPrice.RootTable.Columns[3].Visible = true;
						grdProductPrice.RootTable.Columns[5].Visible = true;
					}
					grdProductPrice.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					if (chkRRP.Checked)
					{
						grdProductPrice.RootTable.Columns[7].Visible = true;
					}
					else
					{
						grdProductPrice.RootTable.Columns[7].Visible = false;
					}
					grdProductPrice.TotalRow = InheritableBoolean.False;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "AllProducts", TextCompare: false) == 0) | (TabProduct.SelectedIndex == 5))
				{
					GrdAllRecords.RootTable.Columns[66].FormatString = "";
					GrdAllRecords.RootTable.Columns[0].FormatString = "";
					GrdAllRecords.RootTable.Columns[0].Visible = false;
					GrdAllRecords.RootTable.Columns[1].FormatString = "";
					GrdAllRecords.RootTable.Columns[1].Visible = false;
					GrdAllRecords.RootTable.Columns[4].FormatString = "";
					GrdAllRecords.RootTable.Columns[4].Visible = false;
					GrdAllRecords.RootTable.Columns[18].FormatString = "";
					GrdAllRecords.RootTable.Columns[18].Visible = false;
					GrdAllRecords.RootTable.Columns[41].FormatString = "";
					GrdAllRecords.RootTable.Columns[41].Visible = false;
					GrdAllRecords.RootTable.Columns[10].FormatString = "";
					GrdAllRecords.RootTable.Columns[10].Visible = false;
					GrdAllRecords.RootTable.Columns[30].FormatString = "";
					GrdAllRecords.RootTable.Columns[30].Visible = false;
					GrdAllRecords.RootTable.Columns[34].FormatString = "";
					GrdAllRecords.RootTable.Columns[34].Visible = false;
					GrdAllRecords.RootTable.Columns[12].FormatString = "";
					GrdAllRecords.RootTable.Columns[12].Visible = false;
					GrdAllRecords.RootTable.Columns[30].FormatString = "";
					GrdAllRecords.RootTable.Columns[30].Visible = false;
					GrdAllRecords.RootTable.Columns[14].FormatString = "";
					GrdAllRecords.RootTable.Columns[14].Visible = false;
					GrdAllRecords.RootTable.Columns[6].FormatString = "";
					GrdAllRecords.RootTable.Columns[6].Visible = false;
					GrdAllRecords.RootTable.Columns[8].FormatString = "";
					GrdAllRecords.RootTable.Columns[8].Visible = false;
					GrdAllRecords.RootTable.Columns[32].FormatString = "";
					GrdAllRecords.RootTable.Columns[32].Visible = false;
					GrdAllRecords.RootTable.Columns[28].FormatString = "";
					GrdAllRecords.RootTable.Columns[28].Visible = false;
					GrdAllRecords.RootTable.Columns[24].FormatString = "";
					GrdAllRecords.RootTable.Columns[24].Visible = false;
					GrdAllRecords.RootTable.Columns[26].FormatString = "";
					GrdAllRecords.RootTable.Columns[26].Visible = false;
					GrdAllRecords.RootTable.Columns[22].FormatString = "";
					GrdAllRecords.RootTable.Columns[22].Visible = false;
					GrdAllRecords.RootTable.Columns[37].FormatString = "";
					GrdAllRecords.RootTable.Columns[37].Visible = false;
					GrdAllRecords.RootTable.Columns[38].FormatString = "";
					GrdAllRecords.RootTable.Columns[38].Visible = false;
					GrdAllRecords.RootTable.Columns[16].FormatString = "";
					GrdAllRecords.RootTable.Columns[16].Visible = false;
					string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
					string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: false) == 0)
					{
						string strSql = "Select * from tblDefAttributes";
						DataTable dataTable = new DALReports().GetDataTable(strSql);
						int count = dataTable.Rows.Count;
						int num = 1;
						while (true)
						{
							int num2 = num;
							int num3 = count;
							if (num2 > num3)
							{
								break;
							}
							GrdAllRecords.RootTable.Columns["Attribute" + Conversions.ToString(num) + "Value"].Visible = true;
							GrdAllRecords.RootTable.Columns["Attribute" + Conversions.ToString(num) + "Value"].Caption = dataTable.Rows[num - 1]["AttributeCaption"].ToString();
							num++;
						}
					}
					GrdAllRecords.RootTable.Columns[19].FormatString = "";
					GrdAllRecords.RootTable.Columns[20].FormatString = "";
					GrdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					GrdAllRecords.RootTable.Columns[43].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					GrdAllRecords.RootTable.Columns[42].FormatString = "";
					GrdAllRecords.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					GrdAllRecords.RootTable.Columns[48].FormatString = "";
					GrdAllRecords.RootTable.Columns[49].FormatString = "";
					GrdAllRecords.RootTable.Columns[49].Visible = true;
					GrdAllRecords.RootTable.Columns[50].FormatString = "";
					GrdAllRecords.RootTable.Columns[50].Visible = false;
					GrdAllRecords.RootTable.Columns[45].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					GrdAllRecords.RootTable.Columns[51].FormatString = "";
					GrdAllRecords.TotalRow = InheritableBoolean.False;
					GrdAllRecords.RootTable.Columns[53].Visible = false;
					GrdAllRecords.RootTable.Columns[59].Visible = false;
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", GrdAllRecords);
					GrdAllRecords.RootTable.Columns[15].Caption = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
					GrdAllRecords.RootTable.Columns[33].Caption = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
					GrdAllRecords.RootTable.Columns[23].Caption = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
					GrdAllRecords.RootTable.Columns[9].Caption = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
					GrdAllRecords.RootTable.Columns[35].Caption = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[15].Caption, "Not in Use", TextCompare: false) == 0)
					{
						GrdAllRecords.RootTable.Columns[15].Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[33].Caption, "Not in Use", TextCompare: false) == 0)
					{
						GrdAllRecords.RootTable.Columns[33].Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[23].Caption, "Not in Use", TextCompare: false) == 0)
					{
						GrdAllRecords.RootTable.Columns[23].Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[9].Caption, "Not in Use", TextCompare: false) == 0)
					{
						GrdAllRecords.RootTable.Columns[9].Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.RootTable.Columns[35].Caption, "Not in Use", TextCompare: false) == 0)
					{
						GrdAllRecords.RootTable.Columns[35].Visible = false;
					}
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						GrdAllRecords.RootTable.Columns[21].Visible = true;
					}
					else
					{
						GrdAllRecords.RootTable.Columns[21].Visible = false;
					}
				}
				else
				{
					switch (Condition)
					{
					case "Sizes":
						grdSizes.RootTable.Columns[0].Visible = true;
						grdSizes.RootTable.Columns[1].Visible = false;
						grdSizes.RootTable.Columns[2].Visible = true;
						grdSizes.RootTable.Columns[0].FormatString = "";
						grdSizes.RootTable.Columns[1].FormatString = "";
						grdSizes.RootTable.Columns[2].FormatString = "";
						grdSizes.RootTable.Columns[0].Width = 20;
						grdSizes.RootTable.Columns[2].Width = 200;
						grdSizes.RootTable.Columns[2].EditType = EditType.NoEdit;
						grdSizes.RootTable.Columns[2].Selectable = false;
						grdSizes.TotalRow = InheritableBoolean.False;
						grdSizes.RecordNavigator = false;
						grdSizes.RootTable.Columns[0].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						break;
					case "Combination":
						grdCombinations.RootTable.Columns[0].Visible = true;
						grdCombinations.RootTable.Columns[1].Visible = false;
						grdCombinations.RootTable.Columns[2].Visible = true;
						grdCombinations.RootTable.Columns[0].FormatString = "";
						grdCombinations.RootTable.Columns[1].FormatString = "";
						grdCombinations.RootTable.Columns[2].FormatString = "";
						grdCombinations.RootTable.Columns[0].Width = 20;
						grdCombinations.RootTable.Columns[2].Width = 200;
						grdCombinations.RootTable.Columns[2].EditType = EditType.NoEdit;
						grdCombinations.RootTable.Columns[2].Selectable = false;
						grdCombinations.TotalRow = InheritableBoolean.False;
						grdCombinations.RecordNavigator = false;
						grdCombinations.RootTable.Columns[0].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						break;
					case "Assembly":
						grdAssembly.AllowEdit = InheritableBoolean.True;
						grdAssembly.RootTable.Columns[2].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[3].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[9].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[1].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[5].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						grdAssembly.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
						grdAssembly.RootTable.Columns[6].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						grdAssembly.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
						grdAssembly.RootTable.Columns[8].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[8].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						grdAssembly.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
						grdAssembly.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
						grdAssembly.RootTable.Columns[8].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						grdAssembly.RootTable.Columns[7].EditType = EditType.NoEdit;
						grdAssembly.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						grdAssembly.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
						grdAssembly.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
						grdAssembly.RootTable.Columns[7].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						grdAssembly.RootTable.Columns[4].MaxLength = 8 + global::Utility.Utility.gintQtyRound;
						grdAssembly.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						grdAssembly.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, 4), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 4))));
						grdAssembly.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
						grdAssembly.RootTable.Columns[4].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
						grdAssembly.RootTable.Columns[9].ColumnType = ColumnType.Link;
						grdAssembly.RootTable.Columns[0].Visible = false;
						ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAssembly", grdAssembly);
						break;
					default:
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdOpeningStock.Name, TextCompare: false) == 0)
						{
							if (grdOpeningStock.RowCount > 0)
							{
								grdOpeningStock.RootTable.Columns[0].Visible = false;
								grdOpeningStock.RootTable.Columns[0].FormatString = string.Empty;
								grdOpeningStock.RootTable.Columns[4].EditType = EditType.NoEdit;
								grdOpeningStock.RootTable.Columns[4].Selectable = false;
								grdOpeningStock.RootTable.Columns[3].EditType = EditType.NoEdit;
								grdOpeningStock.RootTable.Columns[3].Selectable = false;
								grdOpeningStock.RootTable.Columns[2].EditType = EditType.NoEdit;
								grdOpeningStock.RootTable.Columns[2].Selectable = false;
								grdOpeningStock.RootTable.Columns[1].EditType = EditType.NoEdit;
								grdOpeningStock.RootTable.Columns[1].Selectable = false;
								grdOpeningStock.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdOpeningStock.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdOpeningStock.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdOpeningStock.RootTable.Columns[6].Selectable = false;
								grdOpeningStock.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdOpeningStock.RootTable.Columns[5].Selectable = false;
								grdOpeningStock.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdOpeningStock.RootTable.Columns[9].Selectable = false;
								grdOpeningStock.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdOpeningStock.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
								grdOpeningStock.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
								grdOpeningStock.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdOpeningStock.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
								grdOpeningStock.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
								grdOpeningStock.RootTable.Columns[7].FormatString = "";
								grdOpeningStock.RootTable.Columns[7].Visible = false;
								if (ModUtlVariables.gObjUserInfo.IsCostUser)
								{
									grdOpeningStock.RootTable.Columns[5].Visible = true;
									grdOpeningStock.RootTable.Columns[9].Visible = true;
								}
								else
								{
									grdOpeningStock.RootTable.Columns[5].Visible = false;
									grdOpeningStock.RootTable.Columns[9].Visible = false;
								}
								grdOpeningStock.RootTable.Columns[8].MaxLength = 7;
								ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdOpeningStock.Name, grdOpeningStock);
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "AlternateBarcode", TextCompare: false) == 0)
						{
							if (AlternateBarcodesRadioButton.Checked)
							{
								grdAlternateBarcode.RootTable.Columns[0].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[0].Visible = false;
								grdAlternateBarcode.RootTable.Columns[2].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[2].Visible = false;
								grdAlternateBarcode.RootTable.Columns[4].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[4].Visible = false;
								grdAlternateBarcode.RootTable.Columns[3].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[3].Visible = false;
								if (Conversions.ToBoolean(global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue))).ToTable().Rows[0]["With Size color"]))
								{
									grdAlternateBarcode.RootTable.Columns[1].FormatString = "";
									grdAlternateBarcode.RootTable.Columns[1].EditType = EditType.NoEdit;
									grdAlternateBarcode.RootTable.Columns[1].MaxLength = 50;
									grdAlternateBarcode.RootTable.Columns[1].Caption = "SKU Code";
								}
								else
								{
									grdAlternateBarcode.RootTable.Columns[1].Visible = false;
								}
								grdAlternateBarcode.RootTable.Columns[5].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[5].EditType = EditType.TextBox;
								grdAlternateBarcode.RootTable.Columns[5].MaxLength = 50;
								grdAlternateBarcode.RootTable.Columns[5].Caption = "Alternate Code 1";
								grdAlternateBarcode.RootTable.Columns[6].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[6].EditType = EditType.TextBox;
								grdAlternateBarcode.RootTable.Columns[6].MaxLength = 50;
								grdAlternateBarcode.RootTable.Columns[6].Caption = "Alternate Code 2";
								grdAlternateBarcode.RootTable.Columns[7].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[7].EditType = EditType.TextBox;
								grdAlternateBarcode.RootTable.Columns[7].MaxLength = 50;
								grdAlternateBarcode.RootTable.Columns[7].Caption = "Alternate Code 3";
								grdAlternateBarcode.RootTable.Columns[8].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[8].EditType = EditType.TextBox;
								grdAlternateBarcode.RootTable.Columns[8].MaxLength = 50;
								grdAlternateBarcode.RootTable.Columns[8].Caption = "Alternate Code 4";
								grdAlternateBarcode.RootTable.Columns[9].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[9].EditType = EditType.TextBox;
								grdAlternateBarcode.RootTable.Columns[9].MaxLength = 50;
								grdAlternateBarcode.RootTable.Columns[9].Caption = "Alternate Code 5";
								grdAlternateBarcode.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.AllowAddNew = InheritableBoolean.False;
								ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAlternateBarcode.Name, grdAlternateBarcode);
							}
							else
							{
								grdAlternateBarcode.RootTable.Columns[0].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[3].Visible = false;
								grdAlternateBarcode.RootTable.Columns[4].Visible = true;
								grdAlternateBarcode.RootTable.Columns[4].FormatString = "";
								grdAlternateBarcode.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdAlternateBarcode.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdAlternateBarcode.RootTable.Columns[5].HeaderAlignment = TextAlignment.Center;
								grdAlternateBarcode.RootTable.Columns[5].TextAlignment = TextAlignment.Center;
								grdAlternateBarcode.RootTable.Columns[5].Width = 70;
								grdAlternateBarcode.RootTable.Columns[5].Selectable = true;
								grdAlternateBarcode.RootTable.Columns[5].ButtonStyle = ButtonStyle.ButtonCell;
								grdAlternateBarcode.RootTable.Columns[5].ButtonDisplayMode = CellButtonDisplayMode.Always;
								grdAlternateBarcode.AllowDelete = InheritableBoolean.False;
								grdAlternateBarcode.RootTable.Columns[0].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[1].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
								grdAlternateBarcode.AllowAddNew = InheritableBoolean.True;
								ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAlternateBarcode.Name, grdAlternateBarcode);
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Promotion", TextCompare: false) == 0)
						{
							grdPromotion.RootTable.Columns[0].Visible = false;
							grdPromotion.RootTable.Columns[0].FormatString = "";
							grdPromotion.RootTable.Columns[1].Caption = "Product Code";
							grdPromotion.RootTable.Columns[1].Width = 200;
							grdPromotion.RootTable.Columns[1].FormatString = "";
							grdPromotion.RootTable.Columns[1].EditType = EditType.NoEdit;
							grdPromotion.RootTable.Columns[2].Caption = "Product Name";
							grdPromotion.RootTable.Columns[2].Width = 200;
							grdPromotion.RootTable.Columns[2].EditType = EditType.NoEdit;
							grdPromotion.RootTable.Columns[3].ButtonStyle = ButtonStyle.ButtonCell;
							grdPromotion.RootTable.Columns[3].ButtonText = "Delete";
							grdPromotion.RootTable.Columns[3].HeaderAlignment = TextAlignment.Center;
							grdPromotion.RootTable.Columns[3].TextAlignment = TextAlignment.Center;
							grdPromotion.RootTable.Columns[3].Width = 70;
							grdPromotion.RootTable.Columns[3].Selectable = true;
							grdPromotion.RootTable.Columns[3].ButtonDisplayMode = CellButtonDisplayMode.Always;
						}
						break;
					}
				}
				grdAlternateBarcode.RecordNavigator = true;
				grdCombinations.RecordNavigator = false;
				grdProductSizes.RecordNavigator = false;
				grdProductCombinations.RecordNavigator = false;
				grdBarcodeSizes.RecordNavigator = false;
				grdBarcodeCombinitions.RecordNavigator = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		bool flag = false;
		if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsEnableOtherProductCode")))
		{
			lblVendorCode.Visible = true;
			txtVendorCode.Visible = true;
			flag = true;
		}
		else
		{
			lblVendorCode.Visible = false;
			txtVendorCode.Visible = false;
		}
		DataView mendatoryFieldList = GetMendatoryFieldList();
		bool flag2 = false;
		mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtHSCode'";
		if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
		{
			flag2 = true;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString(), "", TextCompare: false) == 0, "FALSE", global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString().ToUpper()), "FALSE", TextCompare: false))
		{
			Label10.Visible = false;
			txtHSCode.Visible = false;
		}
		lblProductVariable1.Text = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
		lblProductVariable2.Text = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
		lblProductVariable3.Text = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
		lblProductVariable4.Text = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
		lblProductVariable5.Text = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
		lblProductVariable11.Text = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
		lblProductVariable21.Text = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
		lblProductVariable31.Text = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
		lblProductVariable41.Text = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
		lblProductVariable51.Text = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblProductVariable1.Text, "Not in Use", TextCompare: false) == 0)
		{
			ddlProductVariable1.Enabled = false;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblProductVariable2.Text, "Not in Use", TextCompare: false) == 0)
		{
			ddlProductVariable2.Enabled = false;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblProductVariable3.Text, "Not in Use", TextCompare: false) == 0)
		{
			ddlProductVariable3.Enabled = false;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblProductVariable4.Text, "Not in Use", TextCompare: false) == 0)
		{
			ddlProductVariable4.Enabled = false;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblProductVariable5.Text, "Not in Use", TextCompare: false) == 0)
		{
			ddlProductVariable5.Enabled = false;
		}
		if (!blnAssortmentEnabled)
		{
			pnlProductCodeOnly.BringToFront();
			grpSizeColor.SendToBack();
			pnlPriceSizeColor.Visible = true;
			pnlPriceSizeColor.BringToFront();
			pnlBarcodeSizeColor.Visible = true;
			pnlBarcodeSizeColor.BringToFront();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grpBoxInvLevel.BringToFront();
				grpBoxInvLevel.Visible = true;
			}
			else
			{
				grpBoxInvLevel.SendToBack();
				grpBoxInvLevel.Visible = false;
			}
			btnAddSize.Visible = false;
			btnAddCombination.Visible = false;
			ddlPurConUnit.Enabled = true;
			txtPurConFactor.Enabled = true;
			txtQty.Enabled = true;
			lblSizesCount.Visible = false;
			lblCombinationsCount.Visible = false;
			chkSetDefaultSizeColor.Visible = false;
		}
		else
		{
			pnlProductCodeOnly.SendToBack();
			grpSizeColor.BringToFront();
			pnlPriceSizeColor.Visible = false;
			pnlPriceSizeColor.SendToBack();
			pnlBarcodeSizeColor.Visible = false;
			pnlBarcodeSizeColor.SendToBack();
			grpBoxInvLevel.SendToBack();
			grpBoxInvLevel.Visible = false;
			btnAddSize.Visible = true;
			btnAddCombination.Visible = true;
			txtQty.Enabled = false;
			lblSizesCount.Visible = true;
			lblCombinationsCount.Visible = true;
			chkSetDefaultSizeColor.Visible = true;
		}
		ShowHideControls(blnAssortmentEnabled);
		UiCtrlProductCode1.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(blnAssortmentEnabled);
		UiCtrlProductCode1.txtProductCode.SelectionStart = 0;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			if (blnAssortmentEnabled)
			{
				grpVendorCost.Visible = false;
				LinkVendorCost.Text = "Show Vendor Cost Info";
			}
			else
			{
				grpVendorCost.Visible = true;
				grpVendorCost.BringToFront();
				LinkVendorCost.Text = "Hide Vendor Cost Info";
			}
		}
		SetBarcodeSettings();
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
			switch (mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				if (TabProduct.SelectedIndex == 0)
				{
					btnFirst.Enabled = false;
					btnPrevious.Enabled = false;
					btnNext.Enabled = false;
					btnLast.Enabled = false;
				}
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		int lErl = default(int);
		if ((TabProduct.SelectedIndex == 0) | (TabProduct.SelectedIndex == 5))
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					txtVendorCost.Text = Conversions.ToString(0);
					txtDiscount.Text = Conversions.ToString(0);
					txtDiscountPercentage.Text = Conversions.ToString(0);
					txtFOC.Text = Conversions.ToString(0);
					txtNetCost.Text = Conversions.ToString(0);
				}
				txtMaximum.Text = Conversions.ToString(0);
				txtMinimum.Text = Conversions.ToString(0);
				txtOptimal.Text = Conversions.ToString(0);
				txtPurConFactor.Text = string.Empty;
				txtNoPieces.Text = string.Empty;
				ProductType = "";
				mPKId = 0;
				txtInternalComments.Text = string.Empty;
				txtName.Text = "";
				if (mblnClearProductCodeOnNewMode)
				{
					UiCtrlProductCode1.Text = "";
				}
				txtVendorCode.Text = "";
				txtHSCode.Text = "";
				pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
				lblProductInfo1.Text = lblProductCode.Text + " = [     ***     ]" + Strings.Space(8) + lblProductName.Text + " = [     ***     ]";
				lblProductInfo2.Text = lblProductCode.Text + " = [     ***     ]" + Strings.Space(8) + lblProductName.Text + " = [     ***     ]";
				lblProductInfo3.Text = lblProductCode.Text + " = [     ***     ]" + Strings.Space(8) + lblProductName.Text + " = [     ***     ]";
				DataTable dataTable = new DataTable();
				dataTable = new ProductDAL().GetProductDefaultValues(Conversions.ToInteger(ddlLineItem.SelectedValue));
				decimal d = 0m;
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					if ((ddlCategory.Items.Count != 1 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(((DataRowView)ddlCategory.Items[0])[2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false)) ? true : false)
					{
						ddlCategory.SelectedValue = Conversion.Val(dataRow["Category ID"].ToString());
					}
					ddlSubCategory.SelectedValue = Conversion.Val(dataRow["Sub Category Id"].ToString());
					ddlProductGroup.SelectedValue = Conversion.Val(dataRow["Product Group Id"].ToString());
					ddlProductVariable1.SelectedValue = Conversion.Val(dataRow["Age Group Id"].ToString());
					ddlProductVariable2.SelectedValue = Conversion.Val(dataRow["Packaging Code Id"].ToString());
					ddlCalSeason.SelectedValue = Conversion.Val(dataRow["Calendar Season Id"].ToString());
					ddlProductVariable4.SelectedValue = Conversion.Val(dataRow["Gender"].ToString());
					ddlProductVariable5.SelectedValue = Conversion.Val(dataRow["Value Addition By Id"].ToString());
					ddlProductVariable3.SelectedValue = Conversion.Val(dataRow["Product Life Type"].ToString());
					ddlAcquireType.SelectedValue = Conversion.Val(dataRow["Acquire Type"].ToString());
					ddlPurchaseType.SelectedValue = Conversion.Val(dataRow["Purchase Type"].ToString());
					ddlSupplier.SelectedValue = Conversion.Val(dataRow["Supplier Id"].ToString());
					ddlManufacturer.SelectedValue = Conversion.Val(dataRow["Manufacture Type"].ToString());
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Basic Designed"].ToString(), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Basic Designed"].ToString(), "Basic", TextCompare: false) == 0))
					{
						optBasic.Checked = true;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Basic Designed"].ToString(), "2", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Basic Designed"].ToString(), "Assembly", TextCompare: false) == 0))
					{
						optDesigned.Checked = true;
					}
					if (ddlPurConUnit.Items.Count > 0)
					{
						ddlPurConUnit.SelectedIndex = 0;
					}
					txtPurConFactor.Text = Conversions.ToString(0.0);
					txtQty.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					txtNoPieces.Text = string.Empty;
					txtSalesTax.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					optSTatPurchasePrice.Checked = true;
					txtVAT.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					optVATPercentage.Checked = true;
					txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					lErl = 65;
					TextBox textBox = txtAvgCost;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataRow dataRow2 = dataRow;
					string columnName = "Average Cost";
					array[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
					array[1] = global::Utility.Utility.gintAmountRound;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
					if (array3[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
					}
					textBox.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Cost Type"].ToString(), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Cost Type"].ToString(), "Fixed", TextCompare: false) == 0))
					{
						optFixedCost.Checked = true;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Cost Type"].ToString(), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["Cost Type"].ToString(), "Percentage", TextCompare: false) == 0))
					{
						optPercentageCost.Checked = true;
					}
					dtOpeningDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtProductPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtQty.Text = Strings.Format(Math.Round(Conversion.Val(dataRow["No Of Pieces"].ToString()), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					chkBarcodePrintPreview.Checked = Conversions.ToBoolean(dataRow["Status"].ToString());
					dtCreationDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					txtTechDetails.Text = dataRow["Technical Details"].ToString();
					chkSetDefault.Checked = false;
					chkUserPrice.Checked = false;
					chkSetDefaultSizeColor.Checked = false;
					chkNoBarcodePrint.Checked = Conversion.Val(dataRow["Barcode Print"].ToString()) != 0.0;
					chkActiveProduct.Checked = true;
					if (ddlSaleTaxCode.Items.Count > 0)
					{
						try
						{
							ddlSaleTaxCode.SelectedIndex = Conversions.ToInteger(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["SalesTaxCodeID"].ToString(), string.Empty, TextCompare: false) == 0) | Information.IsDBNull(dataRow["SalesTaxCodeID"].ToString()), 1, Conversion.Val(dataRow["SalesTaxCodeID"].ToString())));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex, lErl);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
					chkAllowBelowCost.Checked = false;
					chkPriceChangeAllow.Checked = false;
					chkWebItem.Checked = false;
					ItemNotForDiscount.Checked = false;
					UiCtrlProductCode1.IsNewRecord = true;
					txtSalesTax.Text = Strings.Format(Math.Round(Conversion.Val(dataRow["Sale Tax"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtVAT.Text = Strings.Format(Math.Round(Conversion.Val(dataRow["vat"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtHSCode.Text = dataRow["HSCode"].ToString();
					d = Conversions.ToDecimal(Strings.Format(Math.Round(Conversion.Val(dataRow["vat"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(0));
				}
				else
				{
					if (ddlCategory.Items.Count > 0)
					{
						ddlCategory.SelectedIndex = 0;
					}
					if (ddlSubCategory.Items.Count > 0)
					{
						ddlSubCategory.SelectedIndex = 0;
					}
					if (ddlProductGroup.Items.Count > 0)
					{
						ddlProductGroup.SelectedIndex = 0;
					}
					if (ddlProductVariable1.Items.Count > 0)
					{
						ddlProductVariable1.SelectedIndex = 0;
					}
					if (ddlProductVariable2.Items.Count > 0)
					{
						ddlProductVariable2.SelectedIndex = 0;
					}
					if (ddlCalSeason.Items.Count > 0)
					{
						ddlCalSeason.SelectedIndex = 0;
					}
					if (ddlProductVariable4.Items.Count > 0)
					{
						ddlProductVariable4.SelectedIndex = 0;
					}
					if (ddlProductVariable5.Items.Count > 0)
					{
						ddlProductVariable5.SelectedIndex = 0;
					}
					if (ddlProductVariable3.Items.Count > 0)
					{
						ddlProductVariable3.SelectedIndex = 0;
					}
					if (ddlAcquireType.Items.Count > 0)
					{
						ddlAcquireType.SelectedValue = 0;
					}
					if (ddlPurchaseType.Items.Count > 0)
					{
						ddlPurchaseType.SelectedValue = 0;
					}
					if (ddlSupplier.Items.Count > 0)
					{
						ddlSupplier.SelectedValue = 0;
					}
					if (ddlManufacturer.Items.Count > 0)
					{
						ddlManufacturer.SelectedValue = 0;
					}
					optBasic.Checked = true;
					txtPurConFactor.Text = string.Empty;
					if (ddlPurConUnit.Items.Count > 0)
					{
						ddlPurConUnit.SelectedIndex = 0;
					}
					txtPurConFactor.Text = Conversions.ToString(0.0);
					txtQty.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					txtSalesTax.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					optSTatPurchasePrice.Checked = true;
					txtVAT.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					optVATPercentage.Checked = true;
					txtAvgCost.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					optFixedCost.Checked = true;
					txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					dtOpeningDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtQty.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					txtProductPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					chkActiveProduct.Checked = true;
					dtCreationDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					txtTechDetails.Text = "";
					chkSetDefault.Checked = false;
					chkUserPrice.Checked = false;
					chkSetDefaultSizeColor.Checked = false;
					chkNoBarcodePrint.Checked = false;
					if (ddlSaleTaxCode.Items.Count > 0)
					{
						ddlSaleTaxCode.SelectedIndex = 0;
					}
					UiCtrlProductCode1.IsNewRecord = true;
					chkAllowBelowCost.Checked = false;
					chkPriceChangeAllow.Checked = false;
					chkWebItem.Checked = false;
					ItemNotForDiscount.Checked = false;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(0));
				}
				UiCtrlProductCode1.Focus();
				grdSizes.UnCheckAllRecords();
				grdCombinations.UnCheckAllRecords();
				if ((grdSizes.DataSource != null) & (grdCombinations.DataSource != null))
				{
					ClearGrids();
				}
				if (blnAssortmentEnabled)
				{
					txtQty.Enabled = false;
				}
				else
				{
					txtQty.Enabled = true;
				}
				if (ddlSaleTaxCode.Items.Count > 0)
				{
					DataRowView dataRowView = (DataRowView)ddlSaleTaxCode.SelectedItem;
					if (ddlSaleTaxCode.SelectedIndex > 0)
					{
						txtVAT.Text = Conversions.ToString(dataRowView["DefaultValue"]);
					}
					else
					{
						txtVAT.Text = Strings.Format(Math.Round(d, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3, lErl);
				Exception ex4 = ex3;
				throw ex4;
			}
			finally
			{
				mblnClearProductCodeOnNewMode = true;
			}
			try
			{
				chkRFID.Checked = false;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled")))
				{
					chkRFID.Visible = true;
				}
				else
				{
					chkRFID.Visible = false;
				}
				return;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5, lErl);
				Exception ex6 = ex5;
				chkRFID.Visible = false;
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (TabProduct.SelectedIndex == 1)
		{
			try
			{
				dtPriceStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				txtProductPrice.Text = string.Empty;
				grdProductSizes.UnCheckAllRecords();
				grdProductCombinations.UnCheckAllRecords();
				ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(1));
				txtProductPrice.Focus();
				txtRRP.Text = string.Empty;
				return;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7, lErl);
				Exception ex8 = ex7;
				ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (TabProduct.SelectedIndex == 7)
		{
			try
			{
				dtpStartDateAlternateBarcode.Value = CBOCollectionDAL.GetServerDateTime().Date;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(7));
				GetAllRecords("AlternateBarcode");
				return;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9, lErl);
				Exception ex10 = ex9;
				ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (TabProduct.SelectedIndex == 3)
		{
			txtAssemblyQty.Text = "";
			uiCtrlProductCode.Text = "";
			if (grdAssembly.DataSource != null)
			{
				grdAssembly.DataSource = null;
			}
			if (dtAssembly != null)
			{
				dtAssembly.Dispose();
				dtAssembly = null;
			}
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	private void Barcodes_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (AlternateBarcodesRadioButton.Checked)
			{
				GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
			}
			else
			{
				GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (TabProduct.SelectedIndex == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					modeFlag = false;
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
					GrdAllRecords.Enabled = false;
					dtOpeningDate.Enabled = true;
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
					{
						txtQty.Enabled = true;
					}
					txtPrice.Enabled = true;
					chkUserPrice.Enabled = true;
					btnAddCalSeason.Enabled = true;
					btnAddProdVar4.Enabled = ddlProductVariable4.Enabled;
					btnAddProdVar5.Enabled = ddlProductVariable5.Enabled;
					btnAddProdVar3.Enabled = ddlProductVariable3.Enabled;
					btnAddCategory.Enabled = true;
					btnAddSubCategory.Enabled = true;
					btnAddProdGroup.Enabled = true;
					btnAddProdVar1.Enabled = ddlProductVariable1.Enabled;
					btnAddProdVar2.Enabled = ddlProductVariable2.Enabled;
					btnAddSize.Enabled = true;
					btnAddCombination.Enabled = true;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						GroupBox6.Visible = true;
						txtAvgCost.Enabled = true;
					}
					else
					{
						GroupBox6.Visible = false;
					}
					txtWholeSalePrice.Enabled = true;
					txtPrice.Enabled = true;
					optFixedCost.Enabled = true;
					optPercentageCost.Enabled = true;
					chkSetDefault.Enabled = true;
					strImageFileName = "";
					chkRFID.Enabled = true;
					btnChangePrice.Visible = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					modeFlag = true;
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
					GrdAllRecords.Enabled = true;
					GrdAllRecords.Focus();
					txtQty.Enabled = false;
					if (blnAssortmentEnabled)
					{
						txtPrice.Enabled = false;
						dtOpeningDate.Enabled = false;
						txtWholeSalePrice.Enabled = false;
					}
					else
					{
						txtPrice.Enabled = true;
						dtOpeningDate.Enabled = true;
						txtWholeSalePrice.Enabled = true;
					}
					btnAddCalSeason.Enabled = true;
					btnAddProdVar4.Enabled = ddlProductVariable4.Enabled;
					btnAddProdVar5.Enabled = ddlProductVariable5.Enabled;
					btnAddProdVar3.Enabled = ddlProductVariable3.Enabled;
					btnAddCategory.Enabled = true;
					btnAddSubCategory.Enabled = true;
					btnAddProdGroup.Enabled = true;
					btnAddProdVar1.Enabled = ddlProductVariable1.Enabled;
					btnAddProdVar2.Enabled = ddlProductVariable2.Enabled;
					btnAddSize.Enabled = true;
					btnAddCombination.Enabled = true;
					chkSetDefault.Checked = false;
					chkSetDefault.Enabled = false;
					txtPrice.Enabled = false;
					dtOpeningDate.Enabled = false;
					txtWholeSalePrice.Enabled = false;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						GroupBox6.Visible = true;
						txtAvgCost.Enabled = false;
					}
					else
					{
						GroupBox6.Visible = false;
					}
					btnChangePrice.Visible = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					GrdAllRecords.Enabled = true;
					GrdAllRecords.Focus();
					btnAddCalSeason.Enabled = false;
					btnAddProdVar4.Enabled = false;
					btnAddProdVar5.Enabled = false;
					btnAddProdVar3.Enabled = false;
					btnAddCategory.Enabled = false;
					btnAddSubCategory.Enabled = false;
					btnAddProdGroup.Enabled = false;
					btnAddProdVar1.Enabled = false;
					btnAddProdVar2.Enabled = false;
					btnAddSize.Enabled = false;
					btnAddCombination.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
					GrdAllRecords.Enabled = true;
					btnAddCalSeason.Enabled = false;
					btnAddProdVar4.Enabled = false;
					btnAddProdVar5.Enabled = false;
					btnAddProdVar3.Enabled = false;
					btnAddCategory.Enabled = false;
					btnAddSubCategory.Enabled = false;
					btnAddProdGroup.Enabled = false;
					btnAddProdVar1.Enabled = false;
					btnAddProdVar2.Enabled = false;
					btnAddSize.Enabled = false;
					btnAddCombination.Enabled = false;
				}
			}
			else if (TabProduct.SelectedIndex == 1)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
					grdProductPrice.Enabled = false;
					txtProductPrice.Focus();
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
					grdProductPrice.Enabled = true;
					grdProductPrice.Focus();
					if (mobjControlList["UpdateRetailPrice"] != null)
					{
						txtPrice.Enabled = false;
						btnUpdate.Enabled = false;
						dtOpeningDate.Enabled = false;
						txtWholeSalePrice.Enabled = false;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdProductPrice.Enabled = true;
					grdProductPrice.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
				}
			}
			else if (TabProduct.SelectedIndex == 2)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (TabProduct.SelectedIndex == 5)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				GrdAllRecords.Enabled = true;
			}
			else if (TabProduct.SelectedIndex == 3)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					btnDelete.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnUpdate.Enabled = false;
					btnSave.Enabled = true;
					btnDelete.Enabled = false;
				}
			}
			else if (TabProduct.SelectedIndex == 5)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (TabProduct.SelectedIndex == 7)
			{
				if (AlternateBarcodesRadioButton.Checked)
				{
					GroupBox21.Visible = false;
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					btnUpdate.Enabled = true;
				}
				else
				{
					GroupBox21.Visible = true;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
						grdAlternateBarcode.Enabled = true;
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
						grdAlternateBarcode.Enabled = true;
						grdAlternateBarcode.Focus();
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
					{
						btnNew.Enabled = true;
						btnSave.Enabled = false;
						btnUpdate.Enabled = false;
						btnDelete.Enabled = false;
						btnCancel.Enabled = false;
						SetNavigationButtons(Mode);
						grdAlternateBarcode.Enabled = true;
						grdAlternateBarcode.Focus();
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
					{
						btnNew.Enabled = false;
						btnSave.Enabled = false;
						btnUpdate.Enabled = false;
						btnDelete.Enabled = false;
						btnCancel.Enabled = false;
						SetNavigationButtons(Mode);
					}
				}
			}
			else if (TabProduct.SelectedIndex == 6)
			{
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnNew.Enabled = false;
				btnCancel.Enabled = false;
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
			}
			else if (TabProduct.SelectedIndex == 8)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
				gridbarOpeningStock.btnExport.Enabled = false;
				gridbarOpeningStock.btnCSV.Enabled = false;
				UiCtrlGridBar5.btnCSV.Enabled = false;
				UiCtrlGridBar5.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
				UiCtrlGridBar5.btnPrint.Enabled = false;
				gridbarOpeningStock.btnPrint.Enabled = false;
			}
			if (mobjControlList["lblNoPieces"] != null)
			{
				txtNoPieces.Visible = false;
				lblNoPieces.Visible = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			bool result = default(bool);
			try
			{
				if ((TabProduct.SelectedIndex == 0) | (TabProduct.SelectedIndex == 5))
				{
					if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
					{
						goto IL_1668;
					}
					if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
					{
						string right = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlProductCode1.txtProductCode.Text, right, TextCompare: false) != 0)
						{
							goto IL_0109;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdCodeReqValidation"));
						UiCtrlProductCode1.txtProductCode.Focus();
						result = false;
					}
					else
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlProductCode1.txtProductCode.Text.Trim(), "", TextCompare: false) != 0)
						{
							goto IL_0109;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdCodeReqValidation"));
						UiCtrlProductCode1.txtProductCode.Focus();
						result = false;
					}
				}
				else if (TabProduct.SelectedIndex == 1)
				{
					int num = 0;
					int num2 = 0;
					GridEXRow[] rows = grdProductSizes.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						if (gridEXRow.IsChecked)
						{
							num++;
						}
					}
					if (!blnAssortmentEnabled)
					{
						goto IL_1901;
					}
					if (num == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeReqValidation"));
						grdProductSizes.Focus();
						result = false;
					}
					else
					{
						GridEXRow[] rows2 = grdProductCombinations.GetRows();
						foreach (GridEXRow gridEXRow2 in rows2)
						{
							if (gridEXRow2.IsChecked)
							{
								num2++;
							}
						}
						if (num2 != 0)
						{
							goto IL_1901;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCombReqValidation"));
						grdProductCombinations.Focus();
						result = false;
					}
				}
				else if (TabProduct.SelectedIndex == 3)
				{
					if (txtAssemblyProduct.ProductItemID == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please reload collections and select product assembly");
						txtAssemblyProduct.txtProductCode.Text = string.Empty;
						result = false;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.txtProductCode.Text, string.Empty, TextCompare: false) == 0 && grdAssembly.RowCount == 0) ? true : false)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrdValidation"));
						uiCtrlProductCode.txtProductCode.Focus();
						result = false;
					}
					else if ((grdAssembly.RowCount <= 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.txtProductCode.Text, string.Empty, TextCompare: false) != 0))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAddProduct"));
						btnAddAssemblyInGrid.Focus();
						result = false;
					}
					else
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(grdAssembly.GetValue(4), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(grdAssembly.GetValue(4), 0, TextCompare: false))))
						{
							GridEXRow[] rows3 = grdAssembly.GetRows();
							int num3 = 0;
							while (num3 < rows3.Length)
							{
								GridEXRow gridEXRow3 = rows3[num3];
								if (Conversions.ToDouble(gridEXRow3.Cells[4].Text) != 0.0)
								{
									num3++;
									continue;
								}
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateAssemblyQty"));
								result = false;
								goto end_IL_0002;
							}
						}
						FillModel("ProductAssembly");
						result = true;
					}
				}
				else if (TabProduct.SelectedIndex == 4)
				{
					btnSave.Focus();
					if (grdOpeningStock.RowCount == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Record not found");
						result = false;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdOpeningStock.GetTotal(grdOpeningStock.RootTable.Columns[8], AggregateFunction.Sum), 0, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Enter opening stock");
						grdOpeningStock.Focus();
						result = false;
					}
					else if (cmbOpeningShop.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Select shop");
						cmbOpeningShop.Focus();
						result = false;
					}
					else
					{
						string text = "";
						GridEXRow[] rows4 = grdOpeningStock.GetRows();
						foreach (GridEXRow gridEXRow4 in rows4)
						{
							text = ((text.Length != 0) ? (text + "," + gridEXRow4.Cells[0].Text) : gridEXRow4.Cells[0].Text);
						}
						string strSql = " select * from tblShopProductInventory where Product_item_id in ( " + text + ")";
						DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
						if (dataTable.Rows.Count > 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Transaction exists against this product, opening can't be entered");
							result = false;
						}
						else
						{
							try
							{
								if (!((Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("OpeningStockSupplier")) == 0.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("OpeningStockSupplier"), string.Empty, TextCompare: false) == 0)))
								{
									goto end_IL_1dc9;
								}
								ModUtlGlobalFunctions.ShowValidationMessage("Please map opening stock supplier");
								result = false;
								goto end_IL_0002;
								end_IL_1dc9:;
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ModUtlGlobalFunctions.ShowValidationMessage("RCMS key missing (OpeningStockSupplier)");
								result = false;
								ProjectData.ClearProjectError();
								goto end_IL_0002;
							}
							FillModel(cmbOpeningShop.Name);
							result = true;
						}
					}
				}
				else if (TabProduct.SelectedIndex == 7)
				{
					btnSave.Focus();
					if (!AlternateBarcodesRadioButton.Checked)
					{
						DataTable dataTable2 = (DataTable)grdAlternateBarcode.DataSource;
						foreach (DataRow row in dataTable2.Rows)
						{
							if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[2].ToString(), "", TextCompare: false) == 0, 0.0, row[2].ToString()))) <= 0.0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidPrice"));
								grdAlternateBarcode.Focus();
								result = false;
							}
							else if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[1].ToString(), "", TextCompare: false) == 0, 0.0, row[1].ToString()))) <= 0.0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidQTY"));
								grdAlternateBarcode.Focus();
								result = false;
							}
							else
							{
								DALReports dALReports = new DALReports();
								string strSql2 = "Select Count(*) as Counti From tblProductItem Where CustomerSKUCode = '" + row[0].ToString() + "' or CustomerSKUCode2 = '" + row[0].ToString() + "'  or CustomerSKUCode3 = '" + row[0].ToString() + "' or CustomerSKUCode4 = '" + row[0].ToString() + "' or CustomerSKUCode5 = '" + row[0].ToString() + "'";
								if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql2)[0], 0, TextCompare: false))
								{
									continue;
								}
								ModUtlGlobalFunctions.ShowValidationMessage("This nested code is already defined as an alternate barcode");
								grdAlternateBarcode.Row = dataTable2.Rows.IndexOf(row);
								grdAlternateBarcode.Focus();
								result = false;
							}
							goto end_IL_0002;
						}
						goto IL_21c2;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled").ToUpper(), "TRUE", TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAltCustBarcodeUpdate"));
						result = false;
					}
					else if (grdAlternateBarcode.RecordCount == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFillSKUValidation"));
						result = false;
					}
					else
					{
						DataTable dataTable3 = (DataTable)grdAlternateBarcode.DataSource;
						DataTable changes = dataTable3.GetChanges(DataRowState.Modified);
						if (changes != null && changes.Rows.Count != 0)
						{
							goto IL_21c2;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("There is no record for update");
						result = false;
					}
				}
				else if (TabProduct.SelectedIndex == 6)
				{
					if (DateTime.Compare(dtpEndDate.Value, dtpStartDate.Value) < 0)
					{
						dtpEndDate.Focus();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEndDateValidation"));
						result = false;
					}
					else
					{
						FillModel("Promotion");
						result = true;
					}
				}
				goto end_IL_0002;
				IL_19f6:
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndSavePriceValidation", TextCompare: false) == 0)
				{
					FillModel("ProductPrice");
					result = new ProductDAL().IsValidNewPrice(objProductPrice);
				}
				else
				{
					FillModel("ProductPrice");
					result = true;
				}
				goto end_IL_0002;
				IL_21c2:
				FillModel("AlternateBarcode");
				result = true;
				goto end_IL_0002;
				IL_1668:
				FillModel("Product");
				if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
				{
					goto IL_17ba;
				}
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) != 0 && Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName")) && !new ProductDAL().IsValidProductName(objProduct, Mode.ToString()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicatePrdNameValidation"));
					txtName.Focus();
					result = false;
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVendorCode.Text.Trim(), "", TextCompare: false) == 0)
					{
						goto IL_17ba;
					}
					string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("UniqueOtherCode");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue2, string.Empty, TextCompare: false) == 0 || !Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueOtherCode")) || new ProductDAL().IsValidOtherCode(objProduct, Mode.ToString()))
					{
						goto IL_17ba;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateVendorValidation"));
					txtVendorCode.Focus();
					result = false;
				}
				goto end_IL_0002;
				IL_1901:
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductPrice.Text.Trim(), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdPriceValidation"));
					txtProductPrice.Focus();
					result = false;
				}
				else if (chkRRP.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtRRP.Text.Trim(), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdPriceValidation"));
					txtRRP.Focus();
					result = false;
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeletePriceValidation", TextCompare: false) != 0)
					{
						goto IL_19f6;
					}
					FillModel("ProductPrice");
					if (new ProductDAL().IsPriceValidForDelete(objProductPrice))
					{
						goto IL_19f6;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("MsgDependentRecordExist"));
					result = false;
				}
				goto end_IL_0002;
				IL_17ba:
				result = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 || new ProductDAL().IsValidateForDelete(objProduct);
				goto end_IL_0002;
				IL_0109:
				string text2 = UiCtrlProductCode1.txtProductCode.Text;
				int num4 = 0;
				int length = text2.Length;
				while (true)
				{
					if (num4 < length)
					{
						char c = text2[num4];
						if (!char.IsLetterOrDigit(c) & !char.IsControl(c))
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdctCodeSpecialChar"));
							UiCtrlProductCode1.txtProductCode.Text = string.Empty;
							UiCtrlProductCode1.txtProductCode.Focus();
							result = false;
							break;
						}
						num4++;
						continue;
					}
					if (ddlLineItem.SelectedIndex == -1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gMsgLineItemReqValidation);
						ddlLineItem.Focus();
						result = false;
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), "", TextCompare: false) == 0)
					{
						DataTable dataTable4 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()];
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdNameReqValidation"));
						txtName.Focus();
						result = false;
						break;
					}
					DataView mendatoryFieldList = GetMendatoryFieldList();
					if (ddlCategory.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlcategory'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlCategory.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgMendCategory"));
							ddlCategory.Focus();
							result = false;
							break;
						}
					}
					if (ddlSubCategory.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlsubcategory'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlSubCategory.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSubCategory"));
							ddlSubCategory.Focus();
							result = false;
							break;
						}
					}
					if (ddlProductGroup.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductGroup'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlProductGroup.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgProductGroup"));
							ddlProductGroup.Focus();
							result = false;
							break;
						}
					}
					if (ddlProductVariable1.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable1'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlProductVariable1.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(lblProductVariable1.Text + ModUtlGlobalFunctions.GetMessageString("gmsgPrdVar"));
							ddlProductVariable1.Focus();
							result = false;
							break;
						}
					}
					if (ddlProductVariable2.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable2'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlProductVariable2.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(lblProductVariable2.Text + ModUtlGlobalFunctions.GetMessageString("gmsgPrdVar"));
							ddlProductVariable2.Focus();
							result = false;
							break;
						}
					}
					if (ddlCalSeason.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlcalSeason'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlCalSeason.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCalSeason"));
							ddlCalSeason.Focus();
							result = false;
							break;
						}
					}
					if (ddlProductVariable4.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable4'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlProductVariable4.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(lblProductVariable4.Text + ModUtlGlobalFunctions.GetMessageString("gmsgPrdVar"));
							ddlProductVariable4.Focus();
							result = false;
							break;
						}
					}
					if (ddlProductVariable5.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable5'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlProductVariable5.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(lblProductVariable5.Text + ModUtlGlobalFunctions.GetMessageString("gmsgPrdVar"));
							ddlProductVariable5.Focus();
							result = false;
							break;
						}
					}
					if (ddlProductVariable3.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable3'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlProductVariable3.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(lblProductVariable3.Text + ModUtlGlobalFunctions.GetMessageString("gmsgPrdVar"));
							ddlProductVariable3.Focus();
							result = false;
							break;
						}
					}
					if (ddlSupplier.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlSupplier'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlSupplier.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSupplier"));
							ddlSupplier.Focus();
							result = false;
							break;
						}
					}
					if (ddlAcquireType.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlAcquireType'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlAcquireType.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgAcquireType"));
							ddlAcquireType.Focus();
							result = false;
							break;
						}
					}
					if (ddlPurchaseType.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlPurchaseType'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlPurchaseType.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgPurchaseType"));
							ddlPurchaseType.Focus();
							result = false;
							break;
						}
					}
					if (ddlManufacturer.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlManufacture'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlManufacturer.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgManufacturing"));
							ddlManufacturer.Focus();
							result = false;
							break;
						}
					}
					if (txtPurConFactor.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtPurconFactor'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Conversions.ToDouble(txtPurConFactor.Text) == 0.0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgPurConvFactr"));
							txtPurConFactor.Focus();
							result = false;
							break;
						}
					}
					if (txtSalesTax.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtSalesTax'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Conversions.ToDouble(txtSalesTax.Text) == 0.0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSalesTax"));
							txtSalesTax.Focus();
							result = false;
							break;
						}
					}
					if (txtVAT.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtVAT'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Conversions.ToDouble(txtVAT.Text) == 0.0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMSgVat"));
							txtVAT.Focus();
							result = false;
							break;
						}
					}
					if (txtAvgCost.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtAvgCost'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Mode != global::Utility.Utility.EnumDataMode.Edit && Conversions.ToDouble(txtAvgCost.Text) == 0.0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAvgCost"));
							txtAvgCost.Focus();
							result = false;
							break;
						}
					}
					mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtHSCode'";
					if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtHSCode.Text, string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("HS Code is required.");
						txtHSCode.Focus();
						result = false;
						break;
					}
					bool flag = false;
					if (blnAssortmentEnabled & (Mode == global::Utility.Utility.EnumDataMode.Edit))
					{
						flag = true;
					}
					mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtPrice'";
					if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && !flag && ((Conversions.ToDouble(txtPrice.Text) == 0.0) & !chkUserPrice.Checked & (Mode != global::Utility.Utility.EnumDataMode.Edit)))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrice"));
						txtPrice.Focus();
						result = false;
						break;
					}
					mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'chkUserPrice'";
					if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ((Conversions.ToDouble(txtPrice.Text) == 0.0) & !chkUserPrice.Checked & !flag))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUserPrice"));
						chkUserPrice.Focus();
						result = false;
						break;
					}
					if (chkFloatingPrice.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'chkFloatingPrice'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && !chkFloatingPrice.Checked)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFloatingPrice"));
							chkFloatingPrice.Focus();
							result = false;
							break;
						}
					}
					if (chkNoBarcodePrint.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'chkNoBarcodePrint'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && !chkNoBarcodePrint.Checked)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoBarcodePrint"));
							chkNoBarcodePrint.Focus();
							result = false;
							break;
						}
					}
					if (cmbCurrency.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'cmbCurrency'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && cmbCurrency.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCurrency"));
							cmbCurrency.Focus();
							result = false;
							break;
						}
					}
					if (txtTechDetails.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtTechnicalDetail'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTechDetails.Text, string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMSgTechDetail"));
							txtTechDetails.Focus();
							result = false;
							break;
						}
					}
					if (ddlPurConUnit.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlPurConUnit'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ddlPurConUnit.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMSgPurConUnit"));
							ddlPurConUnit.Focus();
							result = false;
							break;
						}
					}
					if (pbProductImage.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'pbProductImage'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && ((pbProductImage.Image == null) | pbProductImage.ImageLocation.Contains("noImageAvailable.jpg")))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgImage"));
							result = false;
							break;
						}
					}
					if (txtVendorCode.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtVendorCode'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVendorCode.Text, string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgVendorCode"));
							txtVendorCode.Focus();
							result = false;
							break;
						}
					}
					if (chkSetDefaultSizeColor.Visible)
					{
						mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'chkDefaultSizeAndColor'";
						if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false) && !chkSetDefaultSizeColor.Checked)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDefaultSizeAndColor"));
							chkSetDefaultSizeColor.Focus();
							result = false;
							break;
						}
					}
					if (blnAssortmentEnabled && !chkSetDefaultSizeColor.Checked)
					{
						int num5 = 0;
						int num6 = 0;
						foreach (DataRow row2 in ((DataTable)grdSizes.DataSource).Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Selector"], true, TextCompare: false))
							{
								num5++;
							}
						}
						if (num5 == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeReqValidation"));
							result = false;
							break;
						}
						foreach (DataRow row3 in ((DataTable)grdCombinations.DataSource).Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["Selector"], true, TextCompare: false))
							{
								num6++;
							}
						}
						if (num6 == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCombReqValidation"));
							result = false;
							break;
						}
					}
					if (Mode == global::Utility.Utility.EnumDataMode.New)
					{
						DataTable dataTable5 = new DataTable();
						dataTable5 = new ProductDAL().GetProductCode(UiCtrlProductCode1.Text);
						if (dataTable5.Rows.Count > 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdCodeExistsValidation"));
							result = false;
							break;
						}
						string text3 = new ProductDAL().ValidateProductCode(UiCtrlProductCode1.Text.ToString().Replace("'", "''")).ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.ToString().ToUpper(), "FALSE", TextCompare: false) != 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdCodeExistsValidation") + " " + text3);
							result = false;
							break;
						}
					}
					if (Conversion.Val(txtSalesTax.Text.Trim()) > 100.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueGr100Validation"));
						txtSalesTax.Focus();
						result = false;
						break;
					}
					if (optVATPercentage.Checked & (Conversion.Val(txtVAT.Text.Trim()) > 100.0))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueGr100Validation"));
						txtVAT.Focus();
						result = false;
						break;
					}
					if (Mode == global::Utility.Utility.EnumDataMode.Edit)
					{
						ProductDAL productDAL = new ProductDAL();
						if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductType, "B", TextCompare: false) == 0) & optDesigned.Checked) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductType, "A", TextCompare: false) == 0) & optBasic.Checked)) && !productDAL.CanChangeProductType(mPKId))
						{
							DialogResult dialogResult = DialogResult.Yes;
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdTypeWarning"), MessageBoxDefaultButton.Button1);
							if (dialogResult == DialogResult.No)
							{
								result = false;
								break;
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductType, "A", TextCompare: false) == 0) & optBasic.Checked)
						{
							ProductDAL productDAL2 = new ProductDAL();
							if (productDAL2.IsExistsAssembly(mPKId))
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdAssemblyValidation"));
								result = false;
								break;
							}
						}
					}
					if ((chkFloatingPrice.Checked && cmbCurrency.SelectedIndex == 0) ? true : false)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgComboSelectionRequired"));
						cmbCurrency.Focus();
						result = false;
						break;
					}
					goto IL_1668;
				}
				end_IL_0002:;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			return result;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			switch (Condition)
			{
			case "Product":
				try
				{
					objProduct = new Product();
					List<Model.Size> list = new List<Model.Size>();
					List<Combinations> list2 = new List<Combinations>();
					ProductDAL productDAL = new ProductDAL();
					if (!blnAssortmentEnabled)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " AND [READ ONLY] = 'READONLY'")));
						Model.Size size = new Model.Size();
						size.SizeID = Conversions.ToInteger(filterDataFromDataTable.ToTable().Rows[0]["Size ID"]);
						list.Add(size);
						filterDataFromDataTable = null;
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " AND [READ ONLY] = 'READONLY'")));
						Combinations combinations = new Combinations();
						combinations.CombinationID = Conversions.ToInteger(filterDataFromDataTable.ToTable().Rows[0]["Combinition ID"]);
						list2.Add(combinations);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
						{
							objProduct.ReOrderLevel = new ProductInventoryLevelAndBlock();
							ProductInventoryLevelAndBlock reOrderLevel = objProduct.ReOrderLevel;
							reOrderLevel.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							reOrderLevel.Min = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMinimum.Text.Trim(), "", TextCompare: false) == 0, 0, txtMinimum.Text));
							reOrderLevel.Opt = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOptimal.Text.Trim(), "", TextCompare: false) == 0, 0, txtOptimal.Text));
							reOrderLevel.Max = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMaximum.Text.Trim(), "", TextCompare: false) == 0, 0, txtMaximum.Text));
							reOrderLevel.strProducts = Conversions.ToString(mPKId);
							reOrderLevel.strSizes = Conversions.ToString(size.SizeID);
							reOrderLevel.strCombinations = Conversions.ToString(combinations.CombinationID);
							reOrderLevel = null;
						}
					}
					else if (!chkSetDefaultSizeColor.Checked)
					{
						foreach (DataRow row in ((DataTable)grdSizes.DataSource).Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Selector"], true, TextCompare: false))
							{
								Model.Size size = new Model.Size();
								size.SizeID = Conversions.ToInteger(row["Size ID"]);
								list.Add(size);
							}
						}
						foreach (DataRow row2 in ((DataTable)grdCombinations.DataSource).Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Selector"], true, TextCompare: false))
							{
								Combinations combinations = new Combinations();
								combinations.CombinationID = Conversions.ToInteger(row2["Combinition ID"]);
								list2.Add(combinations);
							}
						}
					}
					else
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " AND [READ ONLY] = 'READONLY'")));
						Model.Size size = new Model.Size();
						size.SizeID = Conversions.ToInteger(filterDataFromDataTable2.ToTable().Rows[0]["Size ID"]);
						list.Add(size);
						filterDataFromDataTable2 = null;
						filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue), " AND [READ ONLY] = 'READONLY'")));
						if (filterDataFromDataTable2.Count > 0)
						{
							Combinations combinations = new Combinations();
							combinations.CombinationID = Conversions.ToInteger(filterDataFromDataTable2.ToTable().Rows[0]["Combinition ID"]);
							list2.Add(combinations);
						}
					}
					strDeleteSizeIds = "";
					DataTable changes = ((DataTable)grdSizes.DataSource).GetChanges(DataRowState.Modified);
					if (changes != null)
					{
						foreach (DataRow row3 in changes.Rows)
						{
							if (Conversions.ToBoolean(row3[grdSizes.RootTable.Columns[0].Key]) == Conversions.ToBoolean("False"))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeleteSizeIds, "", TextCompare: false) == 0)
								{
									strDeleteSizeIds = row3[grdSizes.RootTable.Columns[1].Key].ToString();
								}
								else
								{
									strDeleteSizeIds = strDeleteSizeIds + ", " + row3[grdSizes.RootTable.Columns[1].Key].ToString();
								}
							}
						}
					}
					strDeleteCombinationIds = "";
					DataTable changes2 = ((DataTable)grdCombinations.DataSource).GetChanges(DataRowState.Modified);
					if (changes2 != null)
					{
						foreach (DataRow row4 in changes2.Rows)
						{
							if (Conversions.ToBoolean(row4[grdCombinations.RootTable.Columns[0].Key]) == Conversions.ToBoolean("False"))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeleteCombinationIds, "", TextCompare: false) == 0)
								{
									strDeleteCombinationIds = row4[grdCombinations.RootTable.Columns[1].Key].ToString();
								}
								else
								{
									strDeleteCombinationIds = strDeleteCombinationIds + ", " + row4[grdCombinations.RootTable.Columns[1].Key].ToString();
								}
							}
						}
					}
					Product product = objProduct;
					product.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
					if (mPKId == 0)
					{
						product.ProductID = Conversions.ToInteger(productDAL.Get_ProductID(UiCtrlProductCode1.txtProductCode.Text));
					}
					else
					{
						product.ProductID = Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString());
					}
					product.HSCode = txtHSCode.Text;
					if (product.ProductID == 0)
					{
						product.ProductID = Conversions.ToInteger(GrdAllRecords.GetValue(0));
					}
					product.ItemName = global::Utility.Utility.RemoveMultipleSpaces(txtName.Text);
					product.ProductCode = UiCtrlProductCode1.txtProductCode.Text;
					product.ProductNumber = UiCtrlProductCode1.txtProductCode.Text;
					product.OtherCode = txtVendorCode.Text;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(browseImage.FileName, "", TextCompare: false) != 0)
					{
						product.ProductThumbnail = UiCtrlProductCode1.txtProductCode.Text + Path.GetExtension(browseImage.FileName);
						product.ProductPic = UiCtrlProductCode1.txtProductCode.Text + Path.GetExtension(browseImage.FileName);
					}
					else if (mPKId != 0 && GrdAllRecords.RecordCount > 0)
					{
						product.ProductThumbnail = GrdAllRecords.GetValue(49).ToString();
						product.ProductPic = GrdAllRecords.GetValue(49).ToString();
					}
					product.CalendarSeasonID = Conversions.ToInteger(ddlCalSeason.SelectedValue);
					product.CategoryID = Conversions.ToInteger(ddlCategory.SelectedValue);
					product.SubCategoryID = Conversions.ToInteger(ddlSubCategory.SelectedValue);
					product.ProductGroupID = Conversions.ToInteger(ddlProductGroup.SelectedValue);
					product.AgeGroupsID = Conversions.ToInteger(ddlProductVariable1.SelectedValue);
					product.PackagingCodeId = Conversions.ToInteger(ddlProductVariable2.SelectedValue);
					product.ProductLifeType = Conversions.ToInteger(ddlProductVariable3.SelectedValue);
					product.Gender = Conversions.ToInteger(ddlProductVariable4.SelectedValue);
					product.ValueAdditionByID = Conversions.ToInteger(ddlProductVariable5.SelectedValue);
					product.SupplierID = Conversions.ToInteger(ddlSupplier.SelectedValue);
					product.AcquireType = Conversions.ToInteger(ddlAcquireType.SelectedValue);
					product.PurchaseType = Conversions.ToInteger(ddlPurchaseType.SelectedValue);
					product.ManufactureType = Conversions.ToInteger(ddlManufacturer.SelectedValue);
					product.PurConUnit = Conversions.ToInteger(ddlPurConUnit.SelectedValue);
					product.SaleTaxCodeID = Conversions.ToInteger(ddlSaleTaxCode.SelectedValue);
					product.CompnayName = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlProductVariable4.Text, "---Select---", TextCompare: false) == 0) ? " " : ddlProductVariable4.Text);
					product.Generic = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlProductVariable2.Text, "---Select---", TextCompare: false) == 0) ? " " : ddlProductVariable2.Text);
					product.Cetegory = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlCategory.Text, "---Select---", TextCompare: false) == 0) ? " " : ddlCategory.Text);
					if ((product.SaleTaxCodeID == 2) | (product.SaleTaxCodeID == 3))
					{
						product.VAT = 0.0;
					}
					else
					{
						product.VAT = Conversion.Val(txtVAT.Text);
					}
					string s = txtNoPieces.Text.Trim();
					Product product2 = product;
					double result = product2.NumberOfPieces;
					double.TryParse(s, out result);
					product2.NumberOfPieces = result;
					product.BasicDesigned = Conversions.ToInteger(Interaction.IIf(optBasic.Checked, 1, 2));
					double purConFactor = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurConFactor.Text, string.Empty, TextCompare: false) == 0, 0.0, Conversions.ToDouble(txtPurConFactor.Text)));
					product.PurConFactor = purConFactor;
					product.SaleTax = Conversion.Val(txtSalesTax.Text);
					product.TaxAtRetailPrice = Conversions.ToBoolean(Interaction.IIf(optSTatRetailPrice.Checked, 1, 0));
					product.VATType = Conversions.ToString(Interaction.IIf(optVATValue.Checked, 1, 0));
					string s2 = txtAvgCost.Text.Trim();
					product2 = product;
					result = product2.AverageCost;
					double.TryParse(s2, out result);
					product2.AverageCost = result;
					string s3 = txtPrice.Text.Trim();
					product2 = product;
					result = product2.Price;
					double.TryParse(s3, out result);
					product2.Price = result;
					string s4 = txtWholeSalePrice.Text.Trim();
					product2 = product;
					result = product2.WholeSalePrice;
					double.TryParse(s4, out result);
					product2.WholeSalePrice = result;
					product.CostType = 1;
					product.OpeningDate = dtOpeningDate.Value;
					product.Status = Conversions.ToInteger(Interaction.IIf(chkActiveProduct.Checked, 1, 0));
					product.CreationDate = dtCreationDate.Value;
					product.TechnicalDetails = txtTechDetails.Text;
					product.IsDefault = Conversions.ToInteger(Interaction.IIf(chkSetDefault.Checked, 1, 0));
					product.IsUserDefine = Conversions.ToBoolean(Interaction.IIf(chkUserPrice.Checked, 1, 0));
					product.BarcodePrint = Conversions.ToBoolean(Interaction.IIf(chkNoBarcodePrint.Checked, 1, 0));
					product.Sizes = list;
					product.Combinations = list2;
					product.DeleteSizeIDs = strDeleteSizeIds;
					product.DeleteCombinationIDs = strDeleteCombinationIds;
					product.FloatingPrice = chkFloatingPrice.Checked;
					product.CurrencyID = Conversions.ToInteger(Interaction.IIf(product.FloatingPrice, RuntimeHelpers.GetObjectValue(cmbCurrency.SelectedValue), 0));
					product.InternalComments = txtInternalComments.Text;
					product.ActivityLog.ShopID = -1;
					product.ActivityLog.ScreenTitle = "Product Definition";
					product.ActivityLog.LogGroup = "Configuration";
					product.ActivityLog.Source = "Product Definition";
					product.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					product.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					product.EnteredDate = CBOCollectionDAL.GetServerDateTime();
					product.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					product.EditedDate = CBOCollectionDAL.GetServerDateTime();
					product.AllowBelowCost = Conversions.ToBoolean(Interaction.IIf(chkAllowBelowCost.Checked, 1, 0));
					product.AllowPriceChange = Conversions.ToBoolean(Interaction.IIf(chkPriceChangeAllow.Checked, 1, 0));
					product.isWebItem = Conversions.ToBoolean(Interaction.IIf(chkWebItem.Checked, 1, 0));
					product.ItemNotForDiscount = Conversions.ToBoolean(Interaction.IIf(ItemNotForDiscount.Checked, 1, 0));
					product.RFIDEnabled = Conversions.ToBoolean(Interaction.IIf(chkRFID.Checked, 1, 0));
					product.Attribute1ID = Conversions.ToInteger(ddlAttribute1.SelectedValue);
					product.Attribute2ID = Conversions.ToInteger(ddlAttribute2.SelectedValue);
					product.Attribute3ID = Conversions.ToInteger(ddlAttribute3.SelectedValue);
					product.Attribute4ID = Conversions.ToInteger(ddlAttribute4.SelectedValue);
					product.Attribute5ID = Conversions.ToInteger(ddlAttribute5.SelectedValue);
					product.Attribute6ID = Conversions.ToInteger(ddlAttribute6.SelectedValue);
					product.Attribute7ID = Conversions.ToInteger(ddlAttribute7.SelectedValue);
					product.Attribute8ID = Conversions.ToInteger(ddlAttribute8.SelectedValue);
					product.Attribute9ID = Conversions.ToInteger(ddlAttribute9.SelectedValue);
					product.Attribute10ID = Conversions.ToInteger(ddlAttribute10.SelectedValue);
					product.Attribute11ID = Conversions.ToInteger(ddlAttribute11.SelectedValue);
					product.Attribute12ID = Conversions.ToInteger(ddlAttribute12.SelectedValue);
					product.Attribute13ID = Conversions.ToInteger(ddlAttribute13.SelectedValue);
					product.Attribute14ID = Conversions.ToInteger(ddlAttribute14.SelectedValue);
					product.Attribute15ID = Conversions.ToInteger(ddlAttribute15.SelectedValue);
					product.Attribute16ID = Conversions.ToInteger(ddlAttribute16.SelectedValue);
					product.Attribute17ID = Conversions.ToInteger(ddlAttribute17.SelectedValue);
					product.Attribute18ID = Conversions.ToInteger(ddlAttribute18.SelectedValue);
					product.Attribute19ID = Conversions.ToInteger(ddlAttribute19.SelectedValue);
					product.Attribute20ID = Conversions.ToInteger(ddlAttribute20.SelectedValue);
					product.Attribute21ID = Conversions.ToInteger(ddlAttribute21.SelectedValue);
					product.Attribute22ID = Conversions.ToInteger(ddlAttribute22.SelectedValue);
					product.Attribute23ID = Conversions.ToInteger(ddlAttribute23.SelectedValue);
					product.Attribute24ID = Conversions.ToInteger(ddlAttribute24.SelectedValue);
					product.Attribute25ID = Conversions.ToInteger(ddlAttribute25.SelectedValue);
					product.Attribute26ID = Conversions.ToInteger(ddlAttribute26.SelectedValue);
					product.Attribute27ID = Conversions.ToInteger(ddlAttribute27.SelectedValue);
					product.Attribute28ID = Conversions.ToInteger(ddlAttribute28.SelectedValue);
					product.Attribute29ID = Conversions.ToInteger(ddlAttribute29.SelectedValue);
					product.Attribute30ID = Conversions.ToInteger(ddlAttribute30.SelectedValue);
					product = null;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
					browseImage.FileName = "";
				}
			case "ProductPrice":
				try
				{
					objProductPrice = new ProductPrice();
					List<Model.Size> list3 = new List<Model.Size>();
					List<Combinations> list4 = new List<Combinations>();
					List<ProductItem> list5 = new List<ProductItem>();
					if (btnSave.Enabled)
					{
						objProductPrice.Action = "Save";
					}
					else if (btnUpdate.Enabled)
					{
						objProductPrice.Action = "Update";
					}
					Model.Size size2;
					Combinations combinations2;
					if (!blnAssortmentEnabled)
					{
						size2 = new Model.Size();
						size2.SizeID = Conversions.ToInteger(grdProductSizes.GetRow(0).Cells[1].Value);
						list3.Add(size2);
						combinations2 = new Combinations();
						combinations2.CombinationID = Conversions.ToInteger(grdProductCombinations.GetRow(0).Cells[1].Value);
						list4.Add(combinations2);
					}
					else
					{
						GridEXRow[] rows = grdProductSizes.GetRows();
						foreach (GridEXRow gridEXRow in rows)
						{
							if (gridEXRow.IsChecked)
							{
								size2 = new Model.Size();
								size2.SizeID = Conversions.ToInteger(gridEXRow.Cells[1].Value);
								list3.Add(size2);
							}
						}
						GridEXRow[] rows2 = grdProductCombinations.GetRows();
						foreach (GridEXRow gridEXRow2 in rows2)
						{
							if (gridEXRow2.IsChecked)
							{
								combinations2 = new Combinations();
								combinations2.CombinationID = Conversions.ToInteger(gridEXRow2.Cells[1].Value);
								list4.Add(combinations2);
							}
						}
					}
					size2 = null;
					combinations2 = null;
					objProductPrice.ProductItems = new List<ProductItem>();
					foreach (Model.Size item in list3)
					{
						foreach (Combinations item2 in list4)
						{
							ProductItem productItem = new ProductItem();
							productItem.ProductID = Conversions.ToInteger(GrdAllRecords.GetValue(0));
							productItem.SizeID = item.SizeID;
							productItem.CombinitionID = item2.CombinationID;
							objProductPrice.ProductItems.Add(productItem);
						}
					}
					ProductPrice productPrice = objProductPrice;
					productPrice.ProductID = Conversions.ToInteger(GrdAllRecords.GetValue(0));
					productPrice.ProductPriceID = Conversions.ToInteger(grdProductPrice.GetValue(0));
					productPrice.ProductItemID = Conversions.ToInteger(grdProductPrice.GetValue(1));
					productPrice.Price = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductPrice.Text.ToString(), string.Empty, TextCompare: false) == 0, 0, txtProductPrice.Text));
					productPrice.RRP = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtRRP.Text.ToString(), string.Empty, TextCompare: false) == 0, 0, txtRRP.Text));
					productPrice.StartDate = dtPriceStartDate.Value;
					productPrice.IsReadonly = "READONLY";
					productPrice.ProductCode = Conversions.ToString(GrdAllRecords.GetValue(2));
					productPrice.ActivityLog.ShopID = -1;
					productPrice.ActivityLog.ScreenTitle = "Product Price";
					productPrice.ActivityLog.LogGroup = "Configuration";
					productPrice.ActivityLog.Source = "Product Definition";
					productPrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					productPrice = null;
					return;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
					ProjectData.ClearProjectError();
					return;
				}
			case "Delete Product Price":
				try
				{
					objProductPrice = new ProductPrice();
					objProductPrice.ProductPriceID = Conversions.ToInteger(grdProductPrice.GetValue(0));
					objProductPrice.ProductItemID = Conversions.ToInteger(grdProductPrice.GetValue(1));
					return;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
					ProjectData.ClearProjectError();
					return;
				}
			case "ProductAssembly":
				try
				{
					objProductAssembly = new List<ProductAssembly>();
					DataTable dataTable = (DataTable)grdAssembly.DataSource;
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							ProductAssembly productAssembly = new ProductAssembly();
							productAssembly.ProductIDAssembly = txtAssemblyProduct.ProductItemID;
							productAssembly.Product = new Product();
							if (cmbConsumptionLevel.SelectedIndex == 0)
							{
								productAssembly.AssemblyConsumptionLevel = 1;
							}
							else
							{
								productAssembly.AssemblyConsumptionLevel = 2;
							}
							if (dataTable.Rows[num2].RowState == DataRowState.Added)
							{
								productAssembly.RowState = "Add";
								productAssembly.Product.ProductID = Conversions.ToInteger(dataTable.Rows[num2]["ProductItemID"]);
								productAssembly.Quantity = Conversions.ToDouble(dataTable.Rows[num2]["Qty"]);
							}
							else if (dataTable.Rows[num2].RowState == DataRowState.Deleted)
							{
								productAssembly.RowState = "Delete";
								int productID = Conversions.ToInteger(dataTable.Rows[num2]["ProductItemID", DataRowVersion.Original]);
								productAssembly.Product.ProductID = productID;
							}
							else if (dataTable.Rows[num2].RowState == DataRowState.Modified)
							{
								productAssembly.RowState = "Edit";
								productAssembly.Product.ProductID = Conversions.ToInteger(dataTable.Rows[num2]["ProductItemID"]);
								productAssembly.Quantity = Conversions.ToDouble(dataTable.Rows[num2]["Qty"]);
							}
							else if (dataTable.Rows[num2].RowState == DataRowState.Unchanged)
							{
								productAssembly.RowState = "NoChange";
							}
							objProductAssembly.Add(productAssembly);
							num2++;
							continue;
						}
						break;
					}
					return;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
					return;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, cmbOpeningShop.Name, TextCompare: false) == 0)
			{
				try
				{
					DataTable dataTable2 = new DataTable();
					DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
					mobjModel = new SupplierInvoice();
					SupplierInvoice supplierInvoice = mobjModel;
					supplierInvoice.shop_id = Conversions.ToInteger(cmbOpeningShop.SelectedValue);
					DateTime serverDateTime2 = CBOCollectionDAL.GetServerDateTime();
					supplierInvoice.transaction_time = Conversions.ToDate(serverDateTime.ToString("hh:mm:ss tt"));
					supplierInvoice.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(Conversions.ToDouble(cmbOpeningShop.SelectedValue)));
					supplierInvoice.Supp_Account_id = 0;
					supplierInvoice.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(Conversions.ToDouble(cmbOpeningShop.SelectedValue), global::Utility.Utility.EnumTransactionType.Purchase));
					supplierInvoice.invoice_no = "Opn" + Conversions.ToString(supplierInvoice.batch_no);
					supplierInvoice.invoice_date = serverDateTime;
					supplierInvoice.prev_invoice_date = supplierInvoice.invoice_date;
					supplierInvoice.shop_id = Conversions.ToInteger(cmbOpeningShop.SelectedValue);
					supplierInvoice.supplier_id = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("OpeningStockSupplier"));
					supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Cash.ToString();
					supplierInvoice.due_date = supplierInvoice.invoice_date;
					supplierInvoice.bill_no = string.Empty;
					supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					supplierInvoice.bill_date = supplierInvoice.invoice_date;
					supplierInvoice.adjustment_amount = 0.0;
					supplierInvoice.po_id = 0;
					supplierInvoice.sales_tax = 0.0;
					supplierInvoice.GRN_Comment = string.Empty;
					supplierInvoice.LoadingExp = 0.0;
					supplierInvoice.FreightExp = 0.0;
					supplierInvoice.OtherExp = 0.0;
					supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
					decimal num5 = 0m;
					DataTable dataTable3 = (DataTable)grdOpeningStock.DataSource;
					int num6 = dataTable3.Rows.Count - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						supplierInvoice.ProInv = new ProductionInventory();
						supplierInvoice.ProInv.transaction_date = mobjModel.invoice_date;
						supplierInvoice.ProInv.shop_id = Conversions.ToInteger(cmbOpeningShop.SelectedValue);
						supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num7][0]));
						if (Conversion.Val(dataTable3.Rows[num7][7].ToString()) > 0.0)
						{
							supplierInvoice.ProInv.transfer_quantity = Conversion.Val(dataTable3.Rows[num7][8].ToString()) * Conversion.Val(dataTable3.Rows[num7][7].ToString());
						}
						else
						{
							supplierInvoice.ProInv.transfer_quantity = Conversion.Val(dataTable3.Rows[num7][8].ToString());
						}
						supplierInvoice.ProInv.comments = string.Empty;
						supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
						supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
						decimal num9 = 0m;
						if (Conversions.ToDouble(txtSalesTax.Text) > 0.0)
						{
							if (optSTatRetailPrice.Checked)
							{
								num9 = new decimal(Conversions.ToDouble(txtPrice.Text) - Conversions.ToDouble(txtPrice.Text) / (1.0 + Conversions.ToDouble(txtSalesTax.Text) / 100.0));
								num5 = new decimal(Convert.ToDouble(num5) + Convert.ToDouble(num9) * supplierInvoice.ProInv.transfer_quantity);
							}
							else if (optSTatPurchasePrice.Checked)
							{
								num9 = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num7][5])) * Conversions.ToDouble(txtSalesTax.Text) / 100.0);
								num5 = new decimal(Convert.ToDouble(num5) + Convert.ToDouble(num9) * supplierInvoice.ProInv.transfer_quantity);
							}
						}
						if (Conversion.Val(dataTable3.Rows[num7][7].ToString()) > 0.0)
						{
							supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num7][5])) * Conversion.Val(dataTable3.Rows[num7][7].ToString()), global::Utility.Utility.gintAmountRound);
						}
						else
						{
							supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num7][5])), global::Utility.Utility.gintAmountRound);
						}
						supplierInvoice.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num7][5])) + Convert.ToDouble(num9), global::Utility.Utility.gintAmountRound);
						supplierInvoice.ProInv.Product_Discount_amount = 0.0;
						supplierInvoice.ProInv.Sale_Tax_Amount = Conversions.ToDouble(Interaction.IIf(Conversion.Val(txtPurConFactor.Text) > 0.0, Convert.ToDouble(num9) * Conversion.Val(txtPurConFactor.Text), num9));
						supplierInvoice.ProInv.product_ref_no = Conversions.ToString(0);
						supplierInvoice.ProInv.Product_distcount = 0.0;
						supplierInvoice.ProInv.Product_Sampling = 0.0;
						supplierInvoice.ProInv.Product_scheme = 0.0;
						supplierInvoice.ProInv.Purchase_qty = Conversion.Val(dataTable3.Rows[num7][8].ToString());
						supplierInvoice.ProInv.Purchase_Unit = Conversions.ToString(ddlPurConUnit.SelectedValue);
						supplierInvoice.ProInv.Purchase_factor = Conversions.ToDouble(Interaction.IIf(Conversion.Val(txtPurConFactor.Text) > 0.0, Conversion.Val(txtPurConFactor.Text), 1));
						supplierInvoice.ProInv.Sale_Tax = Conversions.ToDouble(txtSalesTax.Text);
						if (optSTatRetailPrice.Checked)
						{
							supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
						}
						else
						{
							supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
						}
						supplierInvoice.ProInv.price = Conversions.ToDouble(dataTable3.Rows[num7][6]);
						supplierInvoice.ProInv.N_Rate = Conversions.ToDouble(dataTable3.Rows[num7][5]);
						supplierInvoice.ProInv.pro_Weight = 0;
						supplierInvoice.ProInv.RowState = "New";
						supplierInvoice.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod(mPKId));
						supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
						num7++;
					}
					supplierInvoice.invoice_amount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdOpeningStock.GetTotalRow().Cells[9].Text, Interaction.IIf(Conversion.Val(txtPurConFactor.Text) > 0.0, Conversion.Val(txtPurConFactor.Text), 1)), num5));
					supplierInvoice.total_amount = supplierInvoice.invoice_amount;
					supplierInvoice.User = ModUtlVariables.gObjUserInfo;
					supplierInvoice.ActivityLog.ShopID = Conversions.ToInteger(cmbOpeningShop.SelectedValue);
					supplierInvoice.ActivityLog.ScreenTitle = Text;
					supplierInvoice.ActivityLog.LogGroup = "Purchase";
					supplierInvoice.ActivityLog.Source = "Product Definition";
					supplierInvoice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					supplierInvoice = null;
					return;
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "AlternateBarcode", TextCompare: false) == 0)
			{
				try
				{
					if (!AlternateBarcodesRadioButton.Checked)
					{
						int productItemID = new ProductDAL().Get_ProductITem(mPKId);
						lstObjAlternateBarcode = new List<AlternateBarcode>();
						strAlternateBarcodeIds = "";
						GridEXRow[] rows3 = grdAlternateBarcode.GetRows();
						foreach (GridEXRow gridEXRow3 in rows3)
						{
							AlternateBarcode alternateBarcode = new AlternateBarcode();
							alternateBarcode.AlternateBarcodeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow3.Cells[3].Value.ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(gridEXRow3.Cells[3].Value))));
							if (alternateBarcode.AlternateBarcodeID != 0)
							{
								strAlternateBarcodeIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAlternateBarcodeIds.ToString(), "", TextCompare: false) == 0, "", strAlternateBarcodeIds + ","), alternateBarcode.AlternateBarcodeID));
							}
							alternateBarcode.AlternateBarcodeValue = gridEXRow3.Cells[0].Value.ToString().Replace("'", "''");
							alternateBarcode.ProductItemID = productItemID;
							alternateBarcode.QTY = Convert.ToDouble(gridEXRow3.Cells[1].Value.ToString().Replace(",", ""));
							alternateBarcode.Unit = gridEXRow3.Cells[4].Value.ToString().Replace("'", "''");
							alternateBarcode.AlternateBarcodePrice = new AlternateBarcodePrice();
							alternateBarcode.AlternateBarcodePrice.Price = Convert.ToDouble(gridEXRow3.Cells[2].Value.ToString().Replace(",", ""));
							alternateBarcode.AlternateBarcodePrice.StartDate = Conversions.ToDate(dtpStartDateAlternateBarcode.Value.ToString("dd-MMM-yyyy"));
							alternateBarcode.AlternateBarcodePrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							alternateBarcode.AlternateBarcodePrice.ActivityLog.LogGroup = "Alternate Barcode Price";
							alternateBarcode.AlternateBarcodePrice.ActivityLog.ScreenTitle = Text;
							alternateBarcode.AlternateBarcodePrice.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							alternateBarcode.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							alternateBarcode.ActivityLog.LogGroup = "Alternate Barcode";
							alternateBarcode.ActivityLog.ScreenTitle = Text;
							alternateBarcode.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							lstObjAlternateBarcode.Add(alternateBarcode);
						}
						return;
					}
					lstProductItems = new List<ProductItem>();
					DataTable dataTable4 = (DataTable)grdAlternateBarcode.DataSource;
					DataTable changes3 = dataTable4.GetChanges(DataRowState.Modified);
					if ((changes3 == null || changes3.Rows.Count == 0) && 0 == 0)
					{
						return;
					}
					foreach (DataRow row5 in changes3.Rows)
					{
						ProductItem productItem2 = new ProductItem();
						productItem2.ProductItemID = Conversions.ToInteger(row5["Product Item ID"]);
						productItem2.CustomerSKUCode = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5["Customer SKU Code"])), string.Empty, RuntimeHelpers.GetObjectValue(row5["Customer SKU Code"])));
						productItem2.CustomerSKUCode = productItem2.CustomerSKUCode.Replace("'", "''");
						productItem2.CustomerSKUCode2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 2"])), string.Empty, RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 2"])));
						productItem2.CustomerSKUCode2 = productItem2.CustomerSKUCode2.Replace("'", "''");
						productItem2.CustomerSKUCode3 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 3"])), string.Empty, RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 3"])));
						productItem2.CustomerSKUCode3 = productItem2.CustomerSKUCode3.Replace("'", "''");
						productItem2.CustomerSKUCode4 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 4"])), string.Empty, RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 4"])));
						productItem2.CustomerSKUCode4 = productItem2.CustomerSKUCode4.Replace("'", "''");
						productItem2.CustomerSKUCode5 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 5"])), string.Empty, RuntimeHelpers.GetObjectValue(row5["Customer SKU Code 5"])));
						productItem2.CustomerSKUCode5 = productItem2.CustomerSKUCode5.Replace("'", "''");
						lstProductItems.Add(productItem2);
					}
					return;
				}
				catch (Exception ex11)
				{
					ProjectData.SetProjectError(ex11);
					Exception ex12 = ex11;
					ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Promotion", TextCompare: false) != 0)
			{
				return;
			}
			try
			{
				ObjPromotion = new ProductPromotion();
				int productItemID2;
				if (((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Select("[Product code]='" + GrdAllRecords.GetValue(2).ToString() + "'").Length > 0)
				{
					productItemID2 = Conversions.ToInteger(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Select("[Product code]='" + GrdAllRecords.GetValue(2).ToString() + "'")[0][1]);
				}
				else
				{
					string strSql = "Select * from tblProductItem where Product_ID = " + Conversions.ToString(mPKId) + " ";
					DataTable dataTable5 = new DALReports().GetDataTable(strSql);
					productItemID2 = Conversions.ToInteger(dataTable5.Select("[Product_ID]='" + Conversions.ToString(mPKId) + "'")[0][0]);
				}
				ObjPromotion.productItemID = productItemID2;
				ObjPromotion.startDate = Conversions.ToDate(dtpStartDate.Text);
				ObjPromotion.EndDate = Conversions.ToDate(dtpEndDate.Text);
				ObjPromotion.PromotionMessage = txtPromotionMessage.Text;
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabProduct.SelectedIndex == 0)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New))
						{
							DialogResult dialogResult = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult == DialogResult.Yes)
							{
								Cursor = Cursors.WaitCursor;
								if (new ProductDAL().Add(objProduct))
								{
									if (!Directory.Exists(Application.StartupPath + "\\images\\Products"))
									{
										Directory.CreateDirectory(Application.StartupPath + "\\images\\Products");
									}
									if (strImageFileName.Trim().Length > 0)
									{
										string text = UiCtrlProductCode1.txtProductCode.Text + Path.GetExtension(strImageFileName);
										CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Products\\" + text);
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Refresh Product Collection"), "True", TextCompare: false) == 0)
									{
										ModUtlGlobalFunctions.AddProductListToHashTable();
										ModUtlGlobalFunctions.AddSKUListToHashTable();
									}
									GetAllRecords();
									ApplyGridSettings("AllProducts");
									int num = GrdAllRecords.RowCount - 1;
									int num2 = 0;
									while (true)
									{
										int num3 = num2;
										int num4 = num;
										if (num3 > num4)
										{
											break;
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetRow(num2).Cells[0].Value, objProduct.ProductID, TextCompare: false))
										{
											GrdAllRecords.Row = num2;
											break;
										}
										num2++;
									}
									GrdAllRecords_SelectionChanged(null, null);
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
								}
								Cursor = Cursors.Arrow;
							}
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
							txtName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								throw ex2;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
							UiCtrlProductCode1.Focus();
						}
						ProjectData.ClearProjectError();
					}
					finally
					{
						Cursor = Cursors.Arrow;
					}
				}
				else if (TabProduct.SelectedIndex == 1)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New, "BackEndSavePriceValidation"))
						{
							DialogResult dialogResult2 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult2 == DialogResult.Yes)
							{
								Cursor = Cursors.WaitCursor;
								objProductPrice.Action = "Save";
								if (new ProductDAL().ModifyPrice(objProductPrice))
								{
									GetAllRecords("ProductPrice");
									ApplyGridSettings("ProductPrice");
									ReSetControls();
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
								}
								Cursor = Cursors.Arrow;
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
					finally
					{
						Cursor = Cursors.Arrow;
					}
				}
				else if (TabProduct.SelectedIndex == 3)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New))
						{
							DialogResult dialogResult3 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult3 == DialogResult.Yes && new ProductDAL().SaveAssembly(objProductAssembly))
							{
								ProductDAL productDAL = new ProductDAL();
								DataTable assembly = productDAL.GetAssembly(txtAssemblyProduct.ProductItemID);
								if (assembly.Rows.Count > 0)
								{
									int assemblyConsumptionLevel = productDAL.GetAssemblyConsumptionLevel(txtAssemblyProduct.ProductItemID);
									cmbConsumptionLevel.SelectedIndex = assemblyConsumptionLevel - 1;
									DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
									foreach (DataRow row in assembly.Rows)
									{
										DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select product_price from tblDefProductPrice where end_date is Null and product_item_id = ", row["ProductItemID"]), " ")));
										DataRow dataRow3 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select Avg_Cost_Price from tblproductitem where  product_item_id = ", row["ProductItemID"]), " ")));
										if (dataRow2 != null)
										{
											row["Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
											row["Net Retail Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Qty"], dataRow2[0]);
										}
										if (dataRow3 != null)
										{
											row["Cost Price"] = RuntimeHelpers.GetObjectValue(dataRow3[0]);
											row["Net Cost Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Qty"], dataRow3[0]);
										}
										row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
									}
									grdAssembly.DataSource = assembly;
									grdAssembly.RetrieveStructure();
									ApplyGridSettings("Assembly");
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
									assembly.AcceptChanges();
								}
								else
								{
									ApplySecurity(global::Utility.Utility.EnumDataMode.New);
								}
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
				else if (TabProduct.SelectedIndex == 4)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New))
						{
							DialogResult dialogResult4 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult4 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult4 == DialogResult.Yes && new GRNDAL().Add(mobjModel))
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
							}
						}
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
				}
				else if (TabProduct.SelectedIndex == 7)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New, "BackEndSavePriceValidation"))
						{
							DialogResult dialogResult5 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult5 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult5 == DialogResult.Yes)
							{
								Cursor = Cursors.WaitCursor;
								string text2 = new ProductDAL().ModifyAlternatebarcodeAndPrice(lstObjAlternateBarcode, strDeletedAlternateBarcodeIds);
								ReSetControls();
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
								ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.Trim(), "", TextCompare: false) == 0, "", " " + ModUtlGlobalFunctions.GetMessageString("gMsgRecordCodeAlreadyExists") + text2))));
								Cursor = Cursors.Arrow;
							}
						}
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					finally
					{
						Cursor = Cursors.Arrow;
					}
				}
				else if (TabProduct.SelectedIndex == 6)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New))
						{
							DialogResult dialogResult6 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult6 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult6 == DialogResult.Yes)
							{
								DataTable dt = (DataTable)grdPromotion.DataSource;
								if (new ProductDAL().SavePromotion(ObjPromotion, dt))
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
									ProductDAL productDAL2 = new ProductDAL();
									grdPromotion.DataSource = null;
									int productItemID;
									if (((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Select("[Product code]='" + GrdAllRecords.GetValue(2).ToString() + "'").Length > 0)
									{
										productItemID = Conversions.ToInteger(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Select("[Product code]='" + GrdAllRecords.GetValue(2).ToString() + "'")[0][1]);
									}
									else
									{
										string strSql = "Select * from tblProductItem where Product_ID = " + Conversions.ToString(mPKId) + " ";
										DataTable dataTable = new DALReports().GetDataTable(strSql);
										productItemID = Conversions.ToInteger(dataTable.Select("[Product_ID]='" + Conversions.ToString(mPKId) + "'")[0][0]);
									}
									DataTable promotedProducts = productDAL2.GetPromotedProducts(productItemID);
									if (promotedProducts.Rows.Count > 0)
									{
										promotedProducts.Columns.Remove("PromotionMessage");
										promotedProducts.Columns.Remove("ToDate");
										promotedProducts.Columns.Remove("FromDate");
										grdPromotion.DataSource = promotedProducts;
										grdPromotion.RetrieveStructure();
										ApplyGridSettings("Promotion");
										grdPromotion.RetrieveStructure();
										ApplyGridSettings("Promotion");
										ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
										promotedProducts.AcceptChanges();
									}
									else
									{
										ApplySecurity(global::Utility.Utility.EnumDataMode.New);
									}
								}
							}
						}
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
						ProjectData.ClearProjectError();
					}
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				throw ex14;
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabProduct.SelectedIndex == 0)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult == DialogResult.Yes)
							{
								Cursor = Cursors.WaitCursor;
								if (!Directory.Exists(Application.StartupPath + "\\images\\Products"))
								{
									Directory.CreateDirectory(Application.StartupPath + "\\images\\Products");
								}
								if (CheckDelePic && GrdAllRecords.GetValue(49) != null)
								{
									if (GrdAllRecords.GetValue(49).ToString().Trim()
										.Length > 0)
									{
										File.Delete(Application.StartupPath + "\\Images\\Products\\" + GrdAllRecords.GetValue(49).ToString());
										pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
										objProduct.ProductThumbnail = null;
										objProduct.ProductPic = null;
									}
									else
									{
										pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
										strImageFileName = "";
									}
								}
								if (new ProductDAL().Update(objProduct))
								{
									if (strImageFileName.Length > 0)
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Path.GetExtension(strImageFileName), "", TextCompare: false) != 0)
										{
											string text = UiCtrlProductCode1.txtProductCode.Text + Path.GetExtension(strImageFileName);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strImageFileName, Application.StartupPath + "\\images\\Products\\" + text, TextCompare: false) != 0)
											{
												CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Products\\" + text);
											}
										}
										strImageFileName = "";
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Refresh Product Collection"), "True", TextCompare: false) == 0)
									{
										ModUtlGlobalFunctions.AddProductListToHashTable();
										ModUtlGlobalFunctions.AddSKUListToHashTable();
									}
									int row = GrdAllRecords.Row;
									GetAllRecords();
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
									FetchProduct();
									try
									{
										int num = GrdAllRecords.RowCount - 1;
										int num2 = 0;
										while (true)
										{
											int num3 = num2;
											int num4 = num;
											if (num3 <= num4)
											{
												if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetRow(num2).Cells[0].Value, objProduct.ProductID, TextCompare: false))
												{
													GrdAllRecords.Row = num2;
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
										ProjectData.ClearProjectError();
									}
									GrdAllRecords_SelectionChanged(null, null);
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
								Cursor = Cursors.Arrow;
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
					finally
					{
						Cursor = Cursors.Arrow;
					}
				}
				else if (TabProduct.SelectedIndex == 1)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndSavePriceValidation"))
						{
							DialogResult dialogResult2 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult2 == DialogResult.Yes)
							{
								Cursor = Cursors.WaitCursor;
								objProductPrice.Action = "Update";
								if (new ProductDAL().ModifyPrice(objProductPrice))
								{
									GetAllRecords("ProductPrice");
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(1));
									short num5 = (short)(GrdAllRecords.RowCount - 1);
									short num6 = 0;
									while (true)
									{
										short num7 = num6;
										short num8 = num5;
										if (num7 > num8)
										{
											break;
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdProductPrice.GetRow(num6).Cells[0].Value, objProductPrice.ProductPriceID, TextCompare: false))
										{
											grdProductPrice.Row = num6;
											break;
										}
										num6 = (short)unchecked(num6 + 1);
									}
									grdProductPrice_SelectionChanged(null, null);
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
									txtProductPrice.Focus();
								}
								Cursor = Cursors.Arrow;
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
					finally
					{
						Cursor = Cursors.Arrow;
					}
				}
				else if (TabProduct.SelectedIndex == 3)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult3 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult3 == DialogResult.Yes && new ProductDAL().SaveAssembly(objProductAssembly))
							{
								ProductDAL productDAL = new ProductDAL();
								DataTable assembly = productDAL.GetAssembly(txtAssemblyProduct.ProductItemID);
								if (assembly.Rows.Count > 0)
								{
									int assemblyConsumptionLevel = productDAL.GetAssemblyConsumptionLevel(txtAssemblyProduct.ProductItemID);
									cmbConsumptionLevel.SelectedIndex = assemblyConsumptionLevel - 1;
									DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
									foreach (DataRow row2 in assembly.Rows)
									{
										DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select product_price from tblDefProductPrice where end_date is Null and product_item_id = ", row2["ProductItemID"]), " ")));
										DataRow dataRow3 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select Avg_Cost_Price from tblproductitem where  product_item_id = ", row2["ProductItemID"]), " ")));
										if (dataRow2 != null)
										{
											row2["Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
											row2["Net Retail Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["Qty"], dataRow2[0]);
										}
										if (dataRow3 != null)
										{
											row2["Cost Price"] = RuntimeHelpers.GetObjectValue(dataRow3[0]);
											row2["Net Cost Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["Qty"], dataRow3[0]);
										}
										row2["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
									}
									grdAssembly.DataSource = assembly;
									grdAssembly.RetrieveStructure();
									ApplyGridSettings("Assembly");
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
									assembly.AcceptChanges();
									dtAssembly = null;
									GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
								}
								else
								{
									ApplySecurity(global::Utility.Utility.EnumDataMode.New);
								}
							}
						}
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
				}
				else if (TabProduct.SelectedIndex == 7)
				{
					try
					{
						if (AlternateBarcodesRadioButton.Checked)
						{
							if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
							{
								DialogResult dialogResult4 = DialogResult.Yes;
								dialogResult4 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
								if (dialogResult4 == DialogResult.Yes && new CustomerSKUCodeDAL().UpdateCustomerSKUCode(lstProductItems))
								{
									GetAllRecords("AlternateBarcode");
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
									if (ModUtlVariables.gblnShowAfterUpdateMessages)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
									}
								}
							}
						}
						else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndSavePriceValidation"))
						{
							DialogResult dialogResult5 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult5 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult5 == DialogResult.Yes)
							{
								Cursor = Cursors.WaitCursor;
								string text2 = new ProductDAL().ModifyAlternatebarcodeAndPrice(lstObjAlternateBarcode, strDeletedAlternateBarcodeIds);
								GetAllRecords("AlternateBarcode");
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
								ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.Trim(), "", TextCompare: false) == 0, "", " " + ModUtlGlobalFunctions.GetMessageString("gMsgRecordCodeAlreadyExists") + " " + text2))));
								Cursor = Cursors.Arrow;
							}
						}
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					finally
					{
						Cursor = Cursors.Arrow;
					}
				}
				else if (TabProduct.SelectedIndex == 8)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Updating Product Attributes.....");
					FillModel("Product");
					if (dtProductAttributes.Rows.Count > 0)
					{
						if (!new ProductDAL().UpdateAttribute(objProduct))
						{
						}
					}
					else if (!new ProductDAL().InsertAttribute(objProduct))
					{
					}
					if (new ProductDAL().Update(objProduct))
					{
						GetAllRecords();
						try
						{
							int num9 = GrdAllRecords.RowCount - 1;
							int num10 = 0;
							while (true)
							{
								int num11 = num10;
								int num4 = num9;
								if (num11 <= num4)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetRow(num10).Cells[0].Value, objProduct.ProductID, TextCompare: false))
									{
										GrdAllRecords.Row = num10;
										break;
									}
									num10++;
									continue;
								}
								break;
							}
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							ProjectData.ClearProjectError();
						}
						GrdAllRecords_SelectionChanged(null, null);
						ModUtlGlobalFunctions.EndProgressBar();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				throw ex14;
			}
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("tessystemIntegration").ToUpper(), "TRUE", TextCompare: false) == 0 && !BackgroundWork_TesSystem.IsBusy)
				{
					BackgroundWork_TesSystem.RunWorkerAsync(objProduct.ProductID);
				}
			}
			catch (Exception ex15)
			{
				ProjectData.SetProjectError(ex15);
				Exception ex16 = ex15;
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
		checked
		{
			try
			{
				if ((TabProduct.SelectedIndex == 0) | (TabProduct.SelectedIndex == 5))
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
						{
							DialogResult dialogResult = DialogResult.Yes;
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
							if (dialogResult == DialogResult.Yes && new ProductDAL().Deleted(objProduct))
							{
								int row = GrdAllRecords.Row;
								ModUtlGlobalFunctions.AddProductListToHashTable();
								ModUtlGlobalFunctions.AddSKUListToHashTable();
								GrdAllRecords.SelectionChanged -= GrdAllRecords_SelectionChanged;
								GetAllRecords();
								ApplyGridSettings("AllProducts");
								btnSave_Click(btnNew, null);
								GrdAllRecords_SelectionChanged(null, null);
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
								txtProductPrice.Focus();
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
				else if (TabProduct.SelectedIndex == 1)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeletePriceValidation"))
					{
						DialogResult dialogResult2 = DialogResult.Yes;
						dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
						if (dialogResult2 == DialogResult.Yes)
						{
							objProductPrice.Action = "Delete";
							if (new ProductDAL().ModifyPrice(objProductPrice))
							{
								int num = grdProductPrice.Row;
								GetAllRecords("ProductPrice");
								ApplyGridSettings("ProductPrice");
								grdProductPrice_SelectionChanged(null, null);
								if (num > grdProductPrice.RowCount - 1)
								{
									num = grdProductPrice.RowCount - 1;
								}
								if (num >= 0)
								{
									grdProductPrice.Row = num;
								}
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
								txtProductPrice.Focus();
							}
						}
					}
				}
				else if (TabProduct.SelectedIndex == 3)
				{
					ProductDAL productDAL = new ProductDAL();
					if (!productDAL.CanChangeProductType(mPKId))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdTypeValidation"));
						return false;
					}
					DialogResult dialogResult3 = DialogResult.Yes;
					dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult3 == DialogResult.Yes)
					{
						ProductAssembly productAssembly = new ProductAssembly();
						productAssembly.ProductIDAssembly = mPKId;
						if (new ProductDAL().DeleteAssembly(productAssembly))
						{
							ReSetControls();
						}
					}
				}
				else if (TabProduct.SelectedIndex == 7)
				{
					DialogResult dialogResult4 = DialogResult.Yes;
					dialogResult4 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult4 == DialogResult.Yes && Conversions.ToBoolean(NewLateBinding.LateGet(new ProductDAL(), null, "DeleteAlternatebarcodeAndPrice", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0, mPKId, Condition)) }, null, null, null)))
					{
						GetAllRecords("AlternateBarcode");
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
						ReSetControls("AlternateBarcode");
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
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

	public void FillGrids()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void UpdateTotals(string strGridName)
	{
		checked
		{
			try
			{
				int num = 0;
				switch (strGridName)
				{
				case "grdSizes":
				{
					int num9 = grdSizes.RecordCount - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num5 = num9;
						if (num11 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdSizes.GetRow(num10).Cells[0].Value, true, TextCompare: false))
						{
							num++;
						}
						num10++;
					}
					lblSizesCount.Text = "[" + Conversions.ToString(num) + "/" + Conversions.ToString(grdSizes.RecordCount) + "]";
					break;
				}
				case "grdCombinations":
				{
					int num6 = grdCombinations.RecordCount - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdCombinations.GetRow(num7).Cells[0].Value, true, TextCompare: false))
						{
							num++;
						}
						num7++;
					}
					lblCombinationsCount.Text = "[" + Conversions.ToString(num) + "/" + Conversions.ToString(grdCombinations.RecordCount) + "]";
					break;
				}
				case "grdProductSizes":
				{
					int num12 = grdProductSizes.RecordCount - 1;
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						int num5 = num12;
						if (num14 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdProductSizes.GetRow(num13).Cells[0].Value, true, TextCompare: false))
						{
							num++;
						}
						num13++;
					}
					lblProductSizesCount.Text = "[" + Conversions.ToString(num) + "/" + Conversions.ToString(grdProductSizes.RecordCount) + "]";
					break;
				}
				case "grdProductCombinations":
				{
					int num2 = grdProductCombinations.RecordCount - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdProductCombinations.GetRow(num3).Cells[0].Value, true, TextCompare: false))
						{
							num++;
						}
						num3++;
					}
					lblProductCombinationsCount.Text = "[" + Conversions.ToString(num) + "/" + Conversions.ToString(grdProductCombinations.RecordCount) + "]";
					break;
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
	}

	private void frmDefProduct_Activated(object sender, EventArgs e)
	{
	}

	private void frmDefProduct_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefProduct_Load(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
			{
				ModUtlGlobalFunctions.ApplyRTL(this);
			}
			ApplyScreenCustomization();
			DiscRound = 2;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			btnSave_Click(btnCancel, null);
			btnDeletePict.Visible = false;
			if (chkUserPrice.Checked)
			{
				txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtPrice.Enabled = false;
				txtProductPrice.Enabled = false;
				dtOpeningDate.Enabled = false;
				txtWholeSalePrice.Enabled = false;
			}
			txtProductPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			bool result = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
			{
				TabProduct.TabPages.Remove(TabPgBarcodeLabels);
				TabProduct.TabPages.Remove(TabPgAssembly);
			}
			string left2 = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, systemConfigurationValue, TextCompare: false) != 0)
			{
				TabProduct.TabPages.Remove(TabAdditionalAttributes);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				LinkVendorCost.Visible = true;
				grpVendorCost.Visible = true;
			}
			else
			{
				LinkVendorCost.Visible = false;
				grpVendorCost.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString(), "", TextCompare: false) == 0, "FALSE", global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString().ToUpper()), "FALSE", TextCompare: false))
			{
				Label10.Visible = false;
				txtHSCode.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RRP_Steve").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkRRP.Visible = true;
			}
			else
			{
				chkRRP.Visible = false;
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

	private void frmDefProduct_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				txtName.Focus();
				if (btnSave.Enabled)
				{
					Save();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				txtName.Focus();
				if (btnUpdate.Enabled)
				{
					Update();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					mblnClearProductCodeOnNewMode = true;
					ReSetControls();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					GrdAllRecords_SelectionChanged(null, null);
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Product Definition");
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
			if (e.KeyCode == Keys.F4)
			{
				UiCtrlProductCode1.ApplyLineItemFilter = false;
			}
			else
			{
				UiCtrlProductCode1.ApplyLineItemFilter = true;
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

	private void frmDefProduct_Deselecting(object sender, TabControlCancelEventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				if (TabProduct.SelectedIndex == 5)
				{
					TabProduct.SelectedIndex = 0;
				}
				mblnClearProductCodeOnNewMode = true;
				ReSetControls();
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
				if (TabProduct.SelectedIndex == 0)
				{
					GrdAllRecords_SelectionChanged(null, null);
				}
				else if (TabProduct.SelectedIndex == 1)
				{
					grdProductPrice_SelectionChanged(null, null);
					txtProductPrice.Focus();
				}
				else if (TabProduct.SelectedIndex == 5)
				{
					GrdAllRecords_SelectionChanged(null, null);
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(5));
				}
				else if (TabProduct.SelectedIndex == 7)
				{
					GrdAllRecords_SelectionChanged(null, null);
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				button.Enabled = false;
				Close();
				return;
			}
			if (chkUserPrice.Checked)
			{
				txtPrice.Enabled = false;
				dtOpeningDate.Enabled = false;
				txtWholeSalePrice.Enabled = false;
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
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			Button button = (Button)sender;
			if (TabProduct.SelectedIndex == 3)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAssembly.MoveFirst();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					grdAssembly.MovePrevious();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					grdAssembly.MoveNext();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAssembly.MoveLast();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
			{
				GrdAllRecords.MoveFirst();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
			{
				GrdAllRecords.MovePrevious();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
			{
				GrdAllRecords.MoveNext();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
			{
				GrdAllRecords.MoveLast();
			}
			if (TabProduct.SelectedIndex == 0)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(TabPgProduct, 0, cancel: false, TabControlAction.Selecting));
			}
			else if (TabProduct.SelectedIndex == 1)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(TabPgProductPrice, 1, cancel: false, TabControlAction.Selecting));
				txtProductPrice.Focus();
			}
			else if (TabProduct.SelectedIndex == 2)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(TabPgBarcodeLabels, 2, cancel: false, TabControlAction.Selecting));
			}
			else if (TabProduct.SelectedIndex == 4)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(tabpgOpeningStock, 4, cancel: false, TabControlAction.Selecting));
			}
			else if (TabProduct.SelectedIndex == 6)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(TabPgPromotion, 6, cancel: false, TabControlAction.Selecting));
			}
			else if (TabProduct.SelectedIndex == 7)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(TabPgAlternateBarcode, 7, cancel: false, TabControlAction.Selecting));
			}
			else if (TabProduct.SelectedIndex == 8)
			{
				TabProduct_Selecting(TabProduct, new TabControlCancelEventArgs(TabPgProduct, 8, cancel: false, TabControlAction.Selecting));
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

	private void ddlCategory_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 0;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlCategory.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddCategory, null);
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

	private void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			FillCombos("Category");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GrdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			int lErl = default(int);
			try
			{
				if (GrdAllRecords.RecordCount == 0)
				{
					ReSetControls();
					lblProductIndex.Text = "Product 0 of 0";
					if (grdSizes.DataSource != null)
					{
						UpdateTotals("grdSizes");
					}
					if (grdCombinations.DataSource != null)
					{
						UpdateTotals("grdCombinations");
					}
					return;
				}
				if (GrdAllRecords.GetRow().RowType == RowType.FilterRow && GrdAllRecords.RecordCount > 0)
				{
					GrdAllRecords.Row = 0;
				}
				mPKId = Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString());
				double averageCost = new ProductDAL().GetAverageCost(mPKId);
				if ((TabProduct.SelectedIndex == 0) | (TabProduct.SelectedIndex == 5))
				{
					lblProductInfo3.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					lblProductInfo3.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					UiCtrlProductCode1.txtProductCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(2).ToString()), "", GrdAllRecords.GetValue(2).ToString()));
					UiCtrlProductCode1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(2).ToString()), "", GrdAllRecords.GetValue(2).ToString()));
					txtName.Text = "" + GrdAllRecords.GetValue(3).ToString();
					txtVendorCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(40).ToString()), "", GrdAllRecords.GetValue(40).ToString()));
					txtHSCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(62).ToString()), "", GrdAllRecords.GetValue(62).ToString()));
					try
					{
						if (GrdAllRecords.GetValue(49) != null)
						{
							if (GrdAllRecords.GetValue(49).ToString().Trim()
								.Length > 0)
							{
								pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\Products\\" + GrdAllRecords.GetValue(49).ToString();
								strImageFileName = Application.StartupPath + "\\images\\Products\\" + GrdAllRecords.GetValue(49).ToString();
							}
							else
							{
								pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
								strImageFileName = "";
							}
						}
					}
					catch (FileNotFoundException ex)
					{
						ProjectData.SetProjectError(ex, lErl);
						FileNotFoundException ex2 = ex;
						pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
						strImageFileName = "";
						ProjectData.ClearProjectError();
					}
					ddlCategory.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(4).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(4).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(4).ToString()));
					ddlSubCategory.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(6).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(6).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(6).ToString()));
					ddlProductGroup.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(12).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(12).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(12).ToString()));
					ddlProductVariable1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(14).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(14).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(14).ToString()));
					ddlProductVariable2.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(32).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(32).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(32).ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(54).ToString(), "", TextCompare: false) != 0)
					{
						ddlSaleTaxCode.SelectedIndex = ddlSaleTaxCode.FindStringExact(GrdAllRecords.GetValue(54).ToString());
					}
					else
					{
						ddlSaleTaxCode.SelectedValue = 0;
					}
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ddlSaleTaxCode.SelectedValue, 2, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ddlSaleTaxCode.SelectedValue, 3, TextCompare: false))))
					{
						txtVAT.ReadOnly = true;
					}
					else
					{
						txtVAT.ReadOnly = false;
					}
					ddlCalSeason.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(10).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(10).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(10).ToString()));
					ddlProductVariable4.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(8).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(8).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(8).ToString()));
					ddlProductVariable5.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(34).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(34).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(34).ToString()));
					ddlProductVariable3.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(22).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(22).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(22).ToString()));
					ddlAcquireType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(28).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(28).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(28).ToString()));
					ddlPurchaseType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(26).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(26).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(26).ToString()));
					ddlSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(30).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(30).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(30).ToString()));
					ddlManufacturer.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(24).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(24).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(24).ToString()));
					if (!Information.IsDBNull(GrdAllRecords.GetValue(19).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "", TextCompare: false) == 0))
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "Basic", TextCompare: false) == 0))
						{
							optBasic.Checked = true;
							ProductType = "B";
						}
						else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "2", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "Assembly", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString(), "Designed", TextCompare: false) == 0))
						{
							optDesigned.Checked = true;
							ProductType = "A";
						}
					}
					if (ddlPurConUnit.SelectedIndex > 0)
					{
						ddlPurConUnit.SelectedIndex = 0;
					}
					ddlPurConUnit.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(41).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(41).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(41).ToString()));
					if (Information.IsDBNull(GrdAllRecords.GetValue(43).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(43).ToString(), "", TextCompare: false) == 0))
					{
						txtPurConFactor.Text = Conversions.ToString(0);
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Rounding_Factor"), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Rounding_Factor"), "0", TextCompare: false) == 0))
					{
						txtPurConFactor.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(GrdAllRecords.GetValue(43).ToString()), 0));
					}
					else
					{
						TextBox textBox = txtPurConFactor;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(43)),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments = array;
						bool[] array2 = new bool[2] { false, true };
						object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						textBox.Text = Conversions.ToString(obj);
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(16).ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(16).ToString(), string.Empty, TextCompare: false) == 0))
					{
						txtNoPieces.Text = "";
					}
					else
					{
						txtNoPieces.Text = Conversions.ToString(Convert.ToDouble(GrdAllRecords.GetValue(16).ToString()));
					}
					if (!Information.IsDBNull(GrdAllRecords.GetValue(44).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(44).ToString(), "", TextCompare: false) == 0))
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(44).ToString(), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(44).ToString(), "True", TextCompare: false) == 0))
						{
							optSTatRetailPrice.Checked = true;
						}
						else
						{
							optSTatPurchasePrice.Checked = true;
						}
					}
					if (Information.IsDBNull(GrdAllRecords.GetValue(45).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(45).ToString(), "", TextCompare: false) == 0))
					{
						txtSalesTax.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					else
					{
						txtSalesTax.Text = Strings.Format(Math.Round(Conversion.Val(GrdAllRecords.GetValue(45).ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					if (!Information.IsDBNull(GrdAllRecords.GetValue(48).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(48).ToString(), "", TextCompare: false) == 0))
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(48).ToString(), "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(48).ToString(), "Percentage", TextCompare: false) == 0))
						{
							optVATPercentage.Checked = true;
						}
						else
						{
							optVATValue.Checked = true;
						}
					}
					if (Information.IsDBNull(GrdAllRecords.GetValue(47).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(47).ToString(), "", TextCompare: false) == 0))
					{
						txtVAT.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					else if (optVATPercentage.Checked)
					{
						if (Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint") + "") > 0.0)
						{
							optVATPercentage_CheckedChanged(optVATPercentage, null);
						}
						txtVAT.Text = Strings.Format(Math.Round(Conversion.Val(GrdAllRecords.GetValue(47).ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					else
					{
						txtVAT.Text = Strings.Format(Math.Round(Conversion.Val(GrdAllRecords.GetValue(47).ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					optFixedCost.Checked = true;
					if (Information.IsDBNull(GrdAllRecords.GetValue(21).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(21).ToString(), "", TextCompare: false) == 0))
					{
						txtAvgCost.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					else if (Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint") + "") > 0.0)
					{
						txtAvgCost.Text = Strings.Format(Math.Round(averageCost, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					else
					{
						txtAvgCost.Text = Conversions.ToString(Math.Round(Conversion.Val(averageCost), 0));
					}
					if (Information.IsDBNull(GrdAllRecords.GetValue(66).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(66).ToString(), "", TextCompare: false) == 0))
					{
						txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					else
					{
						txtWholeSalePrice.Text = Strings.Format(Math.Round(Conversion.Val(GrdAllRecords.GetValue(66).ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					dtOpeningDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					DataTable productPrice_Latest = new ProductDAL().GetProductPrice_Latest(mPKId);
					if (!blnAssortmentEnabled)
					{
						if (productPrice_Latest != null)
						{
							if (productPrice_Latest.Rows.Count > 0)
							{
								TextBox textBox2 = txtPrice;
								Type typeFromHandle2 = typeof(Math);
								object[] array = new object[2];
								object[] array3 = array;
								DataRow dataRow = productPrice_Latest.Rows[0];
								DataRow dataRow2 = dataRow;
								string columnName = "product_price";
								array3[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
								array[1] = global::Utility.Utility.gintAmountRound;
								object[] array4 = array;
								object[] arguments2 = array4;
								bool[] array2 = new bool[2] { true, true };
								object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
								if (array2[0])
								{
									dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
								}
								if (array2[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
								}
								textBox2.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj2), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
								TextBox textBox3 = txtWholeSalePrice;
								Type typeFromHandle3 = typeof(Math);
								array = new object[2];
								object[] array5 = array;
								dataRow = productPrice_Latest.Rows[0];
								DataRow dataRow3 = dataRow;
								columnName = "WholeSalePrice";
								array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
								array[1] = global::Utility.Utility.gintAmountRound;
								array4 = array;
								object[] arguments3 = array4;
								array2 = new bool[2] { true, true };
								object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array2);
								if (array2[0])
								{
									dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
								}
								if (array2[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
								}
								textBox3.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj3), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToDate(productPrice_Latest.Rows[0]["start_date"]).ToString("dd/MM/yyyy"), "01/01/0001", TextCompare: false) != 0)
								{
									dtOpeningDate.Value = Conversions.ToDate(productPrice_Latest.Rows[0]["start_date"]);
								}
								else
								{
									dtOpeningDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
								}
							}
							else
							{
								txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
								txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
							}
						}
						else
						{
							txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
							txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						}
						string reOrderLevels = new ProductDAL().GetReOrderLevels(mPKId);
						if (reOrderLevels.ToString().Length != 0)
						{
							string[] array6 = reOrderLevels.Split(',');
							txtMinimum.Text = Strings.Format(Math.Round(new decimal(Conversions.ToInteger(array6[0])), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
							txtOptimal.Text = Strings.Format(Math.Round(new decimal(Conversions.ToInteger(array6[1])), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
							txtMaximum.Text = Strings.Format(Math.Round(new decimal(Conversions.ToInteger(array6[2])), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
						}
						else
						{
							txtMinimum.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
							txtOptimal.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
							txtMaximum.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
						}
					}
					else if (productPrice_Latest != null)
					{
						if (productPrice_Latest.Rows.Count > 0)
						{
							TextBox textBox4 = txtPrice;
							Type typeFromHandle4 = typeof(Math);
							object[] array = new object[2];
							object[] array7 = array;
							DataRow dataRow = productPrice_Latest.Rows[0];
							DataRow dataRow4 = dataRow;
							string columnName = "product_price";
							array7[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
							array[1] = global::Utility.Utility.gintAmountRound;
							object[] array4 = array;
							object[] arguments4 = array4;
							bool[] array2 = new bool[2] { true, true };
							object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array2);
							if (array2[0])
							{
								dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							textBox4.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj4), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
							TextBox textBox5 = txtWholeSalePrice;
							Type typeFromHandle5 = typeof(Math);
							array = new object[2];
							object[] array8 = array;
							dataRow = productPrice_Latest.Rows[0];
							DataRow dataRow5 = dataRow;
							columnName = "WholeSalePrice";
							array8[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
							array[1] = global::Utility.Utility.gintAmountRound;
							array4 = array;
							object[] arguments5 = array4;
							array2 = new bool[2] { true, true };
							object obj5 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array2);
							if (array2[0])
							{
								dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							textBox5.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj5), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						}
						else
						{
							txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
							txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						}
					}
					else
					{
						txtPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						txtWholeSalePrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					txtQty.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					txtProductPrice.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(20))))
					{
						chkActiveProduct.Checked = false;
					}
					else
					{
						chkActiveProduct.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(20).ToString());
					}
					dtCreationDate.Value = Conversions.ToDate(GrdAllRecords.GetValue(17).ToString());
					txtTechDetails.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(36))), "", GrdAllRecords.GetValue(36).ToString()));
					chkFloatingPrice.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(52))), false, Convert.ToString(GrdAllRecords.GetValue(52).ToString())));
					cmbCurrency.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(53))), 0, GrdAllRecords.GetValue(53).ToString()));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(51))))
					{
						chkSetDefault.Checked = false;
					}
					else
					{
						chkSetDefault.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(51).ToString());
					}
					chkSetDefaultSizeColor.Checked = false;
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(39))))
					{
						chkUserPrice.Checked = false;
					}
					else
					{
						chkUserPrice.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(39).ToString());
					}
					try
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(63))))
						{
							chkRFID.Checked = false;
						}
						else
						{
							chkRFID.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(63).ToString());
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3, lErl);
						Exception ex4 = ex3;
						chkRFID.Checked = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(64))))
						{
							chkWebItem.Checked = false;
						}
						else
						{
							chkWebItem.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(64).ToString());
						}
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5, lErl);
						Exception ex6 = ex5;
						chkWebItem.Checked = false;
						ProjectData.ClearProjectError();
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(46))))
					{
						chkNoBarcodePrint.Checked = false;
					}
					else
					{
						chkNoBarcodePrint.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(46).ToString());
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(65))))
					{
						ItemNotForDiscount.Checked = false;
					}
					else
					{
						ItemNotForDiscount.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(65).ToString());
					}
					txtInternalComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(59))), "", GrdAllRecords.GetValue(59).ToString()));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(60))))
					{
						chkAllowBelowCost.Checked = false;
					}
					else
					{
						chkAllowBelowCost.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(60).ToString());
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(61))))
					{
						chkPriceChangeAllow.Checked = false;
					}
					else
					{
						chkPriceChangeAllow.Checked = Conversions.ToBoolean(GrdAllRecords.GetValue(61).ToString());
					}
					if (grdSizes.DataSource != null)
					{
						DataTable dataTable = (DataTable)grdSizes.DataSource;
						DataTable productSizes = new ProductDAL().GetProductSizes(Conversions.ToInteger(GrdAllRecords.GetRow().Cells[0].Value));
						foreach (DataRow row in dataTable.Rows)
						{
							row["Selector"] = false;
						}
						foreach (DataRow row2 in productSizes.Rows)
						{
							foreach (DataRow row3 in dataTable.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3[1], row2["Size ID"], TextCompare: false))
								{
									row3["Selector"] = true;
								}
							}
						}
						dataTable.DefaultView.Sort = "Selector desc";
						dataTable.AcceptChanges();
						UpdateTotals(grdSizes.Name);
					}
					if (grdCombinations.DataSource != null)
					{
						DataTable dataTable2 = (DataTable)grdCombinations.DataSource;
						DataTable productCombinations = new ProductDAL().GetProductCombinations(Conversions.ToInteger(GrdAllRecords.GetRow().Cells[0].Value));
						foreach (DataRow row4 in dataTable2.Rows)
						{
							row4["Selector"] = false;
						}
						foreach (DataRow row5 in productCombinations.Rows)
						{
							foreach (DataRow row6 in dataTable2.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row6[1], row5["Combination ID"], TextCompare: false))
								{
									row6["Selector"] = true;
								}
							}
						}
						dataTable2.DefaultView.Sort = "Selector desc";
						dataTable2.AcceptChanges();
						UpdateTotals(grdCombinations.Name);
					}
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						txtAvgCost.Enabled = false;
						optFixedCost.Enabled = false;
						optPercentageCost.Enabled = false;
					}
					UiCtrlProductCode1.IsNewRecord = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
				}
				else if (TabProduct.SelectedIndex == 1)
				{
					lblProductInfo1.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					lblProductInfo1.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					Application.DoEvents();
					ProductDAL productDAL = new ProductDAL();
					DataTable dataTable3 = new DataTable();
					dataTable3 = productDAL.GetProductSizes(Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString()));
					grdProductSizes.DataSource = dataTable3;
					grdProductSizes.UnCheckAllRecords();
					grdProductSizes.RootTable.SortKeys.Clear();
					dataTable3 = null;
					grdProductSizes.RootTable.Columns[2].Selectable = false;
					grdProductSizes.TotalRow = InheritableBoolean.False;
					UpdateTotals(grdProductSizes.Name);
					DataTable dataTable4 = new DataTable();
					dataTable4 = productDAL.GetProductCombinations(Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString()));
					grdProductCombinations.DataSource = dataTable4;
					grdProductCombinations.RootTable.Columns[1].FormatString = "";
					grdProductCombinations.RootTable.Columns[1].Visible = false;
					grdProductCombinations.UnCheckAllRecords();
					dataTable4 = null;
					grdProductCombinations.RootTable.Columns[2].Selectable = false;
					grdProductCombinations.TotalRow = InheritableBoolean.False;
					UpdateTotals(grdProductCombinations.Name);
					grdProductCombinations.RootTable.SortKeys.Clear();
					DataTable dataTable5 = new DataTable();
					grdProductPrice.ClearStructure();
					dataTable5 = productDAL.GetProductPrices(Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString()));
					grdProductPrice.DataSource = dataTable5;
					grdProductPrice.RetrieveStructure();
					ApplyGridSettings("ProductPrice");
					if (grdProductPrice.RowCount == 0)
					{
						grdProductPrice_SelectionChanged(grdProductPrice, null);
					}
					dataTable5 = null;
					productDAL = null;
				}
				else if (TabProduct.SelectedIndex == 8)
				{
					lblProductInfoAttributes.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					lblProductInfoAttributes.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					ddlCategory1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(4).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(4).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(4).ToString()));
					ddlSubCategory1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(6).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(6).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(6).ToString()));
					ddlProductGroup1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(12).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(12).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(12).ToString()));
					ddlProductVariable11.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(14).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(14).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(14).ToString()));
					ddlProductVariable21.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(32).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(32).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(32).ToString()));
					ddlCalSeason1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(10).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(10).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(10).ToString()));
					ddlProductVariable41.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(8).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(8).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(8).ToString()));
					ddlProductVariable51.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(34).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(34).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(34).ToString()));
					ddlProductVariable31.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(22).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(22).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(22).ToString()));
					ddlAcquireType1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(28).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(28).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(28).ToString()));
					ddlPurchaseType1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(26).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(26).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(26).ToString()));
					ddlSupplier1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(30).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(30).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(30).ToString()));
					ddlManufacturer1.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(24).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(24).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(24).ToString()));
					string strSql = "select * from tblProductAttribute where productid = " + Conversions.ToString(mPKId) + "";
					dtProductAttributes = new DALReports().GetDataTable(strSql);
					if (dtProductAttributes.Rows.Count > 0)
					{
						ddlAttribute1.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute1ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute1ID"].ToString());
						ddlAttribute2.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute2ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute2ID"].ToString());
						ddlAttribute3.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute3ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute3ID"].ToString());
						ddlAttribute4.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute4ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute4ID"].ToString());
						ddlAttribute5.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute5ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute5ID"].ToString());
						ddlAttribute6.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute6ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute6ID"].ToString());
						ddlAttribute7.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute7ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute7ID"].ToString());
						ddlAttribute8.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute8ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute8ID"].ToString());
						ddlAttribute9.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute9ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute9ID"].ToString());
						ddlAttribute10.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute10ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute10ID"].ToString());
						ddlAttribute11.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute11ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute11ID"].ToString());
						ddlAttribute12.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute12ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute12ID"].ToString());
						ddlAttribute13.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute13ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute13ID"].ToString());
						ddlAttribute14.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute14ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute14ID"].ToString());
						ddlAttribute15.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute15ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute15ID"].ToString());
						ddlAttribute16.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute16ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute16ID"].ToString());
						ddlAttribute17.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute17ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute17ID"].ToString());
						ddlAttribute18.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute18ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute18ID"].ToString());
						ddlAttribute19.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute19ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute19ID"].ToString());
						ddlAttribute20.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute20ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute20ID"].ToString());
						ddlAttribute21.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute21ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute21ID"].ToString());
						ddlAttribute22.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute22ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute22ID"].ToString());
						ddlAttribute23.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute23ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute23ID"].ToString());
						ddlAttribute24.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute24ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute24ID"].ToString());
						ddlAttribute25.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute25ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute25ID"].ToString());
						ddlAttribute26.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute26ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute26ID"].ToString());
						ddlAttribute27.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute27ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute27ID"].ToString());
						ddlAttribute28.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute28ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute28ID"].ToString());
						ddlAttribute29.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute29ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute29ID"].ToString());
						ddlAttribute30.SelectedValue = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductAttributes.Rows[0]["Attribute30ID"])) ? "0" : dtProductAttributes.Rows[0]["Attribute30ID"].ToString());
					}
					else
					{
						ddlAttribute1.SelectedValue = 0;
						ddlAttribute2.SelectedValue = 0;
						ddlAttribute3.SelectedValue = 0;
						ddlAttribute4.SelectedValue = 0;
						ddlAttribute5.SelectedValue = 0;
						ddlAttribute6.SelectedValue = 0;
						ddlAttribute7.SelectedValue = 0;
						ddlAttribute8.SelectedValue = 0;
						ddlAttribute9.SelectedValue = 0;
						ddlAttribute10.SelectedValue = 0;
						ddlAttribute11.SelectedValue = 0;
						ddlAttribute12.SelectedValue = 0;
						ddlAttribute13.SelectedValue = 0;
						ddlAttribute14.SelectedValue = 0;
						ddlAttribute15.SelectedValue = 0;
						ddlAttribute16.SelectedValue = 0;
						ddlAttribute17.SelectedValue = 0;
						ddlAttribute18.SelectedValue = 0;
						ddlAttribute19.SelectedValue = 0;
						ddlAttribute20.SelectedValue = 0;
						ddlAttribute21.SelectedValue = 0;
						ddlAttribute22.SelectedValue = 0;
						ddlAttribute23.SelectedValue = 0;
						ddlAttribute24.SelectedValue = 0;
						ddlAttribute25.SelectedValue = 0;
						ddlAttribute26.SelectedValue = 0;
						ddlAttribute27.SelectedValue = 0;
						ddlAttribute28.SelectedValue = 0;
						ddlAttribute29.SelectedValue = 0;
						ddlAttribute30.SelectedValue = 0;
					}
					UiCtrlProductCode1.IsNewRecord = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
				}
				else if (TabProduct.SelectedIndex == 2)
				{
					lblProductInfo2.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					lblProductInfo2.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					Application.DoEvents();
					ProductDAL productDAL2 = new ProductDAL();
					DataTable dataTable6 = new DataTable();
					dataTable6 = productDAL2.GetProductSizes(Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString()));
					grdBarcodeSizes.DataSource = dataTable6;
					dataTable6 = null;
					grdBarcodeSizes.RootTable.Columns[2].Selectable = false;
					grdBarcodeSizes.TotalRow = InheritableBoolean.False;
					DataTable dataTable7 = new DataTable();
					dataTable7 = productDAL2.GetProductCombinations(Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString()));
					grdBarcodeCombinitions.DataSource = dataTable7;
					dataTable7 = null;
					grdBarcodeCombinitions.RootTable.Columns[2].Selectable = false;
					grdBarcodeCombinitions.TotalRow = InheritableBoolean.False;
					productDAL2 = null;
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly, Conversions.ToString(0));
				}
				else if (TabProduct.SelectedIndex == 4)
				{
					lblProductInfoOpeningStock.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					lblProductInfoOpeningStock.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					string strSql2 = "SELECT  tblProductItem.Product_Item_ID,    tblDefSizes.field_name AS [Size Name], tblDefSizes.field_code AS [Size Code], tblDefCombinitions.field_name AS [Color Name],  tblDefCombinitions.field_code AS [Color Code], avg_Cost_price as [Cost Price], Product_price as [Retail Price],tblDefProducts.Pur_Con_factor  FROM         tblProductItem INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id inner join tbldefproductPrice on tblProductItem.Product_Item_ID = tbldefproductprice.Product_item_id inner join tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE     (tblProductItem.Product_ID = " + Conversions.ToString(mPKId) + ") and tbldefProductPrice.end_date is null";
					DataTable dataTable8 = new DAL.DALReports().GetDataTable(strSql2);
					dataTable8.Columns.Add("Opening", typeof(double));
					dataTable8.Columns.Add("Opening Value", typeof(double), "[Cost Price] * Opening");
					grdOpeningStock.DataSource = dataTable8;
					grdOpeningStock.RetrieveStructure();
					ApplyGridSettings(grdOpeningStock.Name);
				}
				else if (TabProduct.SelectedIndex == 7)
				{
					if (AlternateBarcodesRadioButton.Checked)
					{
						lblProductInfo11.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
						lblProductInfo11.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
						Application.DoEvents();
						string text = "";
						text = " tblDefProducts.line_item_id IN (" + GrdAllRecords.GetValue(1).ToString() + ") AND tbldefproducts.Product_code= '" + GrdAllRecords.GetValue(2).ToString() + "' AND tbldefproducts.Item_name= '" + GrdAllRecords.GetValue(3).ToString() + "' AND tblDefProductPrice.end_date IS NULL ";
						DataTable sKUs = new CustomerSKUCodeDAL().GetSKUs(text);
						if (sKUs.Rows.Count > 0)
						{
							grdAlternateBarcode.DataSource = null;
							grdAlternateBarcode.DataSource = sKUs;
							grdAlternateBarcode.RetrieveStructure();
							ApplyGridSettings("AlternateBarcode");
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
						}
						sKUs = null;
					}
					else
					{
						lblProductInfo11.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
						lblProductInfo11.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
						Application.DoEvents();
						ProductDAL productDAL3 = new ProductDAL();
						DataTable dataTable9 = new DataTable();
						dataTable9 = productDAL3.GetProductAlternateBarcode(Conversions.ToInteger(GrdAllRecords.GetValue(0).ToString()));
						if (!dataTable9.Constraints.Contains("PK_ProductID"))
						{
							UniqueConstraint constraint = new UniqueConstraint("PK_ProductID", dataTable9.Columns[0], isPrimaryKey: true);
							dataTable9.Constraints.Add(constraint);
						}
						grdAlternateBarcode.DataSource = dataTable9;
						grdAlternateBarcode.RetrieveStructure();
						ApplyGridSettings("AlternateBarcode");
						dataTable9 = null;
						productDAL3 = null;
					}
				}
				else if (TabProduct.SelectedIndex == 8)
				{
					lblProductInfoAttributes.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					lblProductInfoAttributes.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					Application.DoEvents();
				}
				if (TabProduct.SelectedIndex == 3)
				{
					dtAssembly = null;
					txtAssemblyProduct.Text = GrdAllRecords.GetValue(2).ToString();
					lblProductInfoAssembly.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					lblProductInfoAssembly.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					ProductDAL productDAL4 = new ProductDAL();
					txtAssemblyProduct.LastKeyPressed = Keys.None;
					DataTable assembly = productDAL4.GetAssembly(txtAssemblyProduct.ProductItemID);
					if (assembly.Rows.Count > 0)
					{
						int assemblyConsumptionLevel = productDAL4.GetAssemblyConsumptionLevel(txtAssemblyProduct.ProductItemID);
						cmbConsumptionLevel.SelectedIndex = assemblyConsumptionLevel - 1;
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
						foreach (DataRow row7 in assembly.Rows)
						{
							DataRow dataRow13 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select product_price from tblDefProductPrice where end_date is Null and product_item_id = ", row7["ProductItemID"]), " ")));
							DataRow dataRow14 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select Avg_Cost_Price from tblproductitem where  product_item_id = ", row7["ProductItemID"]), " ")));
							if (dataRow13 != null)
							{
								row7["Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow13[0]);
								row7["Net Retail Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row7["Qty"], dataRow13[0]);
							}
							if (dataRow14 != null)
							{
								row7["Cost Price"] = RuntimeHelpers.GetObjectValue(dataRow14[0]);
								row7["Net Cost Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row7["Qty"], dataRow14[0]);
							}
							row7["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
						}
						grdAssembly.DataSource = assembly;
						grdAssembly.RetrieveStructure();
						uiCtrlProductCode.txtProductCode.Text = "";
						ApplyGridSettings("Assembly");
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						assembly.AcceptChanges();
						dtAssembly = null;
						txtAssemblyProduct.LastKeyPressed = Keys.None;
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
						grdAssembly.DataSource = null;
					}
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageVendorCost").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					lErl = 9;
					string strSql3 = "Select  isnull(VendorCost,0) As VendorCost,isnull(Discount,0) As Discount,isnull(DiscountPercentage,0) As DiscountPercentage,isnull(FOC,0) As FOC,0.0 As NetCost,isnull(PurchasQty,0) As PurchasQty from tblVendorCost inner join tblProductItem on tblProductItem.Product_Item_ID = tblVendorCost.ProductItemId where tblProductItem.Product_ID = " + Conversions.ToString(mPKId) + " ";
					DataTable dataTable10 = new DALReports().GetDataTable(strSql3);
					dataTable10.Columns["NetCost"].Expression = "((VendorCost - (VendorCost * (DiscountPercentage/100)) - Discount) * iif(PurchasQty = 0 , 1 ,PurchasQty ))/iif((PurchasQty + FOC) > 0,(PurchasQty + FOC),1)";
					if (!((dataTable10 == null) | (dataTable10.Rows.Count == 0)))
					{
						TextBox textBox6 = txtVendorCost;
						Type typeFromHandle6 = typeof(Math);
						object[] array = new object[2];
						object[] array9 = array;
						DataRow dataRow = dataTable10.Rows[0];
						DataRow dataRow15 = dataRow;
						string columnName = "VendorCost";
						array9[0] = RuntimeHelpers.GetObjectValue(dataRow15[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array4 = array;
						object[] arguments6 = array4;
						bool[] array2 = new bool[2] { true, true };
						object obj6 = NewLateBinding.LateGet(null, typeFromHandle6, "Round", arguments6, null, null, array2);
						if (array2[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
						}
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
						}
						textBox6.Text = Conversions.ToString(obj6);
						TextBox textBox7 = txtDiscount;
						Type typeFromHandle7 = typeof(Math);
						array = new object[2];
						object[] array10 = array;
						dataRow = dataTable10.Rows[0];
						DataRow dataRow16 = dataRow;
						columnName = "Discount";
						array10[0] = RuntimeHelpers.GetObjectValue(dataRow16[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						array4 = array;
						object[] arguments7 = array4;
						array2 = new bool[2] { true, true };
						object obj7 = NewLateBinding.LateGet(null, typeFromHandle7, "Round", arguments7, null, null, array2);
						if (array2[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
						}
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
						}
						textBox7.Text = Conversions.ToString(obj7);
						TextBox textBox8 = txtDiscountPercentage;
						Type typeFromHandle8 = typeof(Math);
						array = new object[2];
						object[] array11 = array;
						dataRow = dataTable10.Rows[0];
						DataRow dataRow17 = dataRow;
						columnName = "DiscountPercentage";
						array11[0] = RuntimeHelpers.GetObjectValue(dataRow17[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						array4 = array;
						object[] arguments8 = array4;
						array2 = new bool[2] { true, true };
						object obj8 = NewLateBinding.LateGet(null, typeFromHandle8, "Round", arguments8, null, null, array2);
						if (array2[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
						}
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
						}
						textBox8.Text = Conversions.ToString(obj8);
						TextBox textBox9 = txtFOC;
						Type typeFromHandle9 = typeof(Math);
						array = new object[2];
						object[] array12 = array;
						dataRow = dataTable10.Rows[0];
						DataRow dataRow18 = dataRow;
						columnName = "FOC";
						array12[0] = RuntimeHelpers.GetObjectValue(dataRow18[columnName]);
						array[1] = global::Utility.Utility.gintQtyRound;
						array4 = array;
						object[] arguments9 = array4;
						array2 = new bool[2] { true, true };
						object obj9 = NewLateBinding.LateGet(null, typeFromHandle9, "Round", arguments9, null, null, array2);
						if (array2[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
						}
						if (array2[1])
						{
							global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
						}
						textBox9.Text = Conversions.ToString(obj9);
						TextBox textBox10 = txtNetCost;
						Type typeFromHandle10 = typeof(Math);
						array = new object[2];
						object[] array13 = array;
						dataRow = dataTable10.Rows[0];
						DataRow dataRow19 = dataRow;
						columnName = "NetCost";
						array13[0] = RuntimeHelpers.GetObjectValue(dataRow19[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						array4 = array;
						object[] arguments10 = array4;
						array2 = new bool[2] { true, true };
						object obj10 = NewLateBinding.LateGet(null, typeFromHandle10, "Round", arguments10, null, null, array2);
						if (array2[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
						}
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
						}
						textBox10.Text = Conversions.ToString(obj10);
					}
					else
					{
						txtVendorCost.Text = Conversions.ToString(0);
						txtDiscount.Text = Conversions.ToString(0);
						txtDiscountPercentage.Text = Conversions.ToString(0);
						txtFOC.Text = Conversions.ToString(0);
						txtNetCost.Text = Conversions.ToString(0);
					}
				}
				lblProductIndex.Text = "Product " + Conversions.ToString(GrdAllRecords.GetRow().RowIndex + 1) + " of " + Conversions.ToString(GrdAllRecords.RecordCount);
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7, lErl);
				Exception ex8 = ex7;
				ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ddlLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			Application.DoEvents();
			FillCombos("Line Item");
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
			blnAssortmentEnabled = Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size color"]);
			SetConfigurationBaseSetting();
			GetAllRecords();
			if (!blnManualSelectionFromLineItem)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
				UiCtrlProductCode1.Focus();
			}
			else
			{
				GrdAllRecords_SelectionChanged(GrdAllRecords, null);
			}
			if (chkUserPrice.Checked)
			{
				txtPrice.Enabled = false;
				txtProductPrice.Enabled = false;
				dtOpeningDate.Enabled = false;
				txtWholeSalePrice.Enabled = false;
			}
			if (blnAssortmentEnabled)
			{
				optDesigned.Enabled = false;
			}
			else
			{
				optDesigned.Enabled = true;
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
		}
	}

	private void grdSizes_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (mPKId != 0)
			{
				grdSizes.UpdateData();
				if (!e.Column.GridEX.GetRow().IsChecked)
				{
					if (strDeleteSizeIds.Length == 0)
					{
						strDeleteSizeIds = Conversions.ToString(grdSizes.GetRow().Cells[1].Value);
					}
					else
					{
						strDeleteSizeIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strDeleteSizeIds, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", grdSizes.GetRow().Cells[1].Value)));
					}
				}
			}
			UpdateTotals(grdSizes.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdProductSizes_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		try
		{
			UpdateTotals(grdProductSizes.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdSizes_EditingCell(object sender, EditingCellEventArgs e)
	{
	}

	private void grdCombinations_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (mPKId != 0 && !grdCombinations.GetRow().IsChecked)
			{
				if (strDeleteCombinationIds.Length == 0)
				{
					strDeleteCombinationIds = Conversions.ToString(grdCombinations.GetRow().Cells[1].Value);
				}
				else
				{
					strDeleteCombinationIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strDeleteCombinationIds, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", grdCombinations.GetRow().Cells[1].Value)));
				}
			}
			grdCombinations.UpdateData();
			grdCombinations.Update();
			UpdateTotals(grdCombinations.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdProductCombinations_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		try
		{
			UpdateTotals(grdProductCombinations.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAllSizes_Click(object sender, EventArgs e)
	{
		Button button = new Button();
		button = (Button)sender;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnAllSizes", TextCompare: false) == 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdSizes.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					row[0] = true;
				}
				grdSizes.DataSource = dataTable;
				grdSizes.Refetch();
				ApplyGridSettings("Sizes");
				UpdateTotals(grdSizes.Name);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnAllProductSizes", TextCompare: false) == 0)
			{
				grdProductSizes.CheckAllRecords();
				UpdateTotals(grdProductSizes.Name);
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

	private void btnInvertSizes_Click(object sender, EventArgs e)
	{
		Button button = new Button();
		button = (Button)sender;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnInvertSizes", TextCompare: false) == 0)
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdSizes.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				row[0] = !Conversions.ToBoolean(row[0]);
			}
			grdSizes.DataSource = dataTable;
			grdSizes.Refetch();
			ApplyGridSettings("Sizes");
			UpdateTotals(grdSizes.Name);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnInvertProductSizes", TextCompare: false) == 0)
		{
			GridEXRow[] rows = grdProductSizes.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				gridEXRow.IsChecked = !gridEXRow.IsChecked;
			}
			UpdateTotals(grdProductSizes.Name);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnInvertBarcodeSizes", TextCompare: false) == 0)
		{
			GridEXRow[] rows2 = grdBarcodeSizes.GetRows();
			foreach (GridEXRow gridEXRow2 in rows2)
			{
				gridEXRow2.IsChecked = !gridEXRow2.IsChecked;
			}
		}
	}

	private void btntAllCombinations_Click(object sender, EventArgs e)
	{
		Button button = new Button();
		button = (Button)sender;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btntAllCombinations", TextCompare: false) == 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdCombinations.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					row["Selector"] = true;
				}
				grdCombinations.DataSource = dataTable;
				grdCombinations.Refetch();
				UpdateTotals(grdCombinations.Name);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnAllProductCombinatons", TextCompare: false) == 0)
			{
				grdProductCombinations.CheckAllRecords();
				UpdateTotals(grdProductCombinations.Name);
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

	private void btnInvertCombinations_Click(object sender, EventArgs e)
	{
		Button button = new Button();
		button = (Button)sender;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnInvertCombinations", TextCompare: false) == 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdCombinations.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					row["Selector"] = !Conversions.ToBoolean(row["Selector"]);
				}
				grdCombinations.DataSource = dataTable;
				grdCombinations.Refetch();
				UpdateTotals(grdCombinations.Name);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnInvertProductCombinations", TextCompare: false) == 0)
			{
				GridEXRow[] rows = grdProductCombinations.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.IsChecked = !gridEXRow.IsChecked;
				}
				UpdateTotals(grdProductCombinations.Name);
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		if (UiCtrlProductCode1.Text.Trim().Length == 0)
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		DataTable dataTable = new DataTable();
		try
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product Code] = '" + UiCtrlProductCode1.Text + "'");
			if (filterDataFromDataTable.Count > 0)
			{
				blnManualSelectionFromLineItem = false;
				ddlLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(filterDataFromDataTable[0]["Line Item ID"].ToString()), 0, filterDataFromDataTable[0]["Line Item ID"].ToString()));
				FetchProduct();
				DataTable dataTable2 = new DataTable();
				dataTable2 = (DataTable)GrdAllRecords.DataSource;
				if (!dataTable2.Constraints.Contains("PK_ProductID"))
				{
					UniqueConstraint constraint = new UniqueConstraint("PK_ProductID", dataTable2.Columns[0], isPrimaryKey: true);
					dataTable2.Constraints.Add(constraint);
				}
				GridEXFilterCondition condition = new GridEXFilterCondition(GrdAllRecords.RootTable.Columns[0], ConditionOperator.Equal, RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product ID"]));
				GrdAllRecords.RootTable.ApplyFilter(condition);
				GridEXRow row = GrdAllRecords.GetRow(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().DataRow));
				GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
				GrdAllRecords.RootTable.RemoveFilter();
				GrdAllRecords.Row = row.Position;
				blnExistingProductLoaded = false;
				lblProductIndex.Text = "Product " + Conversions.ToString(checked(GrdAllRecords.GetRow().RowIndex + 1)) + " of " + Conversions.ToString(GrdAllRecords.RecordCount);
				return;
			}
			string text = new ProductDAL().ValidateProductCode(UiCtrlProductCode1.Text.ToString().Replace("'", "''")).ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				blnExistingProductLoaded = false;
				mblnClearProductCodeOnNewMode = false;
				if (!btnNew.Enabled)
				{
					if (ActiveControl != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ActiveControl.Name, UiCtrlProductCode1.Name, TextCompare: false) == 0)
					{
						txtName.Focus();
					}
				}
				else if (btnNew.Enabled)
				{
					ReSetControls();
					txtName.Focus();
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(text);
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
			dataTable = null;
			blnManualSelectionFromLineItem = true;
			Cursor = Cursors.Default;
		}
	}

	private void grdProductPrice_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProductPrice.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			if (chkShowHistory.Checked)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(1));
				return;
			}
			if (grdProductPrice.GetRow().RowType == RowType.TotalRow)
			{
				grdProductPrice.Row = checked(grdProductPrice.Row - 1);
				return;
			}
			grdProductSizes.UnCheckAllRecords();
			grdProductCombinations.UnCheckAllRecords();
			txtProductPrice.Text = grdProductPrice.GetValue(6).ToString();
			TextBox textBox = txtProductPrice;
			Type typeFromHandle = typeof(Math);
			object[] array = new object[2]
			{
				RuntimeHelpers.GetObjectValue(grdProductPrice.GetValue(6)),
				global::Utility.Utility.gintAmountRound
			};
			object[] arguments = array;
			bool[] array2 = new bool[2] { false, true };
			object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
			if (array2[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
			}
			textBox.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtRRP.Text = grdProductPrice.GetValue(7).ToString();
			TextBox textBox2 = txtRRP;
			Type typeFromHandle2 = typeof(Math);
			object[] array3 = new object[2]
			{
				RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdProductPrice.GetValue(7))), 0, RuntimeHelpers.GetObjectValue(grdProductPrice.GetValue(7)))),
				global::Utility.Utility.gintAmountRound
			};
			object[] arguments2 = array3;
			array2 = new bool[2] { false, true };
			object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
			if (array2[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
			}
			textBox2.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj2), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			dtPriceStartDate.Value = Conversions.ToDate(grdProductPrice.GetValue(8).ToString());
			GridEXRow[] rows = grdProductSizes.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[1].Text, Interaction.IIf(Information.IsDBNull(grdProductPrice.GetValue(2).ToString()), 0, grdProductPrice.GetValue(2).ToString()), TextCompare: false))
				{
					gridEXRow.IsChecked = true;
					grdProductSizes.Row = gridEXRow.Position;
				}
			}
			UpdateTotals(grdProductSizes.Name);
			GridEXRow[] rows2 = grdProductCombinations.GetRows();
			foreach (GridEXRow gridEXRow2 in rows2)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow2.Cells[1].Text, grdProductPrice.GetValue(4).ToString(), TextCompare: false) == 0)
				{
					gridEXRow2.IsChecked = true;
					grdProductCombinations.Row = gridEXRow2.Position;
				}
			}
			UpdateTotals(grdProductCombinations.Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	private void chkShowHistory_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (chkShowHistory.Checked)
			{
				dataTable = new ProductDAL().GetProductPrices(mPKId, blnShowHistory: true);
				grdProductPrice.DataSource = dataTable;
				grdProductPrice.RetrieveStructure();
				grdProductPrice.RootTable.Columns[6].FormatString = "";
				ApplyGridSettings("ProductPrice");
				grdProductPrice.RootTable.Columns[9].Visible = true;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			dataTable = new ProductDAL().GetProductPrices(mPKId);
			grdProductPrice.DataSource = dataTable;
			grdProductPrice.RetrieveStructure();
			if (grdProductPrice.RowCount == 0)
			{
				grdProductPrice_SelectionChanged(grdProductPrice, null);
			}
			grdProductPrice.RootTable.Columns[6].FormatString = "";
			ApplyGridSettings("ProductPrice");
			grdProductPrice.RootTable.Columns[9].Visible = false;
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
		browseImage.ShowDialog();
	}

	private void browseImage_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			strImageFileName = browseImage.FileName;
			Image image = Image.FromFile(browseImage.FileName);
			pbProductImage.ImageLocation = strImageFileName;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidImgFile"));
			ProjectData.ClearProjectError();
		}
	}

	private void ddlAcquireType_SelectedIndexChanged(object sender, EventArgs e)
	{
		FillCombos("Acquire Type");
	}

	private void chkUserPrice_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if ((TabProduct.SelectedIndex == 0) & chkUserPrice.Checked)
			{
				txtPrice.Enabled = false;
				txtProductPrice.Enabled = false;
				dtOpeningDate.Enabled = false;
				txtWholeSalePrice.Enabled = false;
			}
			else if ((TabProduct.SelectedIndex == 0) & !chkUserPrice.Checked)
			{
				txtPrice.Enabled = true;
				txtProductPrice.Enabled = true;
				txtWholeSalePrice.Enabled = true;
			}
			if (modeFlag)
			{
				txtPrice.Enabled = false;
				dtOpeningDate.Enabled = false;
				txtWholeSalePrice.Enabled = false;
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

	private void btnGenerateBarcode_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsStandardTemplate").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
				{
					string text = Conversions.ToString(new ProductDAL().Get_ProductITem(mPKId, Conversions.ToInteger(grdBarcodeSizes.GetValue(1).ToString()), Conversions.ToInteger(grdBarcodeCombinitions.GetValue(1).ToString())));
					strProductItemIds = "," + text;
					lstQty.Clear();
					lstQty.Add((int)Math.Round(Conversion.Val(txtNoOfLabels.Text)));
					dtGrid = new DataTable();
					DataColumn column = new DataColumn("Product_Item_ID", typeof(string));
					DataColumn column2 = new DataColumn("Product Name", typeof(string));
					dtGrid.Columns.Add(column);
					dtGrid.Columns.Add(column2);
					dtGrid.Rows.Add(text, "");
					dtTemplates = null;
					dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
					dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates(Convert.ToInt32(dtTemplates.Rows[0][0].ToString()));
					objBCPrint.count = 0;
					if (dtTemplates.Rows.Count > 0)
					{
						string text2 = dtTemplates.Rows[0]["bpPrinterPort"].ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "Default Printer", TextCompare: false) != 0)
						{
							prntdcmntCustomTemplate.PrinterSettings.PrinterName = text2;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["nd_laserPrinter"].ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
						{
							prntdcmntCustomTemplate.DefaultPageSettings.PaperSize = new PaperSize("Custom", (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaWidth"])) * 0.03937 * 100.0), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaHeight"])) * 0.03937 * 100.0));
						}
						else
						{
							prntdcmntCustomTemplate.DefaultPageSettings = null;
						}
						FillModelBarcode();
						if (chkBarcodePrintPreview.Checked)
						{
							PrintPreviewDialogCustomTemp.ShowIcon = false;
							PrintPreviewDialogCustomTemp.Document = prntdcmntCustomTemplate;
							PrintPreviewDialogCustomTemp.ShowDialog();
						}
						else
						{
							prntdcmntCustomTemplate.Print();
						}
					}
					return;
				}
				DataRowView dataRowView = (DataRowView)ddlLineItem.SelectedItem;
				ProductDAL.GenerateBarcodeReport(mPKId, Conversions.ToInteger(grdBarcodeSizes.GetValue(1).ToString()), Conversions.ToInteger(grdBarcodeCombinitions.GetValue(1).ToString()), Conversions.ToInteger(txtRowFrom.Text), Conversions.ToInteger(txtRowTo.Text), Conversions.ToBoolean(Interaction.IIf(optBarcodeLableRange.Checked, true, false)), (int)Math.Round(Conversion.Val(txtNoOfLabels.Text)), objProductBarcode, Conversions.ToBoolean(dataRowView[10]));
				if (!Versioned.IsNumeric(objProductBarcode.RptFileName))
				{
					Hashtable hashtable = new Hashtable();
					Hashtable hashtable2 = new Hashtable();
					hashtable.Add("ReportPath", "\\Purchase\\" + objProductBarcode.RptFileName);
					if (mobjControlList["btnPrint"] == null)
					{
						hashtable.Add("PrintRights", "False");
					}
					else
					{
						hashtable.Add("PrintRights", "True");
					}
					if (mobjControlList["btnExport"] == null)
					{
						hashtable.Add("ExportRights", "False");
					}
					else
					{
						hashtable.Add("ExportRights", "True");
					}
					if (!chkBarcodePrintPreview.Checked)
					{
						hashtable2.Add("Print Option", (int)Math.Round(Conversion.Val(txtNoOfCopies.Text)));
					}
					hashtable2.Add("Left Margin", objProductBarcode.LeftMargin);
					hashtable2.Add("Right Margin", objProductBarcode.DefaultRightMargin);
					hashtable2.Add("Top Margin", objProductBarcode.TopMargin);
					global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
					global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
					hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
				else
				{
					BarcodePrinting barcodePrinting = new BarcodePrinting();
					barcodePrinting.PrintBarcode(Conversions.ToInteger(objProductBarcode.RptFileName));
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

	private void TabProduct_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabProduct.SelectedIndex == 5)
			{
				btnDsplyAll.Visible = true;
				return;
			}
			btnDsplyAll.Visible = false;
			if (TabProduct.SelectedIndex == 1)
			{
				txtProductPrice.Focus();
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

	private void TabProduct_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if ((mPKId == 0) & ((e.TabPageIndex == 1) | (e.TabPageIndex == 2) | (e.TabPageIndex == 7)))
		{
			e.Cancel = true;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrdFirst"));
			return;
		}
		checked
		{
			if (e.TabPageIndex == 8)
			{
				string strSql = "Select * from tblDefAttributes";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string key = "lblAttribute" + (num2 + 1);
					Control control = Controls.Find(key, searchAllChildren: true).FirstOrDefault();
					if ((control != null && control is Label) ? true : false)
					{
						((Label)control).Text = dataTable.Rows[num2]["AttributeCaption"].ToString();
					}
					num2++;
				}
				lblProductInfoAttributes.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
				lblProductInfoAttributes.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
			}
			if ((e.TabPageIndex == 0) | (e.TabPageIndex == 1) | (e.TabPageIndex == 2) | (e.TabPageIndex == 8))
			{
				if (e.TabPageIndex == 1)
				{
					grdProductPrice.SelectionChanged += grdProductPrice_SelectionChanged;
				}
				else
				{
					grdProductPrice.SelectionChanged -= grdProductPrice_SelectionChanged;
				}
				GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
			}
			else if (e.TabPageIndex == 3)
			{
				cmbConsumptionLevel.SelectedIndex = 1;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductType, "A", TextCompare: false) == 0)
				{
					uiCtrlProductCode.WhereCriteria = "[Product ID] <> " + GrdAllRecords.GetRow().Cells[0].Text;
					txtAssemblyProduct.WhereCriteria = "[Product ID] = " + GrdAllRecords.GetRow().Cells[0].Text;
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
					blnAssortmentEnabled = Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size color"]);
					if (!blnAssortmentEnabled)
					{
						txtAssemblyProduct.txtProductCode.Text = GrdAllRecords.GetValue(2).ToString();
						SendKeys.Send("{Tab}");
						txtAssemblyProduct.IsNewRecord = true;
					}
					else
					{
						txtAssemblyProduct.txtProductCode.Text = "";
					}
					lblProductInfoAssembly.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					uiCtrlProductCode.txtProductCode.Focus();
					lblProductInfoAssembly.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					grdAssembly.DataSource = null;
					txtAssemblyProduct.LastKeyPressed = Keys.None;
				}
				else
				{
					e.Cancel = true;
				}
			}
			else if (e.TabPageIndex == 4)
			{
				GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
				btnSave.Enabled = true;
				btnUpdate.Enabled = false;
				btnNew.Enabled = false;
				btnCancel.Enabled = false;
				btnDelete.Enabled = false;
				if (cmbOpeningShop.Items.Count == 0)
				{
					FillCombos(cmbOpeningShop.Name);
				}
			}
			else if (e.TabPageIndex == 7)
			{
				strDeletedAlternateBarcodeIds = "";
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
				if (Conversions.ToBoolean(filterDataFromDataTable2.ToTable().Rows[0]["With Size color"]))
				{
					NestedBarcodesRadioButton.Enabled = false;
					NestedBarcodesRadioButton.Checked = false;
					AlternateBarcodesRadioButton.Checked = true;
					GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
				}
				else
				{
					NestedBarcodesRadioButton.Enabled = true;
					NestedBarcodesRadioButton.Checked = true;
					AlternateBarcodesRadioButton.Checked = false;
					GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(7));
				}
			}
			else if (e.TabPageIndex == 6)
			{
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
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductType, "", TextCompare: false) != 0) & !blnAssortmentEnabled)
				{
					dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(6.0);
					UiCtrlPromotionProductCode.Text = "";
					int productItemID = UiCtrlProductCode1.ProductItemID;
					UiCtrlPromotionProductCode.WhereCriteria = "[Product ID] <> " + GrdAllRecords.GetRow().Cells[0].Text;
					DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
					lblPromotionProductInfo.Text = lblProductCode.Text + " = [" + GrdAllRecords.GetValue(2).ToString() + "]" + Strings.Space(8) + lblProductName.Text + " = [" + GrdAllRecords.GetValue(3).ToString() + "]";
					UiCtrlPromotionProductCode.txtProductCode.Focus();
					UiCtrlProductCode1.LastKeyPressed = Keys.None;
					lblPromotionProductInfo.Font = new Font(FontFamily.GenericSansSerif, 48.25f, FontStyle.Bold, GraphicsUnit.Document);
					grdPromotion.DataSource = null;
					ProductDAL productDAL = new ProductDAL();
					int productItemID2;
					if (((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Select("[Product code]='" + GrdAllRecords.GetValue(2).ToString() + "'").Length > 0)
					{
						productItemID2 = Conversions.ToInteger(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Select("[Product code]='" + GrdAllRecords.GetValue(2).ToString() + "'")[0][1]);
					}
					else
					{
						string strSql2 = "Select * from tblProductItem where Product_ID = " + Conversions.ToString(mPKId) + " ";
						DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
						productItemID2 = Conversions.ToInteger(dataTable2.Select("[Product_ID]='" + Conversions.ToString(mPKId) + "'")[0][0]);
					}
					DataTable promotedProducts = productDAL.GetPromotedProducts(productItemID2);
					if (promotedProducts.Rows.Count > 0)
					{
						grdPromotion.DataSource = null;
						DataRow dataRow = promotedProducts.Rows[0];
						txtPromotionMessage.Text = Conversions.ToString(dataRow["PromotionMessage"]);
						dtpStartDate.Value = Conversions.ToDate(dataRow["FromDate"]);
						dtpEndDate.Value = Conversions.ToDate(dataRow["ToDate"]);
						promotedProducts.Columns.Remove("PromotionMessage");
						promotedProducts.Columns.Remove("ToDate");
						promotedProducts.Columns.Remove("FromDate");
						grdPromotion.DataSource = promotedProducts;
						grdPromotion.RetrieveStructure();
						ApplyGridSettings("Promotion");
					}
					else
					{
						grdPromotion.DataSource = null;
						txtPromotionMessage.Text = "";
					}
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					e.Cancel = true;
				}
			}
			else if (e.TabPageIndex == 5)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly, Conversions.ToString(5));
			}
			if (chkUserPrice.Checked & (e.TabPageIndex == 0))
			{
				txtPrice.Enabled = false;
				dtOpeningDate.Enabled = false;
				txtWholeSalePrice.Enabled = false;
			}
		}
	}

	private void AddConfigValue(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			frmAddConfigValue frmAddConfigValue2 = new frmAddConfigValue();
			DataTable dataTable = new DataTable();
			switch (button.Name)
			{
			case "btnAddLineItem":
			{
				frmAddConfigValue2.FormTitle = "Add Line Item";
				frmAddConfigValue2.TableName = "tblDefLineItems";
				frmAddConfigValue2.LineItemID = 0;
				string name16 = MyProject.Forms.frmDefLineItem.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name16, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefLineItem.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddLineItemListToHashTable();
					ModUtlGlobalFunctions.AddSizeListToHashTable();
					ModUtlGlobalFunctions.AddCombinitionListToHashTable();
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Line Item ID]<> 0");
					ddlLineItem.DisplayMember = "Line Item Name";
					ddlLineItem.ValueMember = "Line Item ID";
					ddlLineItem.DataSource = filterDataFromDataTable;
					ddlLineItem.Focus();
				}
				break;
			}
			case "btnAddTemplate":
			{
				frmAddConfigValue2.FormTitle = "Add Product Template";
				frmAddConfigValue2.TableName = "tblDefTemplate";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name4 = MyProject.Forms.frmDefTemplate.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name4, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefTemplate.Name);
				if (frmAddConfigValue2.ShowDialog() != DialogResult.OK)
				{
				}
				break;
			}
			case "btnAddCalSeason":
			{
				frmAddConfigValue2.FormTitle = "Add Calendar Season";
				frmAddConfigValue2.TableName = "tblDefCalendarSeasons";
				frmAddConfigValue2.LineItemID = 0;
				string name14 = MyProject.Forms.frmDefCalendarSeason.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name14, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefCalendarSeason.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()], "");
					ddlCalSeason.DisplayMember = "Calendar Season Name";
					ddlCalSeason.ValueMember = "Calendar Season ID";
					ddlCalSeason.DataSource = filterDataFromDataTable;
					ddlCalSeason.Focus();
				}
				break;
			}
			case "btnAddProdVar4":
			{
				frmAddConfigValue2.FormTitle = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
				frmAddConfigValue2.TableName = "cboProductGender";
				frmAddConfigValue2.LineItemID = 0;
				string name8 = MyProject.Forms.frmDefProductVariable4.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name8, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefProductVariable4.Name);
				frmAddConfigValue2.Text = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()], "");
					ddlProductVariable4.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name";
					ddlProductVariable4.ValueMember = "ProductVariable4 ID";
					ddlProductVariable4.DataSource = filterDataFromDataTable;
					ddlProductVariable4.Focus();
				}
				break;
			}
			case "btnAddProdVar5":
			{
				frmAddConfigValue2.FormTitle = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
				frmAddConfigValue2.TableName = "tblDefProductValueAdditionBy";
				frmAddConfigValue2.LineItemID = 0;
				string name11 = MyProject.Forms.frmDefProductVariable5.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name11, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefProductVariable5.Name);
				frmAddConfigValue2.Text = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()]).Copy(), "");
					ddlProductVariable5.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name";
					ddlProductVariable5.ValueMember = "ProductVariable5 ID";
					ddlProductVariable5.DataSource = filterDataFromDataTable;
					ddlProductVariable5.Focus();
				}
				break;
			}
			case "btnAddProdVar3":
			{
				frmAddConfigValue2.FormTitle = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Life Type");
				frmAddConfigValue2.TableName = "cboProductLifeType";
				frmAddConfigValue2.LineItemID = 0;
				string name15 = MyProject.Forms.frmDefProdcutVariable3.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name15, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefProdcutVariable3.Name);
				frmAddConfigValue2.Text = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Life Type");
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()], "");
					ddlProductVariable3.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name";
					ddlProductVariable3.ValueMember = "ProductVariable3 ID";
					ddlProductVariable3.DataSource = filterDataFromDataTable;
					ddlProductVariable3.Focus();
				}
				break;
			}
			case "btnAddCategory":
			{
				frmAddConfigValue2.TableName = "tblDefCategory";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name6 = MyProject.Forms.frmDefCategory.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name6, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefCategory.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddCategoryListToHashTable();
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
					dataTable.Rows[0]["Line Item ID"] = RuntimeHelpers.GetObjectValue(ddlLineItem.SelectedValue);
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlCategory.DisplayMember = "Category Name";
					ddlCategory.ValueMember = "Category ID";
					ddlCategory.DataSource = filterDataFromDataTable;
					ddlCategory.Focus();
				}
				break;
			}
			case "btnAddSubCategory":
			{
				if (ddlCategory.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCategory"));
					break;
				}
				frmAddConfigValue2.FormTitle = "Add Sub Category";
				frmAddConfigValue2.TableName = "tblDefDefects";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlCategory.SelectedValue);
				string name10 = MyProject.Forms.frmDefSubCategory.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name10, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefSubCategory.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Category ID] = ", ddlCategory.SelectedValue), " Or [SubCategory ID] =  0")));
					ddlSubCategory.DisplayMember = "SubCategory Name";
					ddlSubCategory.ValueMember = "SubCategory ID";
					ddlSubCategory.DataSource = filterDataFromDataTable;
					ddlSubCategory.Focus();
				}
				break;
			}
			case "btnAddProdGroup":
			{
				frmAddConfigValue2.FormTitle = "Add Product Group";
				frmAddConfigValue2.TableName = "tblDefProductGroups";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name3 = MyProject.Forms.frmDefProductGroups.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name3, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefProductGroups.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductGroupListToHashTable();
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
					dataTable.Rows[0]["Line Item ID"] = RuntimeHelpers.GetObjectValue(ddlLineItem.SelectedValue);
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlProductGroup.DisplayMember = "Product Group Name";
					ddlProductGroup.ValueMember = "Product Group ID";
					ddlProductGroup.DataSource = filterDataFromDataTable;
					ddlProductGroup.Focus();
				}
				break;
			}
			case "btnAddProdVar1":
			{
				frmAddConfigValue2.FormTitle = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Age Group");
				frmAddConfigValue2.TableName = "tblDefAgeGroups";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name12 = MyProject.Forms.frmProductVariable1.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name12, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmProductVariable1.Name);
				frmAddConfigValue2.Text = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Age Group");
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()]).Copy();
					dataTable.Rows[0]["Line Item ID"] = RuntimeHelpers.GetObjectValue(ddlLineItem.SelectedValue);
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlProductVariable1.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name";
					ddlProductVariable1.ValueMember = "ProductVariable1 ID";
					ddlProductVariable1.DataSource = filterDataFromDataTable;
					ddlProductVariable1.Focus();
				}
				break;
			}
			case "btnAddProdVar2":
			{
				frmAddConfigValue2.FormTitle = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
				frmAddConfigValue2.TableName = "tblDefPackagingCodes";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name7 = MyProject.Forms.frmDefProductVariable2.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name7, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefProductVariable2.Name);
				frmAddConfigValue2.Text = "Add " + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()]).Copy();
					dataTable.Rows[0]["Line Item ID"] = RuntimeHelpers.GetObjectValue(ddlLineItem.SelectedValue);
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", ddlLineItem.SelectedValue)));
					ddlProductVariable2.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name";
					ddlProductVariable2.ValueMember = "ProductVariable2 ID";
					ddlProductVariable2.DataSource = filterDataFromDataTable;
					ddlProductVariable2.Focus();
				}
				break;
			}
			case "btnAddSize":
			{
				frmAddConfigValue2.FormTitle = "Add Size";
				frmAddConfigValue2.TableName = "tblDefSizes";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name2 = MyProject.Forms.frmDefSizes.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name2, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefSizes.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddSizeListToHashTable();
					FillCombos("Size");
					grdSizes.Focus();
				}
				break;
			}
			case "btnAddCombination":
			{
				frmAddConfigValue2.FormTitle = "Add Combination";
				frmAddConfigValue2.TableName = "tblDefCombinitions";
				frmAddConfigValue2.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				string name13 = MyProject.Forms.frmDefCombinitions.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name13, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefCombinitions.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddCombinitionListToHashTable();
					FillCombos("Combination");
					grdCombinations.Focus();
				}
				break;
			}
			case "btnAddAcquireType":
			{
				frmAddConfigValue2.FormTitle = "Add Acquire Type";
				frmAddConfigValue2.TableName = "cboTableCollection";
				frmAddConfigValue2.LineItemID = 0;
				frmAddConfigValue2.txtCode.Visible = false;
				frmAddConfigValue2.lblCode.Visible = false;
				string name9 = MyProject.Forms.frmDefAquireType.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name9, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmDefAquireType.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductAcquireTypeListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()], "");
					ddlAcquireType.DisplayMember = "Acquire Type Name";
					ddlAcquireType.ValueMember = "Code";
					ddlAcquireType.DataSource = filterDataFromDataTable;
					ddlAcquireType.Focus();
				}
				break;
			}
			case "btnAddPurchaseType":
			{
				frmAddConfigValue2.FormTitle = "Add Purchase Type";
				frmAddConfigValue2.TableName = "cboTableCollection";
				frmAddConfigValue2.LineItemID = 0;
				frmAddConfigValue2.txtCode.Visible = false;
				frmAddConfigValue2.lblCode.Visible = false;
				string name5 = MyProject.Forms.frmPurchaseType.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name5, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmPurchaseType.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductPurchaseTypeListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()], "");
					ddlPurchaseType.DisplayMember = "Purchase Type Name";
					ddlPurchaseType.ValueMember = "Code";
					ddlPurchaseType.DataSource = filterDataFromDataTable;
					ddlPurchaseType.Focus();
				}
				break;
			}
			case "btnAddManufacturedBy":
			{
				frmAddConfigValue2.FormTitle = "Add Manufactured By";
				frmAddConfigValue2.TableName = "cboTableCollection";
				frmAddConfigValue2.LineItemID = 0;
				frmAddConfigValue2.txtCode.Visible = false;
				frmAddConfigValue2.lblCode.Visible = false;
				string name = MyProject.Forms.frmManufacturedBy.Name;
				bool IsForm = true;
				if (!ModUtlGlobalFunctions.CanUserViewThisForm(name, ref IsForm))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
					break;
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAddConfigValue2, MyProject.Forms.frmManufacturedBy.Name);
				if (frmAddConfigValue2.ShowDialog() == DialogResult.OK)
				{
					ModUtlGlobalFunctions.AddProductManufacturerListToHashTable();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()], "");
					ddlManufacturer.DisplayMember = "Manufacturer Name";
					ddlManufacturer.ValueMember = "Code";
					ddlManufacturer.DataSource = filterDataFromDataTable;
					ddlManufacturer.Focus();
				}
				break;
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

	private void optVATPercentage_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			RadioButton radioButton = (RadioButton)sender;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optSTatPurchasePrice", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optSTatRetailPrice", TextCompare: false) == 0))
			{
				txtSalesTax.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optVATPercentage", TextCompare: false) == 0)
			{
				txtVAT.MaxLength = 7;
				txtVAT.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optVATValue", TextCompare: false) == 0)
			{
				txtVAT.MaxLength = 8;
				txtVAT.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optFixedCost", TextCompare: false) == 0) & (GrdAllRecords.RowCount > 0))
			{
				txtAvgCost.MaxLength = 8;
				lblAverageCost.Text = "Average Cost";
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[21].Value)), 0, RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[21].Value)), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(GrdAllRecords.GetRow().Cells[38].Value, 1, TextCompare: false))))
				{
					TextBox textBox = txtAvgCost;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					object[] array2 = array;
					GridEXCell gridEXCell = GrdAllRecords.GetRow().Cells[21];
					array2[0] = RuntimeHelpers.GetObjectValue(gridEXCell.Value);
					array[1] = global::Utility.Utility.gintAmountRound;
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[2] { true, true };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						gridEXCell.Value = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					if (array4[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
					}
					textBox.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					txtAvgCost.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
			}
			else
			{
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optPercentageCost", TextCompare: false) == 0) & (GrdAllRecords.RowCount > 0)))
				{
					return;
				}
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[21].Value)), 0, RuntimeHelpers.GetObjectValue(GrdAllRecords.GetRow().Cells[21].Value)), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(GrdAllRecords.GetRow().Cells[38].Value, 2, TextCompare: false))))
				{
					TextBox textBox2 = txtAvgCost;
					Type typeFromHandle2 = typeof(Math);
					object[] array3 = new object[2];
					object[] array5 = array3;
					GridEXCell gridEXCell = GrdAllRecords.GetRow().Cells[21];
					array5[0] = RuntimeHelpers.GetObjectValue(gridEXCell.Value);
					array3[1] = global::Utility.Utility.gintAmountRound;
					object[] array = array3;
					object[] arguments2 = array;
					bool[] array4 = new bool[2] { true, true };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
					if (array4[0])
					{
						gridEXCell.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					if (array4[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					textBox2.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj2), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					txtAvgCost.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				if (Conversion.Val(txtAvgCost.Text) > 99.0)
				{
					txtAvgCost.Text = "0";
				}
				txtAvgCost.MaxLength = 7;
				lblAverageCost.Text = "Profit Margin";
				txtAvgCost.Enabled = true;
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

	private void txtSalesTax_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\b')
		{
			e.Handled = false;
		}
		TextBox textBox = (TextBox)sender;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Name, "txtNoOfCopies", TextCompare: false) == 0)
		{
			return;
		}
		if (optVATPercentage.Checked & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Name, txtVAT.Name, TextCompare: false) == 0))
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (textBox.Text.IndexOf(".") == -1))
			{
				e.Handled = false;
			}
		}
		else if (Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint") + "") > 0.0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (textBox.Text.IndexOf(".") == -1)))
		{
			e.Handled = false;
		}
	}

	private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\b')
		{
			e.Handled = false;
		}
		TextBox textBox = (TextBox)sender;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Name, txtAvgCost.Name, TextCompare: false) == 0)
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (textBox.Text.IndexOf(".") == -1))
			{
				e.Handled = false;
			}
		}
		else if (Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint") + "") > 0.0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (textBox.Text.IndexOf(".") == -1)))
		{
			e.Handled = false;
		}
	}

	private void btnViewPriceList_Click(object sender, EventArgs e)
	{
		try
		{
			rptProductRetailPriceReport rptProductRetailPriceReport2 = new rptProductRetailPriceReport();
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					rptProductRetailPriceReport2.MdiParent = openForm;
					Application.DoEvents();
					ModUtlGlobalFunctions.ApplyStyleSheet(rptProductRetailPriceReport2, global::Utility.Utility.EnumProjectForms.frmRptPriceList.ToString());
					rptProductRetailPriceReport2.Show();
					break;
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

	private void GrdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			TabProduct.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optBarcodeLabelQty_CheckedChanged(object sender, EventArgs e)
	{
		RadioButton radioButton = (RadioButton)sender;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optBarcodeLabelQty", TextCompare: false) == 0)
		{
			optBarcodeLabelQty.Checked = true;
			optBarcodeLableRange.CheckedChanged -= optBarcodeLabelQty_CheckedChanged;
			optBarcodeLableRange.Checked = false;
			optBarcodeLableRange.CheckedChanged += optBarcodeLabelQty_CheckedChanged;
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optBarcodeLableRange", TextCompare: false) == 0)
		{
			optBarcodeLableRange.Checked = true;
			optBarcodeLabelQty.CheckedChanged -= optBarcodeLabelQty_CheckedChanged;
			optBarcodeLabelQty.Checked = false;
			optBarcodeLabelQty.CheckedChanged += optBarcodeLabelQty_CheckedChanged;
		}
	}

	private void grdSizes_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			GridEXRow row = grdSizes.GetRow();
			row.Cells[0].Value = !Conversions.ToBoolean(row.Cells[0].Value);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdCombinations_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			GridEXRow row = grdCombinations.GetRow();
			row.Cells[0].Value = !Conversions.ToBoolean(row.Cells[0].Value);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnResetDefaultValues_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeleteConfirm_PrdForm").TrimEnd('?') + "\r\n" + ModUtlGlobalFunctions.GetMessageString("gMsgDeleteConfirm1_PrdForm"), MessageBoxDefaultButton.Button2);
			if (dialogResult == DialogResult.Yes)
			{
				if (new ProductDAL().DeleteDefaultValues(Conversions.ToInteger(ddlLineItem.SelectedValue)))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeleteDefaultValues"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDefaultValueSave_PrdForm") + "\r\n" + ModUtlGlobalFunctions.GetMessageString("gMsgNoDefaultValueSave1_PrdForm"));
				}
			}
			btnSave_Click(btnNew, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDefaultValueNotDelete"));
			ProjectData.ClearProjectError();
		}
	}

	private void btnSetDefaultValue_Click(object sender, EventArgs e)
	{
		try
		{
			Product product = new Product();
			product.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
			product.CategoryID = Conversions.ToInteger(ddlCategory.SelectedValue);
			product.Gender = Conversions.ToInteger(ddlProductVariable4.SelectedValue);
			product.AverageCost = Conversions.ToDouble(txtAvgCost.Text);
			product.ProductLifeType = Conversions.ToInteger(ddlProductVariable3.SelectedValue);
			product.CalendarSeasonID = Conversions.ToInteger(ddlCalSeason.SelectedValue);
			product.TechnicalDetails = txtTechDetails.Text;
			product.SupplierID = Conversions.ToInteger(ddlSupplier.SelectedValue);
			product.BasicDesigned = Conversions.ToInteger(Interaction.IIf(optBasic.Checked, 1, 0));
			product.ValueAdditionByID = Conversions.ToInteger(ddlProductVariable5.SelectedValue);
			product.ProductGroupID = Conversions.ToInteger(ddlProductGroup.SelectedValue);
			product.AcquireType = Conversions.ToInteger(ddlAcquireType.SelectedValue);
			product.ManufactureType = Conversions.ToInteger(ddlManufacturer.SelectedValue);
			product.PurchaseType = Conversions.ToInteger(ddlPurchaseType.SelectedValue);
			product.PackagingCodeId = Conversions.ToInteger(ddlProductVariable2.SelectedValue);
			product.AgeGroupsID = Conversions.ToInteger(ddlProductVariable1.SelectedValue);
			product.Status = Conversions.ToInteger(Interaction.IIf(chkActiveProduct.Checked, 1, 0));
			product.CreationDate = dtCreationDate.Value;
			product.SubCategoryID = Conversions.ToInteger(ddlSubCategory.SelectedValue);
			product.CostType = 1;
			product.BarcodePrint = chkNoBarcodePrint.Checked;
			product.SaleTaxCodeID = Conversions.ToInteger(ddlSaleTaxCode.SelectedValue);
			product.SaleTax = Conversions.ToDouble(txtSalesTax.Text);
			product.VAT = Conversions.ToDouble(txtVAT.Text);
			product.HSCode = txtHSCode.Text;
			product.WholeSalePrice = Conversions.ToDouble(txtWholeSalePrice.Text);
			ProductDAL productDAL = new ProductDAL();
			productDAL.SaveProductDefaultValues(product);
			ModUtlGlobalFunctions.ShowInformationMessage("Default values set successfully");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Refreshing data ...", this);
			ModUtlGlobalFunctions.AddProductListToHashTable();
			Application.DoEvents();
			ModUtlGlobalFunctions.AddSKUListToHashTable();
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void pbProductImage_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			frmImageViewer frmImageViewer2 = new frmImageViewer();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strImageFileName, "", TextCompare: false) != 0)
			{
				frmImageViewer2.ImageSource = Image.FromFile(strImageFileName);
			}
			else
			{
				frmImageViewer2.ImageSource = Image.FromFile(Application.StartupPath + "\\Images\\Products\\noImageAvailable.jpg");
			}
			frmImageViewer2.ShowDialog();
		}
		catch (FileNotFoundException ex)
		{
			ProjectData.SetProjectError(ex);
			FileNotFoundException ex2 = ex;
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlAddSupplier1_SupplierAdded(object sender, EventArgs e)
	{
		try
		{
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			ddlSupplier.DisplayMember = "Supplier Name";
			ddlSupplier.ValueMember = "Supplier ID";
			ddlSupplier.DataSource = dataSource;
			if (ddlSupplier.Items.Count > 0)
			{
				ddlSupplier.SelectedIndex = 0;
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

	public void FillModelBarcode()
	{
		try
		{
			mNDBCtemplate = new BarcodeTemplateDesigner();
			int index = 0;
			mNDBCtemplate.TemplateName = dtTemplates.Rows[index][1].ToString();
			mNDBCtemplate.SheetTopMargin = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][12]));
			mNDBCtemplate.SheetLeftMargin = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][13]));
			mNDBCtemplate.VerticalGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][8]));
			mNDBCtemplate.HorizontalGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][9]));
			mNDBCtemplate.Columns = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][2]));
			mNDBCtemplate.Rows = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][3]));
			mNDBCtemplate.LabelTopGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][6]));
			mNDBCtemplate.LabelLeftGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][7]));
			mNDBCtemplate.LabelWidth = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][4]));
			mNDBCtemplate.LabelHeight = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][5]));
			mNDBCtemplate.BarWidth = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][10]));
			mNDBCtemplate.BarHeight = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][11]));
			mNDBCtemplate.Scale = dtTemplates.Rows[index][14].ToString();
			if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[index][15].ToString(), "", TextCompare: false) == 0, "True", Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[index][15].ToString(), "True", TextCompare: false) == 0)))
			{
				mNDBCtemplate.PrinterType = true;
			}
			else
			{
				mNDBCtemplate.PrinterType = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ClearGrids()
	{
		try
		{
			DataTable dataTable = (DataTable)grdSizes.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				row["Selector"] = false;
			}
			DataTable dataTable2 = (DataTable)grdCombinations.DataSource;
			foreach (DataRow row2 in dataTable2.Rows)
			{
				row2["Selector"] = false;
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

	private void SetBarcodeSettings()
	{
		checked
		{
			try
			{
				objProductBarcode = new ProductDAL().GetProductBarcode();
				txtRowFrom.Text = "1";
				ProductBarcode productBarcode = objProductBarcode;
				txtRowTo.Text = Conversions.ToString(productBarcode.NoOfRows);
				try
				{
					pbBarcodeImage.Image = Image.FromFile(Application.StartupPath + "\\Images\\BarCode\\" + productBarcode.ImageName);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if (productBarcode.WithSizeColor)
				{
					productBarcode.MaxProductCode += 8;
				}
				productBarcode = null;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private DataTable GetProductHelp()
	{
		dtAssembly = (DataTable)grdAssembly.DataSource;
		if (dtAssembly == null)
		{
			dtAssembly = new DataTable();
			DataColumn column = new DataColumn("ProductItemID", typeof(int));
			dtAssembly.Columns.Add(column);
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			if (!dtAssembly.Columns.Contains("Sr No"))
			{
				dataColumn.ColumnName = "Sr No";
				dtAssembly.Columns.Add(dataColumn);
			}
			DataColumn column2 = new DataColumn("Code", typeof(string));
			dtAssembly.Columns.Add(column2);
			DataColumn column3 = new DataColumn("Name", typeof(string));
			dtAssembly.Columns.Add(column3);
			DataColumn column4 = new DataColumn("Qty", typeof(double));
			dtAssembly.Columns.Add(column4);
			DataColumn column5 = new DataColumn("Retail Price", typeof(double));
			dtAssembly.Columns.Add(column5);
			DataColumn column6 = new DataColumn("Cost Price", typeof(double));
			dtAssembly.Columns.Add(column6);
			DataColumn column7 = new DataColumn("Net Retail Amount", typeof(double));
			dtAssembly.Columns.Add(column7);
			DataColumn column8 = new DataColumn("Net Cost Amount", typeof(double));
			dtAssembly.Columns.Add(column8);
			DataColumn column9 = new DataColumn("Delete", typeof(string));
			dtAssembly.Columns.Add(column9);
			UniqueConstraint constraint = new UniqueConstraint("ProductItemID", dtAssembly.Columns["ProductItemID"], isPrimaryKey: true);
			dtAssembly.Constraints.Add(constraint);
			grdAssembly.DataSource = dtAssembly;
			grdAssembly.RetrieveStructure();
			ApplyGridSettings("Assembly");
		}
		else if (!dtAssembly.Constraints.Contains("ProductItemID"))
		{
			UniqueConstraint constraint2 = new UniqueConstraint("ProductItemID", dtAssembly.Columns["ProductItemID"], isPrimaryKey: true);
			dtAssembly.Constraints.Add(constraint2);
		}
		DataRow dataRow = dtAssembly.Rows.Find(uiCtrlProductCode.ProductItemID);
		int count = dtAssembly.Rows.Count;
		if (dataRow != null)
		{
			dataRow["Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["Qty"], Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAssemblyQty.Text, "", TextCompare: false) == 0, 1, txtAssemblyQty.Text))));
		}
		else
		{
			DataRow dataRow2 = dtAssembly.NewRow();
			dataRow2["Name"] = uiCtrlProductCode.ProductName;
			dataRow2["ProductItemID"] = uiCtrlProductCode.ProductItemID;
			dataRow2["Code"] = uiCtrlProductCode.ProductCode;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			dataRow2[9] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
			dataRow2["Qty"] = Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAssemblyQty.Text, "", TextCompare: false) == 0, 1, txtAssemblyQty.Text)));
			dataRow2["Retail Price"] = Conversion.Val(uiCtrlProductCode.Price);
			dataRow2["Cost Price"] = Conversion.Val(uiCtrlProductCode.CostPrice);
			dataRow2["Net Cost Amount"] = Conversion.Val(uiCtrlProductCode.CostPrice) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow2["Qty"]));
			dataRow2["Net Retail Amount"] = Conversion.Val(uiCtrlProductCode.Price) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow2["Qty"]));
			dtAssembly.Rows.Add(dataRow2);
			dataRow2["Sr No"] = grdAssembly.RecordCount;
		}
		DataTable result = default(DataTable);
		return result;
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		uiCtrlProductCode.IsNewRecord = true;
		txtproductnameAssemblyitem.Text = uiCtrlProductCode.ProductName.ToString();
	}

	private void btnAddAssemblyInGrid_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.txtProductCode.Text, "", TextCompare: false) != 0)
			{
				uiCtrlProductCode.IsNewRecord = false;
				if (uiCtrlProductCode.ProductItemID == txtAssemblyProduct.ProductItemID)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Main assembly item can't be used in formula");
					return;
				}
				if (new ProductDAL().ValidateAssembly(txtAssemblyProduct.ProductItemID, uiCtrlProductCode.ProductItemID))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Assembly cannot be created because product '" + txtAssemblyProduct.ProductCode + "' is already used as a child of product '" + uiCtrlProductCode.ProductCode + "'");
					return;
				}
				GetProductHelp();
			}
			uiCtrlProductCode.Text = "";
			txtproductnameAssemblyitem.Text = "";
			txtAssemblyQty.Text = "";
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.txtProductCode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAssembly_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		grdAssembly.Delete();
	}

	private void txtAssemblyProduct_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GrdAllRecords_SelectionChanged(GrdAllRecords, new EventArgs());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlSubCategory_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 1;
				frmProductCombosHelp2.CategoryID = Conversions.ToInteger(ddlCategory.SelectedValue);
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlSubCategory.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddSubCategory, null);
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

	private void ddlProductGroup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 2;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlProductGroup.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddProdGroup, null);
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

	private void ddlProductVariable1_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 3;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlProductVariable1.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddProdVar1, null);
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

	private void ddlProductVariable2_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 4;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlProductVariable2.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddProdVar2, null);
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

	private void ddlProductVariable3_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 8;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlProductVariable3.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddProdVar3, null);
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

	private void ddlProductVariable4_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 6;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlProductVariable4.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddProdVar4, null);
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

	private void ddlProductVariable5_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.FilterByID = Conversions.ToInteger(ddlLineItem.SelectedValue);
				frmProductCombosHelp2.ProdCombo = 7;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlProductVariable5.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddProdVar5, null);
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

	private void ddlCalSeason_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.ProdCombo = 5;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlCalSeason.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddCalSeason, null);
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

	private void ddlSupplier_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.ProdCombo = 9;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlSupplier.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[0].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				UiCtrlAddSupplier1.btnAddSupplier_Click(null, null);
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

	private void txtSalesTax_LostFocus(object sender, EventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Text.ToString().Trim(), "", TextCompare: false) == 0)
			{
				textBox.Text = Conversions.ToString(0);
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

	private void txtSalesTax_GotFocus(object sender, EventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Text.ToString().Trim(), "0", TextCompare: false) == 0)
			{
				textBox.Text = "";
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

	private void ShowHideControls(bool blnShow)
	{
		try
		{
			lblProductSizes.Visible = blnShow;
			grdProductSizes.Visible = blnShow;
			lblProductSizesCount.Visible = blnShow;
			btnAllProductSizes.Visible = blnShow;
			btnInvertProductSizes.Visible = blnShow;
			lblProductCombinbations.Visible = blnShow;
			grdProductCombinations.Visible = blnShow;
			lblProductCombinationsCount.Visible = blnShow;
			btnAllProductCombinatons.Visible = blnShow;
			btnInvertProductCombinations.Visible = blnShow;
			lblBarcodeSizes.Visible = blnShow;
			grdBarcodeSizes.Visible = blnShow;
			lblBarcodeCombinitions.Visible = blnShow;
			grdBarcodeCombinitions.Visible = blnShow;
			if (!blnShow)
			{
				grdSizes.CheckAllRecords();
				grdCombinations.CheckAllRecords();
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

	private void btnHelpForKeys_Click(object sender, EventArgs e)
	{
		try
		{
			frmProductDefinationKeysHelp frmProductDefinationKeysHelp2 = new frmProductDefinationKeysHelp();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmProductDefinationKeysHelp2, frmProductDefinationKeysHelp2.Name);
			frmProductDefinationKeysHelp2.ShowDialog();
			frmProductDefinationKeysHelp2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPurConFactor_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtPurConFactor.Text.Trim()))
			{
				txtPurConFactor.Text = "";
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

	private void txtPurConFactor_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\b')
		{
			e.Handled = false;
		}
		TextBox textBox = (TextBox)sender;
		if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Rounding_Factor")) > 0.0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (textBox.Text.IndexOf(".") == -1)))
		{
			e.Handled = false;
		}
	}

	private void grdAssembly_RecordsDeleted(object sender, EventArgs e)
	{
		try
		{
			int num = 1;
			GridEXRow[] rows = grdAssembly.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				gridEXRow.Cells["Sr No"].Text = Conversions.ToString(num);
				num = checked(num + 1);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ApplyScreenCustomization()
	{
		try
		{
			string strSql = "SELECT     tblSecurityForm.Form_Name_New, tblDefScreenCustomization.ControlName,  tblDefScreenCustomization.Hidden FROM         tblSecurityForm INNER JOIN  tblDefScreenCustomization ON tblSecurityForm.FORM_ID = tblDefScreenCustomization.FormID ";
			DataView defaultView = new DAL.DALReports().GetDataTable(strSql).DefaultView;
			if (defaultView.Count == 0)
			{
				return;
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'GroupBox1'";
			if (defaultView.Count != 0)
			{
				GroupBox1.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			if (GroupBox1.Visible)
			{
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblCategory'";
				if (defaultView.Count != 0)
				{
					lblCategory.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlCategory.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddCategory.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				if (ddlCategory.Visible)
				{
					defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblSubCategory'";
					if (defaultView.Count != 0)
					{
						lblSubCategory.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
						ddlSubCategory.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
						btnAddSubCategory.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					}
				}
				else
				{
					lblSubCategory.Visible = false;
					ddlSubCategory.Visible = false;
					btnAddSubCategory.Visible = false;
				}
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductGroup'";
				if (defaultView.Count != 0)
				{
					lblProductGroup.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlProductGroup.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddProdGroup.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductVariable1'";
				if (defaultView.Count != 0)
				{
					lblProductVariable1.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlProductVariable1.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddProdVar1.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductVariable2'";
				if (defaultView.Count != 0)
				{
					lblProductVariable2.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlProductVariable2.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddProdVar2.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				GroupBox1.Size = GroupBox1.GetPreferredSize(GroupBox1.Size);
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'grpInvoiceOptions'";
			if (defaultView.Count != 0)
			{
				grpInvoiceOptions.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			if (grpInvoiceOptions.Visible)
			{
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblCalendarSeason'";
				if (defaultView.Count != 0)
				{
					lblCalendarSeason.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlCalSeason.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddCalSeason.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductVariable4'";
				if (defaultView.Count != 0)
				{
					lblProductVariable4.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlProductVariable4.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddProdVar4.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductVariable5'";
				if (defaultView.Count != 0)
				{
					lblProductVariable5.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlProductVariable5.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddProdVar5.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductVariable3'";
				if (defaultView.Count != 0)
				{
					lblProductVariable3.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					ddlProductVariable3.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					btnAddProdVar3.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
				grpInvoiceOptions.Size = grpInvoiceOptions.GetPreferredSize(GroupBox1.Size);
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblSupplier'";
			if (defaultView.Count != 0)
			{
				lblSupplier.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				ddlSupplier.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				UiCtrlAddSupplier1.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'GroupBox2'";
			if (defaultView.Count != 0)
			{
				GroupBox2.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'grpOwnership'";
			if (defaultView.Count != 0)
			{
				grpOwnership.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'GroupBox3'";
			if (defaultView.Count != 0)
			{
				GroupBox3.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'GroupBox4'";
			if (defaultView.Count != 0)
			{
				GroupBox4.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'GroupBox5'";
			if (defaultView.Count != 0)
			{
				GroupBox5.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblSupplier'";
			if (defaultView.Count != 0)
			{
				grpSupplier.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			GroupBox13.Size = GroupBox13.GetPreferredSize(GroupBox13.Size);
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'btnProductPicture'";
			if (defaultView.Count != 0)
			{
				btnProductPicture.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				pbProductImage.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblNoPieces'";
			if (defaultView.Count != 0)
			{
				lblNoPieces.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				txtNoPieces.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				GroupBox13.Size = GroupBox13.GetPreferredSize(GroupBox13.Size);
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'grpBoxInvLevel'";
			if (defaultView.Count != 0)
			{
				grpSizeColor.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblProductCreationDate'";
			if (defaultView.Count != 0)
			{
				lblProductCreationDate.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				dtCreationDate.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'lblTechnicalDetail'";
			if (defaultView.Count != 0)
			{
				lblTechnicalDetail.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				txtTechDetails.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'btnProductPicture'";
			if (defaultView.Count != 0)
			{
				btnProductPicture.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				pbProductImage.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'GroupBox23'";
			if (defaultView.Count != 0)
			{
				GroupBox23.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
			}
			try
			{
				defaultView.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtWholeSalePrice'";
				if (defaultView.Count != 0)
				{
					Label13.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
					txtWholeSalePrice.Visible = Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(defaultView[0][2]));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				chkRFID.Checked = false;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled")))
				{
					chkRFID.Visible = true;
				}
				else
				{
					chkRFID.Visible = false;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				chkRFID.Visible = false;
				ProjectData.ClearProjectError();
			}
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("product_code_only");
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0))
				{
					btnSize.Visible = false;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0))
				{
					btnColor.Visible = false;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAssembly_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index == 4 && !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			return;
		}
		string text = e.Value.ToString();
		short num = 0;
		checked
		{
			short num2 = (short)text.Length;
			short num3 = 1;
			while (true)
			{
				short num4 = num3;
				short num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(text, num3, 1).ToString(), ".", TextCompare: false) == 0)
				{
					num++;
				}
				num3 = (short)unchecked(num3 + 1);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), ".", TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			if (num > 1)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				return;
			}
			int index = e.Column.Index;
			if (index == 4)
			{
				ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
				e.Value = Math.Round(Conversions.ToDouble(e.Value), global::Utility.Utility.gintQtyRound);
			}
		}
	}

	private void pbProductImage_MouseHover(object sender, EventArgs e)
	{
		try
		{
			if (GrdAllRecords.GetValue(49) != null && GrdAllRecords.GetValue(49).ToString().Trim()
				.Length > 0)
			{
				btnDeletePict.Visible = true;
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
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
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

	private void btnDeletePict_MouseHover(object sender, EventArgs e)
	{
		try
		{
			if (GrdAllRecords.GetValue(49) != null && GrdAllRecords.GetValue(49).ToString().Trim()
				.Length > 0)
			{
				btnDeletePict.Visible = true;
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

	private void btnDeletePict_MouseLeave(object sender, EventArgs e)
	{
		try
		{
			btnDeletePict.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlCategory_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlLineItem.SelectedIndex != -1 && ddlCategory.FindStringExact(ddlCategory.Text) < 0)
			{
				ddlCategory.SelectedIndex = 0;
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

	private void ddlProductGroup_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlLineItem.SelectedIndex != -1 && ddlProductGroup.FindStringExact(ddlProductGroup.Text) < 0)
			{
				ddlProductGroup.SelectedIndex = 0;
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

	private void ddlProductVariable1_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlLineItem.SelectedIndex != -1 && ddlProductVariable1.FindStringExact(ddlProductVariable1.Text) < 0)
			{
				ddlProductVariable1.SelectedIndex = 0;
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

	private void ddlProductVariable2_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlLineItem.SelectedIndex != -1 && ddlProductVariable2.FindStringExact(ddlProductVariable2.Text) < 0)
			{
				ddlProductVariable2.SelectedIndex = 0;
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

	private void ddlProductVariable3_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlProductVariable3.FindStringExact(ddlProductVariable3.Text) < 0)
			{
				ddlProductVariable3.SelectedIndex = 0;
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

	private void ddlProductVariable4_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlProductVariable4.FindStringExact(ddlProductVariable4.Text) < 0)
			{
				ddlProductVariable4.SelectedIndex = 0;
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

	private void ddlProductVariable5_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlProductVariable5.FindStringExact(ddlProductVariable5.Text) < 0)
			{
				ddlProductVariable5.SelectedIndex = 0;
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

	private void ddlPurchaseType_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlPurchaseType.FindStringExact(ddlPurchaseType.Text) < 0)
			{
				ddlPurchaseType.SelectedIndex = 0;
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

	private void ddlPurConUnit_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlPurConUnit.FindStringExact(ddlPurConUnit.Text) < 0)
			{
				ddlPurConUnit.SelectedIndex = 0;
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

	private void ddlSubCategory_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlLineItem.SelectedIndex != -1 && ddlSubCategory.FindStringExact(ddlSubCategory.Text) < 0)
			{
				ddlSubCategory.SelectedIndex = 0;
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

	private void ddlSupplier_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlSupplier.FindStringExact(ddlSupplier.Text) < 0)
			{
				ddlSupplier.SelectedIndex = 0;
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

	private void ddlAcquireType_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlAcquireType.FindStringExact(ddlAcquireType.Text) < 0)
			{
				ddlAcquireType.SelectedIndex = 0;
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

	private void ddlCalSeason_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlCalSeason.FindStringExact(ddlCalSeason.Text) < 0)
			{
				ddlCalSeason.SelectedIndex = 0;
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

	private void ddlLineItem_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlLineItem.FindStringExact(ddlLineItem.Text) < 0)
			{
				ddlLineItem.SelectedIndex = 0;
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

	private void ddlManufacturer_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (ddlManufacturer.FindStringExact(ddlManufacturer.Text) < 0)
			{
				ddlManufacturer.SelectedIndex = 0;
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

	private void TabPgProduct_MouseClick(object sender, MouseEventArgs e)
	{
		if (chkUserPrice.Checked)
		{
			txtPrice.Enabled = false;
			txtProductPrice.Enabled = false;
			dtOpeningDate.Enabled = false;
			txtWholeSalePrice.Enabled = false;
		}
	}

	private void txtAssemblyQty_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void ddlLineItem_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 113)
			{
				AddConfigValue(btnAddLineItem, null);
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

	private void UiCtrlProductCode1_KeyPress(object sender, KeyPressEventArgs e)
	{
		string value = Conversions.ToString(e.KeyChar);
		if (!char.IsLetter(Conversions.ToChar(value)) | !char.IsNumber(Conversions.ToChar(value)))
		{
			UiCtrlProductCode1.txtProductCode.Text = "\0";
		}
	}

	private void UiCtrlProductCode1_Validated(object sender, EventArgs e)
	{
	}

	private void uiCtrlProductCode_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void grdOpeningStock_GotFocus(object sender, EventArgs e)
	{
		grdOpeningStock.Col = 9;
	}

	private void ddlAcquireType_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.ProdCombo = 10;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlAcquireType.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[2].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				EventArgs e2 = new EventArgs();
				AddConfigValue(btnAddAcquireType, e2);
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

	private void ddlPurchaseType_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.ProdCombo = 11;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlPurchaseType.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[2].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				EventArgs e2 = new EventArgs();
				AddConfigValue(btnAddPurchaseType, e2);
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

	private void ddlManufacturer_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyValue == 112)
			{
				frmProductCombosHelp frmProductCombosHelp2 = new frmProductCombosHelp();
				frmProductCombosHelp2.ProdCombo = 12;
				frmProductCombosHelp2.ShowDialog();
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(frmProductCombosHelp2.Tag)))
				{
					ddlManufacturer.SelectedValue = ((GridEXRow)frmProductCombosHelp2.Tag).Cells[2].Text;
				}
			}
			else if (e.KeyValue == 113)
			{
				EventArgs e2 = new EventArgs();
				AddConfigValue(btnAddManufacturedBy, e2);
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

	/// <summary>
	///  CR # 3811
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void chkFloatingPrice_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			cmbCurrency.Enabled = chkFloatingPrice.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbOpeningShop_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (cmbOpeningShop.FindStringExact(cmbOpeningShop.Text) < 0)
			{
				cmbOpeningShop.SelectedIndex = 0;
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

	public void CreateImageThumbnail(string ImagePath, string newPath)
	{
		checked
		{
			try
			{
				Bitmap bitmap = new Bitmap(ImagePath);
				int thumbWidth = default(int);
				int thumbHeight = default(int);
				if (bitmap.Height > 300)
				{
					if (bitmap.Width > 300)
					{
						thumbWidth = 300;
						thumbHeight = (int)Math.Round((double)bitmap.Height / ((double)bitmap.Width / 300.0));
					}
					else
					{
						thumbHeight = 300;
						thumbWidth = (int)Math.Round((double)bitmap.Width / ((double)bitmap.Height / 300.0));
					}
				}
				else if (bitmap.Width > 300)
				{
					if (bitmap.Height > 300)
					{
						thumbHeight = 300;
						thumbWidth = (int)Math.Round((double)bitmap.Width / ((double)bitmap.Height / 300.0));
					}
					else
					{
						thumbWidth = 300;
						thumbHeight = (int)Math.Round((double)bitmap.Height / ((double)bitmap.Width / 300.0));
					}
				}
				else if ((bitmap.Width <= 300 && bitmap.Height <= 300) ? true : false)
				{
					thumbWidth = bitmap.Width;
					thumbHeight = bitmap.Height;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SaveHighQualityImages").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					Image image = new Bitmap(Image.FromFile(ImagePath));
					Bitmap bitmap2 = new Bitmap(thumbWidth, thumbHeight);
					Graphics graphics = Graphics.FromImage(bitmap2);
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics.CompositingQuality = CompositingQuality.HighQuality;
					graphics.SmoothingMode = SmoothingMode.HighQuality;
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					graphics.CompositingMode = CompositingMode.SourceOver;
					graphics.DrawImage(image, 0, 0, thumbWidth, thumbHeight);
					bitmap2.Save(newPath);
				}
				else
				{
					Image.GetThumbnailImageAbort callback = default(Image.GetThumbnailImageAbort);
					IntPtr callbackData = default(IntPtr);
					Image thumbnailImage = bitmap.GetThumbnailImage(thumbWidth, thumbHeight, callback, callbackData);
					thumbnailImage.Save(newPath, ImageFormat.Jpeg);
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

	private void grdAlternateBarcode_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (AlternateBarcodesRadioButton.Checked)
			{
				grdAlternateBarcode.UpdateData();
			}
			else
			{
				if (grdAlternateBarcode.GetRow().RowType == RowType.NewRecord)
				{
					return;
				}
				if (Versioned.IsNumeric(grdAlternateBarcode.GetRow().Cells[1].Text) && Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[1].Text.ToString(), "", TextCompare: false) == 0, 0.0, grdAlternateBarcode.GetRow().Cells[1].Text.ToString()))) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid Quantity");
				}
				if (Versioned.IsNumeric(grdAlternateBarcode.GetRow().Cells[2].Text))
				{
					if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[2].Text.ToString(), "", TextCompare: false) == 0, 0.0, grdAlternateBarcode.GetRow().Cells[2].Text.ToString()))) <= 0.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid Price");
					}
				}
				else if (e.Column.Index == 2)
				{
					if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[2].Text.ToString(), "", TextCompare: false) == 0, 0.0, grdAlternateBarcode.GetRow().Cells[2].Text.ToString()))) <= 0.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidPrice"));
						grdAlternateBarcode.CurrentRow.Cells[e.Column.Index].Value = 1;
						grdAlternateBarcode.Col = e.Column.Index;
					}
				}
				else if (e.Column.Index == 1 && Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[1].Text.ToString(), "", TextCompare: false) == 0, 0.0, grdAlternateBarcode.GetRow().Cells[1].Text.ToString()))) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidQTY"));
					grdAlternateBarcode.CurrentRow.Cells[e.Column.Index].Value = 1;
					grdAlternateBarcode.Col = e.Column.Index;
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

	private void grdAlternateBarcode_AddingRecord(object sender, CancelEventArgs e)
	{
		try
		{
			grdAlternateBarcode.SetValue(5, "Delete");
			if ((Versioned.IsNumeric(grdAlternateBarcode.GetRow().Cells[1].Text) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[1].Text, "", TextCompare: false) == 0)) && Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[1].Text.ToString(), "", TextCompare: false) == 0, 0.0, grdAlternateBarcode.GetRow().Cells[1].Text.ToString()))) <= 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid Quantity");
				e.Cancel = true;
				return;
			}
			if ((Versioned.IsNumeric(grdAlternateBarcode.GetRow().Cells[2].Text) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[2].Text, "", TextCompare: false) == 0)) && Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[2].Text.ToString(), "", TextCompare: false) == 0, 0.0, grdAlternateBarcode.GetRow().Cells[2].Text.ToString()))) <= 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid Price");
				e.Cancel = true;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[0].Text.ToString(), "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid Price");
				e.Cancel = true;
				return;
			}
			DataTable dataTable = (DataTable)grdAlternateBarcode.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Barcode"].ToString(), grdAlternateBarcode.GetRow().Cells[0].Text.ToString(), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("This Barcode has already been added");
					e.Cancel = true;
					break;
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

	private void grdAlternateBarcode_DeletingRecord(object sender, RowActionCancelEventArgs e)
	{
	}

	private void grdAlternateBarcode_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (grdAlternateBarcode.GetRow().RowType == RowType.NewRecord)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAlternateBarcode.GetRow().Cells[3].Value.ToString(), "", TextCompare: false) != 0)
			{
				Delete(grdAlternateBarcode.GetRow().Cells[3].Value.ToString());
				return;
			}
			grdAlternateBarcode.AllowDelete = InheritableBoolean.True;
			grdAlternateBarcode.Delete();
			DataTable dataTable = (DataTable)grdAlternateBarcode.DataSource;
			if (dataTable.Rows.Count == 0)
			{
				grdAlternateBarcode.Refetch();
				return;
			}
			dataTable.AcceptChanges();
			grdAlternateBarcode.AllowDelete = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataView GetMendatoryFieldList()
	{
		DataView result = default(DataView);
		try
		{
			string strSql = " SELECT     'frmdefproduct' as form_name_new, tblDefScreenCustomization.ControlName,  tblDefScreenCustomization.Hidden  FROM tblDefScreenCustomization  where Formid = 0 ";
			DataView defaultView = new DAL.DALReports().GetDataTable(strSql).DefaultView;
			result = defaultView;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnDsplyAll_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Displaying products.....");
				ProductDAL productDAL = new ProductDAL();
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				DataTable dataTable4 = new DataTable();
				string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: false) == 0)
				{
					dataTable2 = productDAL.GetAll(ddlLineItem.SelectedValue.ToString(), Onload: true);
					dataTable3 = productDAL.GetAllAttributes(ddlLineItem.SelectedValue.ToString(), blnAssortmentEnabled: true);
					dataTable4 = productDAL.GetAllAttributes(ddlLineItem.SelectedValue.ToString(), blnAssortmentEnabled: true, "", FirstFifteen: false);
					int num = 1;
					int num2;
					int num3;
					do
					{
						dataTable2.Columns.Add("Attribute" + Conversions.ToString(num) + "Value", typeof(string));
						num++;
						num2 = num;
						num3 = 30;
					}
					while (num2 <= num3);
					foreach (DataRow row in dataTable3.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["product_id"])) || !int.TryParse(row["product_id"].ToString(), out var result) || 1 == 0)
						{
							continue;
						}
						object obj = dataTable2.Select("product_id = " + result).FirstOrDefault();
						if (obj == null)
						{
							continue;
						}
						int num4 = 1;
						int num5;
						do
						{
							string text = "Attribute" + Conversions.ToString(num4) + "Value";
							string text2 = "Attribute" + Conversions.ToString(num4) + "Value";
							if ((dataTable3.Columns.Contains(text2) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[text2]))) ? true : false)
							{
								NewLateBinding.LateIndexSet(obj, new object[2]
								{
									text,
									row[text2].ToString()
								}, null);
							}
							num4++;
							num5 = num4;
							num3 = 30;
						}
						while (num5 <= num3);
					}
					foreach (DataRow row2 in dataTable4.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["product_id"])) || !int.TryParse(row2["product_id"].ToString(), out var result2) || 1 == 0)
						{
							continue;
						}
						object obj2 = dataTable2.Select("product_id = " + Conversions.ToString(result2)).FirstOrDefault();
						if (obj2 == null)
						{
							continue;
						}
						int num6 = 16;
						int num7;
						do
						{
							string text3 = "Attribute{" + Conversions.ToString(num6) + "}Value";
							string text4 = "Attribute{" + Conversions.ToString(num6) + "}Value";
							if ((dataTable4.Columns.Contains(text4) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[text4]))) ? true : false)
							{
								NewLateBinding.LateIndexSet(obj2, new object[2]
								{
									text3,
									row2[text4].ToString()
								}, null);
							}
							num6++;
							num7 = num6;
							num3 = 30;
						}
						while (num7 <= num3);
					}
					dataTable = dataTable2;
				}
				else
				{
					dataTable = productDAL.GetAll(ddlLineItem.SelectedValue.ToString());
				}
				GrdAllRecords.DataSource = dataTable;
				GrdAllRecords.RetrieveStructure();
				ApplyGridSettings("AllProducts");
				ModUtlGlobalFunctions.EndProgressBar();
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

	public void FetchProduct()
	{
		checked
		{
			try
			{
				DataTable dataTable = null;
				DataTable dataTable2 = null;
				dataTable2 = (DataTable)GrdAllRecords.DataSource;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Product Code]='" + UiCtrlProductCode1.Text + "'");
				if (filterDataFromDataTable.Count != 0)
				{
					return;
				}
				DataTable dataTable3 = new DataTable();
				DataTable dataTable4 = new DataTable();
				DataTable dataTable5 = new DataTable();
				string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: false) == 0)
				{
					dataTable3 = new ProductDAL().GetAll(Conversions.ToString(ddlLineItem.SelectedValue), Onload: false, UiCtrlProductCode1.Text);
					dataTable4 = new ProductDAL().GetAllAttributes(Conversions.ToString(ddlLineItem.SelectedValue), blnAssortmentEnabled: false, UiCtrlProductCode1.Text);
					dataTable5 = new ProductDAL().GetAllAttributes(Conversions.ToString(ddlLineItem.SelectedValue), blnAssortmentEnabled: false, UiCtrlProductCode1.Text, FirstFifteen: false);
					int num = 1;
					int num2;
					int num3;
					do
					{
						dataTable3.Columns.Add("Attribute" + Conversions.ToString(num) + "Value", typeof(string));
						num++;
						num2 = num;
						num3 = 30;
					}
					while (num2 <= num3);
					foreach (DataRow row in dataTable4.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["product_id"])) || !int.TryParse(row["product_id"].ToString(), out var result) || 1 == 0)
						{
							continue;
						}
						object obj = dataTable3.Select("product_id = " + result).FirstOrDefault();
						if (obj == null)
						{
							continue;
						}
						int num4 = 1;
						int num5;
						do
						{
							string text = "Attribute" + Conversions.ToString(num4) + "Value";
							string text2 = "Attribute" + Conversions.ToString(num4) + "Value";
							if ((dataTable4.Columns.Contains(text2) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[text2]))) ? true : false)
							{
								NewLateBinding.LateIndexSet(obj, new object[2]
								{
									text,
									row[text2].ToString()
								}, null);
							}
							num4++;
							num5 = num4;
							num3 = 30;
						}
						while (num5 <= num3);
					}
					foreach (DataRow row2 in dataTable5.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["product_id"])) || !int.TryParse(row2["product_id"].ToString(), out var result2) || 1 == 0)
						{
							continue;
						}
						object obj2 = dataTable3.Select("product_id = " + Conversions.ToString(result2)).FirstOrDefault();
						if (obj2 == null)
						{
							continue;
						}
						int num6 = 16;
						int num7;
						do
						{
							string text3 = "Attribute{" + Conversions.ToString(num6) + "}Value";
							string text4 = "Attribute{" + Conversions.ToString(num6) + "}Value";
							if ((dataTable5.Columns.Contains(text4) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[text4]))) ? true : false)
							{
								NewLateBinding.LateIndexSet(obj2, new object[2]
								{
									text3,
									row2[text4].ToString()
								}, null);
							}
							num6++;
							num7 = num6;
							num3 = 30;
						}
						while (num7 <= num3);
					}
					dataTable = dataTable3;
				}
				else
				{
					dataTable = new ProductDAL().GetAll(Conversions.ToString(ddlLineItem.SelectedValue), Onload: false, UiCtrlProductCode1.Text);
				}
				GrdAllRecords.DataSource = dataTable;
				GrdAllRecords.RetrieveStructure();
				ApplyGridSettings("AllProducts");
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

	private void ddlSaleTaxCode_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(ddlSaleTaxCode.SelectedValue, 0, TextCompare: false))
		{
			DataRowView dataRowView = (DataRowView)ddlSaleTaxCode.SelectedItem;
			txtVAT.Text = Conversions.ToString(dataRowView["DefaultValue"]);
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ddlSaleTaxCode.SelectedValue, 2, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ddlSaleTaxCode.SelectedValue, 3, TextCompare: false))))
			{
				txtVAT.ReadOnly = true;
			}
			else
			{
				txtVAT.ReadOnly = false;
			}
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlSaleTaxCode.SelectedValue, 0, TextCompare: false))
		{
			txtVAT.Text = Conversions.ToString(0.0);
			txtVAT.ReadOnly = false;
		}
	}

	private void frmDefProduct_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void prntdcmntCustomTemplate_PrintPage(object sender, PrintPageEventArgs e)
	{
		try
		{
			objBCPrint.PrintGenericBarcode(strProductItemIds, lstQty, mNDBCtemplate, dtTemplates, e, dtGrid);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAlternateBarcode_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (AlternateBarcodesRadioButton.Checked)
			{
				if (!((e.Column.Index == 5) | (e.Column.Index == 6) | (e.Column.Index == 7) | (e.Column.Index == 8) | (e.Column.Index == 9)) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), string.Empty, TextCompare: false) == 0)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdAlternateBarcode.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					ProductItem productItem = new ProductItem();
					if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[5])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[5].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[5], e.Value.ToString(), TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
						e.Value = "";
						return;
					}
					if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[6])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[6].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[6], e.Value.ToString(), TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
						e.Value = "";
						return;
					}
					if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[7])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[7].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[7], e.Value.ToString(), TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
						e.Value = "";
						return;
					}
					if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[8])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[8].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[8], e.Value.ToString(), TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
						e.Value = "";
						return;
					}
					if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[9])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[9].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[9], e.Value.ToString(), TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
						e.Value = "";
						return;
					}
				}
				DALReports dALReports = new DALReports();
				string strSql = "Select Count(*) as Counti From tblProductItem Where CustomerSKUCode = '" + e.Value.ToString() + "' or CustomerSKUCode2 = '" + e.Value.ToString() + "'  or CustomerSKUCode3 = '" + e.Value.ToString() + "' or CustomerSKUCode4 = '" + e.Value.ToString() + "' or CustomerSKUCode5 = '" + e.Value.ToString() + "'";
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql)[0], 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
					e.Value = "";
					return;
				}
				strSql = "Select Count(*) as Counti From tblDefProducts Where Product_Code = '" + e.Value.ToString() + "'";
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql)[0], 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustCodeProductCodeExists"));
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				strSql = "select Count(*) as Counti from tbldefProductAlternateBarcode where Barcode = '" + e.Value.ToString() + "'";
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql)[0], 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("This alternate barcode is already defined as a nested code");
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				else
				{
					if (!e.Value.ToString().Contains("-"))
					{
						return;
					}
					string[] array = e.Value.ToString().Split('-');
					if (array.Length != 3)
					{
						return;
					}
					strSql = "Select line_item_id From tblDefProducts Where Product_Code = '" + array[0] + "'";
					DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
					if (dataRow2 == null || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow2[0], 0, TextCompare: false))
					{
						return;
					}
					strSql = "";
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select size_id  From tblDefSizes Where line_item_id = ", dataRow2[0]), " and field_code = '"), array[1]), "'"));
					DataRow dataRow3 = dALReports.ReturnDataRow(strSql);
					if (dataRow3 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow3[0], 0, TextCompare: false))
					{
						strSql = "";
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select combinition_id  From tblDefCombinitions Where line_item_id = ", dataRow2[0]), " and field_code = '"), array[2]), "'"));
						DataRow dataRow4 = dALReports.ReturnDataRow(strSql);
						if (dataRow4 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow4[0], 0, TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("This Code is already defined as a complete sku");
							e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
						}
					}
				}
			}
			else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAlternateBarcode_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAlternateBarcode.DataSource;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAlternateBarcode_RowDrag(object sender, RowDragEventArgs e)
	{
	}

	private void txtNoPieces_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsControl(e.KeyChar) & !char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) != 0))
			{
				e.Handled = true;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) == 0) & (txtNoPieces.Text.IndexOf(".") > -1))
			{
				e.Handled = true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (txtNoPieces.Text.Length == 0))
			{
				txtNoPieces.Text = "0.";
				txtNoPieces.Select(txtNoPieces.Text.Length, 0);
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

	private void frmDefProduct_Shown(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
			{
				ModUtlGlobalFunctions.ApplyRTL(this);
				btnHelpForKeys.Left = checked(btnHelpForKeys.Parent.Size.Width - (btnHelpForKeys.Left + btnHelpForKeys.Width));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlPromotionProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetProductHelpforPromotion();
			UiCtrlPromotionProductCode.Text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetProductHelpforPromotion()
	{
		try
		{
			grdPromotion.UpdateData();
			dtProductHelp = (DataTable)grdPromotion.DataSource;
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
			}
			if (dtProductHelp.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("ProductItemID", typeof(string));
				dtProductHelp.Columns.Add(column);
				DataColumn column2 = new DataColumn("ProductCode", typeof(string));
				dtProductHelp.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ProductName", typeof(string));
				dtProductHelp.Columns.Add(column3);
				DataColumn column4 = new DataColumn("Delete", typeof(string));
				dtProductHelp.Columns.Add(column4);
			}
			DataRow[] array = dtProductHelp.Select("ProductItemID=" + Conversions.ToString(UiCtrlPromotionProductCode.ProductItemID) + "");
			int count = dtProductHelp.Rows.Count;
			if (array.Length > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgProductisAlreadyLoaded"));
				return;
			}
			DataRow dataRow = dtProductHelp.NewRow();
			dataRow["ProductName"] = UiCtrlPromotionProductCode.ProductName;
			dataRow["ProductItemID"] = UiCtrlPromotionProductCode.ProductItemID;
			dataRow["ProductCode"] = UiCtrlPromotionProductCode.ProductCode;
			dtProductHelp.Rows.InsertAt(dataRow, 0);
			grdPromotion.DataSource = null;
			grdPromotion.DataSource = dtProductHelp;
			grdPromotion.RetrieveStructure();
			ApplyGridSettings("Promotion");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			dtProductHelp = null;
		}
	}

	private void grdPromotion_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdPromotion.AllowDelete = InheritableBoolean.True;
			grdPromotion.Delete();
			grdPromotion.Update();
			grdPromotion.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			UiCtrlPromotionProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void pnlProductCodeOnly_Paint(object sender, PaintEventArgs e)
	{
	}

	private void LinkVendorCost_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (grpVendorCost.Visible)
			{
				grpVendorCost.Visible = false;
				LinkVendorCost.Text = "Show Vendor Cost Info";
			}
			else
			{
				grpVendorCost.Visible = true;
				grpVendorCost.BringToFront();
				LinkVendorCost.Text = "Hide Vendor Cost Info";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BackgroundWork_TesSystem_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("tesSystemApiLink");
			string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("tesSystemsecretKey");
			DataTable dataTable = new DataTable();
			dataTable = GetSkuCodeList(objProduct.ProductID);
			foreach (DataRow row in dataTable.Rows)
			{
				string strSku = Conversions.ToString(row["Product_Code"]);
				object dataSKU = GetDataSKU(strSku, systemConfigurationValue, systemConfigurationValue2);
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

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_0_GetDataSKU))]
	public static Task<string> GetDataSKU(string strSku, string apiLink, string secretKey)
	{
		VB_0024StateMachine_0_GetDataSKU stateMachine = default(VB_0024StateMachine_0_GetDataSKU);
		stateMachine._0024VB_0024Local_strSku = strSku;
		stateMachine._0024VB_0024Local_apiLink = apiLink;
		stateMachine._0024VB_0024Local_secretKey = secretKey;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
		return stateMachine._0024Builder.Task;
	}

	public static string CreateToken(string message, string secret)
	{
		secret = ((secret != null) ? secret : "");
		object instance = new ASCIIEncoding();
		object[] array = new object[1] { secret };
		object[] arguments = array;
		bool[] array2 = new bool[1] { true };
		object obj = NewLateBinding.LateGet(instance, null, "GetBytes", arguments, null, null, array2);
		if (array2[0])
		{
			secret = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
		}
		byte[] key = (byte[])obj;
		object[] array3 = new object[1] { message };
		object[] arguments2 = array3;
		array2 = new bool[1] { true };
		object obj2 = NewLateBinding.LateGet(instance, null, "GetBytes", arguments2, null, null, array2);
		if (array2[0])
		{
			message = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
		}
		byte[] buffer = (byte[])obj2;
		HMACSHA256 hMACSHA = new HMACSHA256(key);
		byte[] inArray = hMACSHA.ComputeHash(buffer);
		return Convert.ToBase64String(inArray);
	}

	public DataTable GetSkuCodeList(int ProductID)
	{
		try
		{
			string strSql = "select case when l.isassortmentenabled = 1 then p.product_code+'-'+s.field_code+'-'+c.field_code else p.product_code end as Product_code from tblproductitem pi inner join tbldefsizes s on s.size_id = pi.size_id inner join tbldefcombinitions c on c.combinition_id = pi.combinition_id inner join tbldefproducts p on pi.product_id = p.product_id inner join tbldeflineitems l on l.line_item_id = p.line_item_id where p.product_id = " + Conversions.ToString(ProductID) + "";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSystemConfig_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmSystemConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnLineItem_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefLineItem);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSize_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSizes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnColor_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefCombinitions);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSupplier_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSupplier);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCodeTemplate_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefTemplate);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnBarcode_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmProductBarcodes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCostPrice_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmChangeProductCostPrice);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnRetailPrice_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmProductRetailPriceChange);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdateProduct_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmUpdateProductInformation);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void chkRRP_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkRRP.Checked)
			{
				lblRRP.Visible = true;
				txtRRP.Visible = true;
				grdProductPrice.RootTable.Columns[7].Visible = true;
			}
			else
			{
				lblRRP.Visible = false;
				txtRRP.Visible = false;
				grdProductPrice.RootTable.Columns[7].Visible = false;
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

	private void btnChangePrice_Click(object sender, EventArgs e)
	{
		if (mPKId == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("You can modify the prices in update mode only.");
			return;
		}
		frmUpdatePrices frmUpdatePrices2 = new frmUpdatePrices();
		frmUpdatePrices2.ProductID = mPKId;
		if (mobjControlList["UpdateRetailPrice"] != null)
		{
			frmUpdatePrices2.RetailPriceEditing = false;
		}
		else
		{
			frmUpdatePrices2.RetailPriceEditing = true;
		}
		frmUpdatePrices2.ShowInTaskbar = false;
		ModUtlGlobalFunctions.ApplyStyleSheet(frmUpdatePrices2, frmUpdatePrices2.Name);
		frmUpdatePrices2.ShowDialog();
		if (frmUpdatePrices2.UpdateButtonClicked)
		{
			GrdAllRecords_SelectionChanged(null, null);
		}
	}
}
