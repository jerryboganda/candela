using System.Collections.Generic;
using System.Data;

namespace Model;

public class SAPIntegration
{
	private List<B1Size> _lstSizes;

	private List<B1Color> _lstColors;

	private List<B1LineItem> _lstLineItems;

	private List<B1Products> _lstProducts;

	private DataTable _dtProducts;

	private int _userId;

	public List<B1Size> lstSizes
	{
		get
		{
			return _lstSizes;
		}
		set
		{
			_lstSizes = value;
		}
	}

	public List<B1Color> lstColors
	{
		get
		{
			return _lstColors;
		}
		set
		{
			_lstColors = value;
		}
	}

	public List<B1LineItem> lstLineItems
	{
		get
		{
			return _lstLineItems;
		}
		set
		{
			_lstLineItems = value;
		}
	}

	public List<B1Products> lstProducts
	{
		get
		{
			return _lstProducts;
		}
		set
		{
			_lstProducts = value;
		}
	}

	public DataTable dtProducts
	{
		get
		{
			return _dtProducts;
		}
		set
		{
			_dtProducts = value;
		}
	}

	public int userId
	{
		get
		{
			return _userId;
		}
		set
		{
			_userId = value;
		}
	}

	public SAPIntegration()
	{
		lstSizes = new List<B1Size>();
		lstColors = new List<B1Color>();
		lstLineItems = new List<B1LineItem>();
		lstProducts = new List<B1Products>();
	}
}
