using System.Diagnostics;

namespace Model;

public class QtyDetail
{
	private int _ProdutItemId;

	private decimal _Quantity;

	private int _SizeId;

	public int ProdutItemId
	{
		get
		{
			return _ProdutItemId;
		}
		set
		{
			_ProdutItemId = value;
		}
	}

	public decimal Quantity
	{
		get
		{
			return _Quantity;
		}
		set
		{
			_Quantity = value;
		}
	}

	public int SizeId
	{
		get
		{
			return _SizeId;
		}
		set
		{
			_SizeId = value;
		}
	}

	[DebuggerNonUserCode]
	public QtyDetail()
	{
	}
}
