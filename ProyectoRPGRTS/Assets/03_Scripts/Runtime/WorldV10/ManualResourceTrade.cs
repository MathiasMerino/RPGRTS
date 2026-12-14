namespace Aethernia
{
    public static class ManualResourceTrade
    {
        // One existing treasury. Buying is dearer than selling, so round trips cannot mint gold.
        public static bool Execute(PrototypeState s,SettlementRules rules,bool wood,bool buy,int amount)
        {
            if(s==null||rules==null||!s.InPlayerSettlement||!SettlementOperations.Has(s,"warehouse")||amount<=0||amount>10000)return false;
            int stock=wood?s.Wood:s.Food;int cap=SettlementOperations.Capacity(s,rules);
            int cost=amount*2;
            if(buy){if(s.Gold<cost||stock>cap-amount)return false;stock+=amount;s.Gold-=cost;}
            else{if(stock<amount||s.Gold>999999-amount)return false;stock-=amount;s.Gold+=amount;}
            if(wood)s.Wood=stock;else s.Food=stock;return true;
        }
    }
}
