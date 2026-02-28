using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

public class GildedRoseTests
{
	private static GildedRose TestSetup(params Item[] items)
	{
		return new GildedRose(new List<Item>(items));
	}

	#region ------------------- Normal Item Test Cases -------------------

	[Fact]
	public void Update_NormalItem_Quality_ShouldDegradeByOneEachDayBeforeSellDate()
	{
		var item = new Item { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 10 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(9, item.Quality);
		Assert.Equal(4, item.SellIn);
	}

	[Fact]
	public void Update_NormalItem_Quality_ShouldDegradeTwiceAsFastAfterSellDate()
	{
		var item = new Item { Name = "Elixir of the Mongoose", SellIn = 0, Quality = 10 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(8, item.Quality);
	}

	[Fact]
	public void Update_NormalItem_Quality_ShouldNeverGoNegative()
	{
		var item = new Item { Name = "Elixir of the Mongoose", SellIn = 0, Quality = 0 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(0, item.Quality);
	}

	#endregion


	#region ---------------------- Aged Brie Test Cases ----------------------

	[Fact]
	public void Update_AgedBrie_Quality_ShouldIncreaseByOneBeforeSellDate()
	{
		var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = 10 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(11, item.Quality);
	}

	[Fact]
	public void Update_AgedBrie_Quality_ShouldIncreaseTwiceAsFastAfterSellDate()
	{
		var item = new Item { Name = "Aged Brie", SellIn = 0, Quality = 10 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(12, item.Quality);
	}

	[Fact]
	public void Update_AgedBrie_Quality_ShouldNeverExceedsMax()
	{
		var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = 40 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(40, item.Quality);
	}

	#endregion


	#region ---------------------- Sulfuras Test Cases ----------------------

	[Fact]
	public void Update_Sulfuras_Quality_ShouldNeverDecrease()
	{
		var item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(80, item.Quality);
	}

	#endregion


	#region ---------------------- BackstagePass Test Cases ----------------------

	// -------------------------------------------------------------------------
	// Backstage passes to a TAFKAL80ETC concert
	// Acceptance Rule: Quality increases by 1 when SellIn > 7,
	//              increases by 3 when SellIn <= 7,
	//              increases by 4 when SellIn <= 2,
	//              drops to 0 after the concert (SellIn < 0).
	//       Quality never exceeds 40.
	// -------------------------------------------------------------------------

	[Fact]
	public void Update_BackstagePass_Quality_ShouldIncreaseByOneWhenMoreThanSevenDays()
	{
		var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 15, Quality = 20 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(21, item.Quality);
		Assert.Equal(14, item.SellIn);
	}

	[Fact]
	public void Update_BackstagePass_Quality_ShouldIncreaseByThreeWhenSevenDaysOrLess()
	{
		var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 7, Quality = 20 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(23, item.Quality);
	}

	[Fact]
	public void Update_BackstagePass_Quality_ShouldIncreaseByFourWhenTwoDaysOrLess()
	{
		var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 2, Quality = 20 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(24, item.Quality);
	}

	[Fact]
	public void Update_BackstagePass_Quality_ShouldDropToZeroAfterConcert()
	{
		var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 0, Quality = 40 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(0, item.Quality);
	}

	[Fact]
	public void Update_BackstagePass_Quality_ShouldNeverExceedsMax()
	{
		var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 2, Quality = 38 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(40, item.Quality);
	}

	#endregion


	#region ---------------------- Conjured Item Test Cases ----------------------

	// -------------------------------------------------------------------------
	// Conjured items
	// Rule: Quality degrades twice as fast as normal items —
	//       by 2 before sell-by date, and by 4 after. Quality is never negative.
	// -------------------------------------------------------------------------

	[Fact]
	public void Update_Conjured_Quality_ShouldDegradeTwiceAsFastBeforeSellDate()
	{
		var item = new Item { Name = "Conjured Mana Cake", SellIn = 5, Quality = 10 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(8, item.Quality);
	}

	[Fact]
	public void Update_Conjured_Quallity_ShouldDegradeFourTimesAsFastAfterSellDate()
	{
		var item = new Item { Name = "Conjured Mana Cake", SellIn = 0, Quality = 10 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(6, item.Quality);
	}

	[Fact]
	public void Update_Conjured_Quality_ShouldNeverGoesNegative()
	{
		var item = new Item { Name = "Conjured Mana Cake", SellIn = 5, Quality = 1 };
		TestSetup(item).UpdateQuality();
		Assert.Equal(0, item.Quality);
	}

	#endregion
}