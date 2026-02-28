using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
	private const int MaxQuality = 40;
	private const int MinQuality = 0;

	private const string AgedBrie = "Aged Brie";
	private const string Sulfuras = "Sulfuras";
	private const string BackstagePasses = "Backstage passes";
	private const string Conjured = "Conjured";

	IList<Item> Items;

	public GildedRose(IList<Item> Items)
	{
		this.Items = Items;
	}

	public void UpdateQuality()
	{
		foreach (var item in Items)
		{
			if (item.Name.Contains(Sulfuras))
				continue;

			if (item.Name.Contains(BackstagePasses))
			{
				int increase = 1;

				item.SellIn -= 1;

				if (item.SellIn < 0)
				{
					item.Quality = MinQuality;
					continue;
				}

				if (item.SellIn < 2)
					increase = 4;
				else if (item.SellIn < 7)
					increase = 3;

				item.Quality = DefaultToMaxOrMin(item.Quality + increase);
				continue;
			}

			if (item.Name.Contains(AgedBrie))
			{
				item.SellIn--;
				int increase = item.SellIn < 0 ? 2 : 1;
				item.Quality = DefaultToMaxOrMin(item.Quality + increase);
				continue;
			}

			if (item.Name.Contains(Conjured))
			{
				item.SellIn--;
				int conjDegradation = item.SellIn < 0 ? 4 : 2;
				item.Quality = DefaultToMaxOrMin(item.Quality - conjDegradation);

				continue;
			}

			item.SellIn--;
			int degradation = item.SellIn < 0 ? 2 : 1;
			item.Quality = DefaultToMaxOrMin(item.Quality - degradation);
		}
	}

	// Ensures that the quality of an item is always between the defined minimum and maximum values.
	private int DefaultToMaxOrMin(int value)
	{
		return value > MaxQuality
			? MaxQuality : value < MinQuality
			? MinQuality : value;
	}
}