using System;

public class GameConstant
{
    public const int UsdToCoinRate = 500;
    public const int QuantityForSale = 3;
    private const float Booster1_pack_price = 2000;
    private const float Booster2_pack_price = 2000;
    private const float Booster3_pack_price = 2000;
    private const float Booster4_pack_price = 2000;

    public static readonly float Booster1_price = (float)Math.Round(Booster1_pack_price/QuantityForSale,2);
    public static readonly float Booster2_price = (float)Math.Round(Booster2_pack_price/QuantityForSale,2);
    public static readonly float Booster3_price = (float)Math.Round(Booster3_pack_price/QuantityForSale,2);
    public static readonly float Booster4_price = (float)Math.Round(Booster4_pack_price/QuantityForSale,2);
}
